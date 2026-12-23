namespace Repository.Interface
{
    public interface IEAMAssetRepository : IBaseRepository<EAMAsset>
    {
        Task<int> UpdateTransactionStateAsync(
            long assetId,
            string expectedStatus,
            string newStatus,
            string? currentUserId,
            long? locationId,
            string? locationName);
    }
}
