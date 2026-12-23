namespace Service.Implement
{
    public class WarehouseInputDetailBarcodeQCErrorService : BaseService<WarehouseInputDetailBarcodeQCError, IWarehouseInputDetailBarcodeQCErrorRepository>
    , IWarehouseInputDetailBarcodeQCErrorService
    {
        private readonly IWarehouseInputDetailBarcodeQCErrorRepository _WarehouseInputDetailBarcodeQCErrorRepository;
        private readonly ICategoryQCErrorRepository _CategoryQCErrorRepository;
        private readonly IWarehouseInputDetailBarcodeRepository _WarehouseInputDetailBarcodeRepository;
        public WarehouseInputDetailBarcodeQCErrorService(IWarehouseInputDetailBarcodeQCErrorRepository WarehouseInputDetailBarcodeQCErrorRepository, ICategoryQCErrorRepository categoryQCErrorRepository, IWarehouseInputDetailBarcodeRepository warehouseInputDetailBarcodeRepository) : base(WarehouseInputDetailBarcodeQCErrorRepository)
        {
            _WarehouseInputDetailBarcodeQCErrorRepository = WarehouseInputDetailBarcodeQCErrorRepository;
            _CategoryQCErrorRepository = categoryQCErrorRepository;
            _WarehouseInputDetailBarcodeRepository = warehouseInputDetailBarcodeRepository;
        }
        public override async Task<BaseResult<WarehouseInputDetailBarcodeQCError>> SaveAsync(BaseParameter<WarehouseInputDetailBarcodeQCError> BaseParameter)
        {
            var result = new BaseResult<WarehouseInputDetailBarcodeQCError>();
            InitializationSave(BaseParameter.BaseModel);
            if (BaseParameter.BaseModel.ID > 0)
            {
                result = await UpdateAsync(BaseParameter);
            }
            else
            {
                result = await AddAsync(BaseParameter);
            }
            if (result.BaseModel.ID > 0)
            {
                try
                {
                    BaseParameter.BaseModel = result.BaseModel;
                    await SyncAsync(BaseParameter);
                }
                catch (Exception ex)
                {
                    string mes = ex.Message;
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInputDetailBarcodeQCError>> SyncAsync(BaseParameter<WarehouseInputDetailBarcodeQCError> BaseParameter)
        {
            var result = new BaseResult<WarehouseInputDetailBarcodeQCError>();
            await SyncWarehouseInputDetailBarcodeAsync(BaseParameter);
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInputDetailBarcodeQCError>> SyncWarehouseInputDetailBarcodeAsync(BaseParameter<WarehouseInputDetailBarcodeQCError> BaseParameter)
        {
            var result = new BaseResult<WarehouseInputDetailBarcodeQCError>();
            if (BaseParameter != null)
            {
                if (BaseParameter.BaseModel != null)
                {
                    if (BaseParameter.BaseModel.ID > 0)
                    {
                        if (BaseParameter.BaseModel.WarehouseInputDetailBarcodeID > 0)
                        {
                            if (BaseParameter.BaseModel.Quantity > 0)
                            {
                                var WarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByIDAsync(BaseParameter.BaseModel.WarehouseInputDetailBarcodeID.Value);
                                if (WarehouseInputDetailBarcode.ID > 0)
                                {
                                    result.List = await GetByCondition(o => o.WarehouseInputDetailBarcodeID == WarehouseInputDetailBarcode.ID).ToListAsync();
                                    WarehouseInputDetailBarcode.QuantityIQCNG = result.List.Sum(o => o.Quantity);
                                    WarehouseInputDetailBarcode.Active = true;
                                    WarehouseInputDetailBarcode.IsQC = true;
                                    await _WarehouseInputDetailBarcodeRepository.UpdateAsync(WarehouseInputDetailBarcode);
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInputDetailBarcodeQCError>> GetByWarehouseInputDetailBarcodeIDToListAsync(BaseParameter<WarehouseInputDetailBarcodeQCError> BaseParameter)
        {
            var result = new BaseResult<WarehouseInputDetailBarcodeQCError>();
            if (BaseParameter.ID > 0)
            {



                result.List = await GetByCondition(o => o.WarehouseInputDetailBarcodeID == BaseParameter.ID).OrderBy(o => o.SortOrder).ToListAsync();
                var ListCategoryQCError = await _CategoryQCErrorRepository.GetByCondition(o => o.Active == true && o.Note == "IQC").ToListAsync();
                var ListWarehouseInputDetailBarcodeQCErrorAdd = new List<WarehouseInputDetailBarcodeQCError>();
                foreach (var CategoryQCError in ListCategoryQCError)
                {
                    var WarehouseInputDetailBarcodeQCErrorCheck = result.List.Where(o => o.CategoryQCErrorID == CategoryQCError.ID).FirstOrDefault();
                    if (WarehouseInputDetailBarcodeQCErrorCheck == null)
                    {
                        var WarehouseInputDetailBarcodeQCError = new WarehouseInputDetailBarcodeQCError();
                        WarehouseInputDetailBarcodeQCError.WarehouseInputDetailBarcodeID = BaseParameter.ID;
                        WarehouseInputDetailBarcodeQCError.CategoryQCErrorID = CategoryQCError.ID;
                        WarehouseInputDetailBarcodeQCError.SortOrder = CategoryQCError.SortOrder;
                        WarehouseInputDetailBarcodeQCError.Note = CategoryQCError.Note;
                        WarehouseInputDetailBarcodeQCError.Code = CategoryQCError.Code;
                        WarehouseInputDetailBarcodeQCError.Name = CategoryQCError.Name;
                        WarehouseInputDetailBarcodeQCError.Display = CategoryQCError.Display;
                        WarehouseInputDetailBarcodeQCError.Description = CategoryQCError.Description;
                        ListWarehouseInputDetailBarcodeQCErrorAdd.Add(WarehouseInputDetailBarcodeQCError);
                    }
                }
                if (ListWarehouseInputDetailBarcodeQCErrorAdd.Count > 0)
                {
                    await _WarehouseInputDetailBarcodeQCErrorRepository.AddRangeAsync(ListWarehouseInputDetailBarcodeQCErrorAdd);
                    result.List = await GetByCondition(o => o.WarehouseInputDetailBarcodeID == BaseParameter.ID).OrderBy(o => o.SortOrder).ToListAsync();
                }
                var WarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByIDAsync(BaseParameter.ID);
                if (WarehouseInputDetailBarcode.ID > 0)
                {
                    //WarehouseInputDetailBarcode.QuantityIQCNG = result.List.Sum(o => o.Quantity);
                    //WarehouseInputDetailBarcode.QuantityInventory = WarehouseInputDetailBarcode.Quantity - WarehouseInputDetailBarcode.QuantityOutput - WarehouseInputDetailBarcode.QuantityIQCNG;
                    //await _WarehouseInputDetailBarcodeRepository.UpdateAsync(WarehouseInputDetailBarcode);
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseInputDetailBarcodeQCError>> UpdateRangeByWarehouseInputDetailBarcodeIDToListAsync(BaseParameter<WarehouseInputDetailBarcodeQCError> BaseParameter)
        {
            var result = new BaseResult<WarehouseInputDetailBarcodeQCError>();
            if (BaseParameter.ID > 0 && BaseParameter.List != null && BaseParameter.List.Count > 0)
            {

                var WarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByIDAsync(BaseParameter.ID);
                if (WarehouseInputDetailBarcode.ID > 0)
                {
                    WarehouseInputDetailBarcode.QuantityIQCNG = BaseParameter.List.Sum(o => o.Quantity);
                    if (WarehouseInputDetailBarcode.QuantityIQCNG <= WarehouseInputDetailBarcode.Quantity)
                    {
                        WarehouseInputDetailBarcode.QuantityOutput = WarehouseInputDetailBarcode.QuantityOutput ?? 0;
                        WarehouseInputDetailBarcode.QuantityInventory = WarehouseInputDetailBarcode.Quantity - WarehouseInputDetailBarcode.QuantityOutput - WarehouseInputDetailBarcode.QuantityIQCNG;
                        await _WarehouseInputDetailBarcodeRepository.UpdateAsync(WarehouseInputDetailBarcode);

                        await _WarehouseInputDetailBarcodeQCErrorRepository.UpdateRangeAsync(BaseParameter.List);
                    }
                }
            }
            return result;
        }
    }
}

