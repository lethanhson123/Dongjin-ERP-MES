namespace Service.Implement
{
    public class EAMSparePartService : BaseService<EAMSparePart, IEAMSparePartRepository>, IEAMSparePartService
    {
        private readonly IEAMSparePartRepository _EAMSparePartRepository;
        private readonly IEAMAssetRepository _EAMAssetRepository;
        private readonly IEAMAssetBomRepository _EAMAssetBomRepository;
        private readonly IEAMStockMovementService _EAMStockMovementService;
        private readonly IEAMLookupCategoryRepository _EAMLookupCategoryRepository;
        private readonly Context.Context.Context _erpContext;
        public EAMSparePartService(
            IEAMSparePartRepository EAMSparePartRepository,
            IEAMAssetRepository EAMAssetRepository,
            IEAMAssetBomRepository EAMAssetBomRepository,
            IEAMStockMovementService EAMStockMovementService,
            IEAMLookupCategoryRepository EAMLookupCategoryRepository,
            Context.Context.Context erpContext) : base(EAMSparePartRepository)
        {
            _EAMSparePartRepository = EAMSparePartRepository;
            _EAMAssetRepository = EAMAssetRepository;
            _EAMAssetBomRepository = EAMAssetBomRepository;
            _EAMStockMovementService = EAMStockMovementService;
            _EAMLookupCategoryRepository = EAMLookupCategoryRepository;
            _erpContext = erpContext;
        }
        public override void InitializationSave(EAMSparePart model)
        {
            BaseInitialization(model);
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            if (model.AssetID > 0 && string.IsNullOrEmpty(model.AssetName))
            {
                var Asset = _EAMAssetRepository.GetByID(model.AssetID.Value);
                if (Asset != null && Asset.ID > 0)
                {
                    model.AssetName = Asset.Name;
                }
            }
        }
        public override async Task<BaseResult<EAMSparePart>> SaveAsync(BaseParameter<EAMSparePart> BaseParameter)
        {
            var result = new BaseResult<EAMSparePart>();

            if (BaseParameter == null || BaseParameter.BaseModel == null)
            {
                result.StatusCode = 400;
                result.Message = "Invalid request: BaseParameter or BaseModel is null.";
                return result;
            }

            var model = BaseParameter.BaseModel;

            if (model.UnitPrice.HasValue && model.UnitPrice.Value < 0)
            {
                result.StatusCode = 400;
                result.Message = "Validation failed: UnitPrice cannot be negative.";
                return result;
            }

            if (model.UnitPrice.HasValue && model.UnitPrice.Value > 999999999m)
            {
                result.StatusCode = 400;
                result.Message = "Validation failed: UnitPrice exceeds maximum allowed value (999,999,999).";
                return result;
            }

            // Validate Code format: only alphanumeric, dash, underscore, dot
            if (!string.IsNullOrEmpty(model.Code) && !System.Text.RegularExpressions.Regex.IsMatch(model.Code, @"^[a-zA-Z0-9\-_\.]+$"))
            {
                result.StatusCode = 400;
                result.Message = "Validation failed: Code can only contain letters, numbers, dash, underscore and dot.";
                return result;
            }

            if (!string.IsNullOrWhiteSpace(model.StampCode))
            {
                model.StampCode = System.Text.RegularExpressions.Regex.Replace(model.StampCode.Trim(), "<[^>]*>", string.Empty);
                if (model.StampCode.Length > 100 || !System.Text.RegularExpressions.Regex.IsMatch(model.StampCode, @"^[a-zA-Z0-9\-_\./ ]+$"))
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: StampCode contains invalid characters or is too long.";
                    return result;
                }
            }

            // Validate AssetID exists if provided
            if (model.AssetID.HasValue && model.AssetID.Value > 0)
            {
                var asset = _EAMAssetRepository.GetByID(model.AssetID.Value);
                if (asset == null || asset.ID <= 0)
                {
                    result.StatusCode = 400;
                    result.Message = $"Validation failed: Asset with ID {model.AssetID.Value} does not exist.";
                    return result;
                }
            }

            // FIX BUG #8: GroupID is a lookup category FK; reject unknown IDs.
            if (model.GroupID.HasValue && model.GroupID.Value > 0)
            {
                var grp = _EAMLookupCategoryRepository.GetByID(model.GroupID.Value);
                if (grp == null || grp.ID <= 0)
                {
                    result.StatusCode = 400;
                    result.Message = $"Validation failed: Spare part group (lookup category) with ID {model.GroupID.Value} does not exist.";
                    return result;
                }
            }
            else if (model.GroupID.HasValue && model.GroupID.Value < 0)
            {
                result.StatusCode = 400;
                result.Message = "Validation failed: GroupID cannot be negative.";
                return result;
            }

            // FIX: reject negative stock quantities (previously only UnitPrice sign was checked).
            if (model.CurrentStock.HasValue && model.CurrentStock.Value < 0)
            {
                result.StatusCode = 400;
                result.Message = "Validation failed: CurrentStock cannot be negative.";
                return result;
            }

            if (model.MinStock.HasValue && model.MinStock.Value < 0)
            {
                result.StatusCode = 400;
                result.Message = "Validation failed: MinStock cannot be negative.";
                return result;
            }

            if (model.MaxStock.HasValue && model.MaxStock.Value < 0)
            {
                result.StatusCode = 400;
                result.Message = "Validation failed: MaxStock cannot be negative.";
                return result;
            }

            if (model.MinStock.HasValue && model.MaxStock.HasValue && model.MinStock.Value > model.MaxStock.Value)
            {
                result.StatusCode = 400;
                result.Message = "Validation failed: MinStock cannot be greater than MaxStock.";
                return result;
            }

            // Validate required fields for create
            if (model.ID <= 0)
            {
                if (string.IsNullOrWhiteSpace(model.Code))
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: Code is required.";
                    return result;
                }
                if (string.IsNullOrWhiteSpace(model.Name))
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: Name is required.";
                    return result;
                }
            }

            InitializationSave(model);

            if (model.ID > 0)
            {
                result = await UpdateAsync(BaseParameter);
            }
            else
            {
                result = await AddAsync(BaseParameter);
                if (result.StatusCode != 400 && !string.IsNullOrEmpty(model.Code))
                {
                    var saved = _EAMSparePartRepository.GetByCode(model.Code);
                    if (saved != null && saved.ID > 0)
                    {
                        result.BaseModel = saved;
                    }
                }
            }

            return result;
        }
        public override async Task<BaseResult<EAMSparePart>> GetAllToListAsync()
        {
            var result = new BaseResult<EAMSparePart>();
            result.List = await GetByCondition(o => o.Active == true)
                .OrderByDescending(o => o.UpdateDate).ToListAsync();
            return result;
        }
        public override async Task<BaseResult<EAMSparePart>> GetBySearchStringToListAsync(BaseParameter<EAMSparePart> BaseParameter)
        {
            var result = new BaseResult<EAMSparePart>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                result.List = await GetByCondition(o => o.Active == true &&
                    ((!string.IsNullOrEmpty(o.Code) && o.Code.Contains(BaseParameter.SearchString)) ||
                    (!string.IsNullOrEmpty(o.Name) && o.Name.Contains(BaseParameter.SearchString)))
                ).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<EAMSparePart>> GetByCompanyID_SearchStringToListAsync(BaseParameter<EAMSparePart> BaseParameter)
        {
            var result = new BaseResult<EAMSparePart>();
            result.List = new List<EAMSparePart>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString) && BaseParameter.CompanyID > 0)
            {
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                result.List = await GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID &&
                    ((!string.IsNullOrEmpty(o.Code) && o.Code.ToLower().Contains(BaseParameter.SearchString.ToLower())) ||
                    (!string.IsNullOrEmpty(o.Name) && o.Name.ToLower().Contains(BaseParameter.SearchString.ToLower())))
                ).OrderByDescending(o => o.UpdateDate).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<EAMSparePart>> GetAllWithBomDemandAsync()
        {
            var result = new BaseResult<EAMSparePart>();
            result.List = await GetByCondition(o => o.Active == true)
                .OrderByDescending(o => o.UpdateDate).ToListAsync();
            var allBomLinks = await _EAMAssetBomRepository.GetByCondition(o => o.Active == true).ToListAsync();
            // Load assets for code/status display
            var assetIds = allBomLinks.Where(o => o.AssetID > 0).Select(o => o.AssetID!.Value).Distinct().ToList();
            var assets = assetIds.Count > 0
                ? await _EAMAssetRepository.GetByCondition(o => assetIds.Contains(o.ID)).ToListAsync()
                : new List<EAMAsset>();
            var assetDict = assets.ToDictionary(a => a.ID);
            foreach (var sparePart in result.List)
            {
                var links = allBomLinks.Where(o => o.SparePartID == sparePart.ID).ToList();
                sparePart.AssetCount = links.Select(o => o.AssetID).Distinct().Count();
                sparePart.TotalDemand = links.Sum(o => o.Quantity ?? 0);
                sparePart.LinkedAssets = links.Select(o =>
                {
                    var asset = assetDict.GetValueOrDefault(o.AssetID ?? 0);
                    return new LinkedAssetInfo
                    {
                        BomId = o.ID,
                        AssetID = o.AssetID ?? 0,
                        AssetName = o.AssetName ?? "",
                        AssetCode = asset?.Code ?? "",
                        AssetStatus = asset?.Status ?? "",
                        Quantity = o.Quantity ?? 0,
                        IsPrimary = o.IsPrimary ?? false
                    };
                }).ToList();
            }
            return result;
        }
        public string GetNextCode(string prefix)
        {
            // Query DB directly for the highest existing code with this prefix
            var maxCode = _EAMSparePartRepository.DbSet()
                .AsNoTracking()
                .Where(o => o.Active == true && o.Code != null && o.Code.StartsWith(prefix))
                .Select(o => o.Code)
                .OrderByDescending(o => o)
                .FirstOrDefault();
            int nextSeq = 1;
            if (!string.IsNullOrEmpty(maxCode) && maxCode.Length > prefix.Length)
            {
                var seqStr = maxCode.Substring(prefix.Length);
                if (int.TryParse(seqStr, out int lastSeq))
                    nextSeq = lastSeq + 1;
            }
            return $"{prefix}{nextSeq:D3}";
        }

        public async Task<BaseResult<EAMSparePart>> CreateLinkedSparePartAsync(BaseParameter<EAMSparePart> parameter, bool isNew)
        {
            var result = new BaseResult<EAMSparePart>();
            try
            {
                // EF Core + MySqlRetryingExecutionStrategy (EnableRetryOnFailure) KHÔNG cho phép
                // tự mở transaction thủ công — phải bọc trong CreateExecutionStrategy().
                var strategy = _erpContext.Database.CreateExecutionStrategy();
                var txResult = await strategy.ExecuteAsync(async () =>
                {
                    var innerResult = new BaseResult<EAMSparePart>();
                    await using var transaction = await _EAMSparePartRepository.BeginTransactionAsync();
                    try
                    {
                        // Sanitize and truncate string fields to prevent XSS and DB overflow
                        const int maxVarchar2000 = 2000;
                        const int maxVarchar500 = 500;
                        const int maxVarchar200 = 200;
                        var stripHtml = (string? s) => string.IsNullOrEmpty(s) ? s : System.Text.RegularExpressions.Regex.Replace(s, "<[^>]*>", string.Empty);

                        if (!string.IsNullOrEmpty(parameter.BaseModel.Name))
                        {
                            var n = stripHtml(parameter.BaseModel.Name);
                            parameter.BaseModel.Name = n.Length > maxVarchar200 ? n.Substring(0, maxVarchar200) : n;
                        }
                        if (!string.IsNullOrEmpty(parameter.BaseModel.Description))
                        {
                            var d = stripHtml(parameter.BaseModel.Description);
                            parameter.BaseModel.Description = d.Length > maxVarchar2000 ? d.Substring(0, maxVarchar2000) : d;
                        }
                        if (!string.IsNullOrEmpty(parameter.BaseModel.Note))
                        {
                            var nt = stripHtml(parameter.BaseModel.Note);
                            parameter.BaseModel.Note = nt.Length > maxVarchar2000 ? nt.Substring(0, maxVarchar2000) : nt;
                        }
                        if (!string.IsNullOrEmpty(parameter.BaseModel.TechnicalSpecs))
                        {
                            var ts = stripHtml(parameter.BaseModel.TechnicalSpecs);
                            parameter.BaseModel.TechnicalSpecs = ts.Length > maxVarchar500 ? ts.Substring(0, maxVarchar500) : ts;
                        }

                        innerResult = await SaveAsync(parameter);
                        // Preserve validation errors from SaveAsync (StatusCode 400)
                        if (innerResult.StatusCode == 400)
                        {
                            await transaction.RollbackAsync();
                            return innerResult;
                        }
                        if (innerResult.BaseModel == null || innerResult.BaseModel.ID <= 0 || innerResult.Count.GetValueOrDefault() <= 0)
                        {
                            await transaction.RollbackAsync();
                            innerResult.StatusCode = 500;
                            innerResult.Message = "Spare part could not be saved.";
                            return innerResult;
                        }

                        if (isNew && (innerResult.BaseModel.CurrentStock ?? 0) > 0)
                        {
                            var movementResult = await _EAMStockMovementService.SaveAsync(
                                new BaseParameter<EAMStockMovement>
                                {
                                    BaseModel = new EAMStockMovement
                                    {
                                        SparePartID = innerResult.BaseModel.ID,
                                        SparePartName = innerResult.BaseModel.Name,
                                        MovementType = "in",
                                        Quantity = innerResult.BaseModel.CurrentStock,
                                        ToLocationID = innerResult.BaseModel.LocationID,
                                        ToLocationName = innerResult.BaseModel.LocationName,
                                        MovementDate = GlobalHelper.InitializationDateTime,
                                        PerformedBy = parameter.BaseModel.CreateUserName ?? "",
                                        Description = "Initial stock on creation"
                                    }
                                });
                            if (movementResult.BaseModel == null || movementResult.BaseModel.ID <= 0
                                || movementResult.Count.GetValueOrDefault() <= 0)
                            {
                                await transaction.RollbackAsync();
                                innerResult.StatusCode = 500;
                                innerResult.Message = "Initial stock movement could not be saved.";
                                return innerResult;
                            }
                        }

                        await transaction.CommitAsync();
                        innerResult.StatusCode = 200;
                        innerResult.Message = isNew ? "Created successfully" : "Updated successfully";
                        return innerResult;
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                });
                result = txResult;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
    }
}
