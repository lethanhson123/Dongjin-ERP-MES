namespace Repository.Implement
{
    public class EAMAssetRepository : BaseRepository<EAMAsset>, IEAMAssetRepository
    {
        private readonly Context.Context.Context _context;
        public EAMAssetRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }

        public async Task<int> UpdateTransactionStateAsync(
            long assetId,
            string expectedStatus,
            string newStatus,
            string? currentUserId,
            long? locationId,
            string? locationName)
        {
            return await _context.Database.ExecuteSqlInterpolatedAsync($@"
                UPDATE EAMAsset
                SET Status = {newStatus},
                    CurrentUserID = {currentUserId},
                    CurrentLocationID = CASE
                        WHEN {locationId} IS NULL THEN CurrentLocationID
                        ELSE {locationId}
                    END,
                    CurrentLocationName = CASE
                        WHEN {locationId} IS NULL THEN CurrentLocationName
                        ELSE {locationName}
                    END,
                    UpdateDate = {DateTime.Now},
                    RowVersion = COALESCE(RowVersion, 0) + 1
                WHERE ID = {assetId} AND Status = {expectedStatus}");
        }
    }
}
