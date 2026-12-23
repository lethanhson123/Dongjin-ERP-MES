namespace Service.Interface
{
    public interface IEAMAssetTransferService : IBaseService<EAMAssetTransferRequest>
    {
        /// <summary>
        /// Với mỗi tài sản đang nằm trong một phiếu chờ duyệt, trả về mã phiếu tương ứng.
        /// Tài sản không có phiếu chờ sẽ không xuất hiện trong kết quả.
        /// </summary>
        Task<Dictionary<long, string>> GetPendingTransferCodeByAssetIdAsync(List<long> assetIds);
    }
}
