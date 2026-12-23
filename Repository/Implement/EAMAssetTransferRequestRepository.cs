namespace Repository.Implement
{
    public class EAMAssetTransferRequestRepository
        : BaseRepository<EAMAssetTransferRequest>, IEAMAssetTransferRequestRepository
    {
        private readonly Context.Context.Context _context;

        public EAMAssetTransferRequestRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }

        public async Task<List<EAMAssetTransferDetail>> GetPendingDetailByAssetIDToListAsync(List<long> assetIds)
        {
            if (assetIds == null || assetIds.Count == 0)
            {
                return new List<EAMAssetTransferDetail>();
            }
            return await _context.EAMAssetTransferDetail.AsNoTracking()
                .Where(item => item.Active == true
                    && item.ApplyStatus == "PendingApproval"
                    && item.AssetID.HasValue
                    && assetIds.Contains(item.AssetID.Value))
                .ToListAsync();
        }

        public async Task<string> GenerateCodeAsync()
        {
            var year = DateTime.Now.Year;
            var prefix = $"TRF-{year}-";
            var codes = await _context.EAMAssetTransferRequest.AsNoTracking()
                .Where(item => item.Code != null && item.Code.StartsWith(prefix))
                .Select(item => item.Code!)
                .ToListAsync();

            var maxSequence = 0;
            foreach (var code in codes)
            {
                var tail = code.Substring(prefix.Length);
                if (int.TryParse(tail, out var sequence) && sequence > maxSequence)
                {
                    maxSequence = sequence;
                }
            }
            return $"{prefix}{(maxSequence + 1):D4}";
        }
    }
}
