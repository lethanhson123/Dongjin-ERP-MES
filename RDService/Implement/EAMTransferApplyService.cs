using Context.Context;
using Data.Model;
using Microsoft.EntityFrameworkCore;

namespace RDService.Implement
{
    /// <summary>
    /// Áp dụng phiếu điều chuyển đã được duyệt hoàn toàn:
    ///  - Kiểm tra MỌI tài sản trước, nếu bất kỳ tài sản nào đã đổi trạng thái kể từ lúc
    ///    lập phiếu thì KHÔNG cập nhật tài sản nào, phiếu về ApplyFailed.
    ///  - Ngược lại: cập nhật từng tài sản + ghi một EAMTransaction type "transfer" mỗi tài sản,
    ///    tất cả trong một transaction ERP.
    /// </summary>
    public class EAMTransferApplyService
    {
        /// <summary>Loại giao dịch cho điều chuyển (khác "allocation").</summary>
        public const string TransactionTypeTransfer = "transfer";
        public const string AssetStatusInUse = "in_use";
        public const string ApplyStatusPending = "PendingApproval";
        public const string ApplyStatusApplied = "Applied";
        public const string ApplyStatusFailed = "ApplyFailed";
        public const string RequestStatusApplied = "Applied";
        public const string RequestStatusApproved = "Approved";
        public const string RequestStatusApplyFailed = "ApplyFailed";

        private readonly Context.Context.Context _erpContext;
        private readonly IEAMAssetStateUpdater _assetStateUpdater;

        public EAMTransferApplyService(Context.Context.Context erpContext, IEAMAssetStateUpdater assetStateUpdater)
        {
            _erpContext = erpContext;
            _assetStateUpdater = assetStateUpdater;
        }

        public async Task<(bool ok, string message)> ApplyAsync(long transferRequestId)
        {
            var request = await _erpContext.EAMAssetTransferRequest
                .FirstOrDefaultAsync(r => r.ID == transferRequestId && r.Active == true);

            if (request == null)
            {
                return (false, "Không tìm thấy phiếu điều chuyển.");
            }

            // Idempotent: phiếu đã áp dụng rồi thì không làm lại.
            if (request.Status == RequestStatusApplied)
            {
                return (true, "Phiếu đã được áp dụng trước đó.");
            }

            var details = await _erpContext.EAMAssetTransferDetail
                .Where(d => d.TransferRequestID == transferRequestId
                         && d.Active == true
                         && d.ApplyStatus == ApplyStatusPending)
                .OrderBy(d => d.ID)
                .ToListAsync();

            if (details.Count == 0)
            {
                return (true, "Không còn tài sản nào cần áp dụng.");
            }

            // 1) Kiểm tra toàn bộ tài sản TRƯỚC khi ghi bất cứ thứ gì.
            var assetIds = details
                .Where(d => d.AssetID.HasValue)
                .Select(d => d.AssetID!.Value)
                .Distinct()
                .ToList();

            var assets = await _erpContext.EAMAsset.AsNoTracking()
                .Where(a => a.Active == true && assetIds.Contains(a.ID))
                .ToDictionaryAsync(a => a.ID);

            var conflicts = new List<string>();
            foreach (var detail in details)
            {
                var code = detail.AssetCode ?? detail.AssetID?.ToString() ?? "(không rõ)";

                if (!detail.AssetID.HasValue || !assets.TryGetValue(detail.AssetID.Value, out var asset))
                {
                    conflicts.Add($"{code} (không còn tồn tại)");
                    continue;
                }

                if (!string.Equals(asset.Status, detail.AssetStatusAtRequest, StringComparison.OrdinalIgnoreCase)
                    || !string.Equals(asset.CurrentUserID, detail.FromUserID, StringComparison.Ordinal)
                    || asset.CurrentLocationID != detail.FromLocationID
                    || !string.Equals(asset.CurrentLocationName, detail.FromLocationName, StringComparison.Ordinal))
                {
                    conflicts.Add($"{code} (trạng thái, người giữ hoặc vị trí hiện tại khác snapshot lúc lập phiếu)");
                }
            }

            // 2) Có xung đột: đánh ApplyFailed, KHÔNG chạm vào tài sản.
            if (conflicts.Count > 0)
            {
                var reason = "Tài sản đã thay đổi kể từ khi lập phiếu: " + string.Join("; ", conflicts);

                var failStrategy = _erpContext.Database.CreateExecutionStrategy();
                await failStrategy.ExecuteAsync(async () =>
                {
                    await using var tx = await _erpContext.Database.BeginTransactionAsync();
                    var trackedRequest = await _erpContext.EAMAssetTransferRequest
                        .FirstAsync(r => r.ID == transferRequestId);
                    trackedRequest.Status = RequestStatusApplyFailed;
                    trackedRequest.ApplyFailedReason = reason;

                    foreach (var detail in await _erpContext.EAMAssetTransferDetail
                                 .Where(d => d.TransferRequestID == transferRequestId
                                          && d.Active == true
                                          && d.ApplyStatus == ApplyStatusPending)
                                 .ToListAsync())
                    {
                        detail.ApplyStatus = ApplyStatusFailed;
                    }

                    await _erpContext.SaveChangesAsync();
                    await tx.CommitAsync();
                });

                return (false, reason);
            }

            // 3) Không xung đột: cập nhật tài sản + ghi transaction trong một transaction.
            var strategy = _erpContext.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _erpContext.Database.BeginTransactionAsync();
                try
                {
                    // Đọc lại trong transaction để có entity được track.
                    var trackedRequest = await _erpContext.EAMAssetTransferRequest
                        .FirstAsync(r => r.ID == transferRequestId);

                    var trackedDetails = await _erpContext.EAMAssetTransferDetail
                        .Where(d => d.TransferRequestID == transferRequestId
                                 && d.Active == true
                                 && d.ApplyStatus == ApplyStatusPending)
                        .OrderBy(d => d.ID)
                        .ToListAsync();

                    var now = DateTime.Now;

                    foreach (var detail in trackedDetails)
                    {
                        var assetId = detail.AssetID!.Value;
                        var expectedStatus = detail.AssetStatusAtRequest ?? AssetStatusInUse;

                        // Cập nhật có điều kiện theo trạng thái mong đợi; != 1 nghĩa là
                        // ai đó vừa đổi tài sản giữa lúc kiểm tra và lúc ghi.
                        var updated = await _assetStateUpdater.UpdateTransactionStateAsync(
                            assetId,
                            expectedStatus,
                            AssetStatusInUse,
                            detail.ToUserID,
                            detail.ToLocationID,
                            detail.ToLocationName);

                        if (updated != 1)
                        {
                            await transaction.RollbackAsync();

                            var reason = $"Tài sản {detail.AssetCode ?? assetId.ToString()} vừa bị thay đổi trong lúc áp dụng. Không tài sản nào được cập nhật.";
                            await MarkApplyFailedAsync(transferRequestId, reason);
                            return (false, reason);
                        }

                        _erpContext.EAMTransaction.Add(new EAMTransaction
                        {
                            Type = TransactionTypeTransfer,
                            AssetID = assetId,
                            AssetName = detail.AssetName,
                            GiverUserID = detail.FromUserID,
                            GiverUserName = detail.FromUserName,
                            ReceiverUserID = detail.ToUserID,
                            ReceiverUserName = detail.ToUserName,
                            FromLocationID = detail.FromLocationID,
                            FromLocationName = detail.FromLocationName,
                            ToLocationID = detail.ToLocationID,
                            ToLocationName = detail.ToLocationName,
                            Date = trackedRequest.EffectiveDate ?? now,
                            Description = trackedRequest.Reason,
                            Note = trackedRequest.ConditionNotes,
                            Active = true,
                            CreateDate = now
                        });

                        detail.ApplyStatus = ApplyStatusApplied;
                    }

                    trackedRequest.Status = RequestStatusApplied;
                    trackedRequest.AppliedDate = now;
                    trackedRequest.ApplyFailedReason = null;

                    await _erpContext.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return (true, "Đã áp dụng phiếu điều chuyển.");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    await MarkApplyFailedAsync(transferRequestId, ex.Message);
                    return (false, ex.Message);
                }
            });
        }

        /// <summary>
        /// Đánh dấu phiếu ApplyFailed trong một transaction riêng (sau khi đã rollback).
        /// </summary>
        private async Task MarkApplyFailedAsync(long transferRequestId, string reason)
        {
            try
            {
                var request = await _erpContext.EAMAssetTransferRequest
                    .FirstOrDefaultAsync(r => r.ID == transferRequestId);
                if (request == null) return;

                request.Status = RequestStatusApplyFailed;
                request.ApplyFailedReason = reason;

                var details = await _erpContext.EAMAssetTransferDetail
                    .Where(d => d.TransferRequestID == transferRequestId
                             && d.Active == true
                             && d.ApplyStatus == ApplyStatusPending)
                    .ToListAsync();
                foreach (var detail in details)
                {
                    detail.ApplyStatus = ApplyStatusFailed;
                }

                await _erpContext.SaveChangesAsync();
            }
            catch
            {
                // Không để lỗi đánh dấu che mất lỗi gốc.
            }
        }
    }
}
