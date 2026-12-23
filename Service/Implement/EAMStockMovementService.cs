namespace Service.Implement
{
    using Microsoft.Extensions.Logging;

    public class EAMStockMovementService : BaseService<EAMStockMovement, IEAMStockMovementRepository>, IEAMStockMovementService
    {
        private readonly IEAMStockMovementRepository _EAMStockMovementRepository;
        private readonly IEAMSparePartRepository _EAMSparePartRepository;
        private readonly IEAMAssetRepository _EAMAssetRepository;
        private readonly ILogger<EAMStockMovementService> _logger;
        private readonly Context.Context.Context _erpContext;
        public EAMStockMovementService(IEAMStockMovementRepository EAMStockMovementRepository, IEAMSparePartRepository EAMSparePartRepository, IEAMAssetRepository EAMAssetRepository, ILogger<EAMStockMovementService> logger, Context.Context.Context erpContext) : base(EAMStockMovementRepository)
        {
            _EAMStockMovementRepository = EAMStockMovementRepository;
            _EAMSparePartRepository = EAMSparePartRepository;
            _EAMAssetRepository = EAMAssetRepository;
            _logger = logger;
            _erpContext = erpContext;
        }
        public override void InitializationSave(EAMStockMovement model)
        {
            BaseInitialization(model);
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            model.MovementDate = model.MovementDate ?? GlobalHelper.InitializationDateTime;
            if (model.SparePartID > 0 && string.IsNullOrEmpty(model.SparePartName))
            {
                var SparePart = _EAMSparePartRepository.GetByID(model.SparePartID.Value);
                if (SparePart != null && SparePart.ID > 0)
                {
                    model.SparePartName = SparePart.Name;
                    if (string.IsNullOrEmpty(model.Code))
                    {
                        model.Code = SparePart.Code;
                    }
                }
            }
            if (model.AssetID > 0 && string.IsNullOrEmpty(model.AssetName))
            {
                var Asset = _EAMAssetRepository.GetByID(model.AssetID.Value);
                if (Asset != null && Asset.ID > 0)
                {
                    model.AssetName = Asset.Name;
                }
            }
        }
        public override async Task<BaseResult<EAMStockMovement>> SaveAsync(BaseParameter<EAMStockMovement> BaseParameter)
        {
            var result = new BaseResult<EAMStockMovement>();
            if (BaseParameter != null && BaseParameter.BaseModel != null)
            {
                InitializationSave(BaseParameter.BaseModel);
                // FIX (edge case) BUG #9: stock movements previously accepted ANY input
                // (non-existent FK, negative quantity, 5000-char strings) and persisted it.
                // Validate the referenced entities and the core fields before saving.
                if (BaseParameter.BaseModel.AssetID.HasValue && BaseParameter.BaseModel.AssetID.Value > 0)
                {
                    var asset = _EAMAssetRepository.GetByID(BaseParameter.BaseModel.AssetID.Value);
                    if (asset == null || asset.ID <= 0)
                    {
                        result.StatusCode = 400;
                        result.Message = $"Validation failed: Asset with ID {BaseParameter.BaseModel.AssetID.Value} does not exist.";
                        return result;
                    }
                }
                if (BaseParameter.BaseModel.SparePartID.HasValue && BaseParameter.BaseModel.SparePartID.Value > 0)
                {
                    var sparePart = _EAMSparePartRepository.GetByID(BaseParameter.BaseModel.SparePartID.Value);
                    if (sparePart == null || sparePart.ID <= 0)
                    {
                        result.StatusCode = 400;
                        result.Message = $"Validation failed: SparePart with ID {BaseParameter.BaseModel.SparePartID.Value} does not exist.";
                        return result;
                    }
                }
                if (BaseParameter.BaseModel.AssetID.HasValue && BaseParameter.BaseModel.AssetID.Value < 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: AssetID cannot be negative.";
                    return result;
                }
                if (BaseParameter.BaseModel.SparePartID.HasValue && BaseParameter.BaseModel.SparePartID.Value < 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: SparePartID cannot be negative.";
                    return result;
                }
                if (!BaseParameter.BaseModel.AssetID.HasValue && !BaseParameter.BaseModel.SparePartID.HasValue)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: a movement requires an AssetID or a SparePartID.";
                    return result;
                }
                if (BaseParameter.BaseModel.Quantity.HasValue && Math.Abs((long)BaseParameter.BaseModel.Quantity.Value) > 1000000000)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: Quantity is out of range.";
                    return result;
                }
                if (!string.IsNullOrEmpty(BaseParameter.BaseModel.Name) && BaseParameter.BaseModel.Name.Length > 500)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: Name is too long (max 500).";
                    return result;
                }
                if (BaseParameter.BaseModel.MovementDate.HasValue && BaseParameter.BaseModel.MovementDate.Value.Year < 1900)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: MovementDate is invalid.";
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
        public override async Task<BaseResult<EAMStockMovement>> GetAllToListAsync()
        {
            var result = new BaseResult<EAMStockMovement>();
            result.List = await GetByCondition(o => o.Active == true)
                .OrderByDescending(o => o.MovementDate).ToListAsync();
            return result;
        }
        public override async Task<BaseResult<EAMStockMovement>> GetBySearchStringToListAsync(BaseParameter<EAMStockMovement> BaseParameter)
        {
            var result = new BaseResult<EAMStockMovement>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                result.List = await GetByCondition(o => o.Active == true &&
                    ((!string.IsNullOrEmpty(o.SparePartName) && o.SparePartName.Contains(BaseParameter.SearchString)) ||
                    (!string.IsNullOrEmpty(o.Description) && o.Description.Contains(BaseParameter.SearchString)))
                ).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<EAMStockMovement>> GetByCompanyID_SearchStringToListAsync(BaseParameter<EAMStockMovement> BaseParameter)
        {
            var result = new BaseResult<EAMStockMovement>();
            result.List = new List<EAMStockMovement>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString) && BaseParameter.CompanyID > 0)
            {
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                result.List = await GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID &&
                    ((!string.IsNullOrEmpty(o.SparePartName) && o.SparePartName.ToLower().Contains(BaseParameter.SearchString.ToLower())) ||
                    (!string.IsNullOrEmpty(o.MovementType) && o.MovementType.ToLower().Contains(BaseParameter.SearchString.ToLower())))
                ).OrderByDescending(o => o.MovementDate).ToListAsync();
            }
            return result;
        }

        public async Task<List<EAMSparePart>> GetSparePartsByIdsAsync(IEnumerable<long> ids)
        {
            return await _EAMSparePartRepository.GetByIdsAsync(ids);
        }

        public async Task<BaseResult<EAMStockMovement>> CreateMovementWithStockUpdateAsync(BaseParameter<EAMStockMovement> parameter)
        {
            var result = new BaseResult<EAMStockMovement>();
            try
            {
                var type = (parameter.BaseModel.MovementType ?? "").Trim().ToLowerInvariant();
                var qty = parameter.BaseModel.Quantity ?? 0;
                if (type != "in" && type != "out" && type != "adjust" && type != "transfer" && type != "return")
                {
                    result.StatusCode = 400;
                    result.Message = "Unsupported movement type.";
                    return result;
                }
                if ((type == "adjust" && qty < 0) || (type != "adjust" && qty <= 0))
                {
                    result.StatusCode = 400;
                    result.Message = "Movement quantity is invalid.";
                    return result;
                }
                if (!parameter.BaseModel.SparePartID.HasValue || parameter.BaseModel.SparePartID.Value <= 0)
                {
                    result.StatusCode = 400;
                    result.Message = "A spare part is required.";
                    return result;
                }

                parameter.BaseModel.ID = 0;
                parameter.BaseModel.Active = true;
                parameter.BaseModel.MovementType = type;
                parameter.BaseModel.MovementDate = parameter.BaseModel.MovementDate ?? GlobalHelper.InitializationDateTime;

                // Truncate string fields to match DB column limits and strip HTML tags
                const int maxVarchar2000 = 2000;
                if (!string.IsNullOrEmpty(parameter.BaseModel.Description))
                {
                    var desc = System.Text.RegularExpressions.Regex.Replace(parameter.BaseModel.Description, "<[^>]*>", string.Empty);
                    parameter.BaseModel.Description = desc.Length > maxVarchar2000 ? desc.Substring(0, maxVarchar2000) : desc;
                }
                if (!string.IsNullOrEmpty(parameter.BaseModel.Note))
                {
                    var note = System.Text.RegularExpressions.Regex.Replace(parameter.BaseModel.Note, "<[^>]*>", string.Empty);
                    parameter.BaseModel.Note = note.Length > maxVarchar2000 ? note.Substring(0, maxVarchar2000) : note;
                }

                // EF Core + MySqlRetryingExecutionStrategy (EnableRetryOnFailure) KHÔNG cho phép
                // tự mở transaction thủ công — phải bọc trong CreateExecutionStrategy().
                var strategy = _erpContext.Database.CreateExecutionStrategy();
                var txResult = await strategy.ExecuteAsync(async () =>
                {
                    var innerResult = new BaseResult<EAMStockMovement>();
                    await using var transaction = await _EAMStockMovementRepository.BeginTransactionAsync();
                    try
                    {
                        var saveResult = await SaveAsync(parameter);
                        if (saveResult.BaseModel == null || saveResult.BaseModel.ID <= 0 || saveResult.Count.GetValueOrDefault() <= 0)
                        {
                            await transaction.RollbackAsync();
                            innerResult.StatusCode = 500;
                            innerResult.Message = "Movement could not be saved.";
                            return innerResult;
                        }

                        if (saveResult.BaseModel.SparePartID.HasValue && saveResult.BaseModel.SparePartID.Value > 0)
                        {
                            var spId = saveResult.BaseModel.SparePartID.Value;
                            int rowsAffected = 0;

                            if (type == "out")
                            {
                                // Pre-check stock for user-friendly message
                                var spResult = await _EAMSparePartRepository.GetByIDAsync(spId);
                                if (spResult != null && spResult.ID > 0)
                                {
                                    var currentStock = spResult.CurrentStock ?? 0;
                                    if (qty > currentStock)
                                    {
                                        await transaction.RollbackAsync();
                                        innerResult.StatusCode = 400;
                                        innerResult.Message = $"Insufficient stock. Available: {currentStock}, requested: {qty}";
                                        return innerResult;
                                    }
                                }

                                rowsAffected = await _EAMSparePartRepository.DeductStockAsync(spId, qty);
                                if (rowsAffected == 0)
                                {
                                    await transaction.RollbackAsync();
                                    innerResult.StatusCode = 409;
                                    innerResult.Message = "Stock changed by another transaction. Please retry.";
                                    return innerResult;
                                }
                            }
                            else if (type == "in" || type == "return")
                            {
                                rowsAffected = await _EAMSparePartRepository.AddStockAsync(spId, qty);
                                if (rowsAffected == 0)
                                {
                                    await transaction.RollbackAsync();
                                    innerResult.StatusCode = 404;
                                    innerResult.Message = "Spare part not found.";
                                    return innerResult;
                                }
                            }
                            else if (type == "adjust")
                            {
                                await _EAMSparePartRepository.AdjustStockAsync(spId, qty);
                            }
                        }

                        await transaction.CommitAsync();
                        innerResult.StatusCode = 200;
                        innerResult.BaseModel = saveResult.BaseModel;
                        innerResult.Count = saveResult.Count;
                        return innerResult;
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        innerResult.StatusCode = 500;
                        innerResult.Message = $"{ex.GetType().Name}: {ex.Message}" + (ex.InnerException != null ? $" | Inner: {ex.InnerException.GetType().Name}: {ex.InnerException.Message}" : "");
                        _logger.LogError(ex, "CreateMovementWithStockUpdateAsync transaction failed for SparePartID={SparePartID}", parameter?.BaseModel?.SparePartID);
                        return innerResult;
                    }
                });
                result = txResult;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = "An unexpected error occurred while creating the stock movement.";
                _logger.LogError(ex, "CreateMovementWithStockUpdateAsync outer catch failed");
            }
            return result;
        }

        public async Task<BaseResult<EAMStockMovement>> DeleteMovementWithStockReversalAsync(long movementId)
        {
            var result = new BaseResult<EAMStockMovement>();
            try
            {
                var loadParam = new BaseParameter<EAMStockMovement> { ID = movementId };
                var loadResult = await GetByIDAsync(loadParam);
                if (loadResult.BaseModel == null || loadResult.BaseModel.ID <= 0)
                {
                    result.StatusCode = 404;
                    result.Message = "Movement not found";
                    return result;
                }

                var movement = loadResult.BaseModel;
                var qty = movement.Quantity ?? 0;
                var type = (movement.MovementType ?? "").Trim().ToLowerInvariant();
                if (type == "adjust")
                {
                    result.StatusCode = 400;
                    result.Message = "Stock adjustment movements cannot be deleted because their previous stock value is unknown.";
                    return result;
                }
                if (type != "in" && type != "out" && type != "return" && type != "transfer")
                {
                    result.StatusCode = 400;
                    result.Message = "Unsupported movement type.";
                    return result;
                }
                if (qty < 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Movement quantity cannot be negative.";
                    return result;
                }

                if (!movement.SparePartID.HasValue || movement.SparePartID.Value <= 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Cannot delete this movement: spare part reference is missing. Manual stock reconciliation required.";
                    return result;
                }

                var strategy = _erpContext.Database.CreateExecutionStrategy();
                var txResult = await strategy.ExecuteAsync(async () =>
                {
                    var innerResult = new BaseResult<EAMStockMovement>();
                    await using var transaction = await _EAMStockMovementRepository.BeginTransactionAsync();
                    try
                    {
                        if (qty > 0)
                        {
                            if (type == "out")
                            {
                                var rowsAffected = await _EAMSparePartRepository.AddStockAsync(movement.SparePartID.Value, qty);
                                if (rowsAffected == 0)
                                {
                                    await transaction.RollbackAsync();
                                    innerResult.StatusCode = 409;
                                    innerResult.Message = "The spare part no longer exists, so the movement cannot be reversed.";
                                    return innerResult;
                                }
                            }
                            else if (type == "in" || type == "return")
                            {
                                var rowsAffected = await _EAMSparePartRepository.DeductStockAsync(movement.SparePartID.Value, qty);
                                if (rowsAffected == 0)
                                {
                                    await transaction.RollbackAsync();
                                    innerResult.StatusCode = 409;
                                    innerResult.Message = "The current stock cannot safely reverse this movement. Refresh the stock and try again.";
                                    return innerResult;
                                }
                            }
                        }

                        var deleteParam = new BaseParameter<EAMStockMovement> { ID = movementId };
                        innerResult = await RemoveAsync(deleteParam);
                        if (innerResult.Count.GetValueOrDefault() <= 0)
                        {
                            await transaction.RollbackAsync();
                            innerResult.StatusCode = 500;
                            innerResult.Message = "Movement could not be deleted.";
                            return innerResult;
                        }
                        await transaction.CommitAsync();
                        innerResult.StatusCode = 200;
                        return innerResult;
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        innerResult.StatusCode = 500;
                        innerResult.Message = "An internal error occurred while deleting the stock movement.";
                        _logger.LogError(ex, "DeleteMovementWithStockReversalAsync transaction failed for MovementID={MovementID}", movementId);
                        return innerResult;
                    }
                });
                result = txResult;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = "An unexpected error occurred while deleting the stock movement.";
                _logger.LogError(ex, "DeleteMovementWithStockReversalAsync outer catch failed for MovementID={MovementID}", movementId);
            }
            return result;
        }
    }
}
