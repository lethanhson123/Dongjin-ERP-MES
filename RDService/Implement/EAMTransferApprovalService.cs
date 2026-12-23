using Context.Context;
using Data.Model;
using Microsoft.EntityFrameworkCore;
using RDModels.Entities;

namespace RDService.Implement
{
    /// <summary>
    /// Tạo và xử lý chuỗi phê duyệt RAD cho phiếu điều chuyển tài sản.
    /// Viết riêng (không sửa ApprovalService của RAD) vì luồng khác cần PIN/chữ ký,
    /// còn ở đây cần hook áp dụng tài sản ngay khi bước cuối hoàn tất.
    /// </summary>
    public class EAMTransferApprovalService
    {
        /// <summary>Chuỗi chính xác dùng cho mọi approval điều chuyển.</summary>
        public const string RelatedModule = "EAM_ASSET_TRANSFER";

        public const string ApproverRoleApprover = "Approver";
        public const string ApproverStatusPending = "Pending";
        public const string ApproverStatusWaiting = "Waiting";
        public const string ApproverStatusApproved = "Approved";
        public const string ApproverStatusRejected = "Rejected";
        public const string ApproverStatusSkipped = "Skipped";

        private readonly Context.Context.Context _erpContext;
        private readonly RDContext.Context.Context _radContext;
        private readonly EAMTransferApplyService _applyService;

        public EAMTransferApprovalService(
            Context.Context.Context erpContext,
            RDContext.Context.Context radContext,
            EAMTransferApplyService applyService)
        {
            _erpContext = erpContext;
            _radContext = radContext;
            _applyService = applyService;
        }

        /// <summary>
        /// Tạo ApprovalRequest bên DB RAD từ phiếu điều chuyển đã lưu, rồi ghi ngược
        /// mã approval về header phiếu. Không áp dụng tài sản — việc đó chờ duyệt xong.
        /// </summary>
        public async Task<(bool ok, string message)> CreateApprovalAsync(long transferRequestId)
        {
            var request = await _erpContext.EAMAssetTransferRequest
                .FirstOrDefaultAsync(r => r.ID == transferRequestId && r.Active == true);

            if (request == null) return (false, "Không tìm thấy phiếu điều chuyển.");

            // Đã có approval rồi thì thôi (gọi lặp an toàn).
            if (request.ApprovalRequestId.HasValue) return (true, "Phiếu đã có yêu cầu phê duyệt.");

            var approvers = await _erpContext.EAMAssetTransferApprover.AsNoTracking()
                .Where(a => a.TransferRequestID == transferRequestId && a.Active == true)
                .OrderBy(a => a.Sequence)
                .ToListAsync();

            if (approvers.Count == 0) return (false, "Phiếu chưa có người duyệt.");

            var details = await _erpContext.EAMAssetTransferDetail.AsNoTracking()
                .Where(d => d.TransferRequestID == transferRequestId && d.Active == true)
                .ToListAsync();

            var skips = await _erpContext.EAMAssetTransferSkip.AsNoTracking()
                .Where(s => s.TransferRequestID == transferRequestId && s.Active == true)
                .ToListAsync();

            // Snapshot thông tin tài sản tại thời điểm gửi duyệt (model, serial, vị trí, tình trạng...).
            var assetIds = details.Where(d => d.AssetID.HasValue).Select(d => d.AssetID!.Value).Distinct().ToList();
            var assets = assetIds.Count == 0
                ? new Dictionary<long, EAMAsset>()
                : await _erpContext.EAMAsset.AsNoTracking()
                    .Where(a => assetIds.Contains(a.ID))
                    .ToDictionaryAsync(a => a.ID);

            // Tên người duyệt lấy trực tiếp từ RAD theo ApproverId để nội dung chuỗi duyệt khớp
            // đúng người trong bảng Người phê duyệt (ApproverName trên ERP có thể thiếu).
            var approverIds = approvers.Where(a => a.ApproverId.HasValue)
                .Select(a => (long)a.ApproverId!.Value)
                .Distinct()
                .ToList();
            var approverPeople = approverIds.Count == 0
                ? new Dictionary<long, string>()
                : await _radContext.ContactPerson.AsNoTracking()
                    .Where(p => approverIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id, p => p.FullName ?? "");

            // Tra trực tiếp người giữ theo mã nhân viên trên EAMAsset.CurrentUserID.
            // Không dùng CurrentUserName của ERP vì dữ liệu cũ có thể chỉ lưu mã nhân viên.
            var holderCodes = details
                .Select(d => d.FromUserID)
                .Where(code => !string.IsNullOrWhiteSpace(code))
                .Select(code => code!)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            var holderPeople = holderCodes.Count == 0
                ? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                : await _radContext.ContactPerson.AsNoTracking()
                    .Where(p => p.IsActive && p.EmployeeCode != null && holderCodes.Contains(p.EmployeeCode))
                    .ToDictionaryAsync(p => p.EmployeeCode!, p => p.FullName ?? "", StringComparer.OrdinalIgnoreCase);

            try
            {
                var creatorContactPersonId = await ResolveCreatorContactPersonIdAsync(request);

                var approvalRequest = new ApprovalRequest
                {
                    RequestCode = await GenerateRequestCodeAsync(),
                    Title = $"Điều chuyển tài sản {request.Code}",
                    DocumentTitle = request.Name,
                    Content = BuildApprovalContent(request, details, assets, approvers, approverPeople, holderPeople, skips),
                    Type = RelatedModule,
                    RelatedModule = RelatedModule,
                    RelatedId = (int)transferRequestId,
                    Status = "Pending",
                    Priority = "Normal",
                    CreatedBy = creatorContactPersonId,
                    CreatedDate = DateTime.Now,
                    SubmitDate = DateTime.Now,
                    IsDeleted = false
                };

                _radContext.ApprovalRequests.Add(approvalRequest);
                await _radContext.SaveChangesAsync();

                // Chỉ bước đầu được Pending; các bước sau Waiting và sẽ lần lượt được mở.
                // ApprovalService của RAD tìm bước kế tiếp theo trạng thái Waiting.
                for (var i = 0; i < approvers.Count; i++)
                {
                    var approver = approvers[i];
                    _radContext.ApprovalApprovers.Add(new ApprovalApprover
                    {
                        ApprovalRequestId = approvalRequest.Id,
                        ApproverId = approver.ApproverId!.Value,
                        ApproverDepartmentID = approver.ApproverDepartmentID,
                        ApproverRole = ApproverRoleApprover,
                        Sequence = i + 1,
                        Status = i == 0 ? ApproverStatusPending : ApproverStatusWaiting,
                        AssignedDate = DateTime.Now
                    });
                }

                _radContext.ApprovalHistories.Add(new ApprovalHistory
                {
                    ApprovalRequestId = approvalRequest.Id,
                    Action = "Submit",
                    Description = $"Gửi phiếu điều chuyển {request.Code} để phê duyệt",
                    PerformedBy = creatorContactPersonId > 0 ? creatorContactPersonId : null,
                    PerformedByName = request.CreateUserName,
                    ActionDate = DateTime.Now
                });

                await _radContext.SaveChangesAsync();

                // Ghi ngược mã approval về phiếu ERP.
                request.ApprovalRequestId = approvalRequest.Id;
                request.ApprovalRequestCode = approvalRequest.RequestCode;
                await _erpContext.SaveChangesAsync();

                return (true, "Đã tạo yêu cầu phê duyệt.");
            }
            catch (Exception ex)
            {
                // Preserve the originating exception for diagnostics; never silently hide a DB failure.
                Console.Error.WriteLine($"[EAMTransferApproval] CreateApprovalAsync failed for transfer {transferRequestId}: {ex}");
                return (false, "Tạo yêu cầu phê duyệt thất bại: " + ex.Message);
            }
        }

        /// <summary>
        /// Xử lý một bước duyệt. Bước cuối (duyệt hết) sẽ gọi ApplyAsync để cập nhật tài sản.
        /// Từ chối thì đánh Skipped các bước còn lại và KHÔNG chạm tài sản.
        /// </summary>
        public async Task<(bool ok, string message)> ProcessAsync(
            int approvalRequestId,
            long actorContactPersonId,
            bool isApproved,
            string? comment)
        {
            var approval = await _radContext.ApprovalRequests
                .FirstOrDefaultAsync(r => r.Id == approvalRequestId && !r.IsDeleted);

            if (approval == null) return (false, "Không tìm thấy yêu cầu phê duyệt.");

            // Chỉ xử lý approval của đúng module này.
            if (!string.Equals(approval.RelatedModule, RelatedModule, StringComparison.Ordinal))
                return (false, "Yêu cầu phê duyệt không thuộc module điều chuyển tài sản.");

            if (approval.Status != "Pending" && approval.Status != "InProgress")
                return (false, "Yêu cầu phê duyệt đã kết thúc.");

            // Chuẩn hóa dữ liệu chưa xử lý về đúng chuỗi tuần tự. Một số phiếu cũ
            // có thể đã lưu tất cả bước là Pending; chỉ bước đầu tiên mới được Pending,
            // các bước còn lại phải là Waiting.
            var activeApprovers = await _radContext.ApprovalApprovers
                .Where(a => a.ApprovalRequestId == approvalRequestId
                         && (a.Status == ApproverStatusPending || a.Status == ApproverStatusWaiting))
                .OrderBy(a => a.Sequence)
                .ToListAsync();

            var firstActive = true;
            foreach (var approver in activeApprovers)
            {
                approver.Status = firstActive ? ApproverStatusPending : ApproverStatusWaiting;
                firstActive = false;
            }

            var pending = activeApprovers.FirstOrDefault(a =>
                a.ApproverId == actorContactPersonId && a.Status == ApproverStatusPending);

            if (pending == null) return (false, "Bạn không phải người duyệt ở bước hiện tại.");

            // Chỉ người đứng đầu chuỗi chưa duyệt mới được duyệt: nếu bước phía trước còn chờ
            // thì người sau không được vượt lượt (tránh phiếu "duyệt xong" khi còn người chưa duyệt).
            var firstPendingSequence = activeApprovers
                .Where(a => a.Status == ApproverStatusPending)
                .Select(a => a.Sequence)
                .First();
            if (pending.Sequence > firstPendingSequence)
                return (false, "Còn người duyệt ở bước trước chưa duyệt xong.");

            // Chặn duyệt lại cùng một bước đã duyệt.
            var alreadyApproved = await _radContext.ApprovalApprovers
                .AnyAsync(a => a.ApprovalRequestId == approvalRequestId
                            && a.ApproverId == actorContactPersonId
                            && a.Status == ApproverStatusApproved);
            if (alreadyApproved)
                return (false, "Bạn đã duyệt bước này rồi.");

            var transferId = approval.RelatedId ?? 0;
            if (transferId <= 0) return (false, "Yêu cầu phê duyệt không gắn với phiếu điều chuyển.");

            var transfer = await _erpContext.EAMAssetTransferRequest
                .FirstOrDefaultAsync(r => r.ID == transferId);
            if (transfer == null) return (false, "Không tìm thấy phiếu điều chuyển.");

            var now = DateTime.Now;

            // ── Từ chối ────────────────────────────────────────────────────
            if (!isApproved)
            {
                pending.Status = ApproverStatusRejected;
                pending.ApprovedDate = now;
                pending.Comments = comment;

                approval.Status = "Rejected";
                approval.CompletedDate = now;

                // Các bước phía sau (Pending/Waiting, chưa ai duyệt) đánh Skipped để chuỗi dừng hẳn.
                var remaining = await _radContext.ApprovalApprovers
                    .Where(a => a.ApprovalRequestId == approvalRequestId
                             && a.Sequence > pending.Sequence
                             && (a.Status == ApproverStatusPending || a.Status == ApproverStatusWaiting))
                    .ToListAsync();
                foreach (var item in remaining) item.Status = ApproverStatusSkipped;

                _radContext.ApprovalHistories.Add(BuildHistory(approvalRequestId, "Reject",
                    comment ?? "Đã từ chối", actorContactPersonId, now));

                await _radContext.SaveChangesAsync();

                transfer.Status = "Rejected";
                transfer.RejectedDate = now;
                transfer.RejectedReason = comment;
                await _erpContext.SaveChangesAsync();

                return (true, "Đã từ chối phiếu điều chuyển.");
            }

            // ── Duyệt ──────────────────────────────────────────────────────
            pending.Status = ApproverStatusApproved;
            pending.ApprovedDate = now;
            pending.Comments = comment;

            _radContext.ApprovalHistories.Add(BuildHistory(approvalRequestId, "Approve",
                comment ?? "Đã phê duyệt", actorContactPersonId, now));

            // Chỉ mở đúng bước kế tiếp đang ở trạng thái Waiting.
            // CreateApprovalAsync khởi tạo bước đầu là Pending, các bước sau là Waiting;
            // sau khi người hiện tại duyệt, chuyển Waiting đầu tiên thành Pending.
            var next = await _radContext.ApprovalApprovers
                .Where(a => a.ApprovalRequestId == approvalRequestId
                         && a.Sequence > pending.Sequence
                         && a.Status == ApproverStatusWaiting)
                .OrderBy(a => a.Sequence)
                .FirstOrDefaultAsync();

            if (next != null)
            {
                next.Status = ApproverStatusPending;
                approval.Status = "InProgress";
                await _radContext.SaveChangesAsync();
                return (true, "Đã duyệt. Chuyển sang người duyệt tiếp theo.");
            }

            // Bước cuối: chốt approval trước, rồi mới áp dụng tài sản.
            approval.Status = "Approved";
            approval.CompletedDate = now;
            await _radContext.SaveChangesAsync();

            transfer.Status = "Approved";
            transfer.ApprovedDate = now;
            await _erpContext.SaveChangesAsync();

            // ApplyAsync lo phần bất biến "không áp dụng một phần". Nếu lỗi, phiếu là
            // ApplyFailed trong khi approval vẫn Approved — đúng như thiết kế.
            var apply = await _applyService.ApplyAsync(transferId);
            if (!apply.ok)
                return (false, "Đã duyệt nhưng áp dụng tài sản thất bại: " + apply.message);

            return (true, "Đã duyệt và áp dụng phiếu điều chuyển.");
        }

        private async Task<int> ResolveCreatorContactPersonIdAsync(EAMAssetTransferRequest request)
        {
            if (request.CreateUserID.GetValueOrDefault() <= 0)
                return 0;

            var membership = await _erpContext.Membership
                .AsNoTracking()
                .Where(x => x.ID == request.CreateUserID.Value && x.Active == true)
                .Select(x => new { x.UserName })
                .FirstOrDefaultAsync();

            if (string.IsNullOrWhiteSpace(membership?.UserName))
                return 0;

            var contactPersonId = await _radContext.ContactPerson
                .AsNoTracking()
                .Where(x => x.IsActive && x.EmployeeCode == membership.UserName)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            return (int)contactPersonId;
        }

        private static ApprovalHistory BuildHistory(int approvalRequestId, string action, string description, long actorId, DateTime now) =>

            new ApprovalHistory
            {
                ApprovalRequestId = approvalRequestId,
                Action = action,
                Description = description,
                PerformedBy = actorId > 0 && actorId <= int.MaxValue ? (int)actorId : null,
                ActionDate = now
            };

        /// <summary>
        /// Mã yêu cầu theo đúng convention của RAD: {yyMMdd}_{số thứ tự trong ngày:D3}.
        /// </summary>
        private async Task<string> GenerateRequestCodeAsync()
        {
            var datePart = DateTime.Now.ToString("yyMMdd");
            var count = await _radContext.ApprovalRequests
                .CountAsync(r => r.CreatedDate.Date == DateTime.Now.Date) + 1;
            return $"{datePart}_{count:D3}";
        }

        /// <summary>
        /// Tóm tắt có cấu trúc để người duyệt đọc trên RAD mà không cần mở EAM.
        /// </summary>
        private static string BuildApprovalContent(
            EAMAssetTransferRequest request,
            List<EAMAssetTransferDetail> details,
            Dictionary<long, EAMAsset> assets,
            List<EAMAssetTransferApprover> approvers,
            Dictionary<long, string> approverPeople,
            Dictionary<string, string> holderPeople,
            List<EAMAssetTransferSkip> skips)
        {
            static string Text(string? value)
                => System.Net.WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(value) ? "-" : value);

            static string GetStatusName(string? status) => status?.ToLowerInvariant() switch
            {
                "in_use" => "Đang sử dụng (in_use)",
                "available" => "Sẵn sàng (available)",
                "maintenance" => "Bảo trì (maintenance)",
                "disposed" => "Đã thanh lý (disposed)",
                _ => status ?? "-"
            };

            static string GetHolderDisplayName(
                EAMAssetTransferDetail detail,
                EAMAsset? asset,
                Dictionary<string, string> holderPeople)
            {
                var code = detail.FromUserID ?? asset?.CurrentUserID;
                var name = !string.IsNullOrWhiteSpace(code) && holderPeople.TryGetValue(code, out var mappedName)
                    ? mappedName
                    : detail.FromUserName ?? asset?.CurrentUserName;
                return string.IsNullOrWhiteSpace(code) ? name ?? "-" : $"{name ?? "-"} ({code})";
            }

            var sb = new System.Text.StringBuilder();
            sb.Append("<p><strong>Mã phiếu:</strong> ").Append(System.Net.WebUtility.HtmlEncode(request.Code)).Append("</p>");

            if (!string.IsNullOrWhiteSpace(request.Reason))
                sb.Append("<p><strong>Lý do:</strong> ").Append(System.Net.WebUtility.HtmlEncode(request.Reason)).Append("</p>");

            if (!string.IsNullOrWhiteSpace(request.ToUserName) || !string.IsNullOrWhiteSpace(request.ToLocationName))
            {
                sb.Append("<p><strong>Người nhận:</strong> ")
                  .Append(System.Net.WebUtility.HtmlEncode(request.ToUserName ?? ""))
                  .Append(string.IsNullOrWhiteSpace(request.ToLocationName) ? "" : " — " + System.Net.WebUtility.HtmlEncode(request.ToLocationName))
                  .Append("</p>");
            }

            sb.Append("<p><strong>Tài sản điều chuyển:</strong></p><ul>");
            foreach (var detail in details)
            {
                sb.Append("<li>")
                  .Append(System.Net.WebUtility.HtmlEncode(detail.AssetCode ?? ""))
                  .Append(" — ")
                  .Append(System.Net.WebUtility.HtmlEncode(detail.AssetName ?? ""))
                  .Append("</li>");
            }
            sb.Append("</ul>");

            // Bảng thông tin chi tiết từng tài sản để người duyệt có đủ dữ kiện.
            if (details.Count > 0)
            {
                sb.Append("<p><strong>Thông tin tài sản:</strong></p>");
                // Dùng inline style trên từng ô vì RAD có CSS toàn cục áp màu trắng
                // và có thể loại bỏ/ghi đè thẻ style trong nội dung HTML.
                const string headerCell = " style=\"color:#111827;background:#bfdbfe;border:1px solid #64748b;font-weight:700;text-align:left\"";
                const string bodyCell = " style=\"color:#111827;background:#ffffff;border:1px solid #64748b\"";
                sb.Append("<table border=\"1\" cellpadding=\"8\" cellspacing=\"0\" style=\"border-collapse:collapse;font-size:14px;width:100%;color:#111827;background:#ffffff\">");
                sb.Append("<thead><tr>")
                  .Append("<th").Append(headerCell).Append(">#</th><th").Append(headerCell).Append(">Mã tài sản</th><th").Append(headerCell).Append(">Tên tài sản</th><th").Append(headerCell).Append(">Model</th><th").Append(headerCell).Append(">Serial</th>")
                  .Append("<th").Append(headerCell).Append(">Nhóm / loại</th><th").Append(headerCell).Append(">Trạng thái</th>")
                  .Append("<th").Append(headerCell).Append(">Người giữ hiện tại</th><th").Append(headerCell).Append(">Bộ phận</th><th").Append(headerCell).Append(">Vị trí hiện tại</th>")
                  .Append("<th").Append(headerCell).Append(">Vị trí / người nhận</th>")
                  .Append("</tr></thead><tbody>");

                var index = 1;
                foreach (var detail in details)
                {
                    var asset = detail.AssetID.HasValue ? assets.GetValueOrDefault(detail.AssetID.Value) : null;
                    sb.Append("<tr>")
                      .Append("<td").Append(bodyCell).Append(">").Append(index++).Append("</td>")
                      .Append("<td").Append(bodyCell).Append(">").Append(Text(detail.AssetCode ?? asset?.AssetCode)).Append("</td>")
                      .Append("<td").Append(bodyCell).Append(">").Append(Text(detail.AssetName ?? asset?.Name)).Append("</td>")
                      .Append("<td").Append(bodyCell).Append(">").Append(Text(asset?.Model)).Append("</td>")
                      .Append("<td").Append(bodyCell).Append(">").Append(Text(asset?.SerialNumber)).Append("</td>")
                      .Append("<td").Append(bodyCell).Append(">").Append(Text(asset?.Category ?? asset?.AssetType)).Append("</td>")
                      .Append("<td").Append(bodyCell).Append(">").Append(Text(GetStatusName(asset?.Status ?? detail.AssetStatusAtRequest))).Append("</td>")
                      .Append("<td").Append(bodyCell).Append(">").Append(Text(GetHolderDisplayName(detail, asset, holderPeople))).Append("</td>")
                      .Append("<td").Append(bodyCell).Append(">").Append(Text(detail.FromDepartmentName)).Append("</td>")
                      .Append("<td").Append(bodyCell).Append(">").Append(Text(asset?.CurrentLocationName ?? detail.FromLocationName)).Append("</td>")
                      .Append("<td").Append(bodyCell).Append(">").Append(Text(
                            string.IsNullOrWhiteSpace(detail.ToUserName) && string.IsNullOrWhiteSpace(detail.ToLocationName)
                                ? request.ToUserName
                                : $"{detail.ToUserName ?? request.ToUserName ?? ""}{(string.IsNullOrWhiteSpace(detail.ToLocationName) ? "" : " — " + detail.ToLocationName)}")).Append("</td>")
                      .Append("</tr>");
                }

                sb.Append("</tbody></table>");
                sb.Append("<p style=\"color:#475569;font-size:12px\"><em>Người nhận tài sản là người phê duyệt cuối cùng và phải xác nhận trước khi phiếu được áp dụng.</em></p>");
            }

            sb.Append("<p><strong>Chuỗi duyệt:</strong></p><ol>");
            foreach (var approver in approvers)
            {
                var name = approver.ApproverId.HasValue ? approverPeople.GetValueOrDefault(approver.ApproverId.Value) : null;
                if (string.IsNullOrWhiteSpace(name)) name = approver.ApproverName;
                sb.Append("<li>")
                  .Append(System.Net.WebUtility.HtmlEncode(name ?? approver.ApproverId?.ToString() ?? ""))
                  .Append(approver.Source == "Holder" ? " (người giữ tài sản)" : approver.Source == "Receiver" ? " (người nhận - phê duyệt cuối)" : "")
                  .Append("</li>");
            }
            sb.Append("</ol>");

            if (skips.Count > 0)
            {
                sb.Append("<p><strong>Người giữ bị bỏ qua:</strong></p><ul>");
                foreach (var skip in skips)
                {
                    sb.Append("<li>")
                      .Append(System.Net.WebUtility.HtmlEncode(skip.SkippedUserName ?? skip.SkippedUserId ?? ""))
                      .Append(" — lý do: ")
                      .Append(System.Net.WebUtility.HtmlEncode(skip.Reason ?? ""))
                      .Append("</li>");
                }
                sb.Append("</ul>");
            }

            return sb.ToString();
        }
    }
}
