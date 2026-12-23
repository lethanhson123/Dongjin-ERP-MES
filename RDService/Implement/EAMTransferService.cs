using RDService.Model;
using Context.Context;
using Data.Model;
using Microsoft.EntityFrameworkCore;

namespace RDService.Implement
{
    public class EAMTransferService
    {
        /// <summary>Trạng thái phiếu đang chờ duyệt.</summary>
        public const string StatusPendingApproval = "PendingApproval";

        private readonly Context.Context.Context _erpContext;
        private readonly IContactPersonLookup _contactPersonLookup;
        private readonly IEAMAssetTransferPendingLookup _eamAssetTransferService;

        private readonly EAMTransferApprovalService? _approvalService;
        private readonly RDContext.Context.Context _radContext;

        public EAMTransferService(
            Context.Context.Context erpContext,
            IContactPersonLookup contactPersonLookup,
            IEAMAssetTransferPendingLookup eamAssetTransferService,
            RDContext.Context.Context radContext,
            EAMTransferApprovalService? approvalService = null)
        {
            _erpContext = erpContext;
            _contactPersonLookup = contactPersonLookup;
            _eamAssetTransferService = eamAssetTransferService;
            _radContext = radContext;
            _approvalService = approvalService;
        }

        /// <summary>
        /// Dựng chuỗi duyệt từ người giữ hiện tại của các tài sản.
        /// Quy tắc:
        ///  - Gom người giữ không trùng, giữ thứ tự lần xuất hiện đầu theo AssetID tăng dần.
        ///  - Mỗi người mang danh sách asset họ đang giữ (AssetIds).
        ///  - Bỏ người tạo khỏi chuỗi nếu người tạo cũng là người giữ (tránh tự duyệt).
        ///  - Người giữ không map được sang ContactPerson -> bỏ khỏi chuỗi + thêm warning.
        /// </summary>
        public async Task<HolderResolution> ResolveHolderApproversAsync(List<long> assetIds, long creatorContactPersonId)
        {
            var result = new HolderResolution();
            if (assetIds == null || assetIds.Count == 0) return result;

            var ids = assetIds.Distinct().ToList();

            var assets = await _erpContext.EAMAsset.AsNoTracking()
                .Where(a => a.Active == true && ids.Contains(a.ID))
                .OrderBy(a => a.ID)
                .Select(a => new { a.ID, a.Code, a.AssetCode, a.CurrentUserID })
                .ToListAsync();

            var byPerson = new Dictionary<int, ResolvedApprover>();

            // Gom trước rồi tra một lượt, tránh N+1 query theo từng tài sản.
            var codes = assets
                .Select(a => a.CurrentUserID)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Select(c => c!)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var people = await _contactPersonLookup.FindByEmployeeCodesAsync(codes);
            var upperCodes = codes.Select(code => code.ToUpperInvariant()).ToArray();
            var inactiveCodes = new HashSet<string>(await _radContext.ContactPerson.AsNoTracking()
                .Where(person => !person.IsActive
                                 && person.EmployeeCode != null
                                 && upperCodes.Contains(person.EmployeeCode.ToUpper()))
                .Select(person => person.EmployeeCode!)
                .ToListAsync(), StringComparer.OrdinalIgnoreCase);

            foreach (var asset in assets)
            {
                var displayCode = string.IsNullOrWhiteSpace(asset.Code) ? asset.AssetCode : asset.Code;

                if (string.IsNullOrWhiteSpace(asset.CurrentUserID))
                {
                    result.Warnings.Add($"Tài sản {displayCode} chưa có người giữ.");
                    continue;
                }

                if (!people.TryGetValue(asset.CurrentUserID, out var person))
                {
                    if (inactiveCodes.Contains(asset.CurrentUserID))
                    {
                        result.Warnings.Add($"Người giữ {asset.CurrentUserID} của tài sản {displayCode} đã nghỉ việc; không cần xác nhận điều chuyển.");
                    }
                    else
                    {
                        result.Warnings.Add($"Không xác định được người giữ của tài sản {displayCode} (mã nhân viên {asset.CurrentUserID}).");
                    }
                    continue;
                }

                // Không đưa người tạo vào chuỗi duyệt của chính phiếu họ lập.
                var personId = (int)person.Id;
                if (creatorContactPersonId > 0 && personId == creatorContactPersonId) continue;

                if (!byPerson.TryGetValue(personId, out var entry))
                {
                    entry = new ResolvedApprover
                    {
                        ContactPersonId = personId,
                        Name = person.FullName,
                        Source = "Holder",
                        AssetIds = new List<long>()
                    };
                    byPerson[personId] = entry;
                    result.Approvers.Add(entry);
                }

                entry.AssetIds.Add(asset.ID);
            }

            return result;
        }

        private async Task<List<SkipHolderModel>> BuildInactiveHolderSkipsAsync(List<long> assetIds)
        {
            if (assetIds == null || assetIds.Count == 0) return new List<SkipHolderModel>();

            var codes = await _erpContext.EAMAsset.AsNoTracking()
                .Where(asset => asset.Active == true && assetIds.Contains(asset.ID) && asset.CurrentUserID != null)
                .Select(asset => asset.CurrentUserID!)
                .Distinct()
                .ToListAsync();
            if (codes.Count == 0) return new List<SkipHolderModel>();

            var upperCodes = codes.Select(code => code.ToUpperInvariant()).ToArray();
            return await _radContext.ContactPerson.AsNoTracking()
                .Where(person => !person.IsActive
                                 && person.EmployeeCode != null
                                 && upperCodes.Contains(person.EmployeeCode.ToUpper()))
                .Select(person => new SkipHolderModel
                {
                    UserId = person.EmployeeCode,
                    UserName = person.FullName,
                    Reason = "Người giữ đã nghỉ việc; không yêu cầu xác nhận khi điều chuyển tài sản."
                })
                .ToListAsync();
        }

        /// <summary>
        /// Danh sách tài sản kèm cờ cho biết tài sản đã nằm trong phiếu chờ duyệt hay chưa.
        /// UI dùng để disable những tài sản không thể chọn.
        /// </summary>
        public async Task<List<TransferEligibleAssetDto>> GetEligibleAssetsAsync(List<long> assetIds)
        {
            var result = new List<TransferEligibleAssetDto>();
            if (assetIds == null || assetIds.Count == 0) return result;

            var ids = assetIds.Distinct().ToList();

            var assets = await _erpContext.EAMAsset.AsNoTracking()
                .Where(a => a.Active == true && ids.Contains(a.ID))
                .OrderBy(a => a.ID)
                .Select(a => new TransferEligibleAssetDto
                {
                    ID = a.ID,
                    Code = a.Code ?? a.AssetCode,
                    Name = a.Name,
                    CurrentUserID = a.CurrentUserID,
                    CurrentUserName = a.CurrentUserName,
                    CurrentLocationID = a.CurrentLocationID,
                    CurrentLocationName = a.CurrentLocationName,
                    Status = a.Status
                })
                .ToListAsync();

            var pending = await _eamAssetTransferService.GetPendingTransferCodeByAssetIdAsync(ids);

            foreach (var asset in assets)
            {
                if (pending.TryGetValue(asset.ID, out var code) && !string.IsNullOrEmpty(code))
                {
                    asset.HasPendingTransfer = true;
                    asset.PendingTransferCode = code;
                }
            }

            return assets;
        }

        /// <summary>
        /// Dựng trước chuỗi duyệt + cảnh báo cho UI, KHÔNG ghi gì xuống DB.
        /// </summary>
        public async Task<TransferPreviewDto> BuildPreviewAsync(TransferPreviewModel model, long creatorContactPersonId)
        {
            var result = new TransferPreviewDto();

            if (model == null || model.AssetIds == null || model.AssetIds.Count == 0)
            {
                result.Errors.Add("Chưa chọn tài sản nào.");
                result.CanSubmit = false;
                return result;
            }

            result.Assets = await GetEligibleAssetsAsync(model.AssetIds);

            if (result.Assets.Count != model.AssetIds.Distinct().Count())
            {
                result.Errors.Add("Một số tài sản không tồn tại hoặc đã ngừng sử dụng.");
            }

            foreach (var asset in result.Assets.Where(a => a.HasPendingTransfer))
            {
                result.Errors.Add($"Tài sản {asset.Code} đang có phiếu {asset.PendingTransferCode} chờ duyệt. Mở phiếu đó để tiếp tục xử lý hoặc hủy trước khi lập phiếu mới.");
            }

            var resolution = await ResolveHolderApproversAsync(model.AssetIds, creatorContactPersonId);
            result.Warnings.AddRange(resolution.Warnings);
            var inactiveSkips = await BuildInactiveHolderSkipsAsync(model.AssetIds);
            var effectiveSkips = (model.SkippedHolders ?? new List<SkipHolderModel>())
                .Concat(inactiveSkips)
                .GroupBy(skip => skip.UserId ?? string.Empty, StringComparer.OrdinalIgnoreCase)
                .Select(group => group.First())
                .ToList();

            var chain = BuildApproverChain(resolution.Approvers, model.ManualApprovers, effectiveSkips, result.Errors);

            // Người nhận tài sản là người phê duyệt cuối cùng, bắt buộc xác nhận việc tiếp nhận.
            // Không thêm trùng nếu người nhận đã là người giữ hoặc người được chọn thủ công.
            if (!string.IsNullOrWhiteSpace(model.ToUserID))
            {
                var receiver = await _contactPersonLookup.FindByEmployeeCodesAsync(new[] { model.ToUserID! });
                if (!receiver.TryGetValue(model.ToUserID!, out var receiverPerson))
                {
                    result.Errors.Add($"Không xác định được người nhận {model.ToUserName ?? model.ToUserID} trong danh bạ.");
                }
                else
                {
                    var receiverId = (int)receiverPerson.Id;
                    if (chain.All(a => a.ContactPersonId != receiverId))
                    {
                        chain.Add(new ResolvedApprover
                        {
                            ContactPersonId = receiverId,
                            Name = receiverPerson.FullName,
                            Source = "Receiver"
                        });
                    }
                }
            }

            result.Approvers = ApplyApproverOrder(chain, model.ApproverOrder);

            if (chain.Count == 0)
            {
                result.Errors.Add("Không có người duyệt nào. Hãy chọn người duyệt thủ công.");
            }

            result.CanSubmit = result.Errors.Count == 0;
            return result;
        }

        /// <summary>
        /// Ghép chuỗi duyệt cuối cùng: người giữ còn lại (Holder) trước, người chọn tay (Manual) sau.
        /// Bỏ trùng theo ContactPersonId. Người giữ bị bỏ qua phải có lý do, nếu thiếu thì ghi lỗi.
        /// </summary>
        private static List<ResolvedApprover> BuildApproverChain(
            List<ResolvedApprover> holderApprovers,
            List<ManualApproverModel>? manualApprovers,
            List<SkipHolderModel>? skippedHolders,
            List<string> errors)
        {
            var chain = new List<ResolvedApprover>();
            var usedIds = new HashSet<int>();

            // Người giữ bị bỏ: đối chiếu theo ContactPersonId.
            var skippedIds = new HashSet<int>();
            foreach (var skip in skippedHolders ?? new List<SkipHolderModel>())
            {
                if (string.IsNullOrWhiteSpace(skip.Reason))
                {
                    errors.Add($"Bỏ qua người giữ {skip.UserName ?? skip.UserId} nhưng chưa nhập lý do.");
                    continue;
                }
                if (int.TryParse(skip.UserId, out var parsedId) && parsedId > 0) skippedIds.Add(parsedId);
            }

            foreach (var holder in holderApprovers)
            {
                if (skippedIds.Contains(holder.ContactPersonId)) continue;
                if (!usedIds.Add(holder.ContactPersonId)) continue;
                holder.Source = "Holder";
                chain.Add(holder);
            }

            foreach (var manual in manualApprovers ?? new List<ManualApproverModel>())
            {
                if (manual.ContactPersonId <= 0) continue;
                if (!usedIds.Add(manual.ContactPersonId)) continue;
                chain.Add(new ResolvedApprover
                {
                    ContactPersonId = manual.ContactPersonId,
                    Name = manual.Name,
                    DepartmentId = manual.DepartmentId,
                    Source = "Manual"
                });
            }

            return chain;
        }

        private static List<ResolvedApprover> ApplyApproverOrder(
            List<ResolvedApprover> chain,
            List<int>? requestedOrder)
        {
            if (requestedOrder == null || requestedOrder.Count == 0) return chain;

            // Giữ đúng một entry cho mỗi ContactPersonId: duplicate trong chain sẽ làm
            // ToDictionary ném lỗi và biến cả preview thành HTTP 500.
            var byId = new Dictionary<int, ResolvedApprover>();
            foreach (var approver in chain)
            {
                if (approver.ContactPersonId > 0) byId.TryAdd(approver.ContactPersonId, approver);
            }

            var ordered = new List<ResolvedApprover>();
            foreach (var id in requestedOrder)
            {
                if (byId.Remove(id, out var approver)) ordered.Add(approver);
            }

            foreach (var approver in chain)
            {
                if (approver.ContactPersonId > 0 && byId.Remove(approver.ContactPersonId))
                {
                    ordered.Add(approver);
                }
            }

            return ordered;
        }

        /// <summary>
        /// Tạo phiếu điều chuyển (chưa tạo approval bên RAD — việc đó do
        /// EAMTransferApprovalService đảm nhận sau khi phiếu đã lưu xong).
        /// Toàn bộ ghi trong một transaction trên DB ERP.
        /// </summary>
        public async Task<TransferOperationResult> CreateAsync(
            CreateTransferRequestModel model,
            long creatorContactPersonId,
            string? creatorEmployeeCode,
            string? creatorName,
            long? creatorErpUserId = null)
        {
            // 1) Idempotency: cùng khoá thì trả lại phiếu đã tạo, không tạo thêm.
            if (!string.IsNullOrWhiteSpace(model?.IdempotencyKey))
            {
                var existing = await _erpContext.EAMAssetTransferRequest.AsNoTracking()
                    .FirstOrDefaultAsync(r => r.IdempotencyKey == model.IdempotencyKey);
                if (existing != null)
                {
                    return new TransferOperationResult
                    {
                        Success = existing.Status != "Cancelled",
                        RequestId = existing.ID,
                        Code = existing.Code,
                        Message = "Phiếu đã được gửi trước đó."
                    };
                }
            }

            // 2) Validate đầu vào.
            var errors = new List<string>();
            if (model == null || model.AssetIds == null || model.AssetIds.Count == 0)
                errors.Add("Chưa chọn tài sản nào.");
            if (string.IsNullOrWhiteSpace(model?.Reason))
                errors.Add("Chưa nhập lý do điều chuyển.");
            if (string.IsNullOrWhiteSpace(model?.ToUserID))
                errors.Add("Chưa chọn người nhận.");

            // Bỏ qua người giữ bắt buộc phải có lý do.
            foreach (var skip in model?.SkippedHolders ?? new List<SkipHolderModel>())
            {
                if (string.IsNullOrWhiteSpace(skip.Reason))
                    errors.Add($"Bỏ qua người giữ {skip.UserName ?? skip.UserId} nhưng chưa nhập lý do.");
            }

            if (errors.Count > 0)
                return Fail(string.Join(" ", errors));

            var assetIds = model!.AssetIds.Distinct().ToList();

            // 3) Chặn trùng: một tài sản chỉ được nằm trong một phiếu chờ duyệt.
            var pending = await _eamAssetTransferService.GetPendingTransferCodeByAssetIdAsync(assetIds);
            if (pending.Count > 0)
            {
                var codes = await _erpContext.EAMAsset.AsNoTracking()
                    .Where(a => a.Active == true && pending.Keys.Contains(a.ID))
                    .Select(a => new { a.ID, a.Code, a.AssetCode })
                    .ToListAsync();

                var details = pending.Select(p =>
                {
                    var asset = codes.FirstOrDefault(c => c.ID == p.Key);
                    var display = asset == null ? p.Key.ToString() : (asset.Code ?? asset.AssetCode ?? p.Key.ToString());
                    return $"tài sản {display} đang có phiếu {p.Value} chờ duyệt";
                });

                return Fail("Không thể tạo phiếu: " + string.Join("; ", details) + ".");
            }

            // 4) Dựng chuỗi duyệt từ người giữ + người chọn tay + người nhận ở cuối.
            var resolution = await ResolveHolderApproversAsync(assetIds, creatorContactPersonId);
            var chainErrors = new List<string>();
            var inactiveSkips = await BuildInactiveHolderSkipsAsync(assetIds);
            var effectiveSkips = (model.SkippedHolders ?? new List<SkipHolderModel>())
                .Concat(inactiveSkips)
                .GroupBy(skip => skip.UserId ?? string.Empty, StringComparer.OrdinalIgnoreCase)
                .Select(group => group.First())
                .ToList();
            var chain = BuildApproverChain(resolution.Approvers, model.ManualApprovers, effectiveSkips, chainErrors);

            if (!string.IsNullOrWhiteSpace(model.ToUserID))
            {
                var receiver = await _contactPersonLookup.FindByEmployeeCodesAsync(new[] { model.ToUserID! });
                if (!receiver.TryGetValue(model.ToUserID!, out var receiverPerson))
                {
                    chainErrors.Add($"Không xác định được người nhận {model.ToUserName ?? model.ToUserID} trong danh bạ.");
                }
                else if (chain.All(a => a.ContactPersonId != (int)receiverPerson.Id))
                {
                    chain.Add(new ResolvedApprover
                    {
                        ContactPersonId = (int)receiverPerson.Id,
                        Name = receiverPerson.FullName,
                        Source = "Receiver"
                    });
                }
            }

            chain = ApplyApproverOrder(chain, model.ApproverOrder);

            if (chainErrors.Count > 0)
                return Fail(string.Join(" ", chainErrors));
            if (chain.Count == 0)
                return Fail("Không có người duyệt nào. Hãy chọn người duyệt thủ công.");

            // Không tin hoàn toàn ContactPersonId từ client; xác nhận lại người duyệt
            // thủ công đang tồn tại và còn hoạt động trong DB RAD.
            var manualIds = chain
                .Where(a => a.Source == "Manual")
                .Select(a => a.ContactPersonId)
                .Distinct()
                .ToList();
            if (manualIds.Count > 0)
            {
                // ContactPerson.Id là long còn ContactPersonId trên phiếu là int, nên lọc theo
                // danh sách long rồi mới ép về int — tránh Contains kiểu khác nhau giữa hai cột.
                var manualLongIds = manualIds.Select(id => (long)id).ToList();
                var activeManualIds = await _radContext.ContactPerson
                    .AsNoTracking()
                    .Where(p => p.IsActive && manualLongIds.Contains(p.Id))
                    .Select(p => p.Id)
                    .ToListAsync();
                var invalidManualIds = manualIds.Except(activeManualIds.Select(id => (int)id)).ToList();
                if (invalidManualIds.Count > 0)
                    return Fail("Người duyệt thủ công không tồn tại hoặc đã ngừng hoạt động: "
                        + string.Join(", ", invalidManualIds));
            }

            // 5) Ghi phiếu. EnableRetryOnFailure bắt buộc phải bọc trong execution strategy.
            var strategy = _erpContext.Database.CreateExecutionStrategy();
            var result = await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _erpContext.Database.BeginTransactionAsync();
                try
                {
                    var now = DateTime.Now;

                    var request = new EAMAssetTransferRequest
                    {
                        Code = await GenerateCodeAsync(),
                        Name = string.IsNullOrWhiteSpace(model.ToUserName)
                            ? "Điều chuyển tài sản"
                            : $"Điều chuyển tài sản cho {model.ToUserName}",
                        Status = StatusPendingApproval,
                        Reason = model.Reason,
                        ConditionNotes = model.ConditionNotes,
                        EffectiveDate = model.EffectiveDate,
                        ToUserID = model.ToUserID,
                        ToUserName = model.ToUserName,
                        ToDepartmentID = model.ToDepartmentID,
                        ToDepartmentName = model.ToDepartmentName,
                        ToLocationID = model.ToLocationID,
                        ToLocationName = model.ToLocationName,
                        SubmittedDate = now,
                        IdempotencyKey = string.IsNullOrWhiteSpace(model.IdempotencyKey) ? null : model.IdempotencyKey,
                        Active = true,
                        CreateDate = now,
                        CreateUserID = creatorErpUserId.GetValueOrDefault() > 0
                            ? creatorErpUserId
                            : (creatorContactPersonId > 0 ? creatorContactPersonId : null),
                        CreateUserName = creatorName,
                        CreateUserCode = creatorEmployeeCode
                    };
                    _erpContext.EAMAssetTransferRequest.Add(request);
                    await _erpContext.SaveChangesAsync();

                    // Snapshot nguồn của từng tài sản tại thời điểm lập phiếu.

                    // 6) Snapshot nguồn của từng tài sản tại thời điểm lập phiếu.
                    var assets = await _erpContext.EAMAsset.AsNoTracking()
                        .Where(a => a.Active == true && assetIds.Contains(a.ID))
                        .ToListAsync();

                    // EAMAsset không có cột Department; phòng ban của người giữ nằm bên RAD.
                    var holderCodes = assets
                        .Select(a => a.CurrentUserID)
                        .Where(c => !string.IsNullOrWhiteSpace(c))
                        .Select(c => c!)
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();
                    var holders = await _contactPersonLookup.FindByEmployeeCodesAsync(holderCodes);

                    // RDData.Model.ContactPerson không có navigation department; tra riêng
                    // ContactDetail + ContactDepartment để lấy tên phòng ban của người giữ.
                    var assetDepartmentNames = await GetDepartmentNamesAsync(holderCodes);

                    foreach (var asset in assets)
                    {
                        var fromDepartmentName = assetDepartmentNames.GetValueOrDefault(asset.CurrentUserID ?? "");

                        _erpContext.EAMAssetTransferDetail.Add(new EAMAssetTransferDetail
                        {
                            TransferRequestID = request.ID,
                            AssetID = asset.ID,
                            AssetCode = asset.Code ?? asset.AssetCode,
                            AssetName = asset.Name,
                            FromUserID = asset.CurrentUserID,
                            FromUserName = asset.CurrentUserName,
                            FromLocationID = asset.CurrentLocationID,
                            FromLocationName = asset.CurrentLocationName,
                            FromDepartmentName = fromDepartmentName,
                            ToUserID = request.ToUserID,
                            ToUserName = request.ToUserName,
                            ToLocationID = request.ToLocationID,
                            ToLocationName = request.ToLocationName,
                            ToDepartmentName = request.ToDepartmentName,
                            AssetStatusAtRequest = asset.Status,
                            AssetRowVersionAtRequest = asset.RowVersion,
                            ApplyStatus = StatusPendingApproval,
                            Active = true,
                            CreateDate = now
                        });
                    }

                    // 7) Chuỗi duyệt đã chốt.
                    for (var i = 0; i < chain.Count; i++)
                    {
                        _erpContext.EAMAssetTransferApprover.Add(new EAMAssetTransferApprover
                        {
                            TransferRequestID = request.ID,
                            ApproverId = chain[i].ContactPersonId,
                            ApproverName = chain[i].Name,
                            ApproverDepartmentID = chain[i].DepartmentId,
                            Sequence = i + 1,
                            Source = chain[i].Source,
                            Active = true,
                            CreateDate = now
                        });
                    }

                    // 8) Audit mọi người giữ bị bỏ khỏi chuỗi duyệt, kể cả inactive holder tự bỏ qua.
                    foreach (var skip in effectiveSkips)
                    {
                        if (string.IsNullOrWhiteSpace(skip.Reason)) continue;
                        _erpContext.EAMAssetTransferSkip.Add(new EAMAssetTransferSkip
                        {
                            TransferRequestID = request.ID,
                            SkippedUserId = skip.UserId,
                            SkippedUserName = skip.UserName,
                            Reason = skip.Reason,
                            Active = true,
                            CreateDate = now,
                            CreateUserID = creatorErpUserId.GetValueOrDefault() > 0
                                ? creatorErpUserId
                                : (creatorContactPersonId > 0 ? creatorContactPersonId : null),
                            CreateUserName = creatorName
                        });
                    }

                    await _erpContext.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return new TransferOperationResult
                    {
                        Success = true,
                        RequestId = request.ID,
                        Code = request.Code,
                        Message = "Đã tạo phiếu điều chuyển."
                    };
                }
                catch (DbUpdateException ex) when (IsPendingGuardViolation(ex))
                {
                    await transaction.RollbackAsync();
                    return Fail("Một tài sản vừa được đưa vào phiếu khác. Vui lòng tải lại và thử lại.");
                }
            });

            // Transaction ERP đã commit. Tạo approval bên DB RAD là bước riêng —
            // hỏng ở đây thì huỷ phiếu chứ không để phiếu treo không người duyệt.
            // (_approvalService null khi chạy test riêng phần tạo phiếu.)
            if (_approvalService != null)
            {
                var approval = await _approvalService.CreateApprovalAsync(result.RequestId);
                if (!approval.ok)
                {
                    await CancelOrphanAsync(result.RequestId);
                    return Fail("Tạo phiếu duyệt thất bại: " + approval.message);
                }
            }

            return result;
        }

        private async Task CancelOrphanAsync(long transferRequestId)
        {
            try
            {
                var request = await _erpContext.EAMAssetTransferRequest
                    .FirstOrDefaultAsync(r => r.ID == transferRequestId);
                if (request == null) return;

                request.Status = "Cancelled";
                request.ApplyFailedReason = "Không tạo được yêu cầu phê duyệt.";

                var details = await _erpContext.EAMAssetTransferDetail
                    .Where(d => d.TransferRequestID == transferRequestId && d.Active == true)
                    .ToListAsync();
                foreach (var detail in details) detail.ApplyStatus = "Cancelled";

                await _erpContext.SaveChangesAsync();
            }
            catch
            {
                // Không che mất lỗi gốc.
            }
        }

        /// <summary>
        /// Tra tên phòng ban (VN > EN > KR) đang active của từng nhân viên, key là EmployeeCode.
        /// </summary>
        private async Task<Dictionary<string, string>> GetDepartmentNamesAsync(List<string> employeeCodes)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (employeeCodes.Count == 0) return result;

            var rows = await (
                from p in _radContext.ContactPerson.AsNoTracking()
                join cd in _radContext.ContactDetail.AsNoTracking() on p.Id equals cd.ContactPersonId
                join d in _radContext.ContactDepartment.AsNoTracking() on cd.ContactDepartmentId equals d.Id
                where p.IsActive && d.IsActive
                      && p.EmployeeCode != null && employeeCodes.Contains(p.EmployeeCode)
                orderby d.SortOrder
                select new { p.EmployeeCode, d.NameVn, d.NameEn, d.NameKr }
            ).ToListAsync();

            foreach (var group in rows.GroupBy(r => r.EmployeeCode!))
            {
                var first = group.First();
                result[group.Key] = first.NameVn ?? first.NameEn ?? first.NameKr ?? "";
            }

            return result;
        }

        /// <summary>
        /// Sinh mã phiếu TRF-{yyyy}-{seq:D4}. seq = số phiếu đã có trong năm + 1.
        /// </summary>
        private async Task<string> GenerateCodeAsync()
        {
            var year = DateTime.Now.Year;
            var prefix = $"TRF-{year}-";

            // Lọc phía client vì số phiếu mỗi năm rất nhỏ và tránh vấn đề dịch LIKE của Pomelo.
            var codes = await _erpContext.EAMAssetTransferRequest.AsNoTracking()
                .Where(r => r.Code != null && r.Code.StartsWith(prefix))
                .Select(r => r.Code!)
                .ToListAsync();

            var maxSeq = 0;
            foreach (var code in codes)
            {
                var tail = code.Substring(prefix.Length);
                if (int.TryParse(tail, out var seq) && seq > maxSeq) maxSeq = seq;
            }

            return prefix + (maxSeq + 1).ToString("D4");
        }

        /// <summary>
        /// UNIQUE KEY UX_TransferDetail_PendingAsset bị vi phạm = tài sản đã có phiếu chờ.
        /// </summary>
        private static bool IsPendingGuardViolation(DbUpdateException ex)
        {
            var message = ex.InnerException?.Message ?? ex.Message;
            return message.Contains("UX_TransferDetail_PendingAsset", StringComparison.OrdinalIgnoreCase)
                || message.Contains("PendingGuard", StringComparison.OrdinalIgnoreCase);
        }

        private static TransferOperationResult Fail(string message) =>
            new TransferOperationResult { Success = false, Message = message };

        /// <summary>
        /// Danh sách phiếu theo tab + tìm kiếm, kèm KPI.
        /// Tab WaitingForMe lọc theo chuỗi duyệt: phiếu mà viewer là người duyệt
        /// và đang có bước Pending (hoặc bước của họ là bước kế tiếp chưa tới lượt).
        /// </summary>
        public async Task<TransferListResult> GetListAsync(TransferListQuery query, long viewerId)
        {
            query ??= new TransferListQuery();
            var tab = string.IsNullOrWhiteSpace(query.Tab) ? "All" : query.Tab;
            var page = query.Page <= 0 ? 1 : query.Page;
            var pageSize = query.PageSize <= 0 ? 20 : Math.Min(query.PageSize, 200);

            var all = _erpContext.EAMAssetTransferRequest.AsNoTracking().Where(r => r.Active == true);

            // KPI tính trên toàn bộ phiếu (không phụ thuộc tab/tìm kiếm).
            var kpiRows = await all.Select(r => r.Status).ToListAsync();
            var kpi = new TransferKpiDto
            {
                All = kpiRows.Count,
                Pending = kpiRows.Count(s => s == "PendingApproval"),
                Approved = kpiRows.Count(s => s == "Applied" || s == "Approved"),
                Rejected = kpiRows.Count(s => s == "Rejected")
            };

            var filtered = all;

            switch (tab)
            {
                case "CreatedByMe":
                    filtered = filtered.Where(r => r.CreateUserID == viewerId);
                    break;

                case "Applied":
                    filtered = filtered.Where(r => r.Status == "Applied");
                    break;

                case "Rejected":
                    filtered = filtered.Where(r => r.Status == "Rejected");
                    break;

                case "WaitingForMe":
                    {
                        // Tài sản đang chờ: viewer nằm trong chuỗi duyệt và phiếu chưa kết thúc.
                        var approvalIds = await _radContext.ApprovalApprovers.AsNoTracking()
                            .Where(a => a.ApproverId == viewerId && a.Status == "Pending")
                            .Select(a => a.ApprovalRequestId)
                            .Distinct()
                            .ToListAsync();

                        var myTransferIds = await all
                            .Where(r => r.Status == "PendingApproval"
                                     && r.ApprovalRequestId.HasValue
                                     && approvalIds.Contains(r.ApprovalRequestId.Value))
                            .Select(r => r.ID)
                            .ToListAsync();

                        filtered = filtered.Where(r => myTransferIds.Contains(r.ID));
                        break;
                    }
            }

            if (!string.IsNullOrWhiteSpace(query.SearchString))
            {
                var search = query.SearchString.Trim();
                filtered = filtered.Where(r =>
                    (r.Code != null && r.Code.Contains(search)) ||
                    (r.Name != null && r.Name.Contains(search)) ||
                    (r.ToUserName != null && r.ToUserName.Contains(search)) ||
                    (r.ApprovalRequestCode != null && r.ApprovalRequestCode.Contains(search)));
            }

            var total = await filtered.CountAsync();

            var rows = await filtered
                .OrderByDescending(r => r.ID)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new TransferListItemDto
                {
                    ID = r.ID,
                    Code = r.Code,
                    Name = r.Name,
                    Status = r.Status,
                    ApprovalRequestCode = r.ApprovalRequestCode,
                    ToUserName = r.ToUserName,
                    ToLocationName = r.ToLocationName,
                    CreateUserName = r.CreateUserName,
                    CreateDate = r.CreateDate,
                    SubmittedDate = r.SubmittedDate
                })
                .ToListAsync();

            // Đếm số tài sản mỗi phiếu trong một query.
            var ids = rows.Select(r => r.ID).ToList();
            if (ids.Count > 0)
            {
                var counts = await _erpContext.EAMAssetTransferDetail.AsNoTracking()
                    .Where(d => d.Active == true && d.TransferRequestID.HasValue && ids.Contains(d.TransferRequestID.Value))
                    .GroupBy(d => d.TransferRequestID!.Value)
                    .Select(g => new { Id = g.Key, Count = g.Count() })
                    .ToListAsync();

                foreach (var row in rows)
                {
                    row.AssetCount = counts.FirstOrDefault(c => c.Id == row.ID)?.Count ?? 0;
                }
            }

            return new TransferListResult { Items = rows, Total = total, Kpi = kpi };
        }

        /// <summary>Chi tiết một phiếu: header + dòng tài sản + chuỗi duyệt + người giữ bị bỏ.</summary>
        public async Task<TransferDetailDto?> GetDetailAsync(long id)
        {
            var request = await _erpContext.EAMAssetTransferRequest.AsNoTracking()
                .FirstOrDefaultAsync(r => r.ID == id && r.Active == true);

            if (request == null) return null;

            var dto = new TransferDetailDto
            {
                ID = request.ID,
                Code = request.Code,
                Name = request.Name,
                Status = request.Status,
                Reason = request.Reason,
                ConditionNotes = request.ConditionNotes,
                EffectiveDate = request.EffectiveDate,
                ToUserID = request.ToUserID,
                ToUserName = request.ToUserName,
                ToLocationID = request.ToLocationID,
                ToLocationName = request.ToLocationName,
                ApprovalRequestId = request.ApprovalRequestId,
                ApprovalRequestCode = request.ApprovalRequestCode,
                CreateUserID = request.CreateUserID,
                CreateUserName = request.CreateUserName,
                CreateDate = request.CreateDate,
                SubmittedDate = request.SubmittedDate,
                ApprovedDate = request.ApprovedDate,
                RejectedDate = request.RejectedDate,
                RejectedReason = request.RejectedReason,
                AppliedDate = request.AppliedDate,
                ApplyFailedReason = request.ApplyFailedReason,
                ParentTransferRequestID = request.ParentTransferRequestID,
                Details = await _erpContext.EAMAssetTransferDetail.AsNoTracking()
                    .Where(d => d.TransferRequestID == id && d.Active == true)
                    .OrderBy(d => d.ID)
                    .Select(d => new TransferDetailItemDto
                    {
                        ID = d.ID,
                        AssetID = d.AssetID,
                        AssetCode = d.AssetCode,
                        AssetName = d.AssetName,
                        FromUserID = d.FromUserID,
                        FromUserName = d.FromUserName,
                        FromLocationName = d.FromLocationName,
                        ToUserID = d.ToUserID,
                        ToUserName = d.ToUserName,
                        ToLocationName = d.ToLocationName,
                        ApplyStatus = d.ApplyStatus
                    })
                    .ToListAsync(),
                Approvers = await _erpContext.EAMAssetTransferApprover.AsNoTracking()
                    .Where(a => a.TransferRequestID == id && a.Active == true)
                    .OrderBy(a => a.Sequence)
                    .Select(a => new TransferApproverDto
                    {
                        ApproverId = a.ApproverId,
                        ApproverName = a.ApproverName,
                        Sequence = a.Sequence,
                        Source = a.Source
                    })
                    .ToListAsync(),
                Skips = await _erpContext.EAMAssetTransferSkip.AsNoTracking()
                    .Where(s => s.TransferRequestID == id && s.Active == true)
                    .Select(s => new TransferSkipDto
                    {
                        SkippedUserId = s.SkippedUserId,
                        SkippedUserName = s.SkippedUserName,
                        Reason = s.Reason
                    })
                    .ToListAsync()
            };

            // RAD là source of truth cho trạng thái và bình luận của chuỗi duyệt.
            // ERP approvers vẫn giữ snapshot nguồn để đọc phiếu khi hai DB không cùng transaction.
            if (request.ApprovalRequestId.HasValue)
            {
                dto.ApprovalStatus = await _radContext.ApprovalRequests.AsNoTracking()
                    .Where(a => a.Id == request.ApprovalRequestId.Value)
                    .Select(a => a.Status)
                    .FirstOrDefaultAsync();

                var radApprovers = await _radContext.ApprovalApprovers.AsNoTracking()
                    .Where(a => a.ApprovalRequestId == request.ApprovalRequestId.Value)
                    .OrderBy(a => a.Sequence)
                    .Select(a => new
                    {
                        a.ApproverId,
                        a.Sequence,
                        a.Status,
                        a.ApprovedDate,
                        a.Comments
                    })
                    .ToListAsync();

                var radBySequence = radApprovers.ToDictionary(a => a.Sequence);
                foreach (var approver in dto.Approvers)
                {
                    if (approver.Sequence.HasValue && radBySequence.TryGetValue(approver.Sequence.Value, out var rad))
                    {
                        approver.Status = rad.Status;
                        approver.ApprovedDate = rad.ApprovedDate;
                        approver.Comments = rad.Comments;
                    }
                }
            }

            return dto;
        }

        /// <summary>Lịch sử điều chuyển của một tài sản (gồm cả phiếu đang chờ).</summary>
        public async Task<List<TransferListItemDto>> GetByAssetAsync(long assetId)
        {
            var transferIds = await _erpContext.EAMAssetTransferDetail.AsNoTracking()
                .Where(d => d.Active == true && d.AssetID == assetId && d.TransferRequestID != null)
                .Select(d => d.TransferRequestID!.Value)
                .Distinct()
                .ToListAsync();

            if (transferIds.Count == 0) return new List<TransferListItemDto>();

            return await _erpContext.EAMAssetTransferRequest.AsNoTracking()
                .Where(r => r.Active == true && transferIds.Contains(r.ID))
                .OrderByDescending(r => r.ID)
                .Select(r => new TransferListItemDto
                {
                    ID = r.ID,
                    Code = r.Code,
                    Name = r.Name,
                    Status = r.Status,
                    ApprovalRequestCode = r.ApprovalRequestCode,
                    ToUserName = r.ToUserName,
                    ToLocationName = r.ToLocationName,
                    CreateUserName = r.CreateUserName,
                    CreateDate = r.CreateDate,
                    SubmittedDate = r.SubmittedDate,
                    AssetCount = 1
                })
                .ToListAsync();
        }

        /// <summary>
        /// Huỷ phiếu đang chờ duyệt; chỉ người tạo mới được huỷ.
        /// Cập nhật ERP và RAD trong hai bước; nếu phiếu approval RAD lỗi/mất thì vẫn giải phóng tài sản và trả cảnh báo.
        /// Phiếu đã gửi sang RAD thì huỷ ở EAM sẽ đóng luôn yêu cầu phê duyệt RAD tương ứng:
        /// RAD chỉ là bản sao trạng thái duyệt, phiếu gốc (ERP) huỷ là mọi bước duyệt phải dừng.
        /// </summary>
        public async Task<(bool ok, string message)> CancelAsync(long id, int creatorContactPersonId)
        {
            var request = await _erpContext.EAMAssetTransferRequest
                .FirstOrDefaultAsync(r => r.ID == id && r.Active == true);

            if (request == null) return (false, "Không tìm thấy phiếu điều chuyển.");

            if (request.Status != StatusPendingApproval)
                return (false, "Chỉ huỷ được phiếu đang chờ duyệt.");

            // CreateUserID là ID người dùng ERP, có thể khác ContactPersonId của RAD nên so cả hai khả năng.
            var creatorMatches = request.CreateUserID == creatorContactPersonId
                || (request.CreateUserCode != null
                    && await _radContext.ContactPerson.AsNoTracking()
                        .AnyAsync(p => p.Id == creatorContactPersonId && p.EmployeeCode == request.CreateUserCode));
            if (!creatorMatches)
                return (false, "Chỉ người tạo phiếu mới được huỷ.");

            var userId = (long)creatorContactPersonId;
            var approvalId = request.ApprovalRequestId;
            var strategy = _erpContext.Database.CreateExecutionStrategy();
            (bool ok, string message) result = await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _erpContext.Database.BeginTransactionAsync();
                try
                {
                    request.Status = "Cancelled";

                    var details = await _erpContext.EAMAssetTransferDetail
                        .Where(d => d.TransferRequestID == id && d.Active == true)
                        .ToListAsync();
                    foreach (var detail in details) detail.ApplyStatus = "Cancelled";

                    await _erpContext.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return (true, "Đã hủy phiếu điều chuyển và đóng yêu cầu phê duyệt. Tài sản đã được giải phóng để lập phiếu khác.");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return (false, ex.Message);
                }
            });

            if (!result.ok) return result;
            if (approvalId.HasValue)
            {
                try
                {
                    // Bao cả Draft/Rejected: phiếu đã bị thu hồi ở RAD về Draft hoặc bị từ chối
                    // vẫn phải đóng theo, tránh RAD còn sống trong khi phiếu EAM đã huỷ.
                    var approval = await _radContext.ApprovalRequests
                        .FirstOrDefaultAsync(a => a.Id == approvalId.Value && !a.IsDeleted);
                    if (approval != null
                        && approval.Status != "Cancelled"
                        && approval.Status != "Approved")
                    {
                        approval.Status = "Cancelled";
                        approval.CompletedDate = DateTime.Now;
                        approval.UpdatedDate = DateTime.Now;
                        var approvers = await _radContext.ApprovalApprovers
                            .Where(a => a.ApprovalRequestId == approval.Id
                                && (a.Status == "Pending" || a.Status == "Waiting"))
                            .ToListAsync();
                        foreach (var approver in approvers) approver.Status = "Skipped";
                        _radContext.ApprovalHistories.Add(new RDModels.Entities.ApprovalHistory
                        {
                            ApprovalRequestId = approval.Id,
                            Action = "Cancel",
                            Description = $"Phiếu điều chuyển EAM {request.Code} đã bị người tạo hủy trên EAM.",
                            PerformedBy = userId > 0 && userId <= int.MaxValue ? (int)userId : null,
                            PerformedByName = request.CreateUserName,
                            ActionDate = DateTime.Now
                        });
                        await _radContext.SaveChangesAsync();
                    }
                }
                catch (Exception ex)
                {
                    return (true, $"{result.message} Không cập nhật được trạng thái approval RAD: {ex.Message}");
                }
            }

            return result;
        }
    }
}
