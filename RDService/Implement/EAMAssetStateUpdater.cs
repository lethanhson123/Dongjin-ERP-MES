using Repository.Interface;

namespace RDService.Implement
{
    /// <summary>
    /// Cập nhật trạng thái/người giữ/vị trí của tài sản.
    /// IEAMAssetRepository dùng raw SQL (ExecuteSqlInterpolated) nên không chạy được
    /// trên EF InMemory; tách interface để test apply atomic không cần DB thật.
    /// </summary>
    public interface IEAMAssetStateUpdater
    {
        /// <returns>Số dòng bị ảnh hưởng; khác 1 nghĩa là tài sản đã đổi trạng thái xen ngang.</returns>
        Task<int> UpdateTransactionStateAsync(
            long assetId,
            string expectedStatus,
            string newStatus,
            string? currentUserId,
            long? locationId,
            string? locationName);
    }

    public class EfEAMAssetStateUpdater : IEAMAssetStateUpdater
    {
        private readonly IEAMAssetRepository _eamAssetRepository;

        public EfEAMAssetStateUpdater(IEAMAssetRepository eamAssetRepository)
        {
            _eamAssetRepository = eamAssetRepository;
        }

        public Task<int> UpdateTransactionStateAsync(
            long assetId,
            string expectedStatus,
            string newStatus,
            string? currentUserId,
            long? locationId,
            string? locationName)
        {
            return _eamAssetRepository.UpdateTransactionStateAsync(
                assetId, expectedStatus, newStatus, currentUserId, locationId, locationName);
        }
    }
}
