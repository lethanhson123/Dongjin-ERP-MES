namespace Service.Implement
{
    public class BOMService : BaseService<BOM, IBOMRepository>
    , IBOMService
    {

        private readonly IBOMRepository _BOMRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IBOMDetailService _BOMDetailService;
        private readonly IBOMDetailRepository _BOMDetailRepository;
        private readonly IBOMTermService _BOMTermService;
        private readonly IBOMTermRepository _BOMTermRepository;
        private readonly IBOMStageService _BOMStageService;
        private readonly IMaterialRepository _MaterialRepository;
        private readonly IMaterialConvertRepository _MaterialConvertRepository;
        private readonly IMaterialService _MaterialService;
        private readonly ICategoryFamilyService _CategoryFamilyService;

        private readonly IPartNoListRepository _PartNoListRepository;
        private readonly IDrawingECNRepository _DrawingECNRepository;
        private readonly IVehicleRegistrationRepository _VehicleRegistrationRepository;
        private readonly ICarMarkerRepository _CarMarkerRepository;
        private readonly ISubModelRepository _SubModelRepository;
        private readonly IOEMRepository _OEMRepository;
        private readonly IApprovalPartNoL1Repository _ApprovalPartNoL1Repository;
        private readonly RDRepository.Interface.IAnnualLeaveRequestRepository _AnnualLeaveRequestRepository;
        private readonly RDRepository.Interface.IApprovalRequestRepository _ApprovalRequestRepository;
        private readonly RDRepository.Interface.IApprovalOvertimeEmployeeRepository _ApprovalOvertimeEmployeeRepository;
        private readonly RDRepository.Interface.IAnnualLeaveWorkerDetailRepository _AnnualLeaveWorkerDetailRepository;




        public BOMService(IBOMRepository BOMRepository
            , IWebHostEnvironment WebHostEnvironment
            , IMaterialRepository materialRepository
            , IBOMDetailService BOMDetailService
            , IBOMDetailRepository BOMDetailRepository
            , IBOMTermService BOMTermService
            , IBOMTermRepository BOMTermRepository
            , IBOMStageService BOMStageService
            , IMaterialRepository MaterialRepository
            , IMaterialConvertRepository MaterialConvertRepository
            , IMaterialService materialService
            , ICategoryFamilyService CategoryFamilyService

            , IPartNoListRepository PartNoListRepository
            , IDrawingECNRepository DrawingECNRepository
            , IVehicleRegistrationRepository VehicleRegistrationRepository
            , ICarMarkerRepository CarMarkerRepository
            , ISubModelRepository SubModelRepository
            , IOEMRepository OEMRepository
            , IApprovalPartNoL1Repository ApprovalPartNoL1Repository
            , RDRepository.Interface.IAnnualLeaveRequestRepository AnnualLeaveRequestRepository
            , RDRepository.Interface.IApprovalRequestRepository ApprovalRequestRepository
            , RDRepository.Interface.IApprovalOvertimeEmployeeRepository ApprovalOvertimeEmployeeRepository
            , RDRepository.Interface.IAnnualLeaveWorkerDetailRepository AnnualLeaveWorkerDetailRepository

            ) : base(BOMRepository)
        {
            _BOMRepository = BOMRepository;
            _WebHostEnvironment = WebHostEnvironment;
            _BOMDetailService = BOMDetailService;
            _BOMDetailRepository = BOMDetailRepository;
            _BOMTermService = BOMTermService;
            _BOMTermRepository = BOMTermRepository;
            _BOMStageService = BOMStageService;
            _MaterialRepository = MaterialRepository;
            _MaterialConvertRepository = MaterialConvertRepository;
            _MaterialService = materialService;
            _CategoryFamilyService = CategoryFamilyService;

            _PartNoListRepository = PartNoListRepository;
            _DrawingECNRepository = DrawingECNRepository;
            _VehicleRegistrationRepository = VehicleRegistrationRepository;
            _CarMarkerRepository = CarMarkerRepository;
            _SubModelRepository = SubModelRepository;
            _OEMRepository = OEMRepository;
            _ApprovalPartNoL1Repository = ApprovalPartNoL1Repository;
            _AnnualLeaveRequestRepository = AnnualLeaveRequestRepository;
            _ApprovalRequestRepository = ApprovalRequestRepository;
            _ApprovalOvertimeEmployeeRepository = ApprovalOvertimeEmployeeRepository;
            _AnnualLeaveWorkerDetailRepository = AnnualLeaveWorkerDetailRepository;

        }
        public override void BaseInitialization(BOM model)
        {
            string folderPathRoot = Path.Combine(_WebHostEnvironment.WebRootPath, model.GetType().Name);
            bool isFolderExists = System.IO.Directory.Exists(folderPathRoot);
            if (!isFolderExists)
            {
                System.IO.Directory.CreateDirectory(folderPathRoot);
            }
            string fileName = model.GetType().Name + "_" + GlobalHelper.InitializationDateTimeCode + ".json";
            string path = Path.Combine(folderPathRoot, fileName);
            bool isFileExists = System.IO.File.Exists(path);
            if (!isFileExists)
            {
                var List = GetAllToList();
                string json = JsonConvert.SerializeObject(List);
                using (FileStream fs = new FileStream(path, FileMode.Create))
                {
                    using (StreamWriter w = new StreamWriter(fs, Encoding.UTF8))
                    {
                        w.WriteLine(json);
                    }
                }
            }
        }
        public override void InitializationSave(BOM model)
        {
            BaseInitialization(model);
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            if (model.ParentID > 0)
            {
                var Parent = _BOMRepository.GetByID(model.ParentID.Value);
                model.ParentName = Parent.MaterialCode;
                model.Code = Parent.Code;
                model.Version = Parent.Version;


            }
            if (model.ParentID01 > 0)
            {
                var Parent = _BOMRepository.GetByID(model.ParentID01.Value);
                model.ParentName01 = Parent.MaterialCode;
            }
            if (model.ParentID02 > 0)
            {
                var Parent = _BOMRepository.GetByID(model.ParentID02.Value);
                model.ParentName02 = Parent.MaterialCode;
            }
            if (model.ParentID03 > 0)
            {
                var Parent = _BOMRepository.GetByID(model.ParentID03.Value);
                model.ParentName03 = Parent.MaterialCode;
            }
            if (model.ParentID04 > 0)
            {
                var Parent = _BOMRepository.GetByID(model.ParentID04.Value);
                model.ParentName04 = Parent.MaterialCode;
            }
            if (model.MaterialID > 0)
            {
            }
            else
            {
                var Material = _MaterialRepository.GetByDescription(model.MaterialCode, model.CompanyID);
                model.MaterialID = Material.ID;
            }
            if (model.MaterialID > 0)
            {
                var material = _MaterialRepository.GetByID(model.MaterialID.Value);
                model.MaterialCode = material.Code;
                model.MaterialName = material.Name;
                model.CategoryFamilyID = material.CategoryFamilyID;
                model.CategoryFamilyName = material.CategoryFamilyName;




            }
            if (model.ParentID > 0 && !string.IsNullOrEmpty(model.MaterialCode))
            {
                if (model.MaterialCode.Contains("SP") || model.MaterialCode.Contains("ST") || model.IsSPST == null)
                {
                    model.IsSPST = true;
                }
            }
            model.Date = model.Date ?? GlobalHelper.InitializationDateTime;
            model.Version = model.Version ?? "1";
            //model.Code = model.Code ?? "ECN-" + model.Date.Value.ToString("yyyyMMddHHmmss");
            model.Quantity = model.Quantity ?? 1;

            model.Level = 0;
            if (model.ParentID > 0)
            {
                model.Level = 1;
                if (model.ParentID01 > 0)
                {
                    model.Level = 2;
                    if (model.ParentID02 > 0)
                    {
                        model.Level = 3;
                        if (model.ParentID03 > 0)
                        {
                            model.Level = 4;
                            if (model.ParentID04 > 0)
                            {
                                model.Level = 5;
                            }
                        }
                    }
                }
            }
            model.RawMaterialCount = _BOMDetailRepository.GetByCondition(o => o.ParentID == model.ID).Count();
            model.BOMCount = _BOMRepository.GetByCondition(o => o.ParentID == model.ID).Count();
            model.IsSPST = model.IsSPST ?? false;
            model.IsFinishGoods = model.IsFinishGoods ?? false;
            model.IsLeadNo = false;
            if (!string.IsNullOrEmpty(model.LeadNo))
            {
                if (!model.LeadNo.Contains("SP") || !model.LeadNo.Contains("ST"))
                {
                    if (model.ParentID > 0)
                    {
                        model.IsLeadNo = true;
                        model.Level = 5;
                    }
                }
            }
            else
            {
                model.IsSPST = true;
            }
            if (model.IsSPST == true)
            {
                model.IsLeadNo = !model.IsSPST;
                model.IsFinishGoods = !model.IsSPST;
            }
            else
            {
                if (model.IsLeadNo != true)
                {
                    model.IsFinishGoods = true;
                    model.IsLeadNo = !model.IsFinishGoods;
                    model.IsSPST = !model.IsFinishGoods;
                }
            }


            if (model.IsFinishGoods == true)
            {
                var MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(model.CompanyID.Value);
                var sql = "select * from tspart where PART_NO='" + model.MaterialCode + "'";
                var Listtspart = new List<tspart>();
                var ds = MySQLHelper.FillDataSetBySQL(MariaDBConectionString, sql);
                for (int i = 0; i < ds.Tables.Count; i++)
                {
                    DataTable dt = ds.Tables[i];
                    Listtspart.AddRange(SQLHelper.ToList<tspart>(dt));
                }
                if (Listtspart.Count == 0)
                {
                    sql = "INSERT INTO tspart (PART_NO, PART_SNP, PART_USENY, PART_SCN, CREATE_DTM) VALUES ('" + model.MaterialCode + "', 1, 'Y', 6, NOW())";
                    MySQLHelper.ExecuteNonQuery(MariaDBConectionString, sql);
                }
                model.ProductName = model.ProductName ?? model.MaterialCode;
                if (!string.IsNullOrEmpty(model.ProductName))
                {
                    sql = "select * from tspart where PART_NO='" + model.ProductName + "'";
                    Listtspart = new List<tspart>();
                    ds = MySQLHelper.FillDataSetBySQL(MariaDBConectionString, sql);
                    for (int i = 0; i < ds.Tables.Count; i++)
                    {
                        DataTable dt = ds.Tables[i];
                        Listtspart.AddRange(SQLHelper.ToList<tspart>(dt));
                    }
                    if (Listtspart.Count == 0)
                    {
                        sql = "INSERT INTO tspart (PART_NO, PART_SNP, PART_USENY, PART_SCN, CREATE_DTM) VALUES ('" + model.ProductName + "', 1, 'Y', 6, NOW())";
                        MySQLHelper.ExecuteNonQuery(MariaDBConectionString, sql);
                    }
                }
            }

            var PartNoList = _PartNoListRepository.GetByCondition(o => o.Code == model.MaterialCode && o.ParentId > 0).FirstOrDefault();
            if (PartNoList != null && PartNoList.Id > 0 && PartNoList.ParentId > 0)
            {
                var PartNoListParent = _PartNoListRepository.GetByCondition(o => o.Id == PartNoList.ParentId).FirstOrDefault();
                if (PartNoListParent != null && PartNoListParent.Id > 0)
                {
                    model.Code01 = PartNoListParent.Code;
                    model.Code02 = PartNoListParent.Name;
                    var VehicleRegistration = _VehicleRegistrationRepository.GetByCondition(o => o.Id == PartNoListParent.VehicleRegistrationId).FirstOrDefault();
                    if (VehicleRegistration != null && VehicleRegistration.Id > 0)
                    {
                        model.Code05 = VehicleRegistration.VehicleCode;
                        model.Code06 = VehicleRegistration.VehicleName;
                        var CarMarker = _CarMarkerRepository.GetByCondition(o => o.Id == VehicleRegistration.CarMarkerId).FirstOrDefault();
                        if (CarMarker != null && CarMarker.Id > 0)
                        {
                            model.Code03 = CarMarker.Code;
                            model.Code04 = CarMarker.Name;
                        }
                    }
                    var SubModel = _SubModelRepository.GetByCondition(o => o.Id == PartNoListParent.SubModelId).FirstOrDefault();
                    if (SubModel != null && SubModel.Id > 0)
                    {
                        model.Code07 = SubModel.Code;
                    }
                    var OEM = _OEMRepository.GetByCondition(o => o.Id == PartNoListParent.OEMId).FirstOrDefault();
                    if (OEM != null && OEM.Id > 0)
                    {
                        model.Code08 = OEM.Code;
                        model.OriginalEquipmentManufacturer = model.Code08;
                    }
                }
            }
        }
        public async Task<string> ValidateBOMUploadL1AndECNAsync(List<string> ListMaterialCode, List<string> ListECN, List<string> ListFileName, List<string> ListColumnName, long? CompanyID,
            List<(string FileName, string CellAddress, string? Version)> ListFileVersion)
        {
            foreach (var FileVersion in ListFileVersion)
            {
                if (string.IsNullOrWhiteSpace(FileVersion.Version))
                {
                    return "Tệp: " + FileVersion.FileName + " | Ô " + FileVersion.CellAddress + " | Thiếu Version.";
                }
            }

            if (CompanyID == 17)
            {
                return string.Empty;
            }

            var ListPartNoList = await _PartNoListRepository.GetAllToListAsync();
            var ListDrawingECN = await _DrawingECNRepository.GetAllToListAsync();
            for (int i = 0; i < ListMaterialCode.Count; i++)
            {
                var ListPartNoListMatch = ListPartNoList.Where(o => o.Code != null && o.Code.Equals(ListMaterialCode[i], StringComparison.OrdinalIgnoreCase) && o.ParentId != null && o.IsActive == 1).ToList();
                if (ListPartNoListMatch.Count == 0)
                {
                    return "Mã L1 không hợp lệ: " + ListMaterialCode[i] + " | Cột: " + ListColumnName[i] + " | Tệp: " + ListFileName[i] + " | Mã chưa được khai báo hoặc đã ngừng hoạt động trên RAD. Liên hệ bộ phận R&D.";
                }

                var ListPartNoListParent = ListPartNoListMatch
                    .Select(o => ListPartNoList.Where(parent => parent.Id == o.ParentId && parent.CompanyId == CompanyID).FirstOrDefault())
                    .Where(o => o != null)
                    .ToList();
                if (ListPartNoListParent.Count == 0)
                {
                    return "Mã L1 không hợp lệ: " + ListMaterialCode[i] + " | Cột: " + ListColumnName[i] + " | Tệp: " + ListFileName[i] + " | Kiểm tra: mã thuộc công ty đang chọn trên RAD.";
                }

                if (string.IsNullOrEmpty(ListECN[i]) || !ListPartNoListParent.Any(parent => ListDrawingECN.Any(o => o.PartNoListId == parent.Id && o.DJECN != null && o.DJECN.Equals(ListECN[i], StringComparison.OrdinalIgnoreCase))))
                {
                    return "ECN không hợp lệ: " + ListECN[i] + " | Mã L1: " + ListMaterialCode[i] + " | Cột: " + ListColumnName[i] + " | Tệp: " + ListFileName[i] + " | Kiểm tra ECN của L0 cha trên RAD. Liên hệ bộ phận R&D.";
                }
            }
            return string.Empty;
        }
        public override async Task<BaseResult<BOM>> SaveAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            if (BaseParameter != null && BaseParameter.BaseModel != null && BaseParameter.BaseModel.CompanyID > 0 && !string.IsNullOrEmpty(BaseParameter.BaseModel.MaterialCode))
            {
                InitializationSave(BaseParameter.BaseModel);
                var ModelCheck = await GetByCondition(o => o.CompanyID == BaseParameter.BaseModel.CompanyID && o.ParentID == BaseParameter.BaseModel.ParentID && o.ParentID01 == BaseParameter.BaseModel.ParentID01 && o.ParentID02 == BaseParameter.BaseModel.ParentID02 && o.ParentID03 == BaseParameter.BaseModel.ParentID03 && o.ParentID04 == BaseParameter.BaseModel.ParentID04 && o.MaterialID == BaseParameter.BaseModel.MaterialID && o.Code == BaseParameter.BaseModel.Code && o.Version == BaseParameter.BaseModel.Version).OrderByDescending(o => o.Date).ThenByDescending(o => o.UpdateDate).FirstOrDefaultAsync();
                SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
                bool IsSave = true;
                if (string.IsNullOrEmpty(BaseParameter.BaseModel.MaterialCode))
                {
                    IsSave = false;
                }
                if (BaseParameter.BaseModel.MaterialID == null)
                {
                    IsSave = false;
                }
                if (BaseParameter.BaseModel.CompanyID == null)
                {
                    IsSave = false;
                }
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
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<BOM>> SyncAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            await SyncBOMAsync(BaseParameter);
            //await SyncBOMStageAsync(BaseParameter);
            //await SyncBOMBySQLAsync(BaseParameter);
            return result;
        }
        public virtual async Task<BaseResult<BOM>> SyncBOMBySQLAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            StringBuilder ListSQL = new StringBuilder();

            ListSQL.AppendLine(@"UPDATE BOM SET IsLeadNo=0, IsFinishGoods=1, IsSPST=0 WHERE ParentID IS NULL;");
            ListSQL.AppendLine(@"UPDATE BOM SET IsLeadNo=1, IsFinishGoods=0, IsSPST=0 WHERE ParentID>0;");
            ListSQL.AppendLine(@"UPDATE BOM AS A SET A.IsLeadNo=0, A.IsFinishGoods=0, A.IsSPST=1 WHERE A.Active=1 AND A.ParentID>0 AND EXISTS (SELECT 1 FROM BOM AS B WHERE B.Active=1 AND B.ParentID01=A.ID);");
            ListSQL.AppendLine(@"UPDATE BOM AS A SET A.IsLeadNo=0, A.IsFinishGoods=0, A.IsSPST=1 WHERE A.Active=1 AND A.ParentID>0 AND EXISTS (SELECT 1 FROM BOM AS B WHERE B.Active=1 AND B.ParentID02=A.ID);");
            ListSQL.AppendLine(@"UPDATE BOM AS A SET A.IsLeadNo=0, A.IsFinishGoods=0, A.IsSPST=1 WHERE A.Active=1 AND A.ParentID>0 AND EXISTS (SELECT 1 FROM BOM AS B WHERE B.Active=1 AND B.ParentID03=A.ID);");
            ListSQL.AppendLine(@"UPDATE BOM AS A SET A.IsLeadNo=0, A.IsFinishGoods=0, A.IsSPST=1 WHERE A.Active=1 AND A.ParentID>0 AND EXISTS (SELECT 1 FROM BOM AS B WHERE B.Active=1 AND B.ParentID04=A.ID);");
            ListSQL.AppendLine(@"DELETE FROM BOMDetail WHERE MaterialID02=0 OR MaterialID02 IS NULL;");

            string sql = ListSQL.ToString();
            await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);

            return result;
        }
        public virtual async Task<BaseResult<BOM>> SyncBOMAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    var List = await GetByCondition(o => o.ParentID == BaseParameter.BaseModel.ID).ToListAsync();
                    for (int i = 0; i < List.Count; i++)
                    {
                        List[i].Code = BaseParameter.BaseModel.Code;
                        List[i].CompanyID = BaseParameter.BaseModel.CompanyID;
                        List[i].CompanyName = BaseParameter.BaseModel.CompanyName;

                    }
                    await _BOMRepository.UpdateRangeAsync(List);

                    List = await GetByCondition(o => o.ParentID == null && o.CompanyID == BaseParameter.BaseModel.CompanyID && o.MaterialID == BaseParameter.BaseModel.MaterialID && o.Code == BaseParameter.BaseModel.Code).OrderByDescending(o => o.Version).ToListAsync();
                    for (int i = 1; i < List.Count; i++)
                    {
                        List[i].Active = false;
                    }
                    await _BOMRepository.UpdateRangeAsync(List);

                    var ListID = List.Where(o => o.Active == false).Select(o => o.ID).ToList();
                    List = await GetByCondition(o => ListID.Contains(o.ParentID ?? 0)).ToListAsync();
                    for (int i = 0; i < List.Count; i++)
                    {
                        List[i].Active = false;
                    }
                    await _BOMRepository.UpdateRangeAsync(List);
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<BOM>> SyncBOMStageAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (!string.IsNullOrEmpty(BaseParameter.BaseModel.Stage))
                    {
                        BaseParameter.BaseModel.Stage = BaseParameter.BaseModel.Stage.Replace(",", ";");
                        foreach (var stage in BaseParameter.BaseModel.Stage.Split(';'))
                        {
                            var BaseParameterBOMStage = new BaseParameter<BOMStage>();
                            BOMStage BOMStage = new BOMStage();
                            BOMStage.ParentID = BaseParameter.BaseModel.ID;
                            BOMStage.Code = stage;
                            BaseParameterBOMStage.BaseModel = BOMStage;
                            await _BOMStageService.SaveAsync(BaseParameterBOMStage);
                        }
                    }
                }
            }
            return result;
        }
        public override async Task<BaseResult<BOM>> CopyAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            long IDOld = BaseParameter.BaseModel.ID;
            BaseParameter.BaseModel.ID = 0;
            BaseParameter.BaseModel.Code = BaseParameter.BaseModel.Code + "-Copy";
            result = await AddAsync(BaseParameter);
            if (result.BaseModel.ID > 0)
            {
                BaseParameter.ID = IDOld;
                BaseParameter.BaseModel = result.BaseModel;
                await SyncCopyAsync(BaseParameter);
            }
            return result;
        }
        public virtual async Task<BaseResult<BOM>> SyncCopyAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            if (BaseParameter != null && BaseParameter.BaseModel != null && BaseParameter.BaseModel.ID > 0)
            {
                var ListBOMDetail = await _BOMDetailRepository.GetByParentIDToListAsync(BaseParameter.ID);
                foreach (var item in ListBOMDetail)
                {
                    item.ID = 0;
                    item.ParentID = BaseParameter.BaseModel.ID;
                    var BaseParameterBOMDetail = new BaseParameter<BOMDetail>();
                    BaseParameterBOMDetail.BaseModel = item;
                    await _BOMDetailService.SaveAsync(BaseParameterBOMDetail);
                }
                var ListBOM = await _BOMRepository.GetByParentIDToListAsync(BaseParameter.ID);
                foreach (var item in ListBOM)
                {
                    item.ID = 0;
                    item.ParentID = BaseParameter.BaseModel.ID;
                    var BaseParameterBOM = new BaseParameter<BOM>();
                    BaseParameterBOM.BaseModel = item;
                    await SaveAsync(BaseParameterBOM);
                }
                var ListBOMTerm = await _BOMTermService.GetByCondition(o => o.ParentID == BaseParameter.ID).ToListAsync();
                foreach (var item in ListBOMTerm)
                {
                    item.ID = 0;
                    item.ParentID = BaseParameter.BaseModel.ID;
                    var BaseParameterBOMTerm = new BaseParameter<BOMTerm>();
                    BaseParameterBOMTerm.BaseModel = item;
                    await _BOMTermService.SaveAsync(BaseParameterBOMTerm);
                }
                var ListBOMStage = await _BOMStageService.GetByCondition(o => o.ParentID == BaseParameter.ID).ToListAsync();
                foreach (var item in ListBOMStage)
                {
                    item.ID = 0;
                    item.ParentID = BaseParameter.BaseModel.ID;
                    var BaseParameterBOMStage = new BaseParameter<BOMStage>();
                    BaseParameterBOMStage.BaseModel = item;
                    await _BOMStageService.SaveAsync(BaseParameterBOMStage);
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<BOM>> Update2026Async(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            if (BaseParameter.List != null && BaseParameter.List.Count > 0)
            {
                for (var i = 0; i < BaseParameter.List.Count; i++)
                {
                    BaseParameter.List[i].CompanyID = 0;
                    BaseParameter.List[i].Active = false;
                    BaseParameter.List[i].ParentID = -1;
                }
                result.Count = await _BOMRepository.UpdateRangeAsync(BaseParameter.List);
            }
            return result;
        }
        public override async Task<BaseResult<BOM>> GetBySearchStringToListAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                result.List = await GetByCondition(o => (!string.IsNullOrEmpty(o.Code) && o.Code.Contains(BaseParameter.SearchString)) || (!string.IsNullOrEmpty(o.MaterialCode) && o.MaterialCode.Contains(BaseParameter.SearchString)) || (o.MaterialID > 0 && o.MaterialID.ToString().Contains(BaseParameter.SearchString))).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<BOM>> SyncAutoCodeByBOMIDsAsync(List<long> bomIDs, bool overwriteExisting = false)
        {
            var result = new BaseResult<BOM>();
            var normalizedBOMIDs = (bomIDs ?? new List<long>()).Where(o => o > 0).Distinct().ToList();
            if (normalizedBOMIDs.Count == 0)
            {
                Console.WriteLine("[BOMService.SyncAutoCodeByBOMIDsAsync] No BOM IDs provided.");
                return result;
            }

            var ListBOM = await GetByCondition(o => normalizedBOMIDs.Contains(o.ID) && o.ParentID == null).ToListAsync();
            if (ListBOM.Count == 0)
            {
                Console.WriteLine($"[BOMService.SyncAutoCodeByBOMIDsAsync] No root BOMs found for Requested={normalizedBOMIDs.Count}");
                return result;
            }

            var ListPartNoList = await _PartNoListRepository.GetAllToListAsync();
            var ListDrawingECN = await _DrawingECNRepository.GetAllToListAsync();
            var ListVehicleRegistration = await _VehicleRegistrationRepository.GetAllToListAsync();
            var ListCarMarker = await _CarMarkerRepository.GetAllToListAsync();
            var ListSubModel = await _SubModelRepository.GetAllToListAsync();
            var ListOEM = await _OEMRepository.GetAllToListAsync();

            foreach (var BOM in ListBOM)
            {
                var ListPartNoListChild = ListPartNoList.Where(o => o.Code == BOM.MaterialCode && o.ParentId > 0 && o.IsActive == 1).ToList();
                var ListMatchedChild = new List<PartNoList>();
                foreach (var PartNoListChild in ListPartNoListChild)
                {
                    var PartNoListParent = ListPartNoList.FirstOrDefault(o => o.Id == PartNoListChild.ParentId && o.CompanyId == BOM.CompanyID);
                    if (PartNoListParent != null && ListDrawingECN.Any(o => o.PartNoListId == PartNoListParent.Id && o.DJECN == BOM.Code))
                    {
                        ListMatchedChild.Add(PartNoListChild);
                    }
                }

                if (ListMatchedChild.Count != 1)
                {
                    Console.WriteLine($"[BOMService.SyncAutoCodeByBOMIDsAsync] {(ListMatchedChild.Count == 0 ? "NoRADMatch" : "AmbiguousRADMatch")} BOMID={BOM.ID} MaterialCode={BOM.MaterialCode} BOMCode={BOM.Code} Matches={ListMatchedChild.Count}");
                    continue;
                }

                var SelectedChild = ListMatchedChild[0];
                var SelectedParent = ListPartNoList.FirstOrDefault(o => o.Id == SelectedChild.ParentId && o.CompanyId == BOM.CompanyID);
                if (SelectedParent == null)
                {
                    Console.WriteLine($"[BOMService.SyncAutoCodeByBOMIDsAsync] ParentNotFound BOMID={BOM.ID} MaterialCode={BOM.MaterialCode} BOMCode={BOM.Code}");
                    continue;
                }

                var UpdatedFields = new List<string>();
                SyncCodeField(BOM.Code01, SelectedParent.Code, overwriteExisting, value => BOM.Code01 = value, "Code01", UpdatedFields);
                SyncCodeField(BOM.Code02, SelectedParent.Name, overwriteExisting, value => BOM.Code02 = value, "Code02", UpdatedFields);

                var VehicleRegistration = ListVehicleRegistration.FirstOrDefault(o => o.Id == SelectedParent.VehicleRegistrationId);
                var CarMarker = VehicleRegistration != null ? ListCarMarker.FirstOrDefault(o => o.Id == VehicleRegistration.CarMarkerId) : null;
                var SubModel = ListSubModel.FirstOrDefault(o => o.Id == SelectedParent.SubModelId);
                var OEM = ListOEM.FirstOrDefault(o => o.Id == SelectedParent.OEMId);
                if (CarMarker != null)
                {
                    SyncCodeField(BOM.Code03, CarMarker.Code, overwriteExisting, value => BOM.Code03 = value, "Code03", UpdatedFields);
                    SyncCodeField(BOM.Code04, CarMarker.Name, overwriteExisting, value => BOM.Code04 = value, "Code04", UpdatedFields);
                }
                if (VehicleRegistration != null)
                {
                    SyncCodeField(BOM.Code05, VehicleRegistration.VehicleCode, overwriteExisting, value => BOM.Code05 = value, "Code05", UpdatedFields);
                    SyncCodeField(BOM.Code06, VehicleRegistration.VehicleName, overwriteExisting, value => BOM.Code06 = value, "Code06", UpdatedFields);
                }
                if (SubModel != null)
                {
                    SyncCodeField(BOM.Code07, SubModel.Code, overwriteExisting, value => BOM.Code07 = value, "Code07", UpdatedFields);
                }
                if (OEM != null)
                {
                    SyncCodeField(BOM.Code08, OEM.Code, overwriteExisting, value => BOM.Code08 = value, "Code08", UpdatedFields);
                    SyncCodeField(BOM.OriginalEquipmentManufacturer, OEM.Code, overwriteExisting, value => BOM.OriginalEquipmentManufacturer = value, "OriginalEquipmentManufacturer", UpdatedFields);
                }

                if (UpdatedFields.Count > 0)
                {
                    await _BOMRepository.UpdateAsync(BOM);
                }
                Console.WriteLine($"[BOMService.SyncAutoCodeByBOMIDsAsync] {(UpdatedFields.Count > 0 ? "Updated" : "NoEmptyFields")} BOMID={BOM.ID} MaterialCode={BOM.MaterialCode} BOMCode={BOM.Code} Fields={string.Join(",", UpdatedFields)}");
            }

            Console.WriteLine($"[BOMService.SyncAutoCodeByBOMIDsAsync] Completed Requested={normalizedBOMIDs.Count} Found={ListBOM.Count}");
            return result;
        }

        private static void SyncCodeField(string? currentValue, string? sourceValue, bool overwriteExisting, Action<string> setValue, string fieldName, List<string> updatedFields)
        {
            if (string.IsNullOrWhiteSpace(sourceValue))
            {
                return;
            }

            bool hasCurrentValue = !string.IsNullOrWhiteSpace(currentValue);
            if (!hasCurrentValue || (overwriteExisting && !string.Equals(currentValue, sourceValue, StringComparison.Ordinal)))
            {
                setValue(sourceValue);
                updatedFields.Add(fieldName);
            }
        }

        public virtual async Task<BaseResult<BOM>> SyncRADInfoByCompanyIDAsync(long CompanyID)
        {
            if (CompanyID <= 0)
            {
                return new BaseResult<BOM>
                {
                    StatusCode = 400,
                    Message = "Vui lòng chọn công ty trước khi đồng bộ từ RAD."
                };
            }

            var BOMQuery = _BOMRepository.GetByCondition(o => o.CompanyID == CompanyID && o.ParentID == null);
            var ListBOM = await BOMQuery
                .Where(o => o.MaterialCode != null && o.MaterialCode != "" && o.Code != null && o.Code != "")
                .Select(o => new { o.ID, o.MaterialCode, o.Code })
                .ToListAsync();
            if (ListBOM.Count == 0)
            {
                await SyncDongJinCodeBOMDetailsByCompanyIDAsync(CompanyID);
                return new BaseResult<BOM> { StatusCode = 200 };
            }

            var ListPartNoList = await _PartNoListRepository.GetAllToListAsync();
            var ListDrawingECN = await _DrawingECNRepository.GetAllToListAsync();
            var ListVehicleRegistration = await _VehicleRegistrationRepository.GetAllToListAsync();
            var ListCarMarker = await _CarMarkerRepository.GetAllToListAsync();
            var ListSubModel = await _SubModelRepository.GetAllToListAsync();
            var ListOEM = await _OEMRepository.GetAllToListAsync();

            var MatchingParents = from Child in ListPartNoList
                                  where Child.ParentId > 0 && Child.IsActive == 1
                                  join Parent in ListPartNoList.Where(o => o.CompanyId == CompanyID)
                                      on (long?)Child.ParentId equals (long?)Parent.Id
                                  join ECN in ListDrawingECN
                                      on (long?)Parent.Id equals (long?)ECN.PartNoListId into ParentECNs
                                  from DJECN in ParentECNs.Select(o => o.DJECN).Distinct()
                                  where !string.IsNullOrWhiteSpace(DJECN)
                                  select new { Child.Code, DJECN, Parent };
            var ParentsByMaterialAndECN = MatchingParents.ToLookup(o => (o.Code, o.DJECN), o => o.Parent);

            foreach (var BOMGroup in ListBOM.GroupBy(o => (o.MaterialCode, o.Code)))
            {
                var ListMatchedParent = ParentsByMaterialAndECN[BOMGroup.Key].Take(2).ToList();
                if (ListMatchedParent.Count != 1)
                {
                    continue;
                }

                var Parent = ListMatchedParent[0];
                var Vehicle = ListVehicleRegistration.FirstOrDefault(o => o.Id == Parent.VehicleRegistrationId);
                var CarMarker = ListCarMarker.FirstOrDefault(o => o.Id == Vehicle?.CarMarkerId);
                var SubModel = ListSubModel.FirstOrDefault(o => o.Id == Parent.SubModelId);
                var OEM = ListOEM.FirstOrDefault(o => o.Id == Parent.OEMId);
                var L0Code = Parent.Code;
                var L0Name = Parent.Name;
                var CarMarkerCode = CarMarker?.Code;
                var CarMarkerName = CarMarker?.Name;
                var VehicleCode = Vehicle?.VehicleCode;
                var VehicleName = Vehicle?.VehicleName;
                var SubModelCode = SubModel?.Code;
                var OEMCode = OEM?.Code;
                var (MaterialCode, ECNCode) = BOMGroup.Key;

                foreach (var BOMIDs in BOMGroup.Select(o => o.ID).Chunk(500))
                {
                    // Preserve the current database value when RAD has no value for that field.
                    await BOMQuery
                        .Where(o => BOMIDs.Contains(o.ID) && o.MaterialCode == MaterialCode && o.Code == ECNCode)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(o => o.Code01, o => string.IsNullOrWhiteSpace(L0Code) ? o.Code01 : L0Code)
                            .SetProperty(o => o.Code02, o => string.IsNullOrWhiteSpace(L0Name) ? o.Code02 : L0Name)
                            .SetProperty(o => o.Code03, o => string.IsNullOrWhiteSpace(CarMarkerCode) ? o.Code03 : CarMarkerCode)
                            .SetProperty(o => o.Code04, o => string.IsNullOrWhiteSpace(CarMarkerName) ? o.Code04 : CarMarkerName)
                            .SetProperty(o => o.Code05, o => string.IsNullOrWhiteSpace(VehicleCode) ? o.Code05 : VehicleCode)
                            .SetProperty(o => o.Code06, o => string.IsNullOrWhiteSpace(VehicleName) ? o.Code06 : VehicleName)
                            .SetProperty(o => o.Code07, o => string.IsNullOrWhiteSpace(SubModelCode) ? o.Code07 : SubModelCode)
                            .SetProperty(o => o.Code08, o => string.IsNullOrWhiteSpace(OEMCode) ? o.Code08 : OEMCode)
                            .SetProperty(o => o.OriginalEquipmentManufacturer,
                                o => string.IsNullOrWhiteSpace(OEMCode) ? o.OriginalEquipmentManufacturer : OEMCode));
                }
            }

            await SyncDongJinCodeBOMDetailsByCompanyIDAsync(CompanyID);
            return new BaseResult<BOM> { StatusCode = 200 };
        }

        private async Task SyncDongJinCodeBOMDetailsByCompanyIDAsync(long CompanyID)
        {
            const string RADSource = "RAD";
            const int BOMBatchSize = 50;
            var LogPrefix = $"[SyncDongJinCodeBOMDetail] CompanyID={CompanyID}";
            Console.WriteLine($"{LogPrefix} Bắt đầu");

            var BOMs = _BOMRepository.GetByCondition(o => o.CompanyID == CompanyID
                && o.Active == true && o.IsFinishGoods == true && o.Code != null && o.MaterialCode != null);
            var Materials = _MaterialRepository.GetByCondition(o => true);
            var Conversions = _MaterialConvertRepository.GetByCondition(o => true);
            var MismatchedDetails = _BOMDetailRepository.GetByCondition(o =>
                !string.IsNullOrWhiteSpace(o.Name)
                && Materials.Any(material => (long?)material.ID == o.MaterialID02
                    && (material.Source == null || material.Source != RADSource || o.MaterialCode02 != material.Code))
                && Conversions.Any(conversion => conversion.ParentID == o.MaterialID02 && conversion.Code == o.Name));
            var MaterialMatches =
                from Conversion in Conversions
                join Material in Materials on Conversion.ParentID equals (long?)Material.ID
                where Material.Source == RADSource && Material.ID > 0 && !string.IsNullOrWhiteSpace(Material.Code)
                    && Conversion.Code != null && Conversion.Code != ""
                    && Conversion.CompanyID != null && Material.CompanyID == Conversion.CompanyID
                orderby Material.UpdateDate descending, Material.ID descending
                select new { Material, ChildCode = Conversion.Code };

            var BOMCount = await BOMs.CountAsync();
            var ListBOMID = await BOMs.Where(o => MismatchedDetails.Any(detail => detail.ParentID == o.ID))
                .OrderBy(o => o.ID).Select(o => o.ID).ToListAsync();
            Console.WriteLine($"{LogPrefix} BOM đủ điều kiện={BOMCount}; BOM có chi tiết lệch={ListBOMID.Count}");

            var BatchCount = 0;
            var UpdatedCount = 0;
            foreach (var BOMIDs in ListBOMID.Chunk(BOMBatchSize))
            {
                var Candidates =
                    from Detail in MismatchedDetails
                    where Detail.ParentID.HasValue && BOMIDs.Contains(Detail.ParentID.Value)
                        && BOMs.Any(bom => (long?)bom.ID == Detail.ParentID)
                    // Giữ cha RAD hiện tại nếu vẫn hợp lệ; nếu không, chọn cha hợp lệ mới nhất.
                    let CurrentMaterialIsValid = MaterialMatches.Any(o =>
                        o.ChildCode == Detail.Name && (long?)o.Material.ID == Detail.MaterialID02)
                    select new
                    {
                        Detail,
                        MaterialID = MaterialMatches
                            .Where(o => o.ChildCode == Detail.Name
                                && (!CurrentMaterialIsValid || (long?)o.Material.ID == Detail.MaterialID02))
                            .Select(o => (long?)o.Material.ID).FirstOrDefault(),
                        MaterialCode = MaterialMatches
                            .Where(o => o.ChildCode == Detail.Name
                                && (!CurrentMaterialIsValid || (long?)o.Material.ID == Detail.MaterialID02))
                            .Select(o => o.Material.Code).FirstOrDefault()
                    };

                var BatchUpdatedCount = await Candidates.Where(o => o.MaterialID.HasValue)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(o => o.Detail.MaterialID02, o => o.MaterialID)
                        .SetProperty(o => o.Detail.MaterialCode02, o => o.MaterialCode));
                BatchCount++;
                UpdatedCount += BatchUpdatedCount;
                Console.WriteLine($"{LogPrefix} Lô {BatchCount}: BOM={BOMIDs.Length}; BOMDetail đã cập nhật={BatchUpdatedCount}");
            }
            Console.WriteLine($"{LogPrefix} Hoàn tất: số lô={BatchCount}; BOMDetail đã cập nhật={UpdatedCount}");
        }

        public virtual async Task<BaseResult<BOM>> CreateAutoAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            var ListBOMDetail = await _BOMDetailRepository.GetAllToListAsync();
            var ListMaterial = await _MaterialRepository.GetAllToListAsync();
            for (int i = 0; i < ListBOMDetail.Count; i++)
            {
                var Material = ListMaterial.Where(o => o.CompanyID == ListBOMDetail[i].CompanyID && o.Code == ListBOMDetail[i].MaterialCode01).FirstOrDefault();
                if (Material != null && Material.ID > 0)
                {
                    ListBOMDetail[i].MaterialID01 = Material.ID;
                }
                Material = ListMaterial.Where(o => o.CompanyID == ListBOMDetail[i].CompanyID && o.Code == ListBOMDetail[i].MaterialCode02).FirstOrDefault();
                if (Material != null && Material.ID > 0)
                {
                    ListBOMDetail[i].MaterialID02 = Material.ID;
                }
                Material = ListMaterial.Where(o => o.CompanyID == ListBOMDetail[i].CompanyID && o.Code == ListBOMDetail[i].MaterialCodeRoot).FirstOrDefault();
                if (Material != null && Material.ID > 0)
                {
                    ListBOMDetail[i].MaterialIDRoot = Material.ID;
                }
            }
            await _BOMDetailRepository.UpdateRangeAsync(ListBOMDetail);
            var ListBOM = await _BOMRepository.GetByCondition(o => o.ParentID == null).ToListAsync();
            var ListPartNoList = await _PartNoListRepository.GetAllToListAsync();
            var ListVehicleRegistration = await _VehicleRegistrationRepository.GetAllToListAsync();
            var ListCarMarker = await _CarMarkerRepository.GetAllToListAsync();
            var ListSubModel = await _SubModelRepository.GetAllToListAsync();
            var ListOEM = await _OEMRepository.GetAllToListAsync();

            for (var i = 0; i < ListBOM.Count; i++)
            {
                var PartNoList = ListPartNoList.Where(o => o.Code == ListBOM[i].MaterialCode && o.ParentId > 0).FirstOrDefault();
                if (PartNoList != null && PartNoList.Id > 0 && PartNoList.ParentId > 0)
                {
                    var PartNoListParent = ListPartNoList.Where(o => o.Id == PartNoList.ParentId).FirstOrDefault();
                    if (PartNoListParent != null && PartNoListParent.Id > 0)
                    {
                        ListBOM[i].Code01 = PartNoListParent.Code;
                        ListBOM[i].Code02 = PartNoListParent.Name;
                        var VehicleRegistration = ListVehicleRegistration.Where(o => o.Id == PartNoListParent.VehicleRegistrationId).FirstOrDefault();
                        if (VehicleRegistration != null && VehicleRegistration.Id > 0)
                        {
                            ListBOM[i].Code05 = VehicleRegistration.VehicleCode;
                            ListBOM[i].Code06 = VehicleRegistration.VehicleName;
                            var CarMarker = ListCarMarker.Where(o => o.Id == VehicleRegistration.CarMarkerId).FirstOrDefault();
                            if (CarMarker != null && CarMarker.Id > 0)
                            {
                                ListBOM[i].Code03 = CarMarker.Code;
                                ListBOM[i].Code04 = CarMarker.Name;
                            }
                        }
                        var SubModel = ListSubModel.Where(o => o.Id == PartNoListParent.SubModelId).FirstOrDefault();
                        if (SubModel != null && SubModel.Id > 0)
                        {
                            ListBOM[i].Code07 = SubModel.Code;
                        }
                        var OEM = ListOEM.Where(o => o.Id == PartNoListParent.OEMId).FirstOrDefault();
                        if (OEM != null && OEM.Id > 0)
                        {
                            ListBOM[i].Code08 = OEM.Code;
                            ListBOM[i].OriginalEquipmentManufacturer = ListBOM[i].Code08;
                        }
                    }
                }
            }
            await _BOMRepository.UpdateRangeAsync(ListBOM);
            var sql = @"UPDATE BOMDetail join BOM ON BOMDetail.ParentID=BOM.ID SET BOMDetail.OriginalEquipmentManufacturer=BOM.OriginalEquipmentManufacturer";
            await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);
            return result;
        }
        public virtual async Task<BaseResult<BOM>> GetByCode_MaterialCodeToListAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            if (!string.IsNullOrEmpty(BaseParameter.Code) && !string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                BaseParameter.Code = BaseParameter.Code.Trim();
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                result.BaseModel = await GetByCondition(o => o.Code == BaseParameter.SearchString && o.MaterialCode == BaseParameter.Code).FirstOrDefaultAsync();
            }
            if (result.BaseModel == null)
            {
                result.BaseModel = new BOM();
            }
            return result;
        }
        public virtual async Task<BaseResult<BOM>> GetByCompanyID_Code_MaterialCodeToListAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            if (!string.IsNullOrEmpty(BaseParameter.Code) && !string.IsNullOrEmpty(BaseParameter.SearchString) && BaseParameter.CompanyID > 0)
            {
                BaseParameter.Code = BaseParameter.Code.Trim();
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                result.BaseModel = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Code == BaseParameter.SearchString && o.MaterialCode == BaseParameter.Code).FirstOrDefaultAsync();
            }
            if (result.BaseModel == null)
            {
                result.BaseModel = new BOM();
            }
            return result;
        }
        public override async Task<BaseResult<BOM>> GetByParentIDToListAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            result.List = new List<BOM>();
            if (BaseParameter.ParentID > 0)
            {
                result.List = await GetByCondition(o => o.ParentID == BaseParameter.ParentID).ToListAsync();
                if (result.List.Count == 0)
                {
                    result.List = await GetByCondition(o => o.ParentID01 == BaseParameter.ParentID).ToListAsync();
                }
                if (result.List.Count == 0)
                {
                    result.List = await GetByCondition(o => o.ParentID02 == BaseParameter.ParentID).ToListAsync();
                }
                if (result.List.Count == 0)
                {
                    result.List = await GetByCondition(o => o.ParentID03 == BaseParameter.ParentID).ToListAsync();
                }
                if (result.List.Count == 0)
                {
                    result.List = await GetByCondition(o => o.ParentID04 == BaseParameter.ParentID).ToListAsync();
                }
                if (result.List.Count > 0)
                {
                    var ListBOMID = result.List.Select(o => o.ID).ToList();
                    var ListBOM = await GetByCondition(o => ListBOMID.Contains(o.ID)).ToListAsync();
                    var ListBOMDetail = await _BOMDetailRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0)).ToListAsync();
                    for (int i = 0; i < result.List.Count; i++)
                    {
                        var ListBOMDetailSub = ListBOMDetail.Where(o => o.ParentID == result.List[i].ID).ToList();
                        result.List[i].RawMaterialCount = ListBOMDetailSub.Count;
                        var ListBOMSub = ListBOM.Where(o => o.ParentID == result.List[i].ID).ToList();
                        if (ListBOMSub.Count == 0)
                        {
                            ListBOMSub = ListBOM.Where(o => o.ParentID01 == result.List[i].ID).ToList();
                        }
                        if (ListBOMSub.Count == 0)
                        {
                            ListBOMSub = ListBOM.Where(o => o.ParentID02 == result.List[i].ID).ToList();
                        }
                        if (ListBOMSub.Count == 0)
                        {
                            ListBOMSub = ListBOM.Where(o => o.ParentID03 == result.List[i].ID).ToList();
                        }
                        if (ListBOMSub.Count == 0)
                        {
                            ListBOMSub = ListBOM.Where(o => o.ParentID04 == result.List[i].ID).ToList();
                        }
                        result.List[i].BOMCount = ListBOMSub.Count();
                    }
                    result.Count = await _BOMRepository.UpdateRangeAsync(result.List);
                }
                var List = ListSort2026(result.List);
                if (List.Count > 0)
                {
                    result.List = List;
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<BOM>> GetByCompanyID_SearchStringToListAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            result.List = new List<BOM>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString) && BaseParameter.CompanyID > 0)
            {
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                if (BaseParameter.SearchString.Split(';').Length > 1)
                {
                    var ListSearchString = BaseParameter.SearchString.Split(';').ToList();
                    result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && (ListSearchString.Contains(o.Code) || ListSearchString.Contains(o.MaterialCode))).OrderByDescending(o => o.UpdateDate).ThenByDescending(o => o.Date).ToListAsync();
                }
                else
                {
                    result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && (!string.IsNullOrEmpty(o.OriginalEquipmentManufacturer) && o.OriginalEquipmentManufacturer.ToLower().Contains(BaseParameter.SearchString.ToLower()))).OrderByDescending(o => o.UpdateDate).ThenByDescending(o => o.Date).ToListAsync();
                    if (result.List.Count == 0)
                    {
                        result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && ((!string.IsNullOrEmpty(o.Code05) && o.Code05.ToLower().Contains(BaseParameter.SearchString.ToLower())))).OrderByDescending(o => o.UpdateDate).ThenByDescending(o => o.Date).ToListAsync();
                    }
                    if (result.List.Count == 0)
                    {
                        result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && ((!string.IsNullOrEmpty(o.Code) && o.Code.ToLower().Contains(BaseParameter.SearchString.ToLower())))).OrderByDescending(o => o.UpdateDate).ThenByDescending(o => o.Date).ToListAsync();
                    }
                    if (result.List.Count == 0)
                    {
                        result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && (!string.IsNullOrEmpty(o.MaterialCode) && o.MaterialCode.ToLower().Contains(BaseParameter.SearchString.ToLower()))).OrderByDescending(o => o.UpdateDate).ThenByDescending(o => o.Date).ToListAsync();
                    }
                    if (result.List.Count == 0)
                    {
                        result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && (!string.IsNullOrEmpty(o.ParentName) && o.ParentName.ToLower().Contains(BaseParameter.SearchString.ToLower()))).OrderByDescending(o => o.UpdateDate).ThenByDescending(o => o.Date).ToListAsync();
                    }
                    if (result.List.Count == 0)
                    {
                        result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.UpdateUserCode == BaseParameter.SearchString).OrderByDescending(o => o.UpdateDate).ThenByDescending(o => o.Date).ToListAsync();
                    }
                    if (result.List.Count == 0)
                    {
                        result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && !string.IsNullOrEmpty(o.UpdateUserName) && o.UpdateUserName.ToLower().Contains(BaseParameter.SearchString.ToLower())).OrderByDescending(o => o.UpdateDate).ThenByDescending(o => o.Date).ToListAsync();
                    }
                    if (result.List.Count == 0)
                    {
                        var ListBOMDetail = await _BOMDetailRepository.GetByCondition(o => o.Active == true && o.ParentID > 0 && !string.IsNullOrEmpty(o.Vehicle) && o.Vehicle.ToLower().Contains(BaseParameter.SearchString.ToLower())).ToListAsync();
                        var ListBOMDetailParentID = ListBOMDetail.Select(o => o.ParentID).Distinct().ToList();
                        result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && ListBOMDetailParentID.Contains(o.ID)).ToListAsync();
                    }
                    if (result.List.Count == 0)
                    {
                        if (BaseParameter.SearchString.Split(' ').Length > 1)
                        {
                            var ListSearchString = BaseParameter.SearchString.Split(' ').ToList();
                            result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && (ListSearchString.Contains(o.Code) || ListSearchString.Contains(o.MaterialCode))).OrderByDescending(o => o.UpdateDate).ThenByDescending(o => o.Date).ToListAsync();
                        }
                    }
                }
                if (BaseParameter.IsShow == true)
                {
                    result.List = result.List.Where(o => o.ParentID == null).ToList();
                }
                if (BaseParameter.Active == true)
                {
                    result.List = result.List.Where(o => o.Active == BaseParameter.Active).ToList();
                }
                if (BaseParameter.IsUpload == true)
                {
                    var List = result.List;
                    var ListMaterialID = List.Select(o => o.MaterialID).Distinct().ToList();
                    result.List = new List<BOM>();
                    foreach (var MaterialID in ListMaterialID)
                    {
                        var BOM = List.Where(o => o.MaterialID == MaterialID).OrderByDescending(o => o.Date).FirstOrDefault();
                        if (BOM != null && BOM.ID > 0)
                        {
                            result.List.Add(BOM);
                        }
                    }
                }
            }
            result.List = await SyncCountAsync(result.List);
            return result;
        }
        public virtual async Task<BaseResult<BOM>> GetByCompanyID_PageAndPageSizeToListAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            result.List = new List<BOM>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.Page > -1 && BaseParameter.PageSize > -1)
            {
                result.List = await GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID && o.ParentID == null).OrderByDescending(o => o.UpdateDate).ThenByDescending(o => o.Date).Skip(BaseParameter.Page.Value * BaseParameter.PageSize.Value).Take(BaseParameter.PageSize.Value).ToListAsync();
            }
            result.List = await SyncCountAsync(result.List);
            return result;
        }
        public virtual async Task<BaseResult<BOM>> GetByCompanyID_PageAndPageSizeToListAsync20261217(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM> { List = new List<BOM>(), Count = 0 };
            if (!(BaseParameter?.CompanyID > 0) || !(BaseParameter.Page >= 0)
                || !(BaseParameter.PageSize > 0) || BaseParameter.PageSize > 1000)
                return result;

            var Query = GetByCondition(o => o.CompanyID == BaseParameter.CompanyID);
            if (BaseParameter.IsShow == true)
                Query = Query.Where(o => o.ParentID == null);
            if (BaseParameter.Active == true)
                Query = Query.Where(o => o.Active == true);

            var Search = BaseParameter.SearchString?.Trim();
            if (!string.IsNullOrEmpty(Search))
            {
                if (Search.Contains(';'))
                {
                    var Codes = Search.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                    Query = Query.Where(o => Codes.Contains(o.MaterialCode) || Codes.Contains(o.Code));
                }
                else
                {
                    var Keyword = Search.ToLower();
                    var Codes = Search.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    var VehicleMatches = _BOMDetailRepository.GetByCondition(o => o.Active == true
                        && o.Vehicle != null && o.Vehicle.ToLower().Contains(Keyword)).Select(o => o.ParentID);
                    Query = Query.Where(o => (o.OriginalEquipmentManufacturer != null && o.OriginalEquipmentManufacturer.ToLower().Contains(Keyword))
                        || (o.Code05 != null && o.Code05.ToLower().Contains(Keyword))
                        || (o.Code != null && o.Code.ToLower().Contains(Keyword))
                        || (o.MaterialCode != null && o.MaterialCode.ToLower().Contains(Keyword))
                        || (o.ParentName != null && o.ParentName.ToLower().Contains(Keyword))
                        || o.UpdateUserCode == Search
                        || (o.UpdateUserName != null && o.UpdateUserName.ToLower().Contains(Keyword))
                        || VehicleMatches.Contains(o.ID)
                        || (Codes.Length > 1 && (Codes.Contains(o.Code) || Codes.Contains(o.MaterialCode))));
                }
            }
            var MaterialGroups = Query.GroupBy(o => o.MaterialID);
            result.Count = BaseParameter.IsUpload == true
                ? await MaterialGroups.Select(group => group.Key).CountAsync()
                : await Query.CountAsync();
            long Offset = (long)BaseParameter.Page.Value * BaseParameter.PageSize.Value;
            if (Offset >= result.Count.Value)
                return result;
            if (BaseParameter.IsUpload == true)
            {
                var LatestDates = MaterialGroups.Select(group => new
                {
                    MaterialID = group.Key,
                    Date = group.Max(o => o.Date)
                });
                // Chỉ so ID giữa các BOM cùng ngày mới nhất; nhóm không có ngày vẫn lấy ID lớn nhất.
                var LatestIDs = from bom in Query
                                from latest in LatestDates
                                where (bom.MaterialID == latest.MaterialID || (bom.MaterialID == null && latest.MaterialID == null))
                                   && (bom.Date == latest.Date || (bom.Date == null && latest.Date == null))
                                group bom by bom.MaterialID into candidates
                                select candidates.Max(o => o.ID);
                Query = from bom in _BOMRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID)
                        join id in LatestIDs on bom.ID equals id
                        select bom;
            }
            var List = await Query.OrderByDescending(o => o.UpdateDate).ThenByDescending(o => o.Date).ThenByDescending(o => o.ID)
                .Skip((int)Offset).Take(BaseParameter.PageSize.Value).ToListAsync();
            result.List = await SyncCountAsync(List);
            return result;
        }
        public override async Task<BaseResult<BOM>> GetByIDAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            result.BaseModel = await _BOMRepository.GetByIDAsync(BaseParameter.ID);
            if (result.BaseModel.ID > 0)
            {
                result.List = new List<BOM>();
                result.List.Add(result.BaseModel);
                result.List = await SyncCountAsync(result.List);
            }
            return result;
        }
        private async Task<List<BOM>> SyncCountAsync(List<BOM> List)
        {
            int result = 0;
            if (List.Count > 0)
            {
                var ListBOMID = List.Select(o => o.ID).ToList();
                var ListBOMDetail = await _BOMDetailRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0)).ToListAsync();
                var ListBOM = await GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0)).ToListAsync();
                if (ListBOM.Count == 0)
                {
                    ListBOM = await GetByCondition(o => ListBOMID.Contains(o.ParentID01 ?? 0)).ToListAsync();
                }
                if (ListBOM.Count == 0)
                {
                    ListBOM = await GetByCondition(o => ListBOMID.Contains(o.ParentID02 ?? 0)).ToListAsync();
                }
                if (ListBOM.Count == 0)
                {
                    ListBOM = await GetByCondition(o => ListBOMID.Contains(o.ParentID03 ?? 0)).ToListAsync();
                }
                if (ListBOM.Count == 0)
                {
                    ListBOM = await GetByCondition(o => ListBOMID.Contains(o.ParentID04 ?? 0)).ToListAsync();
                }
                for (int i = 0; i < List.Count; i++)
                {
                    var ListBOMDetailSub = ListBOMDetail.Where(o => o.ParentID == List[i].ID).ToList();
                    List[i].RawMaterialCount = ListBOMDetailSub.Count;
                    var ListBOMSub = ListBOM.Where(o => o.ParentID == List[i].ID).ToList();
                    if (ListBOMSub.Count == 0)
                    {
                        ListBOMSub = ListBOM.Where(o => o.ParentID01 == List[i].ID).ToList();
                    }
                    if (ListBOMSub.Count == 0)
                    {
                        ListBOMSub = ListBOM.Where(o => o.ParentID02 == List[i].ID).ToList();
                    }
                    if (ListBOMSub.Count == 0)
                    {
                        ListBOMSub = ListBOM.Where(o => o.ParentID03 == List[i].ID).ToList();
                    }
                    if (ListBOMSub.Count == 0)
                    {
                        ListBOMSub = ListBOM.Where(o => o.ParentID04 == List[i].ID).ToList();
                    }
                    List[i].BOMCount = ListBOMSub.Count();

                }
                result = await _BOMRepository.UpdateRangeAsync(List);
            }
            return List;
        }
        public virtual async Task<BaseResult<BOM>> ExportBOMLeadByIDToExcelAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            if (BaseParameter.ID > 0)
            {
                result.BaseModel = await GetByCondition(o => o.ID == BaseParameter.ID).FirstOrDefaultAsync();
                if (result.BaseModel != null && result.BaseModel.ID > 0)
                {
                    result.List = await GetByCondition(o => o.ParentID == BaseParameter.ID && o.Active == true).ToListAsync();
                    if (result.List.Count > 0)
                    {
                        var ListBOMID = result.List.Select(o => o.ID).ToList();
                        var ListBOMDetail = await _BOMDetailRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0)).ToListAsync();
                        var ListBOMTerm = await _BOMTermService.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0)).ToListAsync();
                        string fileName = BaseParameter.ID + "-" + result.BaseModel.MaterialCode + "-" + result.BaseModel.Code + "-BOMLead-" + GlobalHelper.InitializationDateTimeCode0001 + ".xlsx";
                        var streamExport = new MemoryStream();
                        InitializationExcel(result.List, ListBOMDetail, ListBOMTerm, streamExport);
                        var physicalPathCreate = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, fileName);
                        using (var stream = new FileStream(physicalPathCreate, FileMode.Create))
                        {
                            streamExport.CopyTo(stream);
                        }
                        result.Message = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/" + fileName;
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<BOM>> GettrackmtimByCompanyID_PARTNO_ECN_QuantityToListAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            result.List = new List<BOM>();
            BaseParameter.Quantity = BaseParameter.Quantity ?? 0;
            if (BaseParameter.CompanyID > 0 && !string.IsNullOrEmpty(BaseParameter.Name))
            {
                var ListBOMCompany = await _BOMRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true).ToListAsync();
                BaseParameter.Name = BaseParameter.Name.Trim();
                var BOM = new BOM();
                if (!string.IsNullOrEmpty(BaseParameter.Code))
                {
                    BaseParameter.Code = BaseParameter.Code.Trim();
                    BOM = await _BOMRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID && o.Code == BaseParameter.Code && o.MaterialCode == BaseParameter.Name).OrderByDescending(o => o.Date).FirstOrDefaultAsync();
                }
                else
                {
                    BOM = await _BOMRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID && o.MaterialCode == BaseParameter.Name).OrderByDescending(o => o.Date).FirstOrDefaultAsync();
                }

                var Listtrackmtim = new List<trackmtim>();
                string MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.CompanyID.Value);
                string sql = GlobalHelper.InitializationString;
                DataSet ds = new DataSet();
                if (BaseParameter.Active == true)
                {
                    if (BOM != null && BOM.ID > 0)
                    {
                        result.List = await _BOMRepository.GetByParentIDAndActiveToListAsync(BOM.ID, true);
                        if (result.List.Count > 0)
                        {
                            result.List = ListSort(result.List);
                            var ListBOMMaterialCode = result.List.Where(o => !string.IsNullOrEmpty(o.MaterialCode)).Select(o => o.MaterialCode).Distinct().ToList();
                            var ListMaterialCode = string.Join(",", ListBOMMaterialCode);
                            ListMaterialCode = ListMaterialCode.Replace(",", "','");
                            ListMaterialCode = "'" + ListMaterialCode + "'";
                            sql = @"select * from trackmtim where RACKCODE NOT IN ('OUTPUT') AND LEAD_NM IN (" + ListMaterialCode + ") order by RACKDTM desc";
                            ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                            if (ds.Tables.Count > 0)
                            {
                                Listtrackmtim.AddRange(SQLHelper.ToList<trackmtim>(ds.Tables[0]));
                            }

                            for (int i = 0; i < result.List.Count; i++)
                            {
                                result.List[i].UpdateDate = GlobalHelper.InitializationDateTime;
                                result.List[i].Description = string.Join(",", ListBOMCompany.Where(o => o.MaterialCode == result.List[i].MaterialCode).Select(o => $"[{o.ParentName}]").Distinct().ToList());

                                result.List[i].Quantity = BaseParameter.Quantity;
                                result.List[i].RowVersion = Listtrackmtim.Where(o => o.LEAD_NM == result.List[i].MaterialCode).Sum(o => (int?)o.QTY);
                                result.List[i].SortOrder = 0;
                                if (!string.IsNullOrEmpty(result.List[i].ParentName01))
                                {
                                    var ListtrackmtimParentName = Listtrackmtim.Where(o => o.LEAD_NM == result.List[i].ParentName01).ToList();
                                    result.List[i].SortOrder = result.List[i].SortOrder + ListtrackmtimParentName.Sum(o => (int?)o.QTY);
                                }
                                if (!string.IsNullOrEmpty(result.List[i].ParentName02))
                                {
                                    var ListtrackmtimParentName = Listtrackmtim.Where(o => o.LEAD_NM == result.List[i].ParentName02).ToList();
                                    result.List[i].SortOrder = result.List[i].SortOrder + ListtrackmtimParentName.Sum(o => (int?)o.QTY);
                                }
                                if (!string.IsNullOrEmpty(result.List[i].ParentName03))
                                {
                                    var ListtrackmtimParentName = Listtrackmtim.Where(o => o.LEAD_NM == result.List[i].ParentName03).ToList();
                                    result.List[i].SortOrder = result.List[i].SortOrder + ListtrackmtimParentName.Sum(o => (int?)o.QTY);
                                }
                                if (!string.IsNullOrEmpty(result.List[i].ParentName04))
                                {
                                    var ListtrackmtimParentName = Listtrackmtim.Where(o => o.LEAD_NM == result.List[i].ParentName04).ToList();
                                    result.List[i].SortOrder = result.List[i].SortOrder + ListtrackmtimParentName.Sum(o => (int?)o.QTY);
                                }
                                result.List[i].RawMaterialCount = result.List[i].RowVersion + result.List[i].SortOrder;
                                result.List[i].BOMCount = BaseParameter.Quantity - result.List[i].RawMaterialCount;
                            }
                        }
                    }
                }
                else
                {
                    sql = @"select * from trackmtim where RACKCODE NOT IN ('OUTPUT') AND LEAD_NM IN ('" + BaseParameter.Name + "') order by RACKDTM desc";
                    ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                    if (ds.Tables.Count > 0)
                    {
                        Listtrackmtim.AddRange(SQLHelper.ToList<trackmtim>(ds.Tables[0]));
                    }

                    if (BOM == null)
                    {
                        BOM = new BOM();
                    }
                    BOM.MaterialCode = BaseParameter.Name;
                    BOM.UpdateDate = GlobalHelper.InitializationDateTime;
                    BOM.Description = string.Join(",", ListBOMCompany.Where(o => o.MaterialCode == BOM.MaterialCode).Select(o => o.ParentName).Distinct().ToList());
                    BOM.Quantity = BaseParameter.Quantity;
                    BOM.RowVersion = Listtrackmtim.Sum(o => (int?)o.QTY);
                    BOM.SortOrder = 0;
                    BOM.RawMaterialCount = BOM.RowVersion + BOM.SortOrder;
                    BOM.BOMCount = BaseParameter.Quantity - BOM.RawMaterialCount;
                    result.List.Add(BOM);
                }

                var ListBOMID = result.List.Select(o => o.ID).Distinct().ToList();
                var ListBOMDetail = await _BOMDetailRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0)).ToListAsync();
                for (int i = 0; i < result.List.Count; i++)
                {
                    result.List[i].Active = false;
                    if (result.List[i].IsLeadNo == true)
                    {
                        var ListBOMDetailSub = ListBOMDetail.Where(o => o.ParentID == result.List[i].ID).ToList();
                        var BOMDetail = ListBOMDetailSub.Where(o => !string.IsNullOrEmpty(o.Note) && o.Note.Contains("WIRE")).FirstOrDefault();
                        if (BOMDetail != null && BOMDetail.ID > 0)
                        {
                            result.List[i].LeadNo = BOMDetail.Wire;
                            result.List[i].Project = BOMDetail.Color;
                            result.List[i].Strip1 = BOMDetail.Diameter;
                            result.List[i].Strip2 = BOMDetail.Quantity02;
                        }
                        result.List[i].Item = string.Join(" , ", ListBOMDetailSub.Where(o => !string.IsNullOrEmpty(o.Note) && o.Note.Contains("Term")).Select(o => o.MaterialCode02).Distinct().ToList());
                        result.List[i].Group = string.Join(" , ", ListBOMDetailSub.Where(o => !string.IsNullOrEmpty(o.Note) && o.Note.Contains("SS")).Select(o => o.MaterialCode02).Distinct().ToList());
                        result.List[i].WLink = string.Join(" , ", ListBOMDetailSub.Where(o => !string.IsNullOrEmpty(o.Note) && o.Note.Contains("Tube")).Select(o => o.MaterialCode02).Distinct().ToList());
                        result.List[i].Combination = string.Join(", ", ListBOMDetailSub.Where(o => !string.IsNullOrEmpty(o.Note) && o.Note.Contains("Tape")).Select(o => o.MaterialCode02).Distinct().ToList());
                    }
                }
                result.ListFilter = result.List;

                if (BaseParameter.IsComplete == true)
                {
                }
                else
                {
                    result.List = result.List.OrderByDescending(o => o.BOMCount).ThenByDescending(o => o.IsLeadNo).ThenBy(o => o.MaterialCode).ToList();
                }
                //if (BaseParameter.Active == true)
                //{
                //    if (Listtrackmtim.Count > 0)
                //    {
                //        Listtrackmtim = Listtrackmtim.OrderByDescending(o => o.RACKDTM).ToList();
                //        var ListtrackmtimRACK_IDX = Listtrackmtim.Select(o => o.RACK_IDX).Distinct().ToList();
                //        var ListRACK_IDX = string.Join(",", ListtrackmtimRACK_IDX);
                //        List<trackmaster> Listtrackmaster = new List<trackmaster>();
                //        sql = @"select * from trackmaster WHERE RACK_IDX in (" + ListRACK_IDX + ")";
                //        ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                //        for (int i = 0; i < ds.Tables.Count; i++)
                //        {
                //            DataTable dt = ds.Tables[i];
                //            Listtrackmaster.AddRange(SQLHelper.ToList<trackmaster>(dt));
                //        }
                //        var ListFilter = new List<BOM>();
                //        for (int i = 0; i < result.ListFilter.Count; i++)
                //        {
                //            if (result.ListFilter[i].MaterialCode == "Y106-02.9B.ENGA")
                //            {
                //            }
                //            var Quantity = result.ListFilter[i].Quantity;
                //            if (!string.IsNullOrEmpty(result.List[i].ParentName01))
                //            {
                //                var BOMParent01 = result.List.Where(o => o.MaterialCode == result.List[i].ParentName01).FirstOrDefault();
                //                if (BOMParent01 != null && BOMParent01.ID > 0)
                //                {
                //                    Quantity = Quantity - BOMParent01.RowVersion;
                //                }
                //            }
                //            if (!string.IsNullOrEmpty(result.List[i].ParentName02))
                //            {
                //                var BOMParent02 = result.List.Where(o => o.MaterialCode == result.List[i].ParentName02).FirstOrDefault();
                //                if (BOMParent02 != null && BOMParent02.ID > 0)
                //                {
                //                    Quantity = Quantity - BOMParent02.RowVersion;
                //                }
                //            }
                //            if (!string.IsNullOrEmpty(result.List[i].ParentName03))
                //            {
                //                var BOMParent03 = result.List.Where(o => o.MaterialCode == result.List[i].ParentName03).FirstOrDefault();
                //                if (BOMParent03 != null && BOMParent03.ID > 0)
                //                {
                //                    Quantity = Quantity - BOMParent03.RowVersion;
                //                }
                //            }
                //            if (!string.IsNullOrEmpty(result.List[i].ParentName04))
                //            {
                //                var BOMParent04 = result.List.Where(o => o.MaterialCode == result.List[i].ParentName04).FirstOrDefault();
                //                if (BOMParent04 != null && BOMParent04.ID > 0)
                //                {
                //                    Quantity = Quantity - BOMParent04.RowVersion;
                //                }
                //            }
                //            if (Quantity > 0)
                //            {
                //                var ListtrackmtimSub = Listtrackmtim.Where(o => o.LEAD_NM == result.ListFilter[i].MaterialCode).ToList();
                //                if (ListtrackmtimSub.Count > 0)
                //                {
                //                    ListtrackmtimSub = ListtrackmtimSub.OrderByDescending(o => o.RACKDTM).ToList();
                //                    var ListtrackmtimRACK_IDXSub = ListtrackmtimSub.Select(o => o.RACK_IDX).Distinct().ToList();
                //                    var ListtrackmasterSub = Listtrackmaster.Where(o => ListtrackmtimRACK_IDXSub.Contains(o.RACK_IDX ?? 0)).ToList();
                //                    var RowIndex = 0;
                //                    while (Quantity > 0)
                //                    {
                //                        var trackmtim = ListtrackmtimSub[RowIndex];
                //                        if (trackmtim != null && trackmtim.TRACK_IDX > 0)
                //                        {
                //                            var ID = result.ListFilter[i].ID;
                //                            var BOMFilter = result.ListFilter.Where(o => o.ID == ID).FirstOrDefault();
                //                            if (BOMFilter != null && BOMFilter.ID > 0)
                //                            {
                //                                //BOMFilter.MaterialCode = result.ListFilter[i].MaterialCode;
                //                                //BOMFilter.ID = result.ListFilter[i].ID;
                //                                //BOMFilter.ParentID = result.ListFilter[i].ParentID;
                //                                //BOMFilter.ParentName = result.ListFilter[i].ParentName;
                //                                //BOMFilter.ParentID01 = result.ListFilter[i].ParentID01;
                //                                //BOMFilter.ParentName01 = result.ListFilter[i].ParentName01;
                //                                //BOMFilter.ParentID02 = result.ListFilter[i].ParentID02;
                //                                //BOMFilter.ParentName02 = result.ListFilter[i].ParentName02;
                //                                //BOMFilter.ParentID03 = result.ListFilter[i].ParentID03;
                //                                //BOMFilter.ParentName03 = result.ListFilter[i].ParentName03;
                //                                //BOMFilter.ParentID04 = result.ListFilter[i].ParentID04;
                //                                //BOMFilter.ParentName04 = result.ListFilter[i].ParentName04;
                //                                //BOMFilter.Quantity = result.ListFilter[i].Quantity;
                //                                //BOMFilter.IsLeadNo = result.ListFilter[i].IsLeadNo;


                //                                BOMFilter.Display = trackmtim.BARCODE_NM;
                //                                BOMFilter.BOMCount = (int)(trackmtim.QTY ?? 0);
                //                                BOMFilter.UpdateDate = trackmtim.RACKDTM;
                //                                var trackmaster = ListtrackmasterSub.Where(o => o.RACK_IDX == trackmtim.RACK_IDX).FirstOrDefault();
                //                                if (trackmaster != null && trackmaster.RACK_IDX > 0)
                //                                {
                //                                    BOMFilter.Note = trackmaster.HOOK_RACK;
                //                                }
                //                                ListFilter.Add(BOMFilter);
                //                            }
                //                            Quantity = Quantity - (decimal)(trackmtim.QTY ?? 0);
                //                            RowIndex = RowIndex + 1;
                //                            if (RowIndex >= ListtrackmtimSub.Count)
                //                            {
                //                                Quantity = 0;
                //                            }
                //                        }
                //                    }
                //                }
                //            }
                //        }
                //        result.ListFilter = ListFilter;
                //    }
                //}
            }
            return result;
        }
        public virtual async Task<BaseResult<BOM>> SyncFinishGoodsListOftrackmtimAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            if (BaseParameter.CompanyID > 0)
            {
                string MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BaseParameter.CompanyID.Value);
                string sql = @"select * from trackmtim where RACKCODE NOT IN ('OUTPUT') AND FinishGoodsList IS NULL";
                DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                var Listtrackmtim = new List<trackmtim>();
                if (ds.Tables.Count > 0)
                {
                    Listtrackmtim.AddRange(SQLHelper.ToList<trackmtim>(ds.Tables[0]));
                }
                if (Listtrackmtim.Count > 0)
                {
                    var ListBOM = await _BOMRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true).ToListAsync();
                    for (int i = 0; i < Listtrackmtim.Count; i++)
                    {
                        var ListBOMSub = ListBOM.Where(o => o.MaterialCode == Listtrackmtim[i].LEAD_NM).ToList();
                        if (ListBOMSub.Count > 0)
                        {
                            var ListBOMSubParentName = ListBOMSub.Select(o => o.ParentName).Distinct().ToList();
                            Listtrackmtim[i].FinishGoodsList = string.Join(",", ListBOMSubParentName);
                            sql = @"update trackmtim set FinishGoodsList='" + Listtrackmtim[i].FinishGoodsList + "' where TRACK_IDX=" + Listtrackmtim[i].TRACK_IDX;
                            await MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, sql);
                        }
                    }
                }
            }
            return result;
        }
        private List<BOM> ListSort(List<BOM> list)
        {
            List<BOM> ListBOMSub = new List<BOM>();
            var ListBOMLeadNo = list.Where(o => o.IsLeadNo == true && o.ParentID01 == null).OrderBy(o => o.MaterialCode).ToList();
            foreach (BOM BOMLeadNo in ListBOMLeadNo)
            {
                ListBOMSub.Add(BOMLeadNo);
            }
            var ListBOMSPST = list.Where(o => o.IsSPST == true && o.ParentID01 == null).OrderBy(o => o.MaterialCode).ToList();
            foreach (BOM BOMSPST in ListBOMSPST)
            {
                ListBOMSub.Add(BOMSPST);
                var ListBOMLeadNo01 = list.Where(o => o.IsLeadNo == true && o.ParentID01 == BOMSPST.ID && o.ParentID02 == null && o.ParentID03 == null && o.ParentID04 == null).OrderBy(o => o.MaterialCode).ToList();
                foreach (BOM BOMLeadNo01 in ListBOMLeadNo01)
                {
                    ListBOMSub.Add(BOMLeadNo01);
                }
                var ListBOMSPSTParentID01 = list.Where(o => o.IsSPST == true && o.ParentID01 == BOMSPST.ID).OrderBy(o => o.MaterialCode).ToList();
                foreach (BOM BOMSPSTParentID01 in ListBOMSPSTParentID01)
                {
                    ListBOMSub.Add(BOMSPSTParentID01);
                    var ListBOMLeadNo02 = list.Where(o => o.IsLeadNo == true && o.ParentID02 == BOMSPSTParentID01.ID && o.ParentID03 == null && o.ParentID04 == null).OrderBy(o => o.MaterialCode).ToList();
                    foreach (BOM BOMLeadNo02 in ListBOMLeadNo02)
                    {
                        ListBOMSub.Add(BOMLeadNo02);
                    }
                    var ListBOMSPSTParentID02 = list.Where(o => o.IsSPST == true && o.ParentID02 == BOMSPSTParentID01.ID).OrderBy(o => o.MaterialCode).ToList();
                    foreach (BOM BOMSPSTParentID02 in ListBOMSPSTParentID02)
                    {
                        ListBOMSub.Add(BOMSPSTParentID02);
                        var ListBOMLeadNo03 = list.Where(o => o.IsLeadNo == true && o.ParentID03 == BOMSPSTParentID02.ID && o.ParentID04 == null).OrderBy(o => o.MaterialCode).ToList();
                        foreach (BOM BOMLeadNo03 in ListBOMLeadNo03)
                        {
                            ListBOMSub.Add(BOMLeadNo03);
                        }
                        var ListBOMSPSTParentID03 = list.Where(o => o.IsSPST == true && o.ParentID03 == BOMSPSTParentID02.ID).OrderBy(o => o.MaterialCode).ToList();
                        foreach (BOM BOMSPSTParentID03 in ListBOMSPSTParentID03)
                        {
                            ListBOMSub.Add(BOMSPSTParentID03);
                            var ListBOMLeadNo04 = list.Where(o => o.IsLeadNo == true && o.ParentID04 == BOMSPSTParentID03.ID).OrderBy(o => o.MaterialCode).ToList();
                            foreach (BOM BOMLeadNo04 in ListBOMLeadNo04)
                            {
                                ListBOMSub.Add(BOMLeadNo04);
                            }
                            var ListBOMSPSTParentID04 = list.Where(o => o.IsSPST == true && o.ParentID04 == BOMSPSTParentID03.ID).OrderBy(o => o.MaterialCode).ToList();
                            foreach (BOM BOMSPSTParentID04 in ListBOMSPSTParentID04)
                            {
                                ListBOMSub.Add(BOMSPSTParentID04);
                            }
                        }
                    }
                }
            }
            return ListBOMSub;
        }
        private List<BOM> ListSort2026(List<BOM> list)
        {
            List<BOM> ListBOMReturn = new List<BOM>();
            var ListBOM = list.Where(o => o.ParentID01 == null).OrderBy(o => o.MaterialCode).ToList();
            ListBOM = ListBOM.OrderByDescending(o => o.IsSPST).ThenBy(o => o.MaterialCode).ToList();
            foreach (var BOM in ListBOM)
            {
                ListBOMReturn.Add(BOM);
                var ListBOM01 = list.Where(o => o.ParentID01 == BOM.ID && o.ParentID02 == null).ToList();
                ListBOM01 = ListBOM01.OrderBy(o => o.MaterialCode).ToList();
                foreach (var BOM01 in ListBOM01)
                {
                    ListBOMReturn.Add(BOM01);
                    var ListBOM02 = list.Where(o => o.ParentID02 == BOM01.ID && o.ParentID03 == null).ToList();
                    ListBOM02 = ListBOM02.OrderBy(o => o.MaterialCode).ToList();
                    foreach (var BOM02 in ListBOM02)
                    {
                        ListBOMReturn.Add(BOM02);
                        var ListBOM03 = list.Where(o => o.ParentID03 == BOM02.ID && o.ParentID04 == null).ToList();
                        ListBOM03 = ListBOM03.OrderBy(o => o.MaterialCode).ToList();
                        foreach (var BOM03 in ListBOM03)
                        {
                            ListBOMReturn.Add(BOM03);
                            var ListBOM04 = list.Where(o => o.ParentID04 == BOM03.ID).ToList();
                            ListBOM04 = ListBOM04.OrderBy(o => o.MaterialCode).ToList();
                            foreach (var BOM04 in ListBOM04)
                            {
                                ListBOMReturn.Add(BOM04);
                            }
                        }
                    }
                }
            }
            return ListBOMReturn;
        }
        public virtual async Task<BaseResult<BOM>> ExportBOMLeadByECNToExcelAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            result.List = new List<BOM>();
            //if (BaseParameter != null && BaseParameter.List != null && BaseParameter.List.Count == 0)
            //{
            //    result = await GetByCompanyID_SearchStringToListAsync(BaseParameter);
            //    BaseParameter.List = result.List;
            //}
            if (BaseParameter != null && BaseParameter.List != null && BaseParameter.List.Count > 0)
            {
                result.List = BaseParameter.List.Where(o => o.IsFinishGoods == true && o.ParentID == null).ToList();
                var ListBOM = result.List.Where(o => o.ParentID == null).ToList();
                var ListBOMID = ListBOM.Select(o => o.ID).ToList();
                result.List = new List<BOM>();


                var ListBOMChild = await GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0) && o.Active == true).ToListAsync();
                var ListBOMChildID = ListBOMChild.Select(o => o.ID).ToList();
                var ListBOMDetail = await _BOMDetailRepository.GetByCondition(o => ListBOMChildID.Contains(o.ParentID ?? 0)).ToListAsync();
                var ListBOMTerm = await _BOMTermService.GetByCondition(o => ListBOMChildID.Contains(o.ParentID ?? 0)).ToListAsync();
                string fileName = "BOM-CuttingList-" + GlobalHelper.InitializationDateTimeCode0001 + ".xlsx";
                var streamExport = new MemoryStream();
                InitializationExcel2026(ListBOM, ListBOMChild, ListBOMDetail, ListBOMTerm, streamExport);
                var physicalPathCreate = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, fileName);
                using (var stream = new FileStream(physicalPathCreate, FileMode.Create))
                {
                    streamExport.CopyTo(stream);
                }
                result.Message = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/" + fileName;
                BOM BOM = new BOM();
                BOM.Code = result.Message;
                result.List.Add(BOM);


                ListBOMDetail = await _BOMDetailRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0)).ToListAsync();
                fileName = "BOM-RawMaterial-" + GlobalHelper.InitializationDateTimeCode0001 + ".xlsx";
                streamExport = new MemoryStream();
                InitializationExcelBOMDetail2026(ListBOM, ListBOMDetail, streamExport);
                physicalPathCreate = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, fileName);
                using (var stream = new FileStream(physicalPathCreate, FileMode.Create))
                {
                    streamExport.CopyTo(stream);
                }
                result.Message = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/" + fileName;
                BOM = new BOM();
                BOM.Code = result.Message;
                result.List.Add(BOM);

                //foreach (var item in ListBOM)
                //{
                //    var ListBOMSub = ListBOMChild.Where(o => o.ParentID == item.ID).ToList();
                //    if (ListBOMSub.Count > 0)
                //    {
                //        var ListBOMSubID = ListBOMSub.Select(o => o.ID).ToList();
                //        var ListBOMDetail = await _BOMDetailRepository.GetByCondition(o => ListBOMSubID.Contains(o.ParentID ?? 0)).ToListAsync();
                //        var ListBOMTerm = await _BOMTermService.GetByCondition(o => ListBOMSubID.Contains(o.ParentID ?? 0)).ToListAsync();
                //        string fileName = item.ID + "-[" + item.MaterialCode + "]-[" + item.Code + "]-BOM-CuttingList-" + GlobalHelper.InitializationDateTimeCode0001 + ".xlsx";
                //        var streamExport = new MemoryStream();
                //        InitializationExcel(ListBOMSub, ListBOMDetail, ListBOMTerm, streamExport);
                //        var physicalPathCreate = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, fileName);
                //        using (var stream = new FileStream(physicalPathCreate, FileMode.Create))
                //        {
                //            streamExport.CopyTo(stream);
                //        }
                //        result.Message = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/" + fileName;
                //        BOM BOM = new BOM();
                //        BOM.Code = result.Message;
                //        result.List.Add(BOM);
                //        fileName = item.ID + "-[" + item.MaterialCode + "]-[" + item.Code + "]-BOM-RawMaterial-" + GlobalHelper.InitializationDateTimeCode0001 + ".xlsx";
                //        streamExport = new MemoryStream();
                //        InitializationExcelBOMDetail(ListBOMDetail, item, streamExport);
                //        physicalPathCreate = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, fileName);
                //        using (var stream = new FileStream(physicalPathCreate, FileMode.Create))
                //        {
                //            streamExport.CopyTo(stream);
                //        }
                //        result.Message = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/" + fileName;
                //        BOM = new BOM();
                //        BOM.Code = result.Message;
                //        result.List.Add(BOM);
                //    }
                //}
            }
            return result;
        }
        public virtual async Task<BaseResult<BOM>> ExportBOMByCompanyIDToExcelAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            result.List = new List<BOM>();
            if (BaseParameter != null && BaseParameter.CompanyID > 0)
            {
                result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true && o.ParentID == null).OrderByDescending(o => o.Date).ThenBy(o => o.MaterialCode).ToListAsync();
                string fileName = "BOMList-" + GlobalHelper.InitializationDateTimeCode0001 + ".xlsx";
                var streamExport = new MemoryStream();
                InitializationExcelBOMList2026(result.List, streamExport);
                var physicalPathCreate = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, fileName);
                using (var stream = new FileStream(physicalPathCreate, FileMode.Create))
                {
                    streamExport.CopyTo(stream);
                }
                result.Message = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/" + fileName;
            }
            return result;
        }
        private void InitializationExcelBOMList2026(List<BOM> list, MemoryStream streamExport)
        {
            using (var package = new ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add("Cutting list");
                int row = 1;
                int column = 1;
                workSheet.Cells[row, column].Value = "No";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Root";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Finish Goods";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ECN";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Version";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Date";
                column = column + 1;
                workSheet.Cells[row, column].Value = "BOM Count";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Raw Material Count";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Update User";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Update Date";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Active";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ID";

                for (int i = 1; i <= column; i++)
                {
                    workSheet.Cells[1, i].Style.Font.Bold = true;
                    workSheet.Cells[1, i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.Cells[1, i].Style.Font.Name = "Times New Roman";
                    workSheet.Cells[1, i].Style.Font.Size = 12;
                    workSheet.Cells[1, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }
                row = row + 1;
                int No = 0;
                foreach (BOM item in list)
                {
                    No = No + 1;
                    workSheet.Cells[row, 1].Value = No;
                    workSheet.Cells[row, 2].Value = item.ParentName;
                    workSheet.Cells[row, 3].Value = item.MaterialCode;
                    workSheet.Cells[row, 4].Value = item.Code;
                    workSheet.Cells[row, 5].Value = item.Version;
                    workSheet.Cells[row, 6].Value = item.Date.Value.ToString("dd/MM/yyyy");
                    workSheet.Cells[row, 7].Value = item.BOMCount;
                    workSheet.Cells[row, 8].Value = item.RawMaterialCount;
                    workSheet.Cells[row, 9].Value = item.UpdateUserCode + " | " + item.UpdateUserName;
                    workSheet.Cells[row, 10].Value = item.UpdateDate.Value.ToString("dd/MM/yyyy HH:mm:ss");
                    workSheet.Cells[row, 11].Value = item.Active;
                    workSheet.Cells[row, 12].Value = item.ID;

                    for (int i = 1; i <= column; i++)
                    {
                        workSheet.Cells[row, i].Style.Font.Name = "Times New Roman";
                        workSheet.Cells[row, i].Style.Font.Size = 12;
                        workSheet.Cells[row, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }
                    row = row + 1;
                }
                for (int i = 1; i <= column; i++)
                {
                    workSheet.Column(i).AutoFit();
                }
                package.Save();
            }
            streamExport.Position = 0;
        }
        private void InitializationExcel2026(List<BOM> ListBOMParent, List<BOM> list, List<BOMDetail> ListBOMDetail, List<BOMTerm> ListBOMTerm, MemoryStream streamExport)
        {
            using (var package = new ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add("Cutting list");
                int row = 1;
                int column = 1;
                workSheet.Cells[row, column].Value = "Project";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Item";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Group";
                column = column + 1;
                workSheet.Cells[row, column].Value = "1st_Step";
                column = column + 1;
                workSheet.Cells[row, column].Value = "2nd_Step";
                column = column + 1;
                workSheet.Cells[row, column].Value = "3rd_Step";
                column = column + 1;
                workSheet.Cells[row, column].Value = "4th_Step";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Quantity";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Bundle Size";
                column = column + 1;
                workSheet.Cells[row, column].Value = "LEAD NO";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Combination Lead NO";
                column = column + 1;
                workSheet.Cells[row, column].Value = "T1.Dir";
                column = column + 1;
                workSheet.Cells[row, column].Value = "T1.No";
                column = column + 1;
                workSheet.Cells[row, column].Value = "T1.Auto";
                column = column + 1;
                workSheet.Cells[row, column].Value = "T2.Dir";
                column = column + 1;
                workSheet.Cells[row, column].Value = "T2.No";
                column = column + 1;
                workSheet.Cells[row, column].Value = "T2.Auto";
                column = column + 1;
                workSheet.Cells[row, column].Value = "W/Link";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Term1";
                column = column + 1;
                workSheet.Cells[row, column].Value = "REF1";
                column = column + 1;
                workSheet.Cells[row, column].Value = "CCH1";
                column = column + 1;
                workSheet.Cells[row, column].Value = "CCW1";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ICH1";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ICW1";
                column = column + 1;
                workSheet.Cells[row, column].Value = "SS1";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Tube1";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Strip1";
                column = column + 1;
                workSheet.Cells[row, column].Value = "W.Part no";
                column = column + 1;
                workSheet.Cells[row, column].Value = "W.R/No";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Wire";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Diameter";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Color";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Length";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Term2";
                column = column + 1;
                workSheet.Cells[row, column].Value = "REF2";
                column = column + 1;
                workSheet.Cells[row, column].Value = "CCH2";
                column = column + 1;
                workSheet.Cells[row, column].Value = "CCW2";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ICH2";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ICW2";
                column = column + 1;
                workSheet.Cells[row, column].Value = "SS2";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Tube2";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Tape";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Strip2";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ECN";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Version";


                var ListBOMSub = new List<BOM>();
                foreach (BOM item in ListBOMParent)
                {
                    column = column + 1;
                    workSheet.Cells[row, column].Value = item.MaterialCode;
                    var ListBOMSub001 = list.Where(o => o.ParentID == item.ID).ToList();
                    ListBOMSub.AddRange(ListSort2026(ListBOMSub001));
                }
                for (int i = 1; i <= column; i++)
                {
                    workSheet.Cells[1, i].Style.Font.Bold = true;
                    workSheet.Cells[1, i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.Cells[1, i].Style.Font.Name = "Times New Roman";
                    workSheet.Cells[1, i].Style.Font.Size = 12;
                    workSheet.Cells[1, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }
                row = row + 1;

                int BOMParentIndex = 45;
                long? ParentID = 0;
                foreach (BOM item in ListBOMSub)
                {
                    var ListBOMDetailSub = ListBOMDetail.Where(o => o.ParentID == item.ID).ToList();
                    var ListBOMTermSub = ListBOMTerm.Where(o => o.ParentID == item.ID).ToList();
                    var BOMTerm1 = ListBOMTermSub.Where(o => o.CCH1 > 0).FirstOrDefault();
                    var BOMTerm2 = ListBOMTermSub.Where(o => o.CCH2 > 0).FirstOrDefault();
                    workSheet.Cells[row, 1].Value = item.Project;
                    workSheet.Cells[row, 2].Value = item.Item;
                    workSheet.Cells[row, 3].Value = item.Stage;
                    bool IsMaterialCode = false;
                    if (!string.IsNullOrEmpty(item.ParentName01))
                    {
                        workSheet.Cells[row, 4].Value = item.ParentName01;
                    }
                    else
                    {
                        if (IsMaterialCode == false)
                        {
                            workSheet.Cells[row, 4].Value = item.MaterialCode;
                            IsMaterialCode = true;
                        }
                    }
                    if (!string.IsNullOrEmpty(item.ParentName02))
                    {
                        workSheet.Cells[row, 5].Value = item.ParentName02;
                    }
                    else
                    {
                        if (IsMaterialCode == false)
                        {
                            workSheet.Cells[row, 5].Value = item.MaterialCode;
                            IsMaterialCode = true;
                        }
                    }
                    if (!string.IsNullOrEmpty(item.ParentName03))
                    {
                        workSheet.Cells[row, 6].Value = item.ParentName03;
                    }
                    else
                    {
                        if (IsMaterialCode == false)
                        {
                            workSheet.Cells[row, 6].Value = item.MaterialCode;
                            IsMaterialCode = true;
                        }
                    }
                    if (!string.IsNullOrEmpty(item.ParentName04))
                    {
                        workSheet.Cells[row, 7].Value = item.ParentName04;
                    }
                    else
                    {
                        if (IsMaterialCode == false)
                        {
                            workSheet.Cells[row, 7].Value = item.MaterialCode;
                            IsMaterialCode = true;
                        }
                    }
                    workSheet.Cells[row, 8].Value = item.Display;
                    workSheet.Cells[row, 9].Value = item.BundleSize;
                    if (item.IsLeadNo == true)
                    {
                        workSheet.Cells[row, 10].Value = item.LeadNo;
                    }
                    else
                    {
                        workSheet.Cells[row, 10].Value = GlobalHelper.InitializationString;
                    }

                    if (item.IsLeadNo == true)
                    {
                        workSheet.Cells[row, 11].Value = item.Combination;
                        workSheet.Cells[row, 12].Value = item.DirT1;
                        workSheet.Cells[row, 13].Value = item.NoT1;
                        workSheet.Cells[row, 14].Value = item.AutoT1;
                        workSheet.Cells[row, 15].Value = item.DirT2;
                        workSheet.Cells[row, 16].Value = item.NoT2;
                        workSheet.Cells[row, 17].Value = item.AutoT2;
                        workSheet.Cells[row, 18].Value = item.WLink;

                        workSheet.Cells[row, 19].Value = "(899997)";
                        workSheet.Cells[row, 20].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 21].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 22].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 23].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 24].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 25].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 26].Value = GlobalHelper.InitializationString;

                        if (BOMTerm1 != null && BOMTerm1.ID > 0)
                        {
                            workSheet.Cells[row, 19].Value = BOMTerm1.Code;
                            workSheet.Cells[row, 20].Value = GlobalHelper.InitializationString;
                            workSheet.Cells[row, 21].Value = BOMTerm1.CCH1;
                            workSheet.Cells[row, 22].Value = BOMTerm1.CCW1;
                            workSheet.Cells[row, 23].Value = BOMTerm1.ICH1;
                            workSheet.Cells[row, 24].Value = BOMTerm1.ICW1;
                            workSheet.Cells[row, 25].Value = GlobalHelper.InitializationString;
                            workSheet.Cells[row, 26].Value = GlobalHelper.InitializationString;
                        }
                        var BOMDetailSS1 = ListBOMDetailSub.Where(o => o.Note == GlobalHelper.SS1).FirstOrDefault();
                        if (BOMDetailSS1 != null && BOMDetailSS1.ID > 0)
                        {
                            workSheet.Cells[row, 25].Value = BOMDetailSS1.MaterialCode02;
                        }
                        var BOMDetailTube1 = ListBOMDetailSub.Where(o => o.Note == GlobalHelper.Tube1).FirstOrDefault();
                        if (BOMDetailTube1 != null && BOMDetailTube1.ID > 0)
                        {
                            workSheet.Cells[row, 25].Value = BOMDetailTube1.MaterialCode02;
                        }
                        workSheet.Cells[row, 27].Value = item.Strip1;

                        workSheet.Cells[row, 28].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 29].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 30].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 31].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 32].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 33].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 34].Value = "(899997)";
                        workSheet.Cells[row, 35].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 36].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 37].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 38].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 39].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 40].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 41].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 42].Value = GlobalHelper.InitializationString;
                        var BOMDetailWIRE = ListBOMDetailSub.Where(o => o.Note == GlobalHelper.WIRE).FirstOrDefault();
                        if (BOMDetailWIRE != null && BOMDetailWIRE.ID > 0)
                        {
                            workSheet.Cells[row, 28].Value = BOMDetailWIRE.MaterialCode02;
                            workSheet.Cells[row, 29].Value = BOMDetailWIRE.WRNo;
                            workSheet.Cells[row, 30].Value = BOMDetailWIRE.Wire;
                            workSheet.Cells[row, 31].Value = BOMDetailWIRE.Diameter;
                            workSheet.Cells[row, 32].Value = BOMDetailWIRE.Color;
                            workSheet.Cells[row, 33].Value = BOMDetailWIRE.Quantity02;
                        }
                        if (BOMTerm2 != null && BOMTerm2.ID > 0)
                        {
                            workSheet.Cells[row, 34].Value = BOMTerm2.Code;
                            workSheet.Cells[row, 35].Value = GlobalHelper.InitializationString;
                            workSheet.Cells[row, 36].Value = BOMTerm2.CCH2;
                            workSheet.Cells[row, 37].Value = BOMTerm2.CCW2;
                            workSheet.Cells[row, 38].Value = BOMTerm2.ICH2;
                            workSheet.Cells[row, 39].Value = BOMTerm2.ICW2;
                        }
                        var BOMDetailSS2 = ListBOMDetailSub.Where(o => o.Note == GlobalHelper.SS2).FirstOrDefault();
                        if (BOMDetailSS2 != null && BOMDetailSS2.ID > 0)
                        {
                            workSheet.Cells[row, 40].Value = BOMDetailSS2.MaterialCode02;
                        }
                        var BOMDetailTube2 = ListBOMDetailSub.Where(o => o.Note == GlobalHelper.Tube2).FirstOrDefault();
                        if (BOMDetailTube2 != null && BOMDetailTube2.ID > 0)
                        {
                            workSheet.Cells[row, 41].Value = BOMDetailTube2.MaterialCode02;
                        }
                        var BOMDetailTape = ListBOMDetailSub.Where(o => o.Note == GlobalHelper.Tape).FirstOrDefault();
                        if (BOMDetailTape != null && BOMDetailTape.ID > 0)
                        {
                            workSheet.Cells[row, 42].Value = BOMDetailTape.MaterialCode02;
                        }
                        workSheet.Cells[row, 43].Value = item.Strip2;
                    }

                    if (ParentID != item.ParentID)
                    {
                        ParentID = item.ParentID;
                        BOMParentIndex = BOMParentIndex + 1;
                    }

                    var BOMParent = ListBOMParent.Where(o => o.ID == item.ParentID).FirstOrDefault();
                    if (BOMParent != null && BOMParent.ID > 0)
                    {
                        string MaterialCode = (string)workSheet.Cells[1, BOMParentIndex].Value;
                        if (BOMParent.MaterialCode == MaterialCode)
                        {
                            workSheet.Cells[row, BOMParentIndex].Value = BOMParent.Code + " | " + BOMParent.Version;
                        }
                    }

                    for (int i = 1; i <= column; i++)
                    {
                        workSheet.Cells[row, i].Style.Font.Name = "Times New Roman";
                        workSheet.Cells[row, i].Style.Font.Size = 12;
                        workSheet.Cells[row, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }
                    row = row + 1;
                }
                for (int i = 1; i <= column; i++)
                {
                    workSheet.Column(i).AutoFit();
                }
                package.Save();
            }
            streamExport.Position = 0;
        }
        private void InitializationExcel(List<BOM> list, List<BOMDetail> ListBOMDetail, List<BOMTerm> ListBOMTerm, MemoryStream streamExport)
        {
            using (var package = new ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add("Cutting list");
                int row = 1;
                int column = 1;
                workSheet.Cells[row, column].Value = "Project";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Item";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Group";
                column = column + 1;
                workSheet.Cells[row, column].Value = "1st_Step";
                column = column + 1;
                workSheet.Cells[row, column].Value = "2nd_Step";
                column = column + 1;
                workSheet.Cells[row, column].Value = "3rd_Step";
                column = column + 1;
                workSheet.Cells[row, column].Value = "4th_Step";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Quantity";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Bundle Size";
                column = column + 1;
                workSheet.Cells[row, column].Value = "LEAD NO";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Combination Lead NO";
                column = column + 1;
                workSheet.Cells[row, column].Value = "T1.Dir";
                column = column + 1;
                workSheet.Cells[row, column].Value = "T1.No";
                column = column + 1;
                workSheet.Cells[row, column].Value = "T1.Auto";
                column = column + 1;
                workSheet.Cells[row, column].Value = "T2.Dir";
                column = column + 1;
                workSheet.Cells[row, column].Value = "T2.No";
                column = column + 1;
                workSheet.Cells[row, column].Value = "T2.Auto";
                column = column + 1;
                workSheet.Cells[row, column].Value = "W/Link";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Term1";
                column = column + 1;
                workSheet.Cells[row, column].Value = "REF1";
                column = column + 1;
                workSheet.Cells[row, column].Value = "CCH1";
                column = column + 1;
                workSheet.Cells[row, column].Value = "CCW1";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ICH1";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ICW1";
                column = column + 1;
                workSheet.Cells[row, column].Value = "SS1";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Tube1";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Strip1";
                column = column + 1;
                workSheet.Cells[row, column].Value = "W.Part no";
                column = column + 1;
                workSheet.Cells[row, column].Value = "W.R/No";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Wire";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Diameter";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Color";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Length";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Term2";
                column = column + 1;
                workSheet.Cells[row, column].Value = "REF2";
                column = column + 1;
                workSheet.Cells[row, column].Value = "CCH2";
                column = column + 1;
                workSheet.Cells[row, column].Value = "CCW2";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ICH2";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ICW2";
                column = column + 1;
                workSheet.Cells[row, column].Value = "SS2";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Tube2";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Tape";
                column = column + 1;
                workSheet.Cells[row, column].Value = " Strip2";

                for (int i = 1; i <= column; i++)
                {
                    workSheet.Cells[1, i].Style.Font.Bold = true;
                    workSheet.Cells[1, i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.Cells[1, i].Style.Font.Name = "Times New Roman";
                    workSheet.Cells[1, i].Style.Font.Size = 12;
                    workSheet.Cells[1, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }
                row = row + 1;
                var ListBOMSub = ListSort2026(list);

                foreach (BOM item in ListBOMSub)
                {
                    var ListBOMDetailSub = ListBOMDetail.Where(o => o.ParentID == item.ID).ToList();
                    var ListBOMTermSub = ListBOMTerm.Where(o => o.ParentID == item.ID).ToList();
                    var BOMTerm1 = ListBOMTermSub.Where(o => o.CCH1 > 0).FirstOrDefault();
                    var BOMTerm2 = ListBOMTermSub.Where(o => o.CCH2 > 0).FirstOrDefault();
                    workSheet.Cells[row, 1].Value = item.Project;
                    workSheet.Cells[row, 2].Value = item.Item;
                    workSheet.Cells[row, 3].Value = item.Stage;
                    bool IsMaterialCode = false;
                    if (!string.IsNullOrEmpty(item.ParentName01))
                    {
                        workSheet.Cells[row, 4].Value = item.ParentName01;
                    }
                    else
                    {
                        if (IsMaterialCode == false)
                        {
                            workSheet.Cells[row, 4].Value = item.MaterialCode;
                            IsMaterialCode = true;
                        }
                    }
                    if (!string.IsNullOrEmpty(item.ParentName02))
                    {
                        workSheet.Cells[row, 5].Value = item.ParentName02;
                    }
                    else
                    {
                        if (IsMaterialCode == false)
                        {
                            workSheet.Cells[row, 5].Value = item.MaterialCode;
                            IsMaterialCode = true;
                        }
                    }
                    if (!string.IsNullOrEmpty(item.ParentName03))
                    {
                        workSheet.Cells[row, 6].Value = item.ParentName03;
                    }
                    else
                    {
                        if (IsMaterialCode == false)
                        {
                            workSheet.Cells[row, 6].Value = item.MaterialCode;
                            IsMaterialCode = true;
                        }
                    }
                    if (!string.IsNullOrEmpty(item.ParentName04))
                    {
                        workSheet.Cells[row, 7].Value = item.ParentName04;
                    }
                    else
                    {
                        if (IsMaterialCode == false)
                        {
                            workSheet.Cells[row, 7].Value = item.MaterialCode;
                            IsMaterialCode = true;
                        }
                    }
                    workSheet.Cells[row, 8].Value = item.Display;
                    workSheet.Cells[row, 9].Value = item.BundleSize;
                    if (item.IsLeadNo == true)
                    {
                        workSheet.Cells[row, 10].Value = item.LeadNo;
                    }
                    else
                    {
                        workSheet.Cells[row, 10].Value = GlobalHelper.InitializationString;
                    }
                    if (item.IsLeadNo == true)
                    {
                        workSheet.Cells[row, 11].Value = item.Combination;
                        workSheet.Cells[row, 12].Value = item.DirT1;
                        workSheet.Cells[row, 13].Value = item.NoT1;
                        workSheet.Cells[row, 14].Value = item.AutoT1;
                        workSheet.Cells[row, 15].Value = item.DirT2;
                        workSheet.Cells[row, 16].Value = item.NoT2;
                        workSheet.Cells[row, 17].Value = item.AutoT2;
                        workSheet.Cells[row, 18].Value = item.WLink;

                        workSheet.Cells[row, 19].Value = "(899997)";
                        workSheet.Cells[row, 20].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 21].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 22].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 23].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 24].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 25].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 26].Value = GlobalHelper.InitializationString;

                        if (BOMTerm1 != null && BOMTerm1.ID > 0)
                        {
                            workSheet.Cells[row, 19].Value = BOMTerm1.Code;
                            workSheet.Cells[row, 20].Value = GlobalHelper.InitializationString;
                            workSheet.Cells[row, 21].Value = BOMTerm1.CCH1;
                            workSheet.Cells[row, 22].Value = BOMTerm1.CCW1;
                            workSheet.Cells[row, 23].Value = BOMTerm1.ICH1;
                            workSheet.Cells[row, 24].Value = BOMTerm1.ICW1;
                            workSheet.Cells[row, 25].Value = GlobalHelper.InitializationString;
                            workSheet.Cells[row, 26].Value = GlobalHelper.InitializationString;
                        }
                        var BOMDetailSS1 = ListBOMDetailSub.Where(o => o.Note == GlobalHelper.SS1).FirstOrDefault();
                        if (BOMDetailSS1 != null && BOMDetailSS1.ID > 0)
                        {
                            workSheet.Cells[row, 25].Value = BOMDetailSS1.MaterialCode02;
                        }
                        var BOMDetailTube1 = ListBOMDetailSub.Where(o => o.Note == GlobalHelper.Tube1).FirstOrDefault();
                        if (BOMDetailTube1 != null && BOMDetailTube1.ID > 0)
                        {
                            workSheet.Cells[row, 25].Value = BOMDetailTube1.MaterialCode02;
                        }
                        workSheet.Cells[row, 27].Value = item.Strip1;

                        workSheet.Cells[row, 28].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 29].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 30].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 31].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 32].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 33].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 34].Value = "(899997)";
                        workSheet.Cells[row, 35].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 36].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 37].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 38].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 39].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 40].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 41].Value = GlobalHelper.InitializationString;
                        workSheet.Cells[row, 42].Value = GlobalHelper.InitializationString;
                        var BOMDetailWIRE = ListBOMDetailSub.Where(o => o.Note == GlobalHelper.WIRE).FirstOrDefault();
                        if (BOMDetailWIRE != null && BOMDetailWIRE.ID > 0)
                        {
                            workSheet.Cells[row, 28].Value = BOMDetailWIRE.MaterialCode02;
                            workSheet.Cells[row, 29].Value = BOMDetailWIRE.WRNo;
                            workSheet.Cells[row, 30].Value = BOMDetailWIRE.Wire;
                            workSheet.Cells[row, 31].Value = BOMDetailWIRE.Diameter;
                            workSheet.Cells[row, 32].Value = BOMDetailWIRE.Color;
                            workSheet.Cells[row, 33].Value = BOMDetailWIRE.Quantity02;
                        }
                        if (BOMTerm2 != null && BOMTerm2.ID > 0)
                        {
                            workSheet.Cells[row, 34].Value = BOMTerm2.Code;
                            workSheet.Cells[row, 35].Value = GlobalHelper.InitializationString;
                            workSheet.Cells[row, 36].Value = BOMTerm2.CCH2;
                            workSheet.Cells[row, 37].Value = BOMTerm2.CCW2;
                            workSheet.Cells[row, 38].Value = BOMTerm2.ICH2;
                            workSheet.Cells[row, 39].Value = BOMTerm2.ICW2;
                        }
                        var BOMDetailSS2 = ListBOMDetailSub.Where(o => o.Note == GlobalHelper.SS2).FirstOrDefault();
                        if (BOMDetailSS2 != null && BOMDetailSS2.ID > 0)
                        {
                            workSheet.Cells[row, 40].Value = BOMDetailSS2.MaterialCode02;
                        }
                        var BOMDetailTube2 = ListBOMDetailSub.Where(o => o.Note == GlobalHelper.Tube2).FirstOrDefault();
                        if (BOMDetailTube2 != null && BOMDetailTube2.ID > 0)
                        {
                            workSheet.Cells[row, 41].Value = BOMDetailTube2.MaterialCode02;
                        }
                        var BOMDetailTape = ListBOMDetailSub.Where(o => o.Note == GlobalHelper.Tape).FirstOrDefault();
                        if (BOMDetailTape != null && BOMDetailTape.ID > 0)
                        {
                            workSheet.Cells[row, 42].Value = BOMDetailTape.MaterialCode02;
                        }
                        workSheet.Cells[row, 43].Value = item.Strip2;
                    }


                    for (int i = 1; i <= column; i++)
                    {
                        workSheet.Cells[row, i].Style.Font.Name = "Times New Roman";
                        workSheet.Cells[row, i].Style.Font.Size = 12;
                        workSheet.Cells[row, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }
                    row = row + 1;
                }
                for (int i = 1; i <= column; i++)
                {
                    workSheet.Column(i).AutoFit();
                }
                package.Save();
            }
            streamExport.Position = 0;
        }
        private void InitializationExcelBOMDetail2026(List<BOM> ListBOMParent, List<BOMDetail> ListBOMDetail, MemoryStream streamExport)
        {
            using (var package = new ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add("Raw Material");
                int row = 1;
                int column = 1;
                workSheet.Cells[row, column].Value = "Vehicle";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Family";
                column = column + 1;
                workSheet.Cells[row, column].Value = "PART NO (PARENT)";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ECN";
                column = column + 1;
                workSheet.Cells[row, column].Value = "PART NO";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Description";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Quantity";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Actual";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Unit";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ID Code";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Process";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Root";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ECN";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Version";

                foreach (BOM item in ListBOMParent)
                {
                    column = column + 1;
                    workSheet.Cells[row, column].Value = item.MaterialCode;
                }

                for (int i = 1; i <= column; i++)
                {
                    workSheet.Cells[1, i].Style.Font.Bold = true;
                    workSheet.Cells[1, i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.Cells[1, i].Style.Font.Name = "Times New Roman";
                    workSheet.Cells[1, i].Style.Font.Size = 12;
                    workSheet.Cells[1, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }
                row = row + 1;
                int BOMParentIndex = 14;
                long? ParentID = 0;
                foreach (BOM BOM in ListBOMParent)
                {
                    var ListBOMDetailSub = ListBOMDetail.Where(o => o.ParentID == BOM.ID).ToList();
                    foreach (BOMDetail item in ListBOMDetailSub)
                    {
                        workSheet.Cells[row, 1].Value = BOM.Description;
                        workSheet.Cells[row, 2].Value = BOM.Note;
                        workSheet.Cells[row, 3].Value = BOM.MaterialCode;
                        workSheet.Cells[row, 4].Value = BOM.Code;
                        workSheet.Cells[row, 5].Value = item.MaterialCode02;
                        workSheet.Cells[row, 6].Value = item.Description;
                        try
                        {
                            workSheet.Cells[row, 7].Value = item.Quantity02;
                        }
                        catch (Exception ex)
                        {
                            workSheet.Cells[row, 7].Value = "0";
                        }
                        try
                        {
                            workSheet.Cells[row, 8].Value = item.QuantityActual;
                        }
                        catch (Exception ex)
                        {
                            workSheet.Cells[row, 8].Value = "0";
                        }
                        workSheet.Cells[row, 9].Value = item.CategoryUnitName02;
                        workSheet.Cells[row, 10].Value = item.Display;
                        workSheet.Cells[row, 11].Value = item.Code;
                        workSheet.Cells[row, 12].Value = item.MaterialCodeRoot;

                        if (ParentID != item.ParentID)
                        {
                            ParentID = item.ParentID;
                            BOMParentIndex = BOMParentIndex + 1;
                        }

                        var BOMParent = ListBOMParent.Where(o => o.ID == item.ParentID).FirstOrDefault();
                        if (BOMParent != null && BOMParent.ID > 0)
                        {
                            string MaterialCode = (string)workSheet.Cells[1, BOMParentIndex].Value;
                            if (BOMParent.MaterialCode == MaterialCode)
                            {
                                workSheet.Cells[row, BOMParentIndex].Value = BOMParent.Code + " | " + BOMParent.Version;
                            }
                        }

                        for (int i = 1; i <= column; i++)
                        {
                            workSheet.Cells[row, i].Style.Font.Name = "Times New Roman";
                            workSheet.Cells[row, i].Style.Font.Size = 12;
                            workSheet.Cells[row, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                            workSheet.Cells[row, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                            workSheet.Cells[row, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                            workSheet.Cells[row, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        }
                        row = row + 1;
                    }
                }
                for (int i = 1; i <= column; i++)
                {
                    workSheet.Column(i).AutoFit();
                }
                package.Save();
            }
            streamExport.Position = 0;
        }
        private void InitializationExcelBOMDetail(List<BOMDetail> ListBOMDetail, BOM BOM, MemoryStream streamExport)
        {
            using (var package = new ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add("Raw Material");
                int row = 1;
                int column = 1;
                workSheet.Cells[row, column].Value = "Vehicle";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Family";
                column = column + 1;
                workSheet.Cells[row, column].Value = "PART NO (PARENT)";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ECN";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Dongjin";
                column = column + 1;
                workSheet.Cells[row, column].Value = "PART NO";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Description";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Quantity";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Actual";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Unit";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ID Code";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Process";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Root";

                for (int i = 1; i <= column; i++)
                {
                    workSheet.Cells[1, i].Style.Font.Bold = true;
                    workSheet.Cells[1, i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.Cells[1, i].Style.Font.Name = "Times New Roman";
                    workSheet.Cells[1, i].Style.Font.Size = 12;
                    workSheet.Cells[1, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }
                row = row + 1;


                foreach (BOMDetail item in ListBOMDetail)
                {
                    workSheet.Cells[row, 1].Value = BOM.Description;
                    workSheet.Cells[row, 2].Value = BOM.Note;
                    workSheet.Cells[row, 3].Value = BOM.MaterialCode;
                    workSheet.Cells[row, 4].Value = BOM.Code;
                    workSheet.Cells[row, 5].Value = item.MaterialCode02;
                    workSheet.Cells[row, 6].Value = item.Name;
                    workSheet.Cells[row, 7].Value = item.Description;
                    try
                    {
                        workSheet.Cells[row, 8].Value = item.Quantity02;
                    }
                    catch (Exception ex)
                    {
                        workSheet.Cells[row, 8].Value = "0";
                    }
                    try
                    {
                        workSheet.Cells[row, 9].Value = item.QuantityActual;
                    }
                    catch (Exception ex)
                    {
                        workSheet.Cells[row, 9].Value = "0";
                    }
                    workSheet.Cells[row, 10].Value = item.CategoryUnitName02;
                    workSheet.Cells[row, 11].Value = item.Display;
                    workSheet.Cells[row, 12].Value = item.Code;
                    workSheet.Cells[row, 13].Value = item.MaterialCodeRoot;

                    for (int i = 1; i <= column; i++)
                    {
                        workSheet.Cells[row, i].Style.Font.Name = "Times New Roman";
                        workSheet.Cells[row, i].Style.Font.Size = 12;
                        workSheet.Cells[row, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }
                    row = row + 1;
                }
                for (int i = 1; i <= column; i++)
                {
                    workSheet.Column(i).AutoFit();
                }
                package.Save();
            }
            streamExport.Position = 0;
        }
        public virtual async Task<BaseResult<BOM>> GetByApprovalPartNoL1ToListAsync(BaseParameter<BOM> BaseParameter, string employeeCode)
        {
            var result = new BaseResult<BOM>();
            result.List = new List<BOM>();
            var ListApprovalPartNoL1 = await _ApprovalPartNoL1Repository.GetByCondition(o => o.Status == "Released").ToListAsync();
            if (ListApprovalPartNoL1.Count > 0)
            {
                var ListID = ListApprovalPartNoL1.Select(o => o.BomId).Distinct().ToList();
                result.List.AddRange(await GetByCondition(o => o.Active == true && ListID.Contains(o.ID)).ToListAsync());
                foreach (var BOM in result.List)
                {
                    BOM.Display = "BOM";
                    var ApprovalPartNoL1 = ListApprovalPartNoL1.Where(o => o.BomId == BOM.ID).OrderByDescending(o => o.ReleasedAt).FirstOrDefault();
                    if (ApprovalPartNoL1 != null && ApprovalPartNoL1.Id > 0)
                    {
                        BOM.UpdateDate = ApprovalPartNoL1.ReleasedAt;
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(employeeCode))
            {
                var annualLeaveRequests = await _AnnualLeaveRequestRepository.GetApprovedForOverviewAsync(employeeCode);
                foreach (var request in annualLeaveRequests)
                {
                    result.List.Add(new BOM
                    {
                        ID = request.Id,
                        Display = "Annual Leave",
                        Code = request.RequestCode,
                        MaterialCode = request.EmployeeName,
                        Version = request.LeaveType,
                        Date = request.FromDate,
                        UpdateDate = request.CompletedDate ?? request.SubmitDate
                    });
                }
            }

            var approvedRequests = await _ApprovalRequestRepository.GetApprovedByEmployeeCodeAsync(employeeCode);
            foreach (var request in approvedRequests)
            {
                result.List.Add(new BOM
                {
                    ID = request.Id,
                    Display = "Approval",
                    Code = request.RequestCode,
                    MaterialCode = request.Title,
                    Version = request.Status,
                    UpdateDate = request.CompletedDate ?? request.SubmitDate ?? request.CreatedDate
                });
            }

            var approvedWorkerLeave = await _AnnualLeaveWorkerDetailRepository
                .GetApprovedWorkerLeaveForEmployeeAsync(employeeCode);
            foreach (var item in approvedWorkerLeave)
            {
                result.List.Add(new BOM
                {
                    ID = item.ApprovalRequest.Id,
                    Display = "Annual Leave Worker",
                    Code = item.ApprovalRequest.RequestCode,
                    MaterialCode = item.Detail.EmployeeName,
                    Version = item.Detail.DepartmentName,
                    Date = item.Detail.FromDate,
                    UpdateDate = item.ApprovalRequest.CompletedDate ?? item.ApprovalRequest.SubmitDate ?? item.ApprovalRequest.CreatedDate
                });
            }

            var approvedOvertime = await _ApprovalOvertimeEmployeeRepository
                .GetApprovedOvertimeForEmployeeAsync(employeeCode);
            foreach (var item in approvedOvertime)
            {
                result.List.Add(new BOM
                {
                    ID = item.ApprovalRequest.Id,
                    Display = "Approval Overtime",
                    Code = item.ApprovalRequest.RequestCode,
                    MaterialCode = item.Employee.EmployeeName,
                    Version = item.Employee.OvertimeDate.ToString("dd/MM/yyyy"),
                    Date = item.Employee.OvertimeDate,
                    UpdateDate = item.ApprovalRequest.CompletedDate ?? item.ApprovalRequest.SubmitDate ?? item.ApprovalRequest.CreatedDate
                });
            }

            return result;
        }
        public virtual async Task<BaseResult<BOM>> SyncERPToMESByIDAsync(BaseParameter<BOM> BaseParameter)
        {
            var result = new BaseResult<BOM>();
            if (BaseParameter.ID > 0)
            {
                //var BOM = await GetByCondition(o => o.ID == BaseParameter.ID).FirstOrDefaultAsync();
                //if (BOM != null && BOM.ID > 0)
                //{
                //    string MariaDBConectionString = GlobalHelper.MESConectionStringByCompanyID(BOM.CompanyID.Value);
                //    result.List = await GetByCondition(o => o.Active == true && o.ParentID == BOM.ID).ToListAsync();
                //    if (result.List.Count > 0)
                //    {
                //        List<tspart> Listtspart = new List<tspart>();
                //        string sql = @"select * from tspart";
                //        DataSet ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                //        for (int i = 0; i < ds.Tables.Count; i++)
                //        {
                //            DataTable dt = ds.Tables[i];
                //            Listtspart.AddRange(SQLHelper.ToList<tspart>(dt));
                //        }

                //        var ListID = result.List.Select(o => o.ID).Distinct().ToList();
                //        var ListBOMDetailWire = await _BOMDetailRepository.GetByCondition(o => o.Active == true && ListID.Contains(o.ParentID ?? 0) && o.Note == "WIRE").ToListAsync();
                //        var ListBOMDetailTerm = await _BOMDetailRepository.GetByCondition(o => o.Active == true && ListID.Contains(o.ParentID ?? 0) && o.Note == "Term").ToListAsync();
                //        var ListBOMSPST = result.List.Where(o => o.IsSPST == true).ToList();
                //        StringBuilder ListSQL = new StringBuilder();
                //        foreach (var BOMSub in ListBOMSPST)
                //        {
                //            ListSQL.AppendLine(@"INSERT INTO torder_lead_bom (LEAD_SCN, LEAD_PN, BUNDLE_SIZE, DSCN_YN, CREATE_DTM, CompanyID, ECN, BOMID, FinishGoods) VALUES ('SPST', '" + BOMSub.MaterialCode + "', " + BOMSub.BundleSize + ", 'Y', NOW(), " + BOM.CompanyID + ", '" + BOMSub.Code + "', " + BOMSub.ID + ", '" + BOMSub.ParentName + "');");
                //        }
                //        sql = ListSQL.ToString();
                //        string sqlResult = await MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, sql);

                //        ListSQL = new StringBuilder();
                //        var ListBOMLeadNo = result.List.Where(o => o.IsLeadNo == true).ToList();
                //        ListSQL = new StringBuilder();
                //        foreach (var BOMSub in ListBOMLeadNo)
                //        {
                //            var tspartWire = new tspart();
                //            var tspartTerm01 = new tspart();
                //            var tspartTerm02 = new tspart();
                //            var BOMDetailWire = new BOMDetail();
                //            var BOMDetailTerm01 = new BOMDetail();
                //            var BOMDetailTerm02 = new BOMDetail();
                //            var ListBOMDetailWireSub = ListBOMDetailWire.Where(o => o.ParentID == BOMSub.ID).OrderBy(o => o.ID).ToList();
                //            if (ListBOMDetailWireSub.Count > 0)
                //            {
                //                BOMDetailWire = ListBOMDetailWireSub[0];
                //            }
                //            var ListBOMDetailTermSub = ListBOMDetailTerm.Where(o => o.ParentID == BOMSub.ID).OrderBy(o => o.ID).ToList();
                //            if (ListBOMDetailTermSub.Count > 0)
                //            {
                //                BOMDetailTerm01 = ListBOMDetailTermSub[0];
                //                if (ListBOMDetailTermSub.Count > 1)
                //                {
                //                    BOMDetailTerm02 = ListBOMDetailTermSub[1];
                //                }
                //            }
                //            if (BOMDetailWire.ID > 0)
                //            {
                //                tspartWire = Listtspart.Where(o => o.PART_NO == BOMDetailWire.MaterialCode02).FirstOrDefault();
                //                if (tspartWire == null)
                //                {
                //                    sql = @"INSERT INTO tspart (PART_NO, CREATE_DTM) VALUES ('" + BOMDetailWire.MaterialCode02 + "', NOW());";
                //                    sqlResult = await MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, sql);

                //                    sql = @"select * from tspart";
                //                    ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                //                    for (int i = 0; i < ds.Tables.Count; i++)
                //                    {
                //                        DataTable dt = ds.Tables[i];
                //                        Listtspart.AddRange(SQLHelper.ToList<tspart>(dt));
                //                    }
                //                }
                //                tspartWire = Listtspart.Where(o => o.PART_NO == BOMDetailWire.MaterialCode02).FirstOrDefault();
                //                if (tspartWire == null)
                //                {
                //                    tspartWire = new tspart();
                //                }
                //            }
                //            if (BOMDetailTerm01.ID > 0)
                //            {
                //                tspartTerm01 = Listtspart.Where(o => o.PART_NO == BOMDetailTerm01.MaterialCode02).FirstOrDefault();
                //                if (tspartTerm01 == null)
                //                {
                //                    sql = @"INSERT INTO tspart (PART_NO, CREATE_DTM) VALUES ('" + BOMDetailTerm01.MaterialCode02 + "', NOW());";
                //                    sqlResult = await MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, sql);

                //                    sql = @"select * from tspart";
                //                    ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                //                    for (int i = 0; i < ds.Tables.Count; i++)
                //                    {
                //                        DataTable dt = ds.Tables[i];
                //                        Listtspart.AddRange(SQLHelper.ToList<tspart>(dt));
                //                    }
                //                }
                //                tspartTerm01 = Listtspart.Where(o => o.PART_NO == BOMDetailTerm01.MaterialCode02).FirstOrDefault();
                //                if (tspartTerm01 == null)
                //                {
                //                    tspartTerm01 = new tspart();
                //                }
                //            }
                //            if (BOMDetailTerm02.ID > 0)
                //            {
                //                tspartTerm02 = Listtspart.Where(o => o.PART_NO == BOMDetailTerm02.MaterialCode02).FirstOrDefault();
                //                if (tspartTerm01 == null)
                //                {
                //                    sql = @"INSERT INTO tspart (PART_NO, CREATE_DTM) VALUES ('" + BOMDetailTerm02.MaterialCode02 + "', NOW());";
                //                    sqlResult = await MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, sql);

                //                    sql = @"select * from tspart";
                //                    ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                //                    for (int i = 0; i < ds.Tables.Count; i++)
                //                    {
                //                        DataTable dt = ds.Tables[i];
                //                        Listtspart.AddRange(SQLHelper.ToList<tspart>(dt));
                //                    }
                //                }
                //                tspartTerm02 = Listtspart.Where(o => o.PART_NO == BOMDetailTerm01.MaterialCode02).FirstOrDefault();
                //                if (tspartTerm02 == null)
                //                {
                //                    tspartTerm02 = new tspart();
                //                }
                //            }
                //            ListSQL.AppendLine(@"INSERT INTO torder_lead_bom (LEAD_SCN, LEAD_PN, BUNDLE_SIZE, DSCN_YN, CREATE_DTM, CompanyID, ECN, BOMID, FinishGoods, W_PN_IDX, T1_PN_IDX, T2_PN_IDX) VALUES ('LEAD', '" + BOMSub.MaterialCode + "', " + BOMSub.BundleSize + ", 'Y', NOW(), " + BOM.CompanyID + ", '" + BOMSub.Code + "', " + BOMSub.ID + ", '" + BOMSub.ParentName + "', " + tspartWire.PART_IDX + ", " + tspartTerm01.PART_IDX + ", " + tspartTerm02.PART_IDX + ");");

                //        }
                //        sql = ListSQL.ToString();
                //        sqlResult = await MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, sql);

                //        List<torder_lead_bom> Listtorder_lead_bom = new List<torder_lead_bom>();
                //        sql = @"select * from torder_lead_bom where ECN='" + BOM.Code + "'";
                //        ds = await MySQLHelper.FillDataSetBySQLAsync(MariaDBConectionString, sql);
                //        for (int i = 0; i < ds.Tables.Count; i++)
                //        {
                //            DataTable dt = ds.Tables[i];
                //            Listtorder_lead_bom.AddRange(SQLHelper.ToList<torder_lead_bom>(dt));
                //        }

                //        ListSQL = new StringBuilder();
                //        foreach (var BOMSub in ListBOMSPST)
                //        {
                //            var torder_lead_bomSPST = Listtorder_lead_bom.Where(o => o.LEAD_PN == BOMSub.MaterialCode).FirstOrDefault();
                //            if (torder_lead_bomSPST != null && torder_lead_bomSPST.LEAD_INDEX > 0)
                //            {
                //                var ListBOMLeadNoSub = ListBOMLeadNo.Where(o => o.ParentID01 == BOMSub.ID).ToList();
                //                if (ListBOMLeadNoSub.Count == 0)
                //                {
                //                    ListBOMLeadNoSub = ListBOMLeadNo.Where(o => o.ParentID01 == BOMSub.ID).ToList();
                //                }
                //                if (ListBOMLeadNoSub.Count == 0)
                //                {
                //                    ListBOMLeadNoSub = ListBOMLeadNo.Where(o => o.ParentID02 == BOMSub.ID).ToList();
                //                }
                //                if (ListBOMLeadNoSub.Count == 0)
                //                {
                //                    ListBOMLeadNoSub = ListBOMLeadNo.Where(o => o.ParentID03 == BOMSub.ID).ToList();
                //                }
                //                if (ListBOMLeadNoSub.Count == 0)
                //                {
                //                    ListBOMLeadNoSub = ListBOMLeadNo.Where(o => o.ParentID04 == BOMSub.ID).ToList();
                //                }
                //                if (ListBOMLeadNoSub.Count > 0)
                //                {
                //                    foreach (var BOMLeadNoSub in ListBOMLeadNoSub)
                //                    {
                //                        string S_LR = "L";
                //                        if (BOMLeadNoSub.DirT1 == "A")
                //                        {
                //                            S_LR = "L";
                //                        }
                //                        if (BOMLeadNoSub.DirT1 == "B")
                //                        {
                //                            S_LR = "R";
                //                        }
                //                        if (BOMLeadNoSub.DirT2 == "A")
                //                        {
                //                            S_LR = "L";
                //                        }
                //                        if (BOMLeadNoSub.DirT2 == "B")
                //                        {
                //                            S_LR = "R";
                //                        }
                //                        var torder_lead_bomLEAD = Listtorder_lead_bom.Where(o => o.LEAD_PN == BOMLeadNoSub.MaterialCode).FirstOrDefault();
                //                        if (torder_lead_bomLEAD != null && torder_lead_bomLEAD.LEAD_INDEX > 0)
                //                        {
                //                            ListSQL.AppendLine(@"INSERT INTO torder_lead_bom_spst (M_PART_IDX, S_PART_IDX, S_LR, CREATE_DTM) VALUES (" + torder_lead_bomSPST.LEAD_INDEX + ", " + torder_lead_bomLEAD.LEAD_INDEX + ", '" + S_LR + "', NOW());");
                //                        }
                //                    }
                //                }
                //            }
                //        }
                //        sql = ListSQL.ToString();
                //        sqlResult = await MySQLHelper.ExecuteNonQueryAsync(MariaDBConectionString, sql);
                //    }
                //}
            }
            return result;
        }
    }
}

