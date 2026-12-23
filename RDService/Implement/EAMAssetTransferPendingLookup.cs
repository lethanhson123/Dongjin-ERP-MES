using Context.Context;
using Microsoft.EntityFrameworkCore;

namespace RDService.Implement
{
    /// <summary>
    /// Tra mã phiếu chuyển tài sản đang chờ duyệt theo AssetID.
    ///
    /// Trước đây RDService gọi IEAMAssetTransferService của ERPService. Nhưng ERPService
    /// lại tham chiếu ngược RDService nên không thể reference lại (vòng lặp project).
    /// Interface được khai báo lại trong RDService và adapter này tự truy vấn ERP context.
    /// </summary>
    public interface IEAMAssetTransferPendingLookup
    {
        /// <summary>
        /// Với mỗi tài sản đang nằm trong một phiếu chờ duyệt, trả về mã phiếu tương ứng.
        /// Tài sản không có phiếu chờ sẽ không xuất hiện trong kết quả.
        /// </summary>
        Task<Dictionary<long, string>> GetPendingTransferCodeByAssetIdAsync(List<long> assetIds);
    }

    public class EAMAssetTransferPendingLookup : IEAMAssetTransferPendingLookup
    {
        /// <summary>Trạng thái phiếu đang chờ duyệt.</summary>
        public const string StatusPendingApproval = "PendingApproval";

        private readonly Context.Context.Context _erpContext;

        public EAMAssetTransferPendingLookup(Context.Context.Context erpContext)
        {
            _erpContext = erpContext;
        }

        public async Task<Dictionary<long, string>> GetPendingTransferCodeByAssetIdAsync(List<long> assetIds)
        {
            var result = new Dictionary<long, string>();
            if (assetIds == null || assetIds.Count == 0) return result;

            var ids = assetIds.Distinct().ToList();

            // Chỉ chặn theo detail còn PendingApproval VÀ header còn PendingApproval.
            // Chặn theo trạng thái phiếu ERP; recall RAD thông thường vẫn để EAM chờ duyệt.
            var details = await (
                    from detail in _erpContext.EAMAssetTransferDetail.AsNoTracking()
                    join request in _erpContext.EAMAssetTransferRequest.AsNoTracking()
                        on detail.TransferRequestID equals request.ID
                    where detail.Active == true
                        && request.Active == true
                        && request.Status == StatusPendingApproval
                        && (detail.ApplyStatus == StatusPendingApproval || detail.ApplyStatus == "Pending")
                        && detail.AssetID.HasValue
                        && ids.Contains(detail.AssetID!.Value)
                    select new { AssetID = detail.AssetID!.Value, request.Code })
                .ToListAsync();

            foreach (var detail in details)
            {
                // Nếu một tài sản lọt vào nhiều phiếu chờ, giữ phiếu đầu tiên theo thứ tự DB trả về.
                if (!result.ContainsKey(detail.AssetID))
                {
                    result[detail.AssetID] = detail.Code ?? string.Empty;
                }
            }

            return result;
        }
    }
}
