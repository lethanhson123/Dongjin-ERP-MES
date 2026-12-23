using Data.Model;
using Microsoft.Extensions.Logging;

namespace Service.Implement
{
    public class EAMAssetRepairService : BaseService<EAMAssetRepair, IEAMAssetRepairRepository>, IEAMAssetRepairService
    {
        private readonly IEAMAssetRepairRepository _EAMAssetRepairRepository;
        private readonly IEAMAssetRepository _EAMAssetRepository;
        private readonly Service.Interface.IEAMAssetService _EAMAssetService;
        private readonly IEAMAssetRepairTimelineService _timelineService;
        private readonly IEAMSparePartRepository _EAMSparePartRepository;
        private readonly IEAMRepairPartService _EAMRepairPartService;
        private readonly IEAMStockMovementService _EAMStockMovementService;
        private readonly ILogger<EAMAssetRepairService> _logger;
        private readonly Context.Context.Context _erpContext;
        public EAMAssetRepairService(
            IEAMAssetRepairRepository EAMAssetRepairRepository,
            IEAMAssetRepository EAMAssetRepository,
            Service.Interface.IEAMAssetService EAMAssetService,
            IEAMAssetRepairTimelineService timelineService,
            IEAMSparePartRepository EAMSparePartRepository,
            IEAMRepairPartService EAMRepairPartService,
            IEAMStockMovementService EAMStockMovementService,
            ILogger<EAMAssetRepairService> logger,
            Context.Context.Context erpContext
        ) : base(EAMAssetRepairRepository)
        {
            _EAMAssetRepairRepository = EAMAssetRepairRepository;
            _EAMAssetRepository = EAMAssetRepository;
            _EAMAssetService = EAMAssetService;
            _timelineService = timelineService;
            _EAMSparePartRepository = EAMSparePartRepository;
            _EAMRepairPartService = EAMRepairPartService;
            _EAMStockMovementService = EAMStockMovementService;
            _logger = logger;
            _erpContext = erpContext;
        }
        public override void InitializationSave(EAMAssetRepair model)
        {
            BaseInitialization(model);
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;

            // Auto-generate Repair Code
            if (string.IsNullOrEmpty(model.Code))
            {
                model.Code = GetNextRepairCode();
            }

            // Map BaseModel fields
            model.Name = model.Name ?? model.AssetName ?? model.Code;
            model.Description = model.Description ?? model.ProblemDescription;
            model.Note = model.Note ?? "";

            // Fill asset info if missing
            if (model.AssetID > 0 && string.IsNullOrEmpty(model.AssetName))
            {
                var Asset = _EAMAssetRepository.GetByID(model.AssetID.Value);
                if (Asset != null && Asset.ID > 0)
                {
                    model.AssetName = Asset.Name;
                    model.SerialNumber = model.SerialNumber ?? Asset.SerialNumber;
                    model.Model = model.Model ?? Asset.Model;
                }
            }

            // Capture asset's current status before repair (before DB insert)
            if (model.ID == 0 && model.AssetID > 0 && string.IsNullOrEmpty(model.PreviousAssetStatus))
            {
                var asset = _EAMAssetRepository.GetByID(model.AssetID.Value);
                if (asset != null && asset.ID > 0)
                {
                    model.PreviousAssetStatus = asset.Status;
                }
            }
        }

        private string GetNextRepairCode()
        {
            var prefix = "REP-";
            var maxCode = _EAMAssetRepairRepository.DbSet()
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
            return $"{prefix}{nextSeq:D4}";
        }
        public override async Task<BaseResult<EAMAssetRepair>> SaveAsync(BaseParameter<EAMAssetRepair> BaseParameter)
        {
            return await SaveInternalAsync(BaseParameter, true);
        }

        private async Task<BaseResult<EAMAssetRepair>> SaveInternalAsync(
            BaseParameter<EAMAssetRepair>? BaseParameter,
            bool manageCreateWorkflow)
        {
            var result = new BaseResult<EAMAssetRepair>();
            if (BaseParameter == null || BaseParameter.BaseModel == null)
            {
                result.StatusCode = 400;
                result.Message = "Invalid repair request.";
                return result;
            }
            if (BaseParameter != null && BaseParameter.BaseModel != null)
            {
                // Capture BEFORE save — AddAsync sets ID on the model via EF Core
                var isNewRepair = BaseParameter.BaseModel.ID == 0;
                Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? workflowTransaction = null;

                // FIX (edge case): a repair request must identify an asset and describe the problem.
                // Previously an empty payload (AssetID 0/null) skipped every guard below and
                // created a blank repair row.
                if (isNewRepair)
                {
                    if (!BaseParameter.BaseModel.AssetID.HasValue || BaseParameter.BaseModel.AssetID.Value <= 0)
                    {
                        result.StatusCode = 400;
                        result.Message = "Validation failed: an asset is required.";
                        return result;
                    }
                    if (string.IsNullOrWhiteSpace(BaseParameter.BaseModel.ProblemDescription))
                    {
                        result.StatusCode = 400;
                        result.Message = "Validation failed: a problem description is required.";
                        return result;
                    }
                }

                // Validate: asset already in repair → reject new repair
                if (isNewRepair && BaseParameter.BaseModel.AssetID > 0)
                {
                    var asset = await _EAMAssetRepository.GetByIDAsync(BaseParameter.BaseModel.AssetID.Value);
                    if (asset == null || asset.ID <= 0)
                    {
                        result.StatusCode = 404;
                        result.Message = "Asset was not found.";
                        return result;
                    }
                    if (string.Equals(asset.Status, "in_repair", StringComparison.OrdinalIgnoreCase))
                    {
                        result.StatusCode = 409;
                        result.Message = "REPAIR.ASSET_ALREADY_IN_REPAIR";
                        return result;
                    }
                }

                // Validate RequestedBy/AssignedTo are valid employee codes
                if (!string.IsNullOrWhiteSpace(BaseParameter.BaseModel.RequestedBy))
                {
                    var requestedByEmp = _EAMAssetRepository.DbSet().AsNoTracking()
                        .Any(e => e.Active == true && e.Code == BaseParameter.BaseModel.RequestedBy);
                    if (!requestedByEmp)
                    {
                        result.StatusCode = 400;
                        result.Message = $"REPAIR.REQUESTER_NOT_FOUND|{BaseParameter.BaseModel.RequestedBy}";
                        return result;
                    }
                }
                if (!string.IsNullOrWhiteSpace(BaseParameter.BaseModel.AssignedTo))
                {
                    var assignedToEmp = _EAMAssetRepository.DbSet().AsNoTracking()
                        .Any(e => e.Active == true && e.Code == BaseParameter.BaseModel.AssignedTo);
                    if (!assignedToEmp)
                    {
                        result.StatusCode = 400;
                        result.Message = $"REPAIR.ASSIGNEE_NOT_FOUND|{BaseParameter.BaseModel.AssignedTo}";
                        return result;
                    }
                }

                // EF Core + MySqlRetryingExecutionStrategy (EnableRetryOnFailure) KHÔNG cho phép
                // tự mở transaction thủ công — phải bọc trong CreateExecutionStrategy().
                var strategy = _erpContext.Database.CreateExecutionStrategy();
                await strategy.ExecuteAsync(async () =>
                {
                workflowTransaction = null; // reset per retry attempt
                try
                {
                    if (isNewRepair && manageCreateWorkflow)
                        workflowTransaction = await _EAMAssetRepairRepository.BeginTransactionAsync();

                    InitializationSave(BaseParameter.BaseModel);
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

                // After saving new repair → update asset status to "in_repair"
                if (!IsSaved(result))
                {
                    if (workflowTransaction != null)
                        await workflowTransaction.RollbackAsync();
                    if (result.StatusCode.GetValueOrDefault(200) == 200)
                        result.StatusCode = 500;
                    result.Message ??= "Repair could not be saved.";
                    return result;
                }

                // FIX (R6-1): a newly created repair must land in a completable state.
                // Previously the repair's own RepairStatus was left as whatever the caller sent
                // (the UI sends 'open') while only the ASSET was switched to in_repair. Because
                // Complete/Fail only accept in_repair/waiting_parts/waiting_vendor, every repair
                // that did not pass through the manual UI status-advance chain was stuck at 'open'
                // and could never be completed or failed (proved: Complete returned
                // 409 "Repair cannot be completed from status 'open'.").
                // On create we now force the repair itself into 'in_repair' so the workflow is
                // always reachable, regardless of the incoming payload.
                if (isNewRepair && result.BaseModel != null && result.BaseModel.ID > 0
                    && result.BaseModel.AssetID > 0)
                {
                    var createdStatus = NormalizeRepairStatus(result.BaseModel.RepairStatus);
                    if (createdStatus is "open" or "received")
                    {
                        result.BaseModel.RepairStatus = "in_repair";
                        var statusPersist = await _EAMAssetRepairRepository.UpdateAsync(result.BaseModel);
                        if (statusPersist <= 0)
                            throw new InvalidOperationException("Repair status could not be persisted.");
                    }
                }

                if (isNewRepair
                    && result.BaseModel != null && result.BaseModel.ID > 0
                    && BaseParameter.BaseModel.AssetID > 0)
                {
                    var assetParam = new BaseParameter<EAMAsset> { ID = BaseParameter.BaseModel.AssetID.Value };
                    var assetResult = await _EAMAssetService.GetByIDAsync(assetParam);
                    if (assetResult.BaseModel == null || assetResult.BaseModel.ID <= 0)
                        throw new InvalidOperationException("Asset was not found.");

                    assetResult.BaseModel.Status = "in_repair";
                    var assetUpdateResult = await _EAMAssetService.UpdateAsync(
                        new BaseParameter<EAMAsset> { BaseModel = assetResult.BaseModel });
                    // FIX (R6-2): BaseService.UpdateAsync never sets StatusCode and
                    // BaseRepository.UpdateAsync swallows write failures, so IsSaved() could pass
                    // on a no-op write. Require an actual affected row before accepting the update.
                    if (assetUpdateResult.StatusCode.GetValueOrDefault(200) != 200
                        || assetUpdateResult.Count.GetValueOrDefault() <= 0)
                        throw new InvalidOperationException("Asset status could not be updated.");
                }

                // Insert first timeline entry when creating new repair
                if (isNewRepair && result.BaseModel != null && result.BaseModel.ID > 0)
                {
                    var timelineBp = new BaseParameter<EAMAssetRepairTimeline>
                    {
                        BaseModel = new EAMAssetRepairTimeline
                        {
                            RepairID = result.BaseModel.ID,
                            Step = result.BaseModel.RepairStatus ?? "in_repair",
                            Date = DateTime.Now,
                            ByUser = BaseParameter.BaseModel.RequestedBy ?? "",
                            Note = "Phiếu sửa chữa được tạo"
                        }
                    };
                    var timelineResult = await _timelineService.SaveAsync(timelineBp);
                    if (timelineResult.StatusCode.GetValueOrDefault(200) != 200
                        || timelineResult.Count.GetValueOrDefault() <= 0)
                        throw new InvalidOperationException("Repair timeline could not be saved.");
                }
                if (workflowTransaction != null)
                    await workflowTransaction.CommitAsync();
                    return result;
                }
                catch (Exception ex)
                {
                    if (workflowTransaction != null)
                        await workflowTransaction.RollbackAsync();
                    result.StatusCode = 500;
                    result.Message = "An internal error occurred while saving the repair.";
                    _logger.LogError(ex, "EAMAssetRepairService.SaveInternalAsync failed for RepairID={RepairID}", BaseParameter?.BaseModel?.ID);
                    return result;
                }
                finally
                {
                    if (workflowTransaction != null)
                        await workflowTransaction.DisposeAsync();
                }
                });
            }
            return result;
        }
        public override async Task<BaseResult<EAMAssetRepair>> GetBySearchStringToListAsync(BaseParameter<EAMAssetRepair> BaseParameter)
        {
            var result = new BaseResult<EAMAssetRepair>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                result.List = await GetByCondition(o =>
                    (!string.IsNullOrEmpty(o.AssetName) && o.AssetName.Contains(BaseParameter.SearchString)) ||
                    (!string.IsNullOrEmpty(o.SerialNumber) && o.SerialNumber.Contains(BaseParameter.SearchString)) ||
                    (!string.IsNullOrEmpty(o.ProblemDescription) && o.ProblemDescription.Contains(BaseParameter.SearchString))
                ).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<EAMAssetRepair>> GetByCompanyID_SearchStringToListAsync(BaseParameter<EAMAssetRepair> BaseParameter)
        {
            var result = new BaseResult<EAMAssetRepair>();
            result.List = new List<EAMAssetRepair>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString) && BaseParameter.CompanyID > 0)
            {
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID &&
                    ((!string.IsNullOrEmpty(o.AssetName) && o.AssetName.ToLower().Contains(BaseParameter.SearchString.ToLower())) ||
                    (!string.IsNullOrEmpty(o.RepairStatus) && o.RepairStatus.ToLower().Contains(BaseParameter.SearchString.ToLower())))
                ).OrderByDescending(o => o.RequestDate).ToListAsync();
            }
            return result;
        }

        private static bool IsSaved(BaseResult<EAMAssetRepair> saveResult)
        {
            return saveResult.StatusCode.GetValueOrDefault(200) == 200
                && saveResult.BaseModel != null
                && saveResult.BaseModel.ID > 0
                && saveResult.Count.GetValueOrDefault() > 0;
        }

        private static bool IsSaved(BaseResult<EAMAsset> saveResult)
        {
            return saveResult.StatusCode.GetValueOrDefault(200) == 200
                && saveResult.BaseModel != null
                && saveResult.BaseModel.ID > 0
                && saveResult.Count.GetValueOrDefault() > 0;
        }

        private static BaseResult<EAMAssetRepair> CopyFailure(
            BaseResult<EAMAssetRepair> result,
            int? statusCode,
            string? message,
            string fallback)
        {
            result.StatusCode = statusCode.GetValueOrDefault(500);
            result.Message = string.IsNullOrWhiteSpace(message) ? fallback : message;
            return result;
        }

        private async Task AddTimelineAsync(long repairId, string step, string? byUser, string note)
        {
            var timelineResult = await _timelineService.SaveAsync(
                new BaseParameter<EAMAssetRepairTimeline>
                {
                    BaseModel = new EAMAssetRepairTimeline
                    {
                        RepairID = repairId,
                        Step = step,
                        Date = DateTime.Now,
                        ByUser = byUser ?? "",
                        Note = note
                    }
                });

            if (timelineResult.StatusCode.GetValueOrDefault(200) != 200
                || timelineResult.Count.GetValueOrDefault() <= 0)
            {
                throw new InvalidOperationException("Repair timeline could not be saved.");
            }
        }

        private async Task RestoreAssetAsync(EAMAssetRepair repair, string status)
        {
            await SetAssetStatusAsync(repair, status);
        }

        private async Task SetAssetStatusAsync(EAMAssetRepair repair, string status)
        {
            if (!repair.AssetID.HasValue || repair.AssetID.Value <= 0)
                return;

            var assetResult = await _EAMAssetService.GetByIDAsync(
                new BaseParameter<EAMAsset> { ID = repair.AssetID.Value });
            if (assetResult.BaseModel == null || assetResult.BaseModel.ID <= 0)
                throw new InvalidOperationException("Asset was not found.");

            assetResult.BaseModel.Status = status;
            var updateResult = await _EAMAssetService.UpdateAsync(
                new BaseParameter<EAMAsset> { BaseModel = assetResult.BaseModel });
            if (updateResult.StatusCode.GetValueOrDefault(200) != 200
                || updateResult.Count.GetValueOrDefault() <= 0)
            {
                throw new InvalidOperationException("Asset status could not be updated.");
            }
        }

        private async Task<List<string>> ProcessRepairPartsAsync(long repairId, EAMAssetRepair repair, List<RepairPartDto>? parts, string context)
        {
            var failedParts = new List<string>();
            if (parts == null || parts.Count == 0)
                return failedParts;

            var preparedParts = new List<(RepairPartDto Part, EAMSparePart SparePart, decimal UnitCost)>();
            foreach (var part in parts)
            {
                if (part.SparePartId <= 0 && part.Quantity <= 0)
                    continue;
                if (part.SparePartId <= 0 || part.Quantity <= 0)
                {
                    failedParts.Add("A spare part must have a positive quantity.");
                    continue;
                }

                var sparePartResult = await _EAMSparePartRepository.GetByIDAsync(part.SparePartId);
                if (sparePartResult == null || sparePartResult.ID <= 0)
                {
                    failedParts.Add($"SparePartID={part.SparePartId} was not found.");
                    continue;
                }

                var currentStock = sparePartResult.CurrentStock ?? 0;
                if (currentStock < part.Quantity)
                {
                    failedParts.Add($"{sparePartResult.Name} (required {part.Quantity}, available {currentStock})");
                    continue;
                }

                var unitCost = part.UnitCost > 0 ? part.UnitCost : sparePartResult.UnitPrice ?? 0;
                preparedParts.Add((part, sparePartResult, unitCost));
            }

            if (failedParts.Count > 0)
                return failedParts;

            var deductedParts = new List<(long SparePartId, decimal Quantity)>();
            try
            {
                foreach (var prepared in preparedParts)
                {
                    var rowsAffected = await _EAMSparePartRepository.DeductStockAsync(prepared.SparePart.ID, prepared.Part.Quantity);
                    if (rowsAffected == 0)
                    {
                        failedParts.Add($"{prepared.SparePart.Name} (stock changed during processing)");
                        break;
                    }
                    deductedParts.Add((prepared.SparePart.ID, prepared.Part.Quantity));

                    var repairPartResult = await _EAMRepairPartService.SaveAsync(
                        new BaseParameter<EAMRepairPart>
                        {
                            BaseModel = new EAMRepairPart
                            {
                                RepairID = repairId,
                                SparePartID = prepared.Part.SparePartId,
                                SparePartName = prepared.Part.SparePartName ?? prepared.SparePart.Name,
                                Quantity = prepared.Part.Quantity,
                                UnitCost = prepared.UnitCost
                            }
                        });
                    if (repairPartResult.StatusCode.GetValueOrDefault(200) != 200
                        || repairPartResult.Count.GetValueOrDefault() <= 0)
                    {
                        failedParts.Add($"{prepared.SparePart.Name} (repair part could not be saved)");
                        break;
                    }

                    var movementResult = await _EAMStockMovementService.SaveAsync(
                        new BaseParameter<EAMStockMovement>
                        {
                            BaseModel = new EAMStockMovement
                            {
                                SparePartID = prepared.Part.SparePartId,
                                SparePartName = prepared.SparePart.Name,
                                MovementType = "out",
                                Quantity = prepared.Part.Quantity,
                                RepairID = repairId,
                                AssetID = repair.AssetID,
                                AssetName = repair.AssetName,
                                PerformedBy = repair.AssignedTo,
                                MovementDate = DateTime.Now,
                                Description = $"Spare part issued for repair {repairId} ({context})"
                            }
                        });
                    if (movementResult.StatusCode.GetValueOrDefault(200) != 200
                        || movementResult.Count.GetValueOrDefault() <= 0)
                    {
                        failedParts.Add($"{prepared.SparePart.Name} (stock movement could not be saved)");
                        break;
                    }
                }

                // Rollback stock for all deducted parts if any operation failed
                if (failedParts.Count > 0 && deductedParts.Count > 0)
                {
                    foreach (var deducted in deductedParts)
                    {
                        try { await _EAMSparePartRepository.AddStockAsync(deducted.SparePartId, (int)deducted.Quantity); }
                        catch { /* best-effort rollback */ }
                    }
                }
            }
            catch (Exception ex)
            {
                // Rollback stock on unexpected exception
                foreach (var deducted in deductedParts)
                {
                    try { await _EAMSparePartRepository.AddStockAsync(deducted.SparePartId, (int)deducted.Quantity); }
                    catch { /* best-effort rollback */ }
                }
                failedParts.Add("An internal error occurred while processing repair parts.");
                _logger.LogError(ex, "ProcessRepairPartsAsync failed for RepairID={RepairID}", repairId);
            }

            return failedParts;
        }

        private async Task<BaseResult<EAMAssetRepair>?> ValidateTerminalTransitionAsync(
            BaseParameter<EAMAssetRepair>? parameter,
            params string[] allowedStatuses)
        {
            var failure = new BaseResult<EAMAssetRepair>();
            if (parameter?.BaseModel == null || parameter.BaseModel.ID <= 0)
            {
                failure.StatusCode = 400;
                failure.Message = "A valid repair is required.";
                return failure;
            }

            var current = await _EAMAssetRepairRepository.GetByIDAsync(parameter.BaseModel.ID);
            if (current == null || current.ID <= 0)
            {
                failure.StatusCode = 404;
                failure.Message = "Repair was not found.";
                return failure;
            }

            var currentStatus = NormalizeRepairStatus(current.RepairStatus);
            if (IsTerminalRepairStatus(currentStatus))
            {
                failure.StatusCode = 409;
                failure.Message = "This repair has already reached a final status.";
                return failure;
            }

            if (allowedStatuses.Length > 0 && !allowedStatuses.Contains(currentStatus, StringComparer.OrdinalIgnoreCase))
            {
                failure.StatusCode = 409;
                failure.Message = $"Repair cannot be completed from status '{current.RepairStatus ?? "unknown"}'.";
                return failure;
            }

            // The persisted repair is the source of truth for the asset being changed.
            parameter.BaseModel.AssetID = current.AssetID;
            parameter.BaseModel.AssetName ??= current.AssetName;
            parameter.BaseModel.PreviousAssetStatus ??= current.PreviousAssetStatus;
            return null;
        }

        private static string NormalizeRepairStatus(string? status)
        {
            var normalized = (status ?? "open").Trim().ToLowerInvariant().Replace(" ", "_");
            return string.IsNullOrEmpty(normalized) ? "open" : normalized;
        }

        private static bool IsTerminalRepairStatus(string status)
        {
            return status is "completed" or "cannot_repair" or "cancelled" or "proposed_disposal";
        }

        public async Task<BaseResult<EAMAssetRepair>> CompleteRepairAsync(BaseParameter<EAMAssetRepair> parameter, List<RepairPartDto>? repairParts)
        {
            var result = new BaseResult<EAMAssetRepair>();
            var transitionFailure = await ValidateTerminalTransitionAsync(
                parameter,
                "in_repair",
                "waiting_parts",
                "waiting_vendor");
            if (transitionFailure != null)
                return transitionFailure;

            parameter.BaseModel.RepairStatus = "completed";
            parameter.BaseModel.CompletedDate ??= GlobalHelper.InitializationDateTime;
            parameter.BaseModel.TotalRepairCost =
                (parameter.BaseModel.PartsCost ?? 0) +
                (parameter.BaseModel.LaborCost ?? 0) +
                (parameter.BaseModel.VendorCost ?? 0);

            // EF Core + MySqlRetryingExecutionStrategy (EnableRetryOnFailure) KHÔNG cho phép
            // tự mở transaction thủ công — phải bọc trong CreateExecutionStrategy().
            var strategy = _erpContext.Database.CreateExecutionStrategy();
            var txResult = await strategy.ExecuteAsync(async () =>
            {
                var innerResult = new BaseResult<EAMAssetRepair>();
                await using var transaction = await _EAMAssetRepairRepository.BeginTransactionAsync();
                try
                {
                    var saveResult = await SaveInternalAsync(parameter, false);
                    if (!IsSaved(saveResult))
                    {
                        await transaction.RollbackAsync();
                        return CopyFailure(innerResult, saveResult.StatusCode, saveResult.Message, "Repair could not be saved.");
                    }

                    var failedParts = await ProcessRepairPartsAsync(saveResult.BaseModel!.ID, parameter.BaseModel, repairParts, "complete");
                    if (failedParts.Count > 0)
                    {
                        await transaction.RollbackAsync();
                        innerResult.StatusCode = 400;
                        innerResult.Message = "Repair cannot be completed because spare parts were not processed:\n" + string.Join("\n", failedParts);
                        return innerResult;
                    }

                    await AddTimelineAsync(saveResult.BaseModel.ID, "completed", parameter.BaseModel.AssignedTo, "Repair completed");
                    await RestoreAssetAsync(parameter.BaseModel, parameter.BaseModel.PreviousAssetStatus ?? "in_use");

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
                    innerResult.Message = "An internal error occurred while completing the repair.";
                    _logger.LogError(ex, "EAMAssetRepairService.CompleteRepairAsync failed for RepairID={RepairID}", parameter?.BaseModel?.ID);
                    return innerResult;
                }
            });
            result = txResult;
            return result;
        }

        public async Task<BaseResult<EAMAssetRepair>> FailRepairAsync(BaseParameter<EAMAssetRepair> parameter, List<RepairPartDto>? repairParts)
        {
            var result = new BaseResult<EAMAssetRepair>();
            var transitionFailure = await ValidateTerminalTransitionAsync(
                parameter,
                "in_repair",
                "waiting_parts",
                "waiting_vendor");
            if (transitionFailure != null)
                return transitionFailure;

            // Use DB value (from ValidateTerminalTransitionAsync) instead of input to prevent state manipulation
            var currentRepair = await _EAMAssetRepairRepository.GetByIDAsync(parameter.BaseModel.ID);
            var isProposedDisposal = string.Equals(
                currentRepair?.RepairStatus,
                "proposed_disposal",
                StringComparison.OrdinalIgnoreCase);
            parameter.BaseModel.RepairStatus = isProposedDisposal ? "proposed_disposal" : "cannot_repair";
            parameter.BaseModel.CompletedDate ??= GlobalHelper.InitializationDateTime;
            parameter.BaseModel.TotalRepairCost =
                (parameter.BaseModel.PartsCost ?? 0) +
                (parameter.BaseModel.LaborCost ?? 0) +
                (parameter.BaseModel.VendorCost ?? 0);

            // EF Core + MySqlRetryingExecutionStrategy (EnableRetryOnFailure) KHÔNG cho phép
            // tự mở transaction thủ công — phải bọc trong CreateExecutionStrategy().
            var strategy = _erpContext.Database.CreateExecutionStrategy();
            var txResult = await strategy.ExecuteAsync(async () =>
            {
                var innerResult = new BaseResult<EAMAssetRepair>();
                await using var transaction = await _EAMAssetRepairRepository.BeginTransactionAsync();
                try
                {
                    var saveResult = await SaveInternalAsync(parameter, false);
                    if (!IsSaved(saveResult))
                    {
                        await transaction.RollbackAsync();
                        return CopyFailure(innerResult, saveResult.StatusCode, saveResult.Message, "Repair could not be saved.");
                    }

                    var failedParts = await ProcessRepairPartsAsync(saveResult.BaseModel!.ID, parameter.BaseModel, repairParts, "fail");
                    if (failedParts.Count > 0)
                    {
                        await transaction.RollbackAsync();
                        innerResult.StatusCode = 400;
                        innerResult.Message = "Repair cannot be recorded because spare parts were not processed:\n" + string.Join("\n", failedParts);
                        return innerResult;
                    }

                    var finalStatus = isProposedDisposal ? "proposed_disposal" : "cannot_repair";
                    var finalNote = isProposedDisposal ? "Disposal proposed" : "Repair failed";
                    await AddTimelineAsync(saveResult.BaseModel.ID, finalStatus, parameter.BaseModel.AssignedTo, finalNote);
                    await SetAssetStatusAsync(parameter.BaseModel, isProposedDisposal ? "proposed_disposal" : "out_of_service");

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
                    innerResult.Message = "An internal error occurred while recording the repair failure.";
                    _logger.LogError(ex, "EAMAssetRepairService.FailRepairAsync failed for RepairID={RepairID}", parameter?.BaseModel?.ID);
                    return innerResult;
                }
            });
            result = txResult;
            return result;
        }

        public async Task<BaseResult<EAMAssetRepair>> CancelRepairAsync(BaseParameter<EAMAssetRepair> parameter)
        {
            var result = new BaseResult<EAMAssetRepair>();
            var transitionFailure = await ValidateTerminalTransitionAsync(
                parameter,
                "open",
                "received",
                "in_repair",
                "waiting_parts",
                "waiting_vendor");
            if (transitionFailure != null)
                return transitionFailure;

            parameter.BaseModel.RepairStatus = "cancelled";
            parameter.BaseModel.CompletedDate ??= GlobalHelper.InitializationDateTime;

            // EF Core + MySqlRetryingExecutionStrategy (EnableRetryOnFailure) KHÔNG cho phép
            // tự mở transaction thủ công — phải bọc trong CreateExecutionStrategy().
            var strategy = _erpContext.Database.CreateExecutionStrategy();
            var txResult = await strategy.ExecuteAsync(async () =>
            {
                var innerResult = new BaseResult<EAMAssetRepair>();
                await using var transaction = await _EAMAssetRepairRepository.BeginTransactionAsync();
                try
                {
                    var saveResult = await SaveInternalAsync(parameter, false);
                    if (!IsSaved(saveResult))
                    {
                        await transaction.RollbackAsync();
                        return CopyFailure(innerResult, saveResult.StatusCode, saveResult.Message, "Repair could not be cancelled.");
                    }

                    await AddTimelineAsync(saveResult.BaseModel!.ID, "cancelled", parameter.BaseModel.AssignedTo, "Repair cancelled");
                    await RestoreAssetAsync(parameter.BaseModel, parameter.BaseModel.PreviousAssetStatus ?? "in_use");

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
                    innerResult.Message = "An internal error occurred while cancelling the repair.";
                    _logger.LogError(ex, "EAMAssetRepairService.CancelRepairAsync failed for RepairID={RepairID}", parameter?.BaseModel?.ID);
                    return innerResult;
                }
            });
            result = txResult;
            return result;
        }
    }
}
