namespace Service.Implement
{
    public class SyncService : BaseService<WarehouseOutput, IWarehouseOutputRepository>
    , ISyncService
    {
        private readonly IWebHostEnvironment _WebHostEnvironment;

        private readonly IWarehouseOutputRepository _WarehouseOutputRepository;
        private readonly IWarehouseOutputService _WarehouseOutputService;
        private readonly ICategoryDepartmentRepository _CategoryDepartmentRepository;
        private readonly IWarehouseOutputDetailService _WarehouseOutputDetailService;
        private readonly IWarehouseOutputDetailBarcodeService _WarehouseOutputDetailBarcodeService;
        private readonly IWarehouseOutputDetailRepository _WarehouseOutputDetailRepository;
        private readonly IWarehouseOutputDetailBarcodeRepository _WarehouseOutputDetailBarcodeRepository;

        private readonly IWarehouseRequestRepository _WarehouseRequestRepository;
        private readonly IWarehouseRequestDetailRepository _WarehouseRequestDetailRepository;
        private readonly IWarehouseInputService _WarehouseInputService;
        private readonly IWarehouseInputRepository _WarehouseInputRepository;
        private readonly IWarehouseInputDetailRepository _WarehouseInputDetailRepository;
        private readonly IWarehouseInputDetailBarcodeRepository _WarehouseInputDetailBarcodeRepository;
        private readonly IWarehouseInputDetailBarcodeService _WarehouseInputDetailBarcodeService;
        private readonly IMembershipRepository _MembershipRepository;
        private readonly IMembershipDepartmentRepository _MembershipDepartmentRepository;

        private readonly IMaterialConvertRepository _MaterialConvertRepository;

        private readonly INotificationService _NotificationService;
        private readonly IZaloTokenService _ZaloTokenService;

        public SyncService(IWarehouseOutputRepository WarehouseOutputRepository
             , IWebHostEnvironment WebHostEnvironment
             , IWarehouseOutputService WarehouseOutputService
             , ICategoryDepartmentRepository categoryDepartmentRepository
             , IWarehouseOutputDetailRepository WarehouseOutputDetailRepository
             , IWarehouseOutputDetailService WarehouseOutputDetailService
             , IWarehouseOutputDetailBarcodeService WarehouseOutputDetailBarcodeService
             , IWarehouseOutputDetailBarcodeRepository WarehouseOutputDetailBarcodeRepository
             , IWarehouseRequestRepository warehouseRequestRepository
             , IWarehouseRequestDetailRepository warehouseRequestDetailRepository
             , IWarehouseInputService WarehouseInputService
             , IWarehouseInputRepository WarehouseInputRepository
             , IWarehouseInputDetailRepository WarehouseInputDetailRepository
             , IWarehouseInputDetailBarcodeRepository WarehouseInputDetailBarcodeRepository
             , IWarehouseInputDetailBarcodeService WarehouseInputDetailBarcodeService
             , IMembershipRepository MembershipRepository
             , IMembershipDepartmentRepository MembershipDepartmentRepository
             , IMaterialConvertRepository MaterialConvertRepository
             , INotificationService NotificationService
             , IZaloTokenService ZaloTokenService


            ) : base(WarehouseOutputRepository)
        {
            _WebHostEnvironment = WebHostEnvironment;
            _WarehouseOutputRepository = WarehouseOutputRepository;
            _WarehouseOutputService = WarehouseOutputService;
            _CategoryDepartmentRepository = categoryDepartmentRepository;
            _WarehouseOutputDetailService = WarehouseOutputDetailService;
            _WarehouseOutputDetailRepository = WarehouseOutputDetailRepository;
            _WarehouseOutputDetailBarcodeService = WarehouseOutputDetailBarcodeService;
            _WarehouseOutputDetailBarcodeRepository = WarehouseOutputDetailBarcodeRepository;
            _WarehouseRequestRepository = warehouseRequestRepository;
            _WarehouseRequestDetailRepository = warehouseRequestDetailRepository;
            _WarehouseInputService = WarehouseInputService;
            _WarehouseInputRepository = WarehouseInputRepository;
            _WarehouseInputDetailRepository = WarehouseInputDetailRepository;
            _WarehouseInputDetailBarcodeRepository = WarehouseInputDetailBarcodeRepository;
            _WarehouseInputDetailBarcodeService = WarehouseInputDetailBarcodeService;
            _MembershipRepository = MembershipRepository;
            _MembershipDepartmentRepository = MembershipDepartmentRepository;
            _MaterialConvertRepository = MaterialConvertRepository;
            _NotificationService = NotificationService;
            _ZaloTokenService = ZaloTokenService;

        }
        public virtual async Task<BaseResult<WarehouseOutput>> SyncToWarehouseInputAsync(BaseParameter<WarehouseOutput> BaseParameter)
        {
            var result = new BaseResult<WarehouseOutput>();
            if (BaseParameter != null)
            {
                if (BaseParameter.BaseModel != null)
                {
                    if (BaseParameter.BaseModel.ID > 0)
                    {
                        if (BaseParameter.BaseModel.Active == true)
                        {
                            if (BaseParameter.BaseModel.IsComplete == true)
                            {
                                var WarehouseInput = new WarehouseInput();
                                WarehouseInput.Active = BaseParameter.BaseModel.Active;
                                WarehouseInput.IsComplete = BaseParameter.BaseModel.IsComplete;
                                WarehouseInput.WarehouseOutputID = BaseParameter.BaseModel.ID;
                                var BaseParameterWarehouseInput = new BaseParameter<WarehouseInput>();
                                BaseParameterWarehouseInput.BaseModel = WarehouseInput;
                                await _WarehouseInputService.SaveAsync(BaseParameterWarehouseInput);
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseOutput>> SyncFromMES_C03ByCompanyID_CategoryDepartmentID_SearchString_ActionAsync(BaseParameter<WarehouseOutput> BaseParameter)
        {
            var result = new BaseResult<WarehouseOutput>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.CategoryDepartmentID > 0 && BaseParameter.Action > 0 && !string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                string MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.CompanyID.Value);
                List<trackmtim> Listtrackmtim = new List<trackmtim>();
                string sql = @"select * from trackmtim WHERE TRACK_IDX in (" + BaseParameter.SearchString + ")";
                DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                for (int i = 0; i < ds.Tables.Count; i++)
                {
                    DataTable dt = ds.Tables[i];
                    Listtrackmtim.AddRange(SQLHelper.ToList<trackmtim>(dt));
                }
                if (Listtrackmtim.Count > 0)
                {
                    var ListtrackmtimRACK_IDX = Listtrackmtim.Select(o => o.RACK_IDX).Distinct().ToList();
                    var ListRACK_IDX = string.Join(",", ListtrackmtimRACK_IDX);
                    List<trackmaster> Listtrackmaster = new List<trackmaster>();
                    sql = @"select * from trackmaster WHERE RACK_IDX in (" + ListRACK_IDX + ")";
                    ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                    for (int i = 0; i < ds.Tables.Count; i++)
                    {
                        DataTable dt = ds.Tables[i];
                        Listtrackmaster.AddRange(SQLHelper.ToList<trackmaster>(dt));
                    }

                    var trackmtim0 = Listtrackmtim[0];
                    var Description = "MES";
                    var Name = GlobalHelper.HookRack;
                    var CategoryDepartment = await _CategoryDepartmentRepository.GetByIDAsync(BaseParameter.CategoryDepartmentID.Value);
                    if (CategoryDepartment != null && CategoryDepartment.ID > 0)
                    {
                        switch (BaseParameter.Action)
                        {
                            case 1:
                                WarehouseInput WarehouseInput = new WarehouseInput();
                                WarehouseInput.CompanyID = BaseParameter.CompanyID;
                                WarehouseInput.Description = Description;
                                WarehouseInput.Name = Name;
                                WarehouseInput.Date = GlobalHelper.InitializationDateTime;
                                WarehouseInput.Code = CategoryDepartment.Code + "To" + GlobalHelper.HookRack + "-" + GlobalHelper.InitializationDateTime.ToString("yyyyMMdd");
                                WarehouseInput.SupplierID = BaseParameter.CategoryDepartmentID;
                                WarehouseInput.CreateUserCode = trackmtim0.UpdateUserCode;
                                WarehouseInput.UpdateUserCode = trackmtim0.UpdateUserCode;
                                switch (BaseParameter.CompanyID)
                                {
                                    case 16:
                                        WarehouseInput.CustomerID = 205;
                                        break;
                                    case 17:
                                        WarehouseInput.CustomerID = 206;
                                        break;
                                }
                                BaseParameter<WarehouseInput> BaseParameterWarehouseInputSave = new BaseParameter<WarehouseInput>();
                                BaseParameterWarehouseInputSave.BaseModel = WarehouseInput;
                                await _WarehouseInputService.SaveHookRackAsync(BaseParameterWarehouseInputSave);
                                if (WarehouseInput.ID > 0)
                                {
                                    var ListWarehouseInputDetailBarcode = new List<WarehouseInputDetailBarcode>();
                                    foreach (var trackmtim in Listtrackmtim)
                                    {
                                        var WarehouseInputDetailBarcode = new WarehouseInputDetailBarcode();
                                        WarehouseInputDetailBarcode.IsSync = false;
                                        WarehouseInputDetailBarcode.Description = GlobalHelper.HookRack;
                                        WarehouseInputDetailBarcode.ParentID = WarehouseInput.ID;
                                        WarehouseInputDetailBarcode.ParentName = WarehouseInput.Code;
                                        WarehouseInputDetailBarcode.SupplierID = WarehouseInput.SupplierID;
                                        WarehouseInputDetailBarcode.CustomerID = WarehouseInput.CustomerID;
                                        WarehouseInputDetailBarcode.CategoryDepartmentID = WarehouseInput.CustomerID;
                                        WarehouseInputDetailBarcode.Active = true;
                                        WarehouseInputDetailBarcode.CompanyID = BaseParameter.CompanyID;
                                        WarehouseInputDetailBarcode.DateScan = trackmtim.UpdateDate ?? GlobalHelper.InitializationDateTime;
                                        WarehouseInputDetailBarcode.MESID = trackmtim.TRACK_IDX;
                                        WarehouseInputDetailBarcode.Barcode = trackmtim.BARCODE_NM;
                                        WarehouseInputDetailBarcode.CreateUserCode = trackmtim.UpdateUserCode;
                                        WarehouseInputDetailBarcode.UpdateUserCode = trackmtim.UpdateUserCode;
                                        WarehouseInputDetailBarcode.Quantity = (decimal)trackmtim.QTY;
                                        WarehouseInputDetailBarcode.CategoryLocationID = trackmtim.TRACK_IDX;
                                        var trackmaster = Listtrackmaster.Where(o => o.RACK_IDX == trackmtim.RACK_IDX).FirstOrDefault();
                                        if (trackmaster != null && trackmaster.RACK_IDX > 0)
                                        {
                                            WarehouseInputDetailBarcode.CategoryLocationName = trackmaster.HOOK_RACK;
                                        }
                                        ListWarehouseInputDetailBarcode.Add(WarehouseInputDetailBarcode);
                                    }
                                    await _WarehouseInputDetailBarcodeRepository.AddRangeAsync(ListWarehouseInputDetailBarcode);
                                }
                                break;
                            case 2:
                                WarehouseOutput WarehouseOutput = new WarehouseOutput();
                                WarehouseOutput.CompanyID = BaseParameter.CompanyID;
                                WarehouseOutput.Description = Description;
                                WarehouseOutput.Name = Name;
                                WarehouseOutput.Date = GlobalHelper.InitializationDateTime;
                                WarehouseOutput.Code = GlobalHelper.HookRack + "To" + CategoryDepartment.Code + "-" + GlobalHelper.InitializationDateTime.ToString("yyyyMMdd");
                                WarehouseOutput.CustomerID = BaseParameter.CategoryDepartmentID;
                                WarehouseOutput.CreateUserCode = trackmtim0.UpdateUserCode;
                                WarehouseOutput.UpdateUserCode = trackmtim0.UpdateUserCode;
                                switch (BaseParameter.CompanyID)
                                {
                                    case 16:
                                        WarehouseOutput.SupplierID = 205;
                                        break;
                                    case 17:
                                        WarehouseOutput.SupplierID = 206;
                                        break;
                                }
                                BaseParameter<WarehouseOutput> BaseParameterWarehouseOutputSave = new BaseParameter<WarehouseOutput>();
                                BaseParameterWarehouseOutputSave.BaseModel = WarehouseOutput;
                                await _WarehouseOutputService.SaveHookRackAsync(BaseParameterWarehouseOutputSave);
                                if (WarehouseOutput.ID > 0)
                                {
                                    var ListWarehouseOutputDetailBarcode = new List<WarehouseOutputDetailBarcode>();
                                    foreach (var trackmtim in Listtrackmtim)
                                    {
                                        var WarehouseOutputDetailBarcode = new WarehouseOutputDetailBarcode();
                                        WarehouseOutputDetailBarcode.IsSync = false;
                                        WarehouseOutputDetailBarcode.Description = GlobalHelper.HookRack;
                                        WarehouseOutputDetailBarcode.ParentID = WarehouseOutput.ID;
                                        WarehouseOutputDetailBarcode.ParentName = WarehouseOutput.Code;
                                        WarehouseOutputDetailBarcode.SupplierID = WarehouseOutput.SupplierID;
                                        WarehouseOutputDetailBarcode.CustomerID = WarehouseOutput.CustomerID;
                                        WarehouseOutputDetailBarcode.CategoryDepartmentID = WarehouseOutput.SupplierID;
                                        WarehouseOutputDetailBarcode.Active = true;
                                        WarehouseOutputDetailBarcode.CompanyID = BaseParameter.CompanyID;
                                        WarehouseOutputDetailBarcode.MESID = trackmtim.TRACK_IDX;
                                        WarehouseOutputDetailBarcode.DateScan = trackmtim.UpdateDate ?? GlobalHelper.InitializationDateTime;
                                        WarehouseOutputDetailBarcode.Barcode = trackmtim.BARCODE_NM;
                                        WarehouseOutputDetailBarcode.CreateUserCode = trackmtim.UpdateUserCode;
                                        WarehouseOutputDetailBarcode.UpdateUserCode = trackmtim.UpdateUserCode;
                                        WarehouseOutputDetailBarcode.Quantity = (decimal)trackmtim.QTY;
                                        WarehouseOutputDetailBarcode.CategoryLocationID = trackmtim.TRACK_IDX;
                                        var trackmaster = Listtrackmaster.Where(o => o.RACK_IDX == trackmtim.RACK_IDX).FirstOrDefault();
                                        if (trackmaster != null && trackmaster.RACK_IDX > 0)
                                        {
                                            WarehouseOutputDetailBarcode.CategoryLocationName = trackmaster.HOOK_RACK;
                                        }
                                        ListWarehouseOutputDetailBarcode.Add(WarehouseOutputDetailBarcode);
                                    }
                                    await _WarehouseOutputDetailBarcodeRepository.AddRangeAsync(ListWarehouseOutputDetailBarcode);
                                }
                                break;
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseOutput>> SyncWarehouseInputDetailBarcodeMaterialAsync(BaseParameter<WarehouseOutput> BaseParameter)
        {
            var result = new BaseResult<WarehouseOutput>();
            return result;
        }
    }
}