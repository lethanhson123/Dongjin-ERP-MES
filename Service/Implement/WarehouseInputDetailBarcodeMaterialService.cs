namespace Service.Implement
{
    public class WarehouseInputDetailBarcodeMaterialService : BaseService<WarehouseInputDetailBarcodeMaterial, IWarehouseInputDetailBarcodeMaterialRepository>
    , IWarehouseInputDetailBarcodeMaterialService
    {
        private readonly IWarehouseInputDetailBarcodeMaterialRepository _WarehouseInputDetailBarcodeMaterialRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IWarehouseInputMaterialService _WarehouseInputMaterialService;
        private readonly ITraceabilityHistoryRepository _TraceabilityHistoryRepository;
        private readonly IWarehouseInputDetailBarcodeRepository _WarehouseInputDetailBarcodeRepository;



        public WarehouseInputDetailBarcodeMaterialService(IWarehouseInputDetailBarcodeMaterialRepository WarehouseInputDetailBarcodeMaterialRepository
            , IWebHostEnvironment webHostEnvironment
            , IWarehouseInputMaterialService WarehouseInputMaterialService
            , ITraceabilityHistoryRepository TraceabilityHistoryRepository
            , IWarehouseInputDetailBarcodeRepository WarehouseInputDetailBarcodeRepository


            ) : base(WarehouseInputDetailBarcodeMaterialRepository)
        {
            _WarehouseInputDetailBarcodeMaterialRepository = WarehouseInputDetailBarcodeMaterialRepository;
            _WebHostEnvironment = webHostEnvironment;
            _WarehouseInputMaterialService = WarehouseInputMaterialService;
            _TraceabilityHistoryRepository = TraceabilityHistoryRepository;
            _WarehouseInputDetailBarcodeRepository = WarehouseInputDetailBarcodeRepository;
        }
        public override void InitializationSave(WarehouseInputDetailBarcodeMaterial model)
        {
            model.Active = model.Active ?? true;
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            if (string.IsNullOrEmpty(model.Barcode))
            {
                if (!string.IsNullOrEmpty(model.Display))
                {
                    var TraceabilityHistory = _TraceabilityHistoryRepository.GetByCondition(o => o.ParentID == model.ORDER_IDX && o.MaterialID == model.MaterialID).FirstOrDefault();
                    if (TraceabilityHistory == null)
                    {
                        TraceabilityHistory = _TraceabilityHistoryRepository.GetByCondition(o => o.ParentID == model.ORDER_IDX && o.MaterialCode == model.MaterialName).FirstOrDefault();
                    }
                    if (TraceabilityHistory != null && TraceabilityHistory.ID > 0)
                    {                       
                        model.Barcode = TraceabilityHistory.Barcode;
                        model.Date = TraceabilityHistory.Date;
                    }                   
                }
            }
            if (!string.IsNullOrEmpty(model.Barcode))
            {
                long? CategoryDepartmentID = 23;
                if (model.CompanyID == 17)
                {
                    CategoryDepartmentID = 188;
                }
                var WarehouseInputDetailBarcode = _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.Barcode == model.Barcode && o.CategoryDepartmentID == CategoryDepartmentID).FirstOrDefault();
                if (WarehouseInputDetailBarcode != null && WarehouseInputDetailBarcode.ID > 0)
                {
                    model.CategoryDepartmentID = WarehouseInputDetailBarcode.CategoryDepartmentID;
                    model.WarehouseInputDetailBarcodeIDMaterial = WarehouseInputDetailBarcode.ID;
                    model.InvoiceInputID = WarehouseInputDetailBarcode.ParentID;
                    model.InvoiceInputName = WarehouseInputDetailBarcode.ParentName;
                }
            }
        }
        public override async Task<BaseResult<WarehouseInputDetailBarcodeMaterial>> SaveAsync(BaseParameter<WarehouseInputDetailBarcodeMaterial> BaseParameter)
        {
            var result = new BaseResult<WarehouseInputDetailBarcodeMaterial>();
            if (BaseParameter.BaseModel != null && BaseParameter.BaseModel.ParentID > 0)
            {
                InitializationSave(BaseParameter.BaseModel);
                var ModelCheck = await GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ParentID && o.WarehouseInputDetailBarcodeID == BaseParameter.BaseModel.WarehouseInputDetailBarcodeID && o.MaterialID01 == BaseParameter.BaseModel.MaterialID01 && o.MaterialID == BaseParameter.BaseModel.MaterialID).FirstOrDefaultAsync();
                SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
                if (BaseParameter.BaseModel.ID > 0)
                {
                    result = await UpdateAsync(BaseParameter);
                }
                else
                {
                    result = await AddAsync(BaseParameter);
                }
                if (result.BaseModel != null && result.BaseModel.ID > 0)
                {
                    try
                    {
                        BaseParameter.BaseModel = result.BaseModel;
                        result = await SyncAsync(BaseParameter);
                    }
                    catch (Exception ex)
                    {
                        string mes = ex.Message;
                    }
                }
            }
            return result;
        }
        public override async Task<BaseResult<WarehouseInputDetailBarcodeMaterial>> RemoveAsync(BaseParameter<WarehouseInputDetailBarcodeMaterial> BaseParameter)
        {
            var result = new BaseResult<WarehouseInputDetailBarcodeMaterial>();
            result.BaseModel = await _WarehouseInputDetailBarcodeMaterialRepository.GetByIDAsync(BaseParameter.ID);
            if (result.BaseModel.ID > 0)
            {
                result.Count = await _WarehouseInputDetailBarcodeMaterialRepository.RemoveAsync(BaseParameter.ID);
                if (result.Count > 0)
                {
                    BaseParameter.BaseModel = result.BaseModel;
                    await SyncAsync(BaseParameter);
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInputDetailBarcodeMaterial>> SyncAsync(BaseParameter<WarehouseInputDetailBarcodeMaterial> BaseParameter)
        {
            var result = new BaseResult<WarehouseInputDetailBarcodeMaterial>();
            await SyncWarehouseInputMaterialAsync(BaseParameter);
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInputDetailBarcodeMaterial>> SyncWarehouseInputMaterialAsync(BaseParameter<WarehouseInputDetailBarcodeMaterial> BaseParameter)
        {
            var result = new BaseResult<WarehouseInputDetailBarcodeMaterial>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.ParentID > 0)
                    {
                        if (BaseParameter.BaseModel.MaterialID > 0)
                        {
                            var ListWarehouseInputDetailBarcodeMaterial = await GetByCondition(o => o.Active == true && o.ParentID == BaseParameter.BaseModel.ParentID && o.MaterialID == BaseParameter.BaseModel.MaterialID).ToListAsync();
                            if (ListWarehouseInputDetailBarcodeMaterial.Count > 0)
                            {
                                var WarehouseInputMaterial = new WarehouseInputMaterial();
                                WarehouseInputMaterial.ParentID = ListWarehouseInputDetailBarcodeMaterial[0].ParentID;
                                WarehouseInputMaterial.ParentName = ListWarehouseInputDetailBarcodeMaterial[0].ParentName;
                                WarehouseInputMaterial.MaterialID = ListWarehouseInputDetailBarcodeMaterial[0].MaterialID;
                                WarehouseInputMaterial.MaterialName = ListWarehouseInputDetailBarcodeMaterial[0].MaterialName;
                                var BaseParameterWarehouseInputMaterial = new BaseParameter<WarehouseInputMaterial>();
                                BaseParameterWarehouseInputMaterial.BaseModel = WarehouseInputMaterial;
                                await _WarehouseInputMaterialService.SaveAsync(BaseParameterWarehouseInputMaterial);
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInputDetailBarcodeMaterial>> GetByWarehouseInputDetailBarcodeIDToListAsync(BaseParameter<WarehouseInputDetailBarcodeMaterial> BaseParameter)
        {
            var result = new BaseResult<WarehouseInputDetailBarcodeMaterial>();
            if (BaseParameter.GeneralID > 0)
            {
                result.List = await GetByCondition(o => o.WarehouseInputDetailBarcodeID == BaseParameter.GeneralID).OrderBy(o => o.MaterialName).ToListAsync();
            }
            return result;
        }
    }
}

