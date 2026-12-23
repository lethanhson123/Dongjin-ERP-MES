namespace Repository.Interface
{
    public interface IEAMAssetTransferRequestRepository : IBaseRepository<EAMAssetTransferRequest>
    {
        /// <summary>
        /// Trả mọi dòng tài sản đang nằm trong một phiếu chờ duyệt cho các tài sản được chỉ định.
        /// Dùng để chặn một tài sản lọt vào hai phiếu chờ cùng lúc.
        /// </summary>
        Task<List<EAMAssetTransferDetail>> GetPendingDetailByAssetIDToListAsync(List<long> assetIds);

        /// <summary>
        /// Sinh mã phiếu dạng TRF-{năm}-{số thứ tự 4 chữ số} cho năm hiện tại.
        /// </summary>
        Task<string> GenerateCodeAsync();
    }
}
