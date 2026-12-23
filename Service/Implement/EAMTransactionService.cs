using Repository.Interface;

namespace Service.Implement
{
    public class EAMTransactionService : BaseService<EAMTransaction, IEAMTransactionRepository>, IEAMTransactionService
    {
        private readonly IEAMTransactionRepository _EAMTransactionRepository;
        private readonly IEAMAssetRepository _EAMAssetRepository;
        private readonly IEAMLookupItemRepository _EAMLookupItemRepository;
        private readonly Context.Context.Context _erpContext;
        public EAMTransactionService(IEAMTransactionRepository EAMTransactionRepository, IEAMAssetRepository EAMAssetRepository, IEAMLookupItemRepository EAMLookupItemRepository, Context.Context.Context erpContext) : base(EAMTransactionRepository)
        {
            _EAMTransactionRepository = EAMTransactionRepository;
            _EAMAssetRepository = EAMAssetRepository;
            _EAMLookupItemRepository = EAMLookupItemRepository;
            _erpContext = erpContext;
        }
        public override void InitializationSave(EAMTransaction model)
        {
            BaseInitialization(model);
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            model.Date = model.Date ?? GlobalHelper.InitializationDateTime;
            if (model.AssetID > 0 && string.IsNullOrEmpty(model.AssetName))
            {
                var Asset = _EAMAssetRepository.GetByID(model.AssetID.Value);
                if (Asset != null && Asset.ID > 0)
                {
                    model.AssetName = Asset.Name;
                }
            }
            // Populate LocationName from LocationID
            if (model.LocationID > 0 && string.IsNullOrEmpty(model.LocationName))
            {
                var location = _EAMLookupItemRepository.GetByID(model.LocationID.Value);
                if (location != null && location.ID > 0)
                {
                    model.LocationName = location.Name;
                }
            }
        }
        public override async Task<BaseResult<EAMTransaction>> SaveAsync(BaseParameter<EAMTransaction> BaseParameter)
        {
            var result = new BaseResult<EAMTransaction>();
            if (BaseParameter != null && BaseParameter.BaseModel != null)
            {
                InitializationSave(BaseParameter.BaseModel);
                // FIX (edge case): a transaction MUST reference an existing asset.
                // Previously AssetID was optional and negatives/orphans were accepted.
                if (!BaseParameter.BaseModel.AssetID.HasValue || BaseParameter.BaseModel.AssetID.Value <= 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: a transaction requires a valid AssetID.";
                    return result;
                }
                var asset = _EAMAssetRepository.GetByID(BaseParameter.BaseModel.AssetID.Value);
                if (asset == null || asset.ID <= 0)
                {
                    result.StatusCode = 400;
                    result.Message = $"Validation failed: Asset with ID {BaseParameter.BaseModel.AssetID.Value} does not exist.";
                    return result;
                }
                if (BaseParameter.BaseModel.Quantity.HasValue && BaseParameter.BaseModel.Quantity.Value < 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: Quantity cannot be negative.";
                    return result;
                }
                bool IsSave = true;
                if (IsSave == true)
                {
                    if (BaseParameter.BaseModel.ID > 0)
                    {
                        result = await UpdateAsync(BaseParameter);
                    }
                    else
                    {
                        result = await AddAsync(BaseParameter);
                    }
                }
            }
            return result;
        }

        public Task<BaseResult<EAMTransaction>> CreateAllocationAsync(BaseParameter<EAMTransaction> parameter)
        {
            return CreateAssetTransactionAsync(
                parameter,
                "allocation",
                "in_stock",
                "in_use",
                parameter?.BaseModel?.ReceiverUserID,
                parameter?.BaseModel?.ReceiverUserID,
                "Allocation requires a receiver.");
        }

        public Task<BaseResult<EAMTransaction>> CreateRevocationAsync(BaseParameter<EAMTransaction> parameter)
        {
            return CreateAssetTransactionAsync(
                parameter,
                "revocation",
                "in_use",
                "in_stock",
                null,
                parameter?.BaseModel?.GiverUserID,
                "Revocation requires the current holder.");
        }

        private async Task<BaseResult<EAMTransaction>> CreateAssetTransactionAsync(
            BaseParameter<EAMTransaction>? parameter,
            string transactionType,
            string expectedAssetStatus,
            string nextAssetStatus,
            string? currentUserId,
            string? requiredUserId,
            string missingUserMessage)
        {
            var result = new BaseResult<EAMTransaction>();
            var model = parameter?.BaseModel;
            if (parameter == null || model == null)
            {
                result.StatusCode = 400;
                result.Message = "Invalid transaction request.";
                return result;
            }

            if (!model.AssetID.HasValue || model.AssetID.Value <= 0)
            {
                result.StatusCode = 400;
                result.Message = "An asset is required.";
                return result;
            }

            if (string.IsNullOrWhiteSpace(requiredUserId))
            {
                result.StatusCode = 400;
                result.Message = missingUserMessage;
                return result;
            }

            model.Type = transactionType;
            model.Date ??= GlobalHelper.InitializationDateTime;

            if (model.LocationID > 0 && string.IsNullOrWhiteSpace(model.LocationName))
            {
                var location = await _EAMLookupItemRepository.GetByIDAsync(model.LocationID.Value);
                model.LocationName = location?.Name;
            }

            // EF Core + MySqlRetryingExecutionStrategy (EnableRetryOnFailure) KHÔNG cho phép
            // tự mở transaction thủ công — phải bọc toàn bộ khối trong CreateExecutionStrategy()
            // để nó là một đơn vị retry được. Thiếu bước này BeginTransactionAsync ném lỗi
            // "... does not support user-initiated transactions".
            var strategy = _erpContext.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                var innerResult = new BaseResult<EAMTransaction>();
                await using var transaction = await _EAMTransactionRepository.BeginTransactionAsync();
                try
                {
                    var asset = await _EAMAssetRepository.GetByIDAsync(model.AssetID.Value);
                    if (asset == null || asset.ID <= 0)
                    {
                        await transaction.RollbackAsync();
                        innerResult.StatusCode = 404;
                        innerResult.Message = "Asset was not found.";
                        return innerResult;
                    }

                    if (!string.Equals(asset.Status, expectedAssetStatus, StringComparison.OrdinalIgnoreCase))
                    {
                        await transaction.RollbackAsync();
                        innerResult.StatusCode = 409;
                        innerResult.Message = $"Asset '{asset.Code ?? asset.AssetCode}' is currently '{asset.Status ?? "unknown"}' and cannot be used for {transactionType}.";
                        return innerResult;
                    }

                    var stateUpdated = await _EAMAssetRepository.UpdateTransactionStateAsync(
                        asset.ID,
                        expectedAssetStatus,
                        nextAssetStatus,
                        transactionType == "allocation" ? currentUserId : null,
                        model.LocationID,
                        model.LocationName);
                    if (stateUpdated != 1)
                    {
                        await transaction.RollbackAsync();
                        innerResult.StatusCode = 409;
                        innerResult.Message = "The asset status changed during this operation. Please refresh and try again.";
                        return innerResult;
                    }

                    model.AssetName ??= asset.Name;
                    var saveResult = await SaveAsync(parameter);
                    if (!IsSaved(saveResult))
                    {
                        await transaction.RollbackAsync();
                        saveResult.StatusCode = saveResult.StatusCode.GetValueOrDefault(500);
                        saveResult.Message ??= "Transaction could not be saved.";
                        return saveResult;
                    }

                    await transaction.CommitAsync();
                    return saveResult;
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    innerResult.StatusCode = 500;
                    innerResult.Message = ex.Message;
                    return innerResult;
                }
            });
        }

        private static bool IsSaved(BaseResult<EAMTransaction>? saveResult)
        {
            return saveResult?.StatusCode.GetValueOrDefault(200) == 200
                && saveResult.BaseModel != null
                && saveResult.BaseModel.ID > 0
                && saveResult.Count.GetValueOrDefault() > 0;
        }

        public override async Task<BaseResult<EAMTransaction>> GetBySearchStringToListAsync(BaseParameter<EAMTransaction> BaseParameter)
        {
            var result = new BaseResult<EAMTransaction>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                result.List = await GetByCondition(o =>
                    (!string.IsNullOrEmpty(o.Code) && o.Code.Contains(BaseParameter.SearchString)) ||
                    (!string.IsNullOrEmpty(o.AssetName) && o.AssetName.Contains(BaseParameter.SearchString)) ||
                    (!string.IsNullOrEmpty(o.Description) && o.Description.Contains(BaseParameter.SearchString))
                ).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<EAMTransaction>> GetByCompanyID_SearchStringToListAsync(BaseParameter<EAMTransaction> BaseParameter)
        {
            var result = new BaseResult<EAMTransaction>();
            result.List = new List<EAMTransaction>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString) && BaseParameter.CompanyID > 0)
            {
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID &&
                    ((!string.IsNullOrEmpty(o.AssetName) && o.AssetName.ToLower().Contains(BaseParameter.SearchString.ToLower())) ||
                    (!string.IsNullOrEmpty(o.Type) && o.Type.ToLower().Contains(BaseParameter.SearchString.ToLower())) ||
                    (!string.IsNullOrEmpty(o.Description) && o.Description.ToLower().Contains(BaseParameter.SearchString.ToLower())))
                ).OrderByDescending(o => o.Date).ToListAsync();
            }
            return result;
        }
    }
}
