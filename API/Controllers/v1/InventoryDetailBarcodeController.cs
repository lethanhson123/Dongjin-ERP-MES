namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class InventoryDetailBarcodeController : BaseController<InventoryDetailBarcode, IInventoryDetailBarcodeService>
    {
        private readonly IInventoryDetailBarcodeService _InventoryDetailBarcodeService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IInventoryRepository _InventoryRepository;
        private readonly IInventoryDetailBarcodeRepository _InventoryDetailBarcodeRepository;
        private readonly IWarehouseInputDetailBarcodeRepository _WarehouseInputDetailBarcodeRepository;
        private readonly IWarehouseOutputDetailBarcodeRepository _WarehouseOutputDetailBarcodeRepository;
        private readonly IMembershipRepository _MembershipRepository;
        private readonly IMaterialRepository _MaterialRepository;
        public InventoryDetailBarcodeController(IInventoryDetailBarcodeService InventoryDetailBarcodeService
            , IWebHostEnvironment WebHostEnvironment
            , IInventoryRepository InventoryRepository
            , IInventoryDetailBarcodeRepository inventoryDetailBarcodeRepository
            , IWarehouseInputDetailBarcodeRepository warehouseInputDetailBarcodeRepository
            , IWarehouseOutputDetailBarcodeRepository WarehouseOutputDetailBarcodeRepository
            , IMembershipRepository MembershipRepository
            , IMaterialRepository MaterialRepository

            ) : base(InventoryDetailBarcodeService, WebHostEnvironment)
        {
            _InventoryDetailBarcodeService = InventoryDetailBarcodeService;
            _WebHostEnvironment = WebHostEnvironment;
            _InventoryRepository = InventoryRepository;
            _InventoryDetailBarcodeRepository = inventoryDetailBarcodeRepository;
            _WarehouseInputDetailBarcodeRepository = warehouseInputDetailBarcodeRepository;
            _WarehouseOutputDetailBarcodeRepository = WarehouseOutputDetailBarcodeRepository;
            _MembershipRepository = MembershipRepository;
            _MaterialRepository = MaterialRepository;
        }
        [AllowAnonymous]
        [HttpGet]
        [Route("InventoryDetailBarcodeCreateAutoAsync")]
        public virtual async Task<BaseResult<InventoryDetailBarcode>> InventoryDetailBarcodeCreateAutoAsync()
        {
            var result = new BaseResult<InventoryDetailBarcode>();
            try
            {
                var BaseParameter = new BaseParameter<InventoryDetailBarcode>();
                var ListInventoryDetailBarcode = await _InventoryDetailBarcodeService.GetByCondition(o => !string.IsNullOrEmpty(o.CategoryLocationName) && o.Active == true && o.ParentID == 1150).ToListAsync();
                //var ListInventoryDetailBarcodeBarcode = ListInventoryDetailBarcode.Select(o => o.Barcode).Distinct().ToList();
                //var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.CategoryDepartmentID == 23 && string.IsNullOrEmpty(o.CategoryLocationName) && ListInventoryDetailBarcodeBarcode.Contains(o.Barcode)).ToListAsync();
                //foreach (var WarehouseInputDetailBarcode in ListWarehouseInputDetailBarcode)
                //{
                //    var InventoryDetailBarcode = ListInventoryDetailBarcode.Where(o => o.Barcode == WarehouseInputDetailBarcode.Barcode).FirstOrDefault();
                //    if (InventoryDetailBarcode != null && InventoryDetailBarcode.ID > 0)
                //    {
                //        WarehouseInputDetailBarcode.CategoryLocationName = InventoryDetailBarcode.CategoryLocationName;
                //        await _WarehouseInputDetailBarcodeRepository.UpdateAsync(WarehouseInputDetailBarcode);
                //    }
                //}
                foreach (var InventoryDetailBarcode in ListInventoryDetailBarcode)
                {
                    var sql = @"update WarehouseInputDetailBarcode set CategoryLocationName='" + InventoryDetailBarcode.CategoryLocationName + "' where CategoryDepartmentID=23 AND CategoryLocationName IS NULL AND Barcode='" + InventoryDetailBarcode.Barcode + "';";
                    result.Message = await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);
                }
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByParentID_Active_SearchString_EmptyToListAsync")]
        public virtual async Task<BaseResult<InventoryDetailBarcode>> GetByParentID_Active_SearchString_EmptyToListAsync()
        {
            var result = new BaseResult<InventoryDetailBarcode>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<InventoryDetailBarcode>>(Request.Form["BaseParameter"]);
                result = await _InventoryDetailBarcodeService.GetByParentID_Active_SearchString_EmptyToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCategoryDepartmentIDToListAsync")]
        public virtual async Task<BaseResult<InventoryDetailBarcode>> GetByCategoryDepartmentIDToListAsync()
        {
            var result = new BaseResult<InventoryDetailBarcode>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<InventoryDetailBarcode>>(Request.Form["BaseParameter"]);
                result = await _InventoryDetailBarcodeService.GetByCategoryDepartmentIDToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("ExportToExcelAsync")]
        public virtual async Task<BaseResult<InventoryDetailBarcode>> ExportToExcelAsync()
        {
            var result = new BaseResult<InventoryDetailBarcode>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<InventoryDetailBarcode>>(Request.Form["BaseParameter"]);
                result = await _InventoryDetailBarcodeService.ExportToExcelAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("ExportWithCategoryLocationNameToExcelAsync")]
        public virtual async Task<BaseResult<InventoryDetailBarcode>> ExportWithCategoryLocationNameToExcelAsync()
        {
            var result = new BaseResult<InventoryDetailBarcode>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<InventoryDetailBarcode>>(Request.Form["BaseParameter"]);
                result = await _InventoryDetailBarcodeService.ExportWithCategoryLocationNameToExcelAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("ExportWithNotExistToExcelAsync")]
        public virtual async Task<BaseResult<InventoryDetailBarcode>> ExportWithNotExistToExcelAsync()
        {
            var result = new BaseResult<InventoryDetailBarcode>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<InventoryDetailBarcode>>(Request.Form["BaseParameter"]);
                result = await _InventoryDetailBarcodeService.ExportWithNotExistToExcelAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("ExportWithQuantityToExcelAsync")]
        public virtual async Task<BaseResult<InventoryDetailBarcode>> ExportWithQuantityToExcelAsync()
        {
            var result = new BaseResult<InventoryDetailBarcode>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<InventoryDetailBarcode>>(Request.Form["BaseParameter"]);
                result = await _InventoryDetailBarcodeService.ExportWithQuantityToExcelAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("SyncCategoryLocationNameByParentIDAsync")]
        public virtual async Task<BaseResult<InventoryDetailBarcode>> SyncCategoryLocationNameByParentIDAsync()
        {
            var result = new BaseResult<InventoryDetailBarcode>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<InventoryDetailBarcode>>(Request.Form["BaseParameter"]);
                result = await _InventoryDetailBarcodeService.SyncCategoryLocationNameByParentIDAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("SyncQuantityByParentIDAsync")]
        public virtual async Task<BaseResult<InventoryDetailBarcode>> SyncQuantityByParentIDAsync()
        {
            var result = new BaseResult<InventoryDetailBarcode>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<InventoryDetailBarcode>>(Request.Form["BaseParameter"]);
                result = await _InventoryDetailBarcodeService.SyncQuantityByParentIDAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("SyncByParentIDOutputBarcodeToListAsync")]
        public virtual async Task<BaseResult<InventoryDetailBarcode>> SyncByParentIDOutputBarcodeToListAsync()
        {
            var result = new BaseResult<InventoryDetailBarcode>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<InventoryDetailBarcode>>(Request.Form["BaseParameter"]);
                result = await _InventoryDetailBarcodeService.SyncByParentIDOutputBarcodeToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("SaveListAsync")]
        public override async Task<BaseResult<InventoryDetailBarcode>> SaveListAsync()
        {
            var result = new BaseResult<InventoryDetailBarcode>();
            result.List = new List<InventoryDetailBarcode>();
            result.BaseModel = new InventoryDetailBarcode();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<InventoryDetailBarcode>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null && BaseParameter.List != null && BaseParameter.List.Count > 0 && BaseParameter.ParentID > 0 && BaseParameter.CategoryDepartmentID > 0)
                {
                    string folderPathRoot = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, result.BaseModel.GetType().Name);
                    bool isFolderExists = System.IO.Directory.Exists(folderPathRoot);
                    if (!isFolderExists)
                    {
                        System.IO.Directory.CreateDirectory(folderPathRoot);
                    }
                    string fileName = result.BaseModel.GetType().Name + "-" + BaseParameter.ParentID + "-" + GlobalHelper.InitializationDateTimeCode + ".json";
                    string path = Path.Combine(folderPathRoot, fileName);
                    bool isFileExists = System.IO.File.Exists(path);
                    if (!isFileExists)
                    {
                        var List = BaseParameter.List;
                        string json = JsonConvert.SerializeObject(List);
                        using (FileStream fs = new FileStream(path, FileMode.Create))
                        {
                            using (StreamWriter w = new StreamWriter(fs, Encoding.UTF8))
                            {
                                w.WriteLine(json);
                            }
                        }
                    }
                    result.List = BaseParameter.List.Where(o => o.Active == true).ToList();
                    await ProcessAsync(result.List, BaseParameter.ParentID);
                }
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("SaveListByParentIDViaJSONAsync")]
        public virtual async Task<BaseResult<InventoryDetailBarcode>> SaveListByParentIDViaJSONAsync()
        {
            var result = new BaseResult<InventoryDetailBarcode>();
            result.List = new List<InventoryDetailBarcode>();
            result.BaseModel = new InventoryDetailBarcode();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<InventoryDetailBarcode>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null && BaseParameter.ParentID > 0)
                {
                    string folderPathRoot = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, result.BaseModel.GetType().Name);
                    if (Directory.Exists(folderPathRoot))
                    {
                        DirectoryInfo dirInfo = new DirectoryInfo(folderPathRoot);
                        if (dirInfo.Exists)
                        {
                            FileInfo[] files = dirInfo.GetFiles().OrderByDescending(f => f.CreationTime).ToArray();
                            foreach (FileInfo fileInfo in files)
                            {
                                var fileName = fileInfo.Name;
                                var parts = fileName.Split('-');
                                if (parts.Length > 1)
                                {
                                    try
                                    {
                                        if (long.TryParse(parts[1], out long ParentID))
                                        {
                                            if (BaseParameter.ParentID == ParentID)
                                            {
                                                string jsonString = System.IO.File.ReadAllText(fileInfo.FullName);
                                                var ListInventoryDetailBarcode = JsonConvert.DeserializeObject<List<InventoryDetailBarcode>>(jsonString);

                                                if (ListInventoryDetailBarcode != null && ListInventoryDetailBarcode.Count > 0)
                                                {
                                                    ListInventoryDetailBarcode = ListInventoryDetailBarcode.Where(o => o.Active == true && !string.IsNullOrEmpty(o.Barcode) && !string.IsNullOrEmpty(o.CategoryLocationName) && o.Quantity01 > 0).ToList();
                                                    foreach (var InventoryDetailBarcode in ListInventoryDetailBarcode)
                                                    {
                                                        InventoryDetailBarcode.Active = true;
                                                        result.List.Add(InventoryDetailBarcode);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        var Message = ex.Message;
                                    }
                                }
                            }
                        }
                        await ProcessAsync(result.List, BaseParameter.ParentID);

                    }
                }
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        private async Task<int> ProcessAsync(List<InventoryDetailBarcode> List, long? ParentID)
        {
            var result = 1;
            if (List.Count > 0)
            {
                var Date = new DateTime(GlobalHelper.InitializationDateTime.Year, GlobalHelper.InitializationDateTime.Month, GlobalHelper.InitializationDateTime.Day, 0, 0, 0);
                var OriginalEquipmentManufacturer = GlobalHelper.InitializationString;
                long? CategoryDepartmentID = 23;
                long? CompanyID = GlobalHelper.CompanyID;
                var Inventory = await _InventoryRepository.GetByIDAsync(ParentID.Value);
                if (Inventory.ID > 0)
                {
                    CompanyID = Inventory.CompanyID;
                    CategoryDepartmentID = Inventory.SupplierID;
                    OriginalEquipmentManufacturer = Inventory.OriginalEquipmentManufacturer ?? GlobalHelper.InitializationString;
                    Inventory.Date = Inventory.Date ?? Date;
                    Date = new DateTime(Inventory.Date.Value.Year, Inventory.Date.Value.Month, Inventory.Date.Value.Day, 0, 0, 0);
                }
                var ListOriginalEquipmentManufacturer = new List<string>();
                foreach (var OEM in OriginalEquipmentManufacturer.Split(';'))
                {
                    ListOriginalEquipmentManufacturer.Add(OEM);
                }

                var ListAdd = new List<InventoryDetailBarcode>();
                var ListUpdate = new List<InventoryDetailBarcode>();
                var ListRemove = new List<InventoryDetailBarcode>();
                var ListMembership = await _MembershipRepository.GetAllToListAsync();
                var ListMaterial = await _MaterialRepository.GetByCondition(o => o.CompanyID == CompanyID && ListOriginalEquipmentManufacturer.Contains(o.OriginalEquipmentManufacturer ?? GlobalHelper.InitializationString)).ToListAsync();
                var ListMaterialCode = ListMaterial.Select(o => o.Code).ToList();

                var ListUnique = new List<InventoryDetailBarcode>();
                var ListSort = List.Where(o => ListMaterialCode.Contains(o.MaterialName)).OrderBy(o => o.Barcode).ToList();
                var Barcode = GlobalHelper.InitializationString;
                foreach (var InventoryDetailBarcode in ListSort)
                {
                    if (Barcode != InventoryDetailBarcode.Barcode)
                    {
                        Barcode = InventoryDetailBarcode.Barcode;
                        var ListInventoryDetailBarcodeUnique = ListSort.Where(o => o.Barcode == Barcode).OrderByDescending(o => o.DateScan).ToList();
                        if (ListInventoryDetailBarcodeUnique.Count > 0)
                        {
                            var InventoryDetailBarcodeCheck = ListUnique.Where(o => o.Barcode == Barcode).FirstOrDefault();
                            if (InventoryDetailBarcodeCheck == null)
                            {
                                ListUnique.Add(ListInventoryDetailBarcodeUnique[0]);
                            }
                        }
                    }
                }
                List = ListUnique;

                string sql = "UPDATE InventoryDetailBarcode SET ACTIVE=0 WHERE ParentID=" + ParentID;
                await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);

                var ListFilter = await _InventoryDetailBarcodeRepository.GetByCondition(o => o.ParentID == ParentID).ToListAsync();
                List = List.OrderBy(o => o.DateScan).ToList();
                foreach (var InventoryDetailBarcode in List)
                {
                    if (!string.IsNullOrEmpty(InventoryDetailBarcode.CategoryLocationName))
                    {
                        InventoryDetailBarcode.CategoryLocationName = InventoryDetailBarcode.CategoryLocationName.ToUpper();
                        InventoryDetailBarcode.CategoryLocationName = InventoryDetailBarcode.CategoryLocationName.Replace(" ", "-");
                    }
                    if (!string.IsNullOrEmpty(InventoryDetailBarcode.MaterialName))
                    {
                        InventoryDetailBarcode.MaterialName = InventoryDetailBarcode.MaterialName.ToUpper();
                    }
                    if (!string.IsNullOrEmpty(InventoryDetailBarcode.Barcode) && !string.IsNullOrEmpty(InventoryDetailBarcode.CategoryLocationName) && !string.IsNullOrEmpty(InventoryDetailBarcode.MaterialName))
                    {
                        var Material = ListMaterial.Where(o => o.Code == InventoryDetailBarcode.MaterialName).FirstOrDefault();
                        if (Material != null && Material.ID > 0)
                        {
                            InventoryDetailBarcode.FileName = OriginalEquipmentManufacturer;
                            InventoryDetailBarcode.Date01 = InventoryDetailBarcode.DateScan ?? GlobalHelper.InitializationDateTime;
                            InventoryDetailBarcode.UpdateDate = InventoryDetailBarcode.Date01;
                            InventoryDetailBarcode.Barcode = InventoryDetailBarcode.Barcode.ToUpper();
                            var parts = InventoryDetailBarcode.Barcode.Split(new[] { "$$" }, StringSplitOptions.None);
                            if (parts[parts.Length - 1] == "00")
                            {
                                InventoryDetailBarcode.Quantity01 = 0;
                            }
                            else
                            {
                                if (InventoryDetailBarcode.Quantity01 == 0)
                                {
                                    try
                                    {
                                        InventoryDetailBarcode.Quantity01 = decimal.Parse(parts[1]);
                                    }
                                    catch (Exception ex)
                                    {
                                        var Message = ex.Message;
                                    }
                                }
                            }
                            if (InventoryDetailBarcode.Quantity01 == null)
                            {
                                InventoryDetailBarcode.Active = false;
                            }
                            if (InventoryDetailBarcode.Quantity01 > 0)
                            {
                                InventoryDetailBarcode.Active = true;
                            }
                            InventoryDetailBarcode.UpdateUserID01 = InventoryDetailBarcode.UpdateUserID;
                            var Membership = ListMembership.Where(o => o.ID == InventoryDetailBarcode.UpdateUserID01).FirstOrDefault();
                            if (Membership != null && Membership.ID > 0)
                            {
                                InventoryDetailBarcode.UpdateUserCode = Membership.UserName;
                                InventoryDetailBarcode.UpdateUserName = Membership.Name;
                                InventoryDetailBarcode.UpdateUserCode01 = InventoryDetailBarcode.UpdateUserCode;
                                InventoryDetailBarcode.UpdateUserName01 = InventoryDetailBarcode.UpdateUserName;
                            }

                            var InventoryDetailBarcodeCheck = ListFilter.Where(o => o.Barcode == InventoryDetailBarcode.Barcode).OrderBy(o => o.ID).FirstOrDefault();
                            if (InventoryDetailBarcodeCheck == null)
                            {
                                ListAdd.Add(InventoryDetailBarcode);
                                ListFilter.Add(InventoryDetailBarcode);
                            }
                            else
                            {
                                InventoryDetailBarcodeCheck.Active = InventoryDetailBarcode.Active;
                                InventoryDetailBarcodeCheck.CategoryLocationName = InventoryDetailBarcode.CategoryLocationName;
                                InventoryDetailBarcodeCheck.FileName = InventoryDetailBarcode.FileName;

                                InventoryDetailBarcodeCheck.Quantity01 = InventoryDetailBarcode.Quantity01;
                                InventoryDetailBarcodeCheck.Date01 = InventoryDetailBarcode.Date01;

                                InventoryDetailBarcodeCheck.UpdateUserID = InventoryDetailBarcode.UpdateUserID;
                                InventoryDetailBarcodeCheck.UpdateUserCode = InventoryDetailBarcode.UpdateUserCode;
                                InventoryDetailBarcodeCheck.UpdateUserName = InventoryDetailBarcode.UpdateUserName;

                                InventoryDetailBarcodeCheck.UpdateUserID01 = InventoryDetailBarcode.UpdateUserID01;
                                InventoryDetailBarcodeCheck.UpdateUserCode01 = InventoryDetailBarcode.UpdateUserCode01;
                                InventoryDetailBarcodeCheck.UpdateUserName01 = InventoryDetailBarcode.UpdateUserName01;

                                ListUpdate.Add(InventoryDetailBarcodeCheck);
                            }
                        }
                    }
                }


                await _InventoryDetailBarcodeRepository.UpdateRangeAsync(ListUpdate);
                foreach (var InventoryDetailBarcode in ListAdd)
                {
                    var BaseParameterSave = new BaseParameter<InventoryDetailBarcode>();
                    BaseParameterSave.BaseModel = InventoryDetailBarcode;
                    await _InventoryDetailBarcodeService.SaveAsync(BaseParameterSave);
                }

                ListFilter = await _InventoryDetailBarcodeService.GetByCondition(o => o.Active == true && !string.IsNullOrEmpty(o.CategoryLocationName) && (o.Quantity01 == null || o.Quantity01 <= 0) && o.ParentID == ParentID).ToListAsync();
                ListAdd = new List<InventoryDetailBarcode>();
                ListUpdate = new List<InventoryDetailBarcode>();
                foreach (var InventoryDetailBarcode in ListFilter)
                {
                    if (!string.IsNullOrEmpty(InventoryDetailBarcode.Barcode) && !string.IsNullOrEmpty(InventoryDetailBarcode.CategoryLocationName))
                    {
                        var parts = InventoryDetailBarcode.Barcode.Split(new[] { "$$" }, StringSplitOptions.None);
                        if (parts[parts.Length - 1] == "00")
                        {
                            InventoryDetailBarcode.Quantity01 = 0;
                        }
                        else
                        {
                            if (InventoryDetailBarcode.Quantity01 == 0)
                            {
                                if (parts.Length > 3)
                                {
                                    try
                                    {
                                        InventoryDetailBarcode.Quantity01 = decimal.Parse(parts[1]);
                                    }
                                    catch (Exception ex)
                                    {
                                        var Message = ex.Message;
                                    }
                                }
                            }
                        }
                        if (InventoryDetailBarcode.Quantity01 == null)
                        {
                            InventoryDetailBarcode.Active = false;
                        }
                        if (InventoryDetailBarcode.Quantity01 > 0)
                        {
                            InventoryDetailBarcode.Active = true;
                        }
                        ListUpdate.Add(InventoryDetailBarcode);
                    }
                }
                await _InventoryDetailBarcodeRepository.UpdateRangeAsync(ListUpdate);


                ListFilter = await _InventoryDetailBarcodeService.GetByCondition(o => o.Active == true && o.ParentID == ParentID && o.Quantity01 > 1000000).ToListAsync();
                if (ListFilter.Count > 0)
                {
                    ListUpdate = new List<InventoryDetailBarcode>();
                    var ListFilterBarcode = ListFilter.Select(o => o.Barcode).Distinct().ToList();
                    var ListWarehouseInputDetailBarcode001 = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.CategoryDepartmentID == CategoryDepartmentID && !string.IsNullOrEmpty(o.Barcode) && ListFilterBarcode.Contains(o.Barcode)).ToListAsync();
                    foreach (var InventoryDetailBarcode in ListFilter)
                    {
                        var WarehouseInputDetailBarcode = ListWarehouseInputDetailBarcode001.Where(o => o.Barcode == InventoryDetailBarcode.Barcode).FirstOrDefault();
                        if (WarehouseInputDetailBarcode != null && WarehouseInputDetailBarcode.ID > 0)
                        {
                            InventoryDetailBarcode.Quantity01 = WarehouseInputDetailBarcode.QuantityInventory;
                        }
                    }
                    await _InventoryDetailBarcodeRepository.UpdateRangeAsync(ListUpdate);
                }

                var ListWarehouseOutputDetailBarcode = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.CategoryDepartmentID == CategoryDepartmentID && o.DateScan != null && o.DateScan.Value.Date >= Date.Date).ToListAsync();
                ListFilter = await _InventoryDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.ParentID == ParentID).ToListAsync();
                if (CategoryDepartmentID > 0)
                {
                    if (ListFilter.Count > 0)
                    {
                        var ListCategoryLocationName = ListFilter.Select(o => o.CategoryLocationName).Distinct().ToList();
                        var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => ListCategoryLocationName.Contains(o.CategoryLocationName) && o.Active == true && o.QuantityInventory > 0 && o.CategoryDepartmentID == CategoryDepartmentID).ToListAsync();
                        for (var i = 0; i < ListWarehouseInputDetailBarcode.Count; i++)
                        {
                            ListWarehouseInputDetailBarcode[i].CategoryLocationName = GlobalHelper.InitializationString;
                        }
                        await _WarehouseInputDetailBarcodeRepository.UpdateRangeAsync(ListWarehouseInputDetailBarcode);
                        var ListBarcode = ListFilter.Select(o => o.Barcode).Distinct().ToList();
                        ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.CategoryDepartmentID == CategoryDepartmentID && !string.IsNullOrEmpty(o.Barcode) && ListBarcode.Contains(o.Barcode)).ToListAsync();
                        if (ListWarehouseInputDetailBarcode.Count > 0)
                        {
                            for (var i = 0; i < ListWarehouseInputDetailBarcode.Count; i++)
                            {
                                var InventoryDetailBarcode = ListFilter.Where(o => o.Barcode == ListWarehouseInputDetailBarcode[i].Barcode).FirstOrDefault();
                                if (InventoryDetailBarcode != null)
                                {
                                    var ListWarehouseOutputDetailBarcodeSub = ListWarehouseOutputDetailBarcode.Where(o => o.Barcode == ListWarehouseInputDetailBarcode[i].Barcode).ToList();
                                    var QuantityOutput = ListWarehouseOutputDetailBarcodeSub.Sum(o => o.Quantity);
                                    if (!string.IsNullOrEmpty(OriginalEquipmentManufacturer))
                                    {
                                        //ListWarehouseInputDetailBarcode[i].OriginalEquipmentManufacturer = OriginalEquipmentManufacturer;
                                    }
                                    if (!string.IsNullOrEmpty(InventoryDetailBarcode.CategoryLocationName))
                                    {
                                        ListWarehouseInputDetailBarcode[i].CategoryLocationName = InventoryDetailBarcode.CategoryLocationName;
                                    }
                                    ListWarehouseInputDetailBarcode[i].Quantity = (InventoryDetailBarcode.Quantity01 - QuantityOutput) + ListWarehouseInputDetailBarcode[i].QuantityOutput;
                                    ListWarehouseInputDetailBarcode[i].QuantityInventory = ListWarehouseInputDetailBarcode[i].Quantity - ListWarehouseInputDetailBarcode[i].QuantityOutput;
                                    ListWarehouseInputDetailBarcode[i].Active = true;
                                }                                
                            }
                            await _WarehouseInputDetailBarcodeRepository.UpdateRangeAsync(ListWarehouseInputDetailBarcode);
                        }

                        var ListMaterialName = ListFilter.Select(o => o.MaterialName).Distinct().ToList();

                        ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.QuantityInventory > 0 && o.CategoryDepartmentID == CategoryDepartmentID && !string.IsNullOrEmpty(o.Barcode) && !ListBarcode.Contains(o.Barcode) && !string.IsNullOrEmpty(o.MaterialName) && ListMaterialName.Contains(o.MaterialName)).ToListAsync();
                        if (ListWarehouseInputDetailBarcode.Count > 0)
                        {
                            for (var i = 0; i < ListWarehouseInputDetailBarcode.Count; i++)
                            {
                                ListWarehouseInputDetailBarcode[i].Active = false;
                            }
                            await _WarehouseInputDetailBarcodeRepository.UpdateRangeAsync(ListWarehouseInputDetailBarcode);
                        }

                        StringBuilder ListSQL = new StringBuilder();

                        ListSQL.AppendLine("UPDATE WarehouseInputDetailBarcode JOIN InventoryDetailBarcode ON WarehouseInputDetailBarcode.Barcode=InventoryDetailBarcode.Barcode");
                        ListSQL.AppendLine(" SET WarehouseInputDetailBarcode.CategoryLocationName=InventoryDetailBarcode.CategoryLocationName");
                        ListSQL.AppendLine(" WHERE WarehouseInputDetailBarcode.CategoryLocationName IS NULL ");
                        ListSQL.AppendLine(" AND InventoryDetailBarcode.Active=1");
                        ListSQL.AppendLine(" AND InventoryDetailBarcode.CategoryLocationName IS NOT NULL ");
                        ListSQL.AppendLine(" AND InventoryDetailBarcode.ParentID IN (" + ParentID + ");");

                        var Message = await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, ListSQL.ToString());
                    }
                }

            }
            return result;
        }
    }
}

