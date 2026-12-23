namespace Service.Implement
{
    public class InventoryService : BaseService<Inventory, IInventoryRepository>
    , IInventoryService
    {
        private readonly IInventoryRepository _InventoryRepository;
        private readonly IInventoryDetailBarcodeService _InventoryDetailBarcodeService;
        private readonly IInventoryDetailBarcodeRepository _InventoryDetailBarcodeRepository;
        private readonly ICategoryDepartmentRepository _CategoryDepartmentRepository;
        private readonly IWarehouseInputRepository _WarehouseInputRepository;
        private readonly IWarehouseInputDetailBarcodeRepository _WarehouseInputDetailBarcodeRepository;
        private readonly IMembershipDepartmentRepository _MembershipDepartmentRepository;
        public InventoryService(IInventoryRepository InventoryRepository
            , IInventoryDetailBarcodeService InventoryDetailBarcodeService
            , IInventoryDetailBarcodeRepository InventoryDetailBarcodeRepository
            , ICategoryDepartmentRepository CategoryDepartmentRepository
            , IWarehouseInputRepository warehouseInputRepository
            , IWarehouseInputDetailBarcodeRepository warehouseInputDetailBarcodeRepository
            , IMembershipDepartmentRepository MembershipDepartmentRepository

            ) : base(InventoryRepository)
        {
            _InventoryRepository = InventoryRepository;
            _InventoryDetailBarcodeService = InventoryDetailBarcodeService;
            _InventoryDetailBarcodeRepository = InventoryDetailBarcodeRepository;
            _CategoryDepartmentRepository = CategoryDepartmentRepository;
            _WarehouseInputRepository = warehouseInputRepository;
            _WarehouseInputDetailBarcodeRepository = warehouseInputDetailBarcodeRepository;
            _MembershipDepartmentRepository = MembershipDepartmentRepository;
        }
        public override void InitializationSave(Inventory model)
        {
            BaseInitialization(model);

            model.Date = model.Date ?? GlobalHelper.InitializationDateTime;
            model.Code = model.Code ?? model.Date.Value.ToString("yyyyMMddhhmmss");
            if (model.SupplierID > 0)
            {
                var CategoryDepartment = _CategoryDepartmentRepository.GetByID(model.SupplierID.Value);
                model.SupplierName = CategoryDepartment.Name;
            }

        }
        public override async Task<BaseResult<Inventory>> SaveAsync(BaseParameter<Inventory> BaseParameter)
        {
            var result = new BaseResult<Inventory>();
            InitializationSave(BaseParameter.BaseModel);
            var ModelCheck = await GetByCondition(o => o.Active == true && o.Code == BaseParameter.BaseModel.Code && o.CompanyID == BaseParameter.BaseModel.CompanyID && o.SupplierID == BaseParameter.BaseModel.SupplierID).FirstOrDefaultAsync();
            SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);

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
        public virtual async Task<BaseResult<Inventory>> SyncAsync(BaseParameter<Inventory> BaseParameter)
        {
            var result = new BaseResult<Inventory>();
            await SyncWarehouseInputDetailBarcodeAsync(BaseParameter);
            return result;
        }

        public virtual async Task<BaseResult<Inventory>> SyncWarehouseInputDetailBarcodeAsync(BaseParameter<Inventory> BaseParameter)
        {
            var result = new BaseResult<Inventory>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.Active == true)
                    {
                        if (BaseParameter.BaseModel.IsSync == true)
                        {
                            if (BaseParameter.BaseModel.IsComplete != true)
                            {
                                if (BaseParameter.BaseModel.CompanyID > 0)
                                {
                                    if (BaseParameter.BaseModel.SupplierID > 0)
                                    {
                                        var ListInventoryDetailBarcodeUpdate = new List<InventoryDetailBarcode>();
                                        var ListInventoryDetailBarcodeAdd = new List<InventoryDetailBarcode>();
                                        string MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.BaseModel.CompanyID.Value);
                                        string sql = GlobalHelper.InitializationString;
                                        DataSet ds = new DataSet();
                                        var ListInventoryDetailBarcode = await _InventoryDetailBarcodeService.GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ID).ToListAsync();
                                        switch (BaseParameter.BaseModel.SupplierID)
                                        {
                                            case 108:
                                            case 199:
                                                sql = "SELECT * FROM tdpdmtim where VLID_DSCN_YN='N' AND YEAR(VLID_DTM)=2026";
                                                List<tdpdmtim> Listtdpdmtim = new List<tdpdmtim>();
                                                ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                                                for (int i = 0; i < ds.Tables.Count; i++)
                                                {
                                                    DataTable dt = ds.Tables[i];
                                                    Listtdpdmtim.AddRange(SQLHelper.ToList<tdpdmtim>(dt));
                                                }
                                                var ListtrackmtimVLID_PART_IDX = Listtdpdmtim.Select(o => o.VLID_PART_IDX).Distinct().ToList();
                                                var ListVLID_PART_IDX = string.Join(",", ListtrackmtimVLID_PART_IDX);
                                                sql = " SELECT * FROM tspart where PART_IDX IN (" + ListVLID_PART_IDX + ")";
                                                List<tspart> Listtspart = new List<tspart>();
                                                ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                                                for (int i = 0; i < ds.Tables.Count; i++)
                                                {
                                                    DataTable dt = ds.Tables[i];
                                                    Listtspart.AddRange(SQLHelper.ToList<tspart>(dt));
                                                }
                                                foreach (var tdpdmtim in Listtdpdmtim)
                                                {
                                                    var InventoryDetailBarcode = ListInventoryDetailBarcode.Where(o => o.Barcode == tdpdmtim.VLID_BARCODE).FirstOrDefault();
                                                    if (InventoryDetailBarcode == null)
                                                    {
                                                        InventoryDetailBarcode = new InventoryDetailBarcode();
                                                    }
                                                    InventoryDetailBarcode.MESID = tdpdmtim.PDMTIN_IDX;
                                                    InventoryDetailBarcode.ParentID = BaseParameter.BaseModel.ID;
                                                    InventoryDetailBarcode.ParentName = BaseParameter.BaseModel.Code;
                                                    InventoryDetailBarcode.CompanyID = BaseParameter.BaseModel.CompanyID;
                                                    InventoryDetailBarcode.CompanyName = BaseParameter.BaseModel.CompanyName;
                                                    InventoryDetailBarcode.Active = false;
                                                    InventoryDetailBarcode.MaterialID = 0;
                                                    InventoryDetailBarcode.MaterialName = GlobalHelper.InitializationString;
                                                    InventoryDetailBarcode.CategoryLocationName = GlobalHelper.InitializationString;
                                                    InventoryDetailBarcode.ProductName = GlobalHelper.InitializationString;
                                                    InventoryDetailBarcode.FileName = GlobalHelper.InitializationString;
                                                    InventoryDetailBarcode.Barcode = tdpdmtim.VLID_BARCODE;
                                                    InventoryDetailBarcode.Description = tdpdmtim.VLID_GRP;
                                                    var tspart = Listtspart.Where(o => o.PART_IDX == tdpdmtim.VLID_PART_IDX).FirstOrDefault();
                                                    if (tspart != null)
                                                    {
                                                        InventoryDetailBarcode.MaterialID = tspart.PART_IDX;
                                                        InventoryDetailBarcode.MaterialName = tspart.PART_NO;
                                                    }

                                                    decimal? QTY = 1;
                                                    bool IsSave = true;
                                                    if (InventoryDetailBarcode.ID > 0)
                                                    {
                                                        if (InventoryDetailBarcode.Quantity == QTY)
                                                        {
                                                            IsSave = false;
                                                        }
                                                    }
                                                    if (IsSave == true)
                                                    {
                                                        InventoryDetailBarcode.Quantity = QTY;
                                                        if (InventoryDetailBarcode.ID > 0)
                                                        {
                                                            ListInventoryDetailBarcodeUpdate.Add(InventoryDetailBarcode);
                                                        }
                                                        else
                                                        {
                                                            ListInventoryDetailBarcodeAdd.Add(InventoryDetailBarcode);
                                                        }
                                                    }

                                                }
                                                break;
                                            case 205:
                                            case 206:
                                                sql = "SELECT* FROM trackmtim where RACKCODE = 'INPUT'";
                                                List<trackmtim> Listtrackmtim = new List<trackmtim>();
                                                ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                                                for (int i = 0; i < ds.Tables.Count; i++)
                                                {
                                                    DataTable dt = ds.Tables[i];
                                                    Listtrackmtim.AddRange(SQLHelper.ToList<trackmtim>(dt));
                                                }
                                                var ListtrackmtimRACK_IDX = Listtrackmtim.Select(o => o.RACK_IDX).Distinct().ToList();
                                                var ListRACK_IDX = string.Join(",", ListtrackmtimRACK_IDX);
                                                sql = " SELECT* FROM trackmaster where RACK_IDX IN (" + ListRACK_IDX + ")";
                                                List<trackmaster> Listtrackmaster = new List<trackmaster>();
                                                ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                                                for (int i = 0; i < ds.Tables.Count; i++)
                                                {
                                                    DataTable dt = ds.Tables[i];
                                                    Listtrackmaster.AddRange(SQLHelper.ToList<trackmaster>(dt));
                                                }
                                                foreach (var trackmtim in Listtrackmtim)
                                                {
                                                    var InventoryDetailBarcode = ListInventoryDetailBarcode.Where(o => o.Barcode == trackmtim.BARCODE_NM).FirstOrDefault();
                                                    if (InventoryDetailBarcode == null)
                                                    {
                                                        InventoryDetailBarcode = new InventoryDetailBarcode();
                                                    }
                                                    InventoryDetailBarcode.MESID = trackmtim.TRACK_IDX;
                                                    InventoryDetailBarcode.ParentID = BaseParameter.BaseModel.ID;
                                                    InventoryDetailBarcode.ParentName = BaseParameter.BaseModel.Code;
                                                    InventoryDetailBarcode.CompanyID = BaseParameter.BaseModel.CompanyID;
                                                    InventoryDetailBarcode.CompanyName = BaseParameter.BaseModel.CompanyName;
                                                    InventoryDetailBarcode.Active = false;
                                                    InventoryDetailBarcode.MaterialID = trackmtim.MaterialID;
                                                    InventoryDetailBarcode.MaterialName = trackmtim.LEAD_NM;
                                                    InventoryDetailBarcode.CategoryLocationName = GlobalHelper.InitializationString;
                                                    InventoryDetailBarcode.ProductName = GlobalHelper.InitializationString;
                                                    InventoryDetailBarcode.FileName = GlobalHelper.InitializationString;
                                                    InventoryDetailBarcode.Barcode = trackmtim.BARCODE_NM;
                                                    InventoryDetailBarcode.Description = GlobalHelper.InitializationString;
                                                    var trackmaster = Listtrackmaster.Where(o => o.RACK_IDX == trackmtim.RACK_IDX).FirstOrDefault();
                                                    if (trackmaster != null)
                                                    {
                                                        InventoryDetailBarcode.Description = trackmaster.HOOK_RACK;
                                                    }
                                                    if (!string.IsNullOrEmpty(InventoryDetailBarcode.Barcode))
                                                    {
                                                        if (InventoryDetailBarcode.Barcode.Contains("$"))
                                                        {
                                                            InventoryDetailBarcode.MaterialName = InventoryDetailBarcode.Barcode.Split('$')[0];
                                                        }
                                                    }
                                                    decimal? QTY = (decimal)trackmtim.QTY;
                                                    bool IsSave = true;
                                                    if (InventoryDetailBarcode.ID > 0)
                                                    {
                                                        if (InventoryDetailBarcode.Quantity == QTY)
                                                        {
                                                            IsSave = false;
                                                        }
                                                    }
                                                    if (IsSave == true)
                                                    {
                                                        InventoryDetailBarcode.Quantity = QTY;
                                                        if (InventoryDetailBarcode.ID > 0)
                                                        {
                                                            ListInventoryDetailBarcodeUpdate.Add(InventoryDetailBarcode);
                                                        }
                                                        else
                                                        {
                                                            ListInventoryDetailBarcodeAdd.Add(InventoryDetailBarcode);
                                                        }
                                                    }

                                                }
                                                break;
                                            case 23:
                                            case 188:
                                                var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.CustomerID == BaseParameter.BaseModel.SupplierID && o.Active == true).OrderBy(o => o.Date).ToListAsync();
                                                if (ListWarehouseInput.Count > 0)
                                                {
                                                    var ListWarehouseInputID = ListWarehouseInput.Select(o => o.ID).ToList();

                                                    var ListWarehouseInputNew = new List<WarehouseInput>();
                                                    var ListWarehouseInputNewID = new List<long>();
                                                    if (!string.IsNullOrEmpty(BaseParameter.BaseModel.OriginalEquipmentManufacturer))
                                                    {
                                                        if (BaseParameter.BaseModel.Date != null)
                                                        {
                                                            ListWarehouseInputNew = await _WarehouseInputRepository.GetByCondition(o => o.CustomerID == BaseParameter.BaseModel.SupplierID && o.Active == true && o.OriginalEquipmentManufacturer == BaseParameter.BaseModel.OriginalEquipmentManufacturer && o.Date != null && o.Date.Value.Date >= BaseParameter.BaseModel.Date.Value.Date).ToListAsync();
                                                            if (ListWarehouseInputNew.Count > 0)
                                                            {
                                                                ListWarehouseInputNewID = ListWarehouseInputNew.Select(o => o.ID).Distinct().ToList();
                                                            }
                                                        }
                                                    }

                                                    var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.ParentID > 0 && ListWarehouseInputID.Contains(o.ParentID ?? 0) && o.Active == true && o.QuantityInventory > 0 && !string.IsNullOrEmpty(o.Barcode) && !o.Barcode.ToLower().Contains("stock")).ToListAsync();
                                                    if (ListWarehouseInputDetailBarcode.Count > 0)
                                                    {
                                                        foreach (var WarehouseInputDetailBarcode in ListWarehouseInputDetailBarcode)
                                                        {
                                                            var InventoryDetailBarcode = ListInventoryDetailBarcode.Where(o => o.Barcode == WarehouseInputDetailBarcode.Barcode).FirstOrDefault();
                                                            if (InventoryDetailBarcode == null)
                                                            {
                                                                InventoryDetailBarcode = new InventoryDetailBarcode();
                                                            }
                                                            InventoryDetailBarcode.MESID = WarehouseInputDetailBarcode.ID;
                                                            InventoryDetailBarcode.ParentID = BaseParameter.BaseModel.ID;
                                                            InventoryDetailBarcode.ParentName = BaseParameter.BaseModel.Code;
                                                            InventoryDetailBarcode.CompanyID = BaseParameter.BaseModel.CompanyID;
                                                            InventoryDetailBarcode.CompanyName = BaseParameter.BaseModel.CompanyName;
                                                            InventoryDetailBarcode.CategoryDepartmentID = BaseParameter.BaseModel.SupplierID;
                                                            InventoryDetailBarcode.CategoryDepartmentName = BaseParameter.BaseModel.SupplierName;
                                                            InventoryDetailBarcode.Active = false;
                                                            InventoryDetailBarcode.MaterialID = WarehouseInputDetailBarcode.MaterialID;
                                                            InventoryDetailBarcode.MaterialName = WarehouseInputDetailBarcode.MaterialName;
                                                            InventoryDetailBarcode.CategoryLocationName = WarehouseInputDetailBarcode.CategoryLocationName;
                                                            InventoryDetailBarcode.ProductName = WarehouseInputDetailBarcode.CategoryLocationName;
                                                            InventoryDetailBarcode.FileName = WarehouseInputDetailBarcode.OriginalEquipmentManufacturer;
                                                            InventoryDetailBarcode.Barcode = WarehouseInputDetailBarcode.Barcode;
                                                            InventoryDetailBarcode.Description = WarehouseInputDetailBarcode.Description;

                                                            if (!string.IsNullOrEmpty(InventoryDetailBarcode.Barcode))
                                                            {
                                                                if (InventoryDetailBarcode.Barcode.Contains("$"))
                                                                {
                                                                    InventoryDetailBarcode.MaterialName = InventoryDetailBarcode.Barcode.Split('$')[0];
                                                                }
                                                            }

                                                            bool IsSave = true;
                                                            //if (InventoryDetailBarcode.ID > 0)
                                                            //{
                                                            //    if (InventoryDetailBarcode.Quantity == WarehouseInputDetailBarcode.QuantityInventory)
                                                            //    {
                                                            //        IsSave = false;
                                                            //    }
                                                            //}                                                           
                                                            if (IsSave == true)
                                                            {
                                                                InventoryDetailBarcode.Quantity = WarehouseInputDetailBarcode.QuantityInventory;

                                                                if (ListWarehouseInputNewID.Count > 0)
                                                                {
                                                                    if (ListWarehouseInputNewID.Contains(WarehouseInputDetailBarcode.ParentID ?? 0))
                                                                    {
                                                                        InventoryDetailBarcode.Active = true;
                                                                        InventoryDetailBarcode.Quantity01 = InventoryDetailBarcode.Quantity;
                                                                        InventoryDetailBarcode.Date01 = WarehouseInputDetailBarcode.DateScan;
                                                                    }
                                                                }

                                                                if (InventoryDetailBarcode.ID > 0)
                                                                {
                                                                    ListInventoryDetailBarcodeUpdate.Add(InventoryDetailBarcode);
                                                                }
                                                                else
                                                                {
                                                                    ListInventoryDetailBarcodeAdd.Add(InventoryDetailBarcode);
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                break;
                                        }
                                        await _InventoryDetailBarcodeRepository.UpdateRangeAsync(ListInventoryDetailBarcodeUpdate);
                                        await _InventoryDetailBarcodeRepository.AddRangeAsync(ListInventoryDetailBarcodeAdd);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<Inventory>> SyncByIDAsync(BaseParameter<Inventory> BaseParameter)
        {
            var result = new BaseResult<Inventory>();
            if (BaseParameter.ID > 0)
            {
                BaseParameter.BaseModel = await _InventoryRepository.GetByIDAsync(BaseParameter.ID);
                await SyncWarehouseInputDetailBarcodeAsync(BaseParameter);
            }
            return result;
        }
        public virtual async Task<BaseResult<Inventory>> GetByCategoryDepartmentIDAsync(BaseParameter<Inventory> BaseParameter)
        {
            var result = new BaseResult<Inventory>();
            if (BaseParameter.CategoryDepartmentID > 0)
            {
                result.BaseModel = await GetByCondition(o => o.SupplierID == BaseParameter.CategoryDepartmentID && o.Active == true && o.IsSync == true && o.IsComplete != true).OrderByDescending(o => o.Date).FirstOrDefaultAsync();
                if (result.BaseModel != null && result.BaseModel.ID > 0)
                {
                    BaseParameter.BaseModel = result.BaseModel;
                    await SaveAsync(BaseParameter);
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<Inventory>> GetByCategoryDepartmentIDToListAsync(BaseParameter<Inventory> BaseParameter)
        {
            var result = new BaseResult<Inventory>();
            if (BaseParameter.CategoryDepartmentID > 0)
            {
                result.List = await GetByCondition(o => o.SupplierID == BaseParameter.CategoryDepartmentID && o.Active == true && o.IsComplete != true).OrderByDescending(o => o.Date).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<Inventory>> GetByMembershipIDToListAsync(BaseParameter<Inventory> BaseParameter)
        {
            var result = new BaseResult<Inventory>();
            if (BaseParameter.MembershipID > 0)
            {
                List<long?> ListMembershipCategoryDepartmentID = await _MembershipDepartmentRepository.GetByCondition(o => o.CategoryDepartmentID > 0 && o.ParentID == BaseParameter.MembershipID && o.Active == BaseParameter.Active).Select(o => o.CategoryDepartmentID).ToListAsync();
                if (ListMembershipCategoryDepartmentID.Count > 0)
                {
                    result.List = await GetByCondition(o => o.SupplierID > 0 && ListMembershipCategoryDepartmentID.Contains(o.SupplierID)).ToListAsync();
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<Inventory>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter<Inventory> BaseParameter)
        {
            var result = new BaseResult<Inventory>();
            if (BaseParameter.CompanyID > 0)
            {
                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                    result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && !string.IsNullOrEmpty(o.Code) && o.Code.Contains(BaseParameter.SearchString)).ToListAsync();
                }
                else
                {
                    if (BaseParameter.CategoryDepartmentID > 0)
                    {
                        if (BaseParameter.DateBegin != null && BaseParameter.DateEnd != null)
                        {
                            result.List = await GetByCondition(o => o.SupplierID == BaseParameter.CategoryDepartmentID && o.Date != null && o.Date.Value.Date >= BaseParameter.DateBegin && o.Date.Value.Date <= BaseParameter.DateEnd).ToListAsync();
                        }
                    }
                }
            }
            return result;
        }
    }
}

