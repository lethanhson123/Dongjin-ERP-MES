namespace Service.Implement
{
    public class MaterialConvertQuantityService : BaseService<MaterialConvertQuantity, IMaterialConvertQuantityRepository>
    , IMaterialConvertQuantityService
    {
        private readonly IMaterialConvertQuantityRepository _MaterialConvertQuantityRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IMaterialRepository _MaterialRepository;
        private readonly IWarehouseInputDetailBarcodeRepository _WarehouseInputDetailBarcodeRepository;
        private readonly IMaterialConvertQuantityBarcodeRepository _MaterialConvertQuantityBarcodeRepository;
        public MaterialConvertQuantityService(IMaterialConvertQuantityRepository MaterialConvertQuantityRepository

            , IWebHostEnvironment webHostEnvironment
            , IMaterialRepository materialRepository
            , IWarehouseInputDetailBarcodeRepository WarehouseInputDetailBarcodeRepository
            , IMaterialConvertQuantityBarcodeRepository MaterialConvertQuantityBarcodeRepository

            ) : base(MaterialConvertQuantityRepository)
        {
            _MaterialConvertQuantityRepository = MaterialConvertQuantityRepository;
            _WebHostEnvironment = webHostEnvironment;

            _MaterialRepository = materialRepository;
            _WarehouseInputDetailBarcodeRepository = WarehouseInputDetailBarcodeRepository;
            _MaterialConvertQuantityBarcodeRepository = MaterialConvertQuantityBarcodeRepository;

        }
        public override void Initialization(MaterialConvertQuantity model)
        {
            BaseInitialization(model);

            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            model.Date = model.Date ?? GlobalHelper.InitializationDateTime;

            var Material = _MaterialRepository.GetByDescription(model.ParentName, model.CompanyID);
            model.ParentID = Material.ID;

            Material = _MaterialRepository.GetByDescription(model.MaterialCode, model.CompanyID);
            model.MaterialID = Material.ID;

            model.Code = model.ParentID + "-" + model.ParentName + "-" + model.Date.Value.ToString("yyyyMMdd");

            model.Quantity = model.Quantity ?? 0;

            var CategoryDepartmentID = 23;
            switch (model.CompanyID)
            {
                case 17:
                    CategoryDepartmentID = 188;
                    break;
            }
            var ListWarehouseInputDetailBarcode = _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.QuantityInventory > 0 && o.CategoryDepartmentID == CategoryDepartmentID && o.MaterialID == model.ParentID).ToList();
            model.QuantityInventory = ListWarehouseInputDetailBarcode.Sum(o => o.QuantityInventory);
        }
        public override async Task<BaseResult<MaterialConvertQuantity>> SaveAsync(BaseParameter<MaterialConvertQuantity> BaseParameter)
        {
            var result = new BaseResult<MaterialConvertQuantity>();
            Initialization(BaseParameter.BaseModel);
            var ModelCheck = await GetByCondition(o => o.CompanyID == BaseParameter.BaseModel.CompanyID && o.Date == BaseParameter.BaseModel.Date && o.ParentID == BaseParameter.BaseModel.ParentID && o.MaterialID == BaseParameter.BaseModel.MaterialID).FirstOrDefaultAsync();
            SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
            if (BaseParameter.BaseModel.ID > 0)
            {
                result = await UpdateAsync(BaseParameter);
            }
            else
            {
                result = await AddAsync(BaseParameter);
            }
            BaseParameter.BaseModel = result.BaseModel;
            await SyncAsync(BaseParameter);
            return result;
        }
        public virtual async Task<BaseResult<MaterialConvertQuantity>> SyncAsync(BaseParameter<MaterialConvertQuantity> BaseParameter)
        {
            var result = new BaseResult<MaterialConvertQuantity>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.CompanyID > 0)
                    {
                        if (BaseParameter.BaseModel.Date != null)
                        {
                            if (BaseParameter.BaseModel.ParentID > 0)
                            {
                                if (BaseParameter.BaseModel.QuantityInventory > 0)
                                {
                                    try
                                    {
                                        var CategoryDepartmentID = 23;
                                        switch (BaseParameter.BaseModel.CompanyID)
                                        {
                                            case 17:
                                                CategoryDepartmentID = 188;
                                                break;
                                        }
                                        var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.QuantityInventory > 0 && o.CategoryDepartmentID == CategoryDepartmentID && o.MaterialID == BaseParameter.BaseModel.ParentID).OrderBy(o => o.DateScan).ToListAsync();
                                        var ListMaterialConvertQuantity = await GetByCondition(o => o.CompanyID == BaseParameter.BaseModel.CompanyID && o.ParentID == BaseParameter.BaseModel.ParentID && o.Date != null && o.Date.Value.Date == BaseParameter.BaseModel.Date.Value.Date).ToListAsync();
                                        var ListMaterialConvertQuantityBarcode = await _MaterialConvertQuantityBarcodeRepository.GetByCodeToListAsync(BaseParameter.BaseModel.Code);
                                        var ListMaterialConvertQuantityBarcodeAdd = new List<MaterialConvertQuantityBarcode>();

                                        foreach (var MaterialConvertQuantity in ListMaterialConvertQuantity)
                                        {
                                            if (MaterialConvertQuantity.MaterialID > 0)
                                            {
                                                if (MaterialConvertQuantity.Quantity > 0)
                                                {
                                                    var Quantity = MaterialConvertQuantity.Quantity;
                                                    foreach (var WarehouseInputDetailBarcode in ListWarehouseInputDetailBarcode)
                                                    {
                                                        if (Quantity > 0)
                                                        {
                                                            var MaterialConvertQuantityBarcode = new MaterialConvertQuantityBarcode();
                                                            MaterialConvertQuantityBarcode.Code = BaseParameter.BaseModel.Code;
                                                            MaterialConvertQuantityBarcode.ParentID = MaterialConvertQuantity.ID;
                                                            MaterialConvertQuantityBarcode.ParentName = MaterialConvertQuantity.ParentName;
                                                            MaterialConvertQuantityBarcode.MaterialID01 = MaterialConvertQuantity.ParentID;
                                                            MaterialConvertQuantityBarcode.MaterialCode01 = MaterialConvertQuantity.ParentName;
                                                            MaterialConvertQuantityBarcode.Quantity01 = MaterialConvertQuantity.QuantityInventory;
                                                            MaterialConvertQuantityBarcode.MaterialID = MaterialConvertQuantity.MaterialID;
                                                            MaterialConvertQuantityBarcode.MaterialCode = MaterialConvertQuantity.MaterialCode;
                                                            MaterialConvertQuantityBarcode.WarehouseInputDetailBarcodeID = WarehouseInputDetailBarcode.ID;
                                                            MaterialConvertQuantityBarcode.Display = WarehouseInputDetailBarcode.Barcode;
                                                            MaterialConvertQuantityBarcode.Quantity = WarehouseInputDetailBarcode.QuantityInventory;
                                                            if (MaterialConvertQuantityBarcode.Quantity >= Quantity)
                                                            {
                                                                MaterialConvertQuantityBarcode.Quantity = Quantity;
                                                            }
                                                            Quantity = Quantity - MaterialConvertQuantityBarcode.Quantity;
                                                            MaterialConvertQuantityBarcode.Barcode = WarehouseInputDetailBarcode.Barcode.Replace(MaterialConvertQuantityBarcode.MaterialCode01, MaterialConvertQuantityBarcode.MaterialCode);
                                                            var MaterialConvertQuantityBarcodeCheck = ListMaterialConvertQuantityBarcode.Where(o => o.Barcode == MaterialConvertQuantityBarcode.Barcode).FirstOrDefault();
                                                            if (MaterialConvertQuantityBarcodeCheck == null)
                                                            {
                                                                ListMaterialConvertQuantityBarcodeAdd.Add(MaterialConvertQuantityBarcode);
                                                                ListMaterialConvertQuantityBarcode.Add(MaterialConvertQuantityBarcode);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            break;
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    string sql = "DELETE FROM MaterialConvertQuantityBarcode WHERE ParentID=" + MaterialConvertQuantity.ID;
                                                    await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);
                                                }
                                            }
                                        }
                                        await _MaterialConvertQuantityBarcodeRepository.AddRangeAsync(ListMaterialConvertQuantityBarcodeAdd);
                                    }
                                    catch (Exception ex)
                                    {
                                        var mes = ex.Message;
                                    }


                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<MaterialConvertQuantity>> SyncToWarehouseInputDetailBarcodeByCodeAsync(BaseParameter<MaterialConvertQuantity> BaseParameter)
        {
            var result = new BaseResult<MaterialConvertQuantity>();
            if (BaseParameter.CompanyID > 0 && !string.IsNullOrEmpty(BaseParameter.Code))
            {
                var CategoryDepartmentID = 23;
                switch (BaseParameter.BaseModel.CompanyID)
                {
                    case 17:
                        CategoryDepartmentID = 188;
                        break;
                }
                var ListMaterialConvertQuantityBarcode = await _MaterialConvertQuantityBarcodeRepository.GetByCodeToListAsync(BaseParameter.BaseModel.Code);
                if (ListMaterialConvertQuantityBarcode.Count > 0)
                {
                    foreach (var MaterialConvertQuantityBarcode in ListMaterialConvertQuantityBarcode)
                    {
                        var WarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.CategoryDepartmentID == CategoryDepartmentID && o.Barcode == MaterialConvertQuantityBarcode.Display).FirstOrDefaultAsync();
                        if (WarehouseInputDetailBarcode != null && WarehouseInputDetailBarcode.ID > 0)
                        {
                            WarehouseInputDetailBarcode.Quantity = WarehouseInputDetailBarcode.Quantity - MaterialConvertQuantityBarcode.Quantity;
                            WarehouseInputDetailBarcode.QuantityInventory = WarehouseInputDetailBarcode.Quantity - WarehouseInputDetailBarcode.QuantityOutput;
                            await _WarehouseInputDetailBarcodeRepository.UpdateAsync(WarehouseInputDetailBarcode);

                            var WarehouseInputDetailBarcodeCheck = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.CategoryDepartmentID == CategoryDepartmentID && o.Barcode == MaterialConvertQuantityBarcode.Barcode).FirstOrDefaultAsync();
                            if (WarehouseInputDetailBarcodeCheck == null)
                            {
                                WarehouseInputDetailBarcode.ID = 0;
                                WarehouseInputDetailBarcode.MaterialID = MaterialConvertQuantityBarcode.MaterialID;
                                WarehouseInputDetailBarcode.MaterialName = MaterialConvertQuantityBarcode.MaterialCode;
                                WarehouseInputDetailBarcode.Barcode = MaterialConvertQuantityBarcode.Barcode;
                                WarehouseInputDetailBarcode.Quantity = MaterialConvertQuantityBarcode.Quantity;
                                WarehouseInputDetailBarcode.QuantityOutput = 0;
                                WarehouseInputDetailBarcode.QuantityInventory = WarehouseInputDetailBarcode.Quantity - WarehouseInputDetailBarcode.QuantityOutput;
                                await _WarehouseInputDetailBarcodeRepository.AddAsync(WarehouseInputDetailBarcode);
                            }
                        }
                    }
                }
            }
            return result;
        }

        public virtual async Task<BaseResult<MaterialConvertQuantity>> GetByCompanyID_Date_EmptyToListAsync(BaseParameter<MaterialConvertQuantity> BaseParameter)
        {
            var result = new BaseResult<MaterialConvertQuantity>();
            result.List = new List<MaterialConvertQuantity>();
            if (BaseParameter.CompanyID > 0)
            {
                BaseParameter.Date = BaseParameter.Date ?? GlobalHelper.InitializationDateTime;
                result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Date != null && o.Date.Value.Date == BaseParameter.Date.Value.Date).ToListAsync();
                var empty = new MaterialConvertQuantity();
                empty.Quantity = 0;
                empty.Date = BaseParameter.Date;
                empty.CompanyID = BaseParameter.CompanyID;
                result.List.Add(empty);
            }
            return result;
        }
    }
}

