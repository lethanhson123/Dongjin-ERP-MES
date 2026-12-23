namespace Service.Implement
{
    public class EAMAssetTransferService
        : BaseService<EAMAssetTransferRequest, IEAMAssetTransferRequestRepository>, IEAMAssetTransferService
    {
        private readonly IEAMAssetTransferRequestRepository _EAMAssetTransferRequestRepository;
        private readonly Context.Context.Context _erpContext;

        public EAMAssetTransferService(
            IEAMAssetTransferRequestRepository EAMAssetTransferRequestRepository,
            Context.Context.Context erpContext)
            : base(EAMAssetTransferRequestRepository)
        {
            _EAMAssetTransferRequestRepository = EAMAssetTransferRequestRepository;
            _erpContext = erpContext;
        }

        public async Task<Dictionary<long, string>> GetPendingTransferCodeByAssetIdAsync(List<long> assetIds)
        {
            var result = new Dictionary<long, string>();
            if (assetIds == null || assetIds.Count == 0)
            {
                return result;
            }

            var details = await _EAMAssetTransferRequestRepository.GetPendingDetailByAssetIDToListAsync(assetIds);
            if (details.Count == 0)
            {
                return result;
            }

            var requestIds = details
                .Where(item => item.TransferRequestID.HasValue)
                .Select(item => item.TransferRequestID!.Value)
                .Distinct()
                .ToList();

            var requests = await _erpContext.EAMAssetTransferRequest.AsNoTracking()
                .Where(item => item.Active == true && requestIds.Contains(item.ID) && item.Status == "PendingApproval")
                .Select(item => new { item.ID, item.Code })
                .ToListAsync();

            foreach (var detail in details)
            {
                if (!detail.AssetID.HasValue || !detail.TransferRequestID.HasValue)
                {
                    continue;
                }
                var request = requests.FirstOrDefault(item => item.ID == detail.TransferRequestID.Value);
                if (request != null)
                {
                    result[detail.AssetID.Value] = request.Code ?? string.Empty;
                }
            }
            return result;
        }
    }
}
