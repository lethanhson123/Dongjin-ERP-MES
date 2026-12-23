using Service.Model;

namespace Service.Interface
{
    public interface IMESMaintenanceHistoryService
    {
        Task<MESMaintenanceHistoryResult> GetByAssetAsync(
            long assetId,
            long? companyId,
            DateTime? fromDate,
            DateTime? toDate,
            string? keyword,
            int page,
            int pageSize);

        /// <summary>
        /// Đếm lịch sử bảo trì MES cho nhiều tài sản cùng lúc (1 kết nối MES cho cả lô),
        /// dùng cho chỉ báo lịch sử ở danh sách tài sản.
        /// </summary>
        Task<MESMaintenanceHistoryCountResult> GetCountsByAssetsAsync(
            IReadOnlyCollection<long> assetIds,
            long? companyId);
    }
}
