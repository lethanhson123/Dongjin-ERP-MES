namespace API.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class MembershipController : BaseController<Membership, IMembershipService>
    {
        private readonly IMembershipService _MembershipService;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly ICategoryHRMPhongBanService _CategoryHRMPhongBanService;

        public MembershipController(IMembershipService MembershipService, IWebHostEnvironment WebHostEnvironment, ICategoryHRMPhongBanService CategoryHRMPhongBanService) : base(MembershipService, WebHostEnvironment)
        {
            _MembershipService = MembershipService;
            _WebHostEnvironment = WebHostEnvironment;
            _CategoryHRMPhongBanService = CategoryHRMPhongBanService;
        }
        [HttpPost]
        [Route("GetOrganizationMembersPagedAsync")]
        public async Task<BaseResult<Service.Model.OrganizationChartMemberDto>> GetOrganizationMembersPagedAsync()
        {
            var result = new BaseResult<Service.Model.OrganizationChartMemberDto>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.GetOrganizationMembersPagedAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetOrganizationChartNodesAsync")]
        public async Task<BaseResult<Service.Model.OrganizationChartNodeDto>> GetOrganizationChartNodesAsync()
        {
            var result = new BaseResult<Service.Model.OrganizationChartNodeDto>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.GetOrganizationChartNodesAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetOrganizationDepartmentOptionsAsync")]
        public async Task<List<Service.Model.OrganizationChartDepartmentOptionDto>> GetOrganizationDepartmentOptionsAsync()
        {
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                return await _MembershipService.GetOrganizationDepartmentOptionsAsync(BaseParameter);
            }
            catch
            {
                return new List<Service.Model.OrganizationChartDepartmentOptionDto>();
            }
        }

        [HttpPost]
        [Route("GetOrganizationManagerCandidatesAsync")]
        public async Task<BaseResult<Membership>> GetOrganizationManagerCandidatesAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.GetOrganizationManagerCandidatesAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetOrganizationDirectManagerIDsAsync")]
        public async Task<BaseResult<Membership>> GetOrganizationDirectManagerIDsAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.GetOrganizationDirectManagerIDsAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("UpdateOrganizationAssignmentAsync")]
        public async Task<BaseResult<Membership>> UpdateOrganizationAssignmentAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.UpdateOrganizationAssignmentAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("AuthenticationAsync")]
        public virtual async Task<BaseResult<Membership>> AuthenticationAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.AuthenticationAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("GetByUserNameAsync")]
        public virtual async Task<BaseResult<Membership>> GetByUserNameAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.GetByUserNameAsync(BaseParameter);
            }

            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
   
        [AllowAnonymous]
        [HttpPost]
        [Route("GetByUserName20260825Async")]
        public virtual async Task<BaseResult<Membership>> GetByUserName20260825Async()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.GetByUserNameAsync(BaseParameter);
                if (result.BaseModel != null && result.BaseModel.ID > 0)
                {
                    if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                    {
                        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                        byte[] bytes = Encoding.GetEncoding(1252).GetBytes(BaseParameter.SearchString);
                        string correctedText = Encoding.UTF8.GetString(bytes);
                        string[] info = correctedText.Split('|');
                        result.BaseModel.CCCD = info[0];
                        result.BaseModel.Name = info[2];
                        result.BaseModel.CategoryHRMGioiTinhName = info[4];
                        result.BaseModel.DiaChi = info[5];

                        try
                        {
                            string Value = info[3];
                            string Ngay = Value.Substring(0, 2);
                            string Thang = Value.Substring(2, 2);
                            string Nam = Value.Substring(4);
                            result.BaseModel.NgaySinh = new DateTime(int.Parse(Nam), int.Parse(Thang), int.Parse(Ngay));
                        }
                        catch (Exception ex)
                        {
                            string mes = ex.Message;
                        }
                        try
                        {
                            string Value = info[6];
                            string Ngay = Value.Substring(0, 2);
                            string Thang = Value.Substring(2, 2);
                            string Nam = Value.Substring(4);
                            result.BaseModel.CCCDNgayCap = new DateTime(int.Parse(Nam), int.Parse(Thang), int.Parse(Ngay));
                        }
                        catch (Exception ex)
                        {
                            string mes = ex.Message;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }


        [AllowAnonymous]
        [HttpPost]
        [Route("SyncFileName")]
        public virtual async Task<BaseResult<Membership>> SyncFileName()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.SyncFileName(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }



        [AllowAnonymous]
        [HttpPost]
        [Route("GetByUserName20260926Async")]
        public virtual async Task<BaseResult<Membership>> GetByUserName20260926Async()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.GetByUserNameAsync(BaseParameter);
                if (result.BaseModel != null && result.BaseModel.ID > 0)
                {
                    if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                    {
                        string correctedText = VietnameseQRHelper.FixVietnameseQrEncoding(BaseParameter.SearchString);                     
                        string[] info = correctedText.Split('|');
                        result.BaseModel.CCCD = info[0];
                        result.BaseModel.Name = info[2];
                        result.BaseModel.CategoryHRMGioiTinhName = info[4];
                        result.BaseModel.DiaChi = info[5];

                        try
                        {
                            string Value = info[3];
                            string Ngay = Value.Substring(0, 2);
                            string Thang = Value.Substring(2, 2);
                            string Nam = Value.Substring(4);
                            result.BaseModel.NgaySinh = new DateTime(int.Parse(Nam), int.Parse(Thang), int.Parse(Ngay));
                        }
                        catch (Exception ex)
                        {
                            string mes = ex.Message;
                        }
                        try
                        {
                            string Value = info[6];
                            string Ngay = Value.Substring(0, 2);
                            string Thang = Value.Substring(2, 2);
                            string Nam = Value.Substring(4);
                            result.BaseModel.CCCDNgayCap = new DateTime(int.Parse(Nam), int.Parse(Thang), int.Parse(Ngay));
                        }
                        catch (Exception ex)
                        {
                            string mes = ex.Message;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }


        [AllowAnonymous]
        [HttpPost]
        [Route("GetByCategoryHRMPhongBanIdAsync")]
        public virtual async Task<BaseResult<Membership>> GetByCategoryHRMPhongBanIdAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.GetByCategoryHRMPhongBanIdAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }



        [HttpPost]
        [Route("GetByCompanyIDToList20260915Async")]
        public virtual async Task<BaseResult<Membership>> GetByCompanyIDToList20260915Async()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.GetByCompanyIDToList20260915Async(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [Route("GetByParentIDCategoryPhongBanIDAsync")]
        public virtual async Task<BaseResult<Membership>> GetByParentIDCategoryPhongBanIDAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.GetByParentIDCategoryPhongBanIDAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }


        [AllowAnonymous]
        [HttpPost]
        [Route("Save20260925Async")]
        public virtual async Task<BaseResult<Membership>> Save20260925Async()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                BaseParameter.BaseModel.Active = true;
                result = await _MembershipService.UpdateAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("Save2026Async")]
        public virtual async Task<BaseResult<Membership>> Save2026Async()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                if (BaseParameter == null)
                {
                    BaseParameter = new BaseParameter<Membership>();
                }
                if (BaseParameter.BaseModel == null)
                {
                    BaseParameter.BaseModel = new Membership();
                }
                if (Request.Form.Files.Count > 0)
                {
                    var file = Request.Form.Files[0];
                    if (file == null || file.Length == 0)
                    {
                    }
                    if (file != null)
                    {
                        string fileExtension = Path.GetExtension(file.FileName);
                        BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "_" + BaseParameter.BaseModel.ID + "_" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;
                        if (!string.IsNullOrEmpty(BaseParameter.BaseModel.Name))
                        {
                            BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.ID + "-" + GlobalHelper.SetName(BaseParameter.BaseModel.Name) + "_" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;
                        }
                        string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, BaseParameter.BaseModel.GetType().Name);
                        bool isFolderExists = System.IO.Directory.Exists(folderPath);
                        if (!isFolderExists)
                        {
                            System.IO.Directory.CreateDirectory(folderPath);
                        }
                        var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                        using (var stream = new FileStream(physicalPath, FileMode.Create))
                        {
                            file.CopyTo(stream);
                            BaseParameter.BaseModel.FileName = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + BaseParameter.BaseModel.GetType().Name + "/" + BaseParameter.BaseModel.FileName;
                        }
                        //BaseParameter.BaseModel.FileName = GlobalHelper.ConvertFileToBase64(physicalPath);
                    }
                }
                result = await _MembershipService.Save2026Async(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("Save20260928Async")]
        public virtual async Task<BaseResult<Membership>> Save20260928Async()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                if (BaseParameter == null)
                {
                    BaseParameter = new BaseParameter<Membership>();
                }
                if (BaseParameter.BaseModel == null)
                {
                    BaseParameter.BaseModel = new Membership();
                }
                if (Request.Form.Files.Count > 0)
                {
                    var file = Request.Form.Files[0];
                    if (file == null || file.Length == 0)
                    {
                    }
                    if (file != null)
                    {
                        string fileExtension = Path.GetExtension(file.FileName);
                        BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "_" + BaseParameter.BaseModel.ID + "_" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;
                        if (!string.IsNullOrEmpty(BaseParameter.BaseModel.Name))
                        {
                            BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.ID + "-" + GlobalHelper.SetName(BaseParameter.BaseModel.Name) + "_" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;
                        }
                        string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, BaseParameter.BaseModel.GetType().Name);
                        bool isFolderExists = System.IO.Directory.Exists(folderPath);
                        if (!isFolderExists)
                        {
                            System.IO.Directory.CreateDirectory(folderPath);
                        }
                        var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                        using (var stream = new FileStream(physicalPath, FileMode.Create))
                        {
                            file.CopyTo(stream);
                            BaseParameter.BaseModel.FileName = GlobalHelper.URLSite + "/" + GlobalHelper.Upload + "/" + BaseParameter.BaseModel.GetType().Name + "/" + BaseParameter.BaseModel.FileName;
                        }
                    }
                }
                else
                {
                    if (BaseParameter.BaseModel.ID > 0)
                    {
                        var BaseParameterOld = new BaseParameter<Membership>();
                        BaseParameterOld.ID = BaseParameter.BaseModel.ID;
                        var modelOld = await _MembershipService.GetByIDAsync(BaseParameterOld);
                        if (modelOld != null && modelOld.BaseModel != null && !string.IsNullOrEmpty(modelOld.BaseModel.FileName))
                        {
                            BaseParameter.BaseModel.FileName = modelOld.BaseModel.FileName;
                        }
                    }
                }
                result = await _MembershipService.Save20260928Async(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("SaveList2026Async")]
        public virtual async Task<BaseResult<Membership>> SaveList2026Async()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null && BaseParameter.List != null && BaseParameter.List.Count > 0)
                {
                    result.List = new List<Membership>();
                    foreach (var item in BaseParameter.List)
                    {
                        var BaseParameterItem = new BaseParameter<Membership>();
                        BaseParameterItem.BaseModel = item;
                        BaseParameterItem.CompanyID = BaseParameter.CompanyID;
                        var resultItem = await _MembershipService.Save2026Async(BaseParameterItem);
                        if (resultItem.BaseModel != null && resultItem.BaseModel.ID > 0)
                        {
                            result.List.Add(resultItem.BaseModel);
                        }
                    }
                    result.Message = "Save success";
                }
            }
            catch (Exception ex)
            {
                result.Message = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("TranslateKoreanAsync")]
        public virtual async Task<BaseResult<Membership>> TranslateKoreanAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.TranslateKoreanAsync(BaseParameter);
            }
            catch (Exception ex)
            {

                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("Save20260811Async")]
        public virtual async Task<BaseResult<Membership>> Save20260811Async()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.Save20260811Async(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("Save20260818Async")]
        public virtual async Task<BaseResult<Membership>> Save20260818Async()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.Save20260818Async(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [AllowAnonymous]
        [HttpPost]
        [Route("MembershipCreateAutoAsync")]
        public virtual async Task<BaseResult<Membership>> MembershipCreateAutoAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = new BaseParameter<Membership>();
                result = await _MembershipService.CreateAutoAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyIDToExcelAsync")]
        public virtual async Task<BaseResult<Membership>> GetByCompanyIDToExcelAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.GetByCompanyIDToExcelAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyIDToExcel20260905Async")]
        public virtual async Task<BaseResult<Membership>> GetByCompanyIDToExcel20260905Async()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.GetByCompanyIDToExcel20260905Async(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCategoryDepartmentID_ActiveToListAsync")]
        public virtual async Task<BaseResult<Membership>> GetByCategoryDepartmentID_ActiveToListAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.GetByCategoryDepartmentID_ActiveToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCategoryDepartmentID_CategoryPositionID_ActiveToListAsync")]
        public virtual async Task<BaseResult<Membership>> GetByCategoryDepartmentID_CategoryPositionID_ActiveToListAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.GetByCategoryDepartmentID_CategoryPositionID_ActiveToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByMembershipID_CategoryPositionID_ActiveToListAsync")]
        public virtual async Task<BaseResult<Membership>> GetByMembershipID_CategoryPositionID_ActiveToListAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.GetByMembershipID_CategoryPositionID_ActiveToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("IsPasswordValidWithRegex")]
        public virtual async Task<BaseResult<Membership>> IsPasswordValidWithRegex()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.IsPasswordValidWithRegex(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("ChangePasswordAsync")]
        public virtual async Task<BaseResult<Membership>> ChangePasswordAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var membershipIdClaim = User.Claims.FirstOrDefault(c => c.Type == "ID")?.Value;
                long membershipID = 0;
                long.TryParse(membershipIdClaim, out membershipID);

                var baseParameterString = Request.Form["BaseParameter"].ToString();
                var model = JsonConvert.DeserializeObject<Service.Model.MembershipChangePasswordModel>(baseParameterString);
                if (model != null)
                {
                    model.IPAddress = HttpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString() ?? "Unknown";
                }

                result = await _MembershipService.ChangePasswordAsync(membershipID, model);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("PrintAsync")]
        public virtual async Task<BaseResult<Membership>> PrintAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.PrintAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("PrintByListAsync")]
        public virtual async Task<BaseResult<Membership>> PrintByListAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.PrintByListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_SearchStringToListAsync")]
        public virtual async Task<BaseResult<Membership>> GetByCompanyID_SearchStringToListAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.GetByCompanyID_SearchStringToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByCompanyID_SearchString_DateToListAsync")]
        public virtual async Task<BaseResult<Membership>> GetByCompanyID_SearchString_DateToListAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.GetByCompanyID_SearchString_DateToListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                string mes = ex.Message;
            }
            return result;
        }

        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveAndUploadFileAsync")]
        public override async Task<BaseResult<Membership>> SaveAndUploadFileAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (BaseParameter.CompanyID > 0)
                    {
                        if (Request.Form.Files.Count > 0)
                        {
                            var file = Request.Form.Files[0];
                            if (file == null || file.Length == 0)
                            {
                            }
                            if (file != null)
                            {
                                //var ListMembership = await _MembershipService.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                                //for (var i = 0; i < ListMembership.Count; i++)
                                //{
                                //    ListMembership[i].IsOffice = null;
                                //}
                                //var BaseParameterUpdate = new BaseParameter<Membership>();
                                //BaseParameterUpdate.List = ListMembership;
                                //await _MembershipService.UpdateRangeAsync(BaseParameterUpdate);

                                string fileExtension = Path.GetExtension(file.FileName);
                                BaseParameter.BaseModel = new Membership();
                                BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "_" + BaseParameter.BaseModel.ID + "_" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;
                                string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, BaseParameter.BaseModel.GetType().Name);
                                bool isFolderExists = System.IO.Directory.Exists(folderPath);
                                if (!isFolderExists)
                                {
                                    System.IO.Directory.CreateDirectory(folderPath);
                                }
                                var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                                using (var stream = new FileStream(physicalPath, FileMode.Create))
                                {
                                    file.CopyTo(stream);
                                }

                                FileInfo fileLocation = new FileInfo(physicalPath);
                                if (fileLocation.Length > 0)
                                {
                                    using (ExcelPackage package = new ExcelPackage(fileLocation))
                                    {
                                        if (package.Workbook.Worksheets.Count > 0)
                                        {
                                            ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                                            if (workSheet != null)
                                            {
                                                int totalRows = workSheet.Dimension.Rows;
                                                var invalidDepartments = new List<string>();
                                                for (int row = 3; row <= totalRows; row++)
                                                {
                                                    var userName = workSheet.Cells["B" + row].Value?.ToString()?.Trim();
                                                    var CategoryHRMPhongBanName = workSheet.Cells["G" + row].Value?.ToString()?.Trim();
                                                    if (!string.IsNullOrWhiteSpace(userName) && !string.IsNullOrWhiteSpace(CategoryHRMPhongBanName))
                                                    {
                                                        var CategoryHRMPhongBanParameter = new BaseParameter<CategoryHRMPhongBan> { Name = CategoryHRMPhongBanName };
                                                        var CategoryHRMPhongBanResult = await _CategoryHRMPhongBanService.GetByNameAsync(CategoryHRMPhongBanParameter);
                                                        if (CategoryHRMPhongBanResult?.BaseModel == null || CategoryHRMPhongBanResult.BaseModel.ID <= 0)
                                                        {
                                                            invalidDepartments.Add($"Dòng {row - 1}: nhân viên '{userName}' có phòng ban '{CategoryHRMPhongBanName}' không tồn tại.");
                                                        }
                                                    }
                                                }

                                                if (invalidDepartments.Count > 0)
                                                {
                                                    result.StatusCode = 400;
                                                    result.Message = "Không thể import do có phòng ban không tồn tại:\n" + string.Join("\n", invalidDepartments);
                                                    return result;
                                                }

                                                for (int j = 3; j <= totalRows; j++)
                                                {
                                                    var Membership = new Membership();
                                                    Membership.UserName = null;
                                                    if (workSheet.Cells["B" + j].Value != null)
                                                    {
                                                        Membership.UserName = workSheet.Cells["B" + j].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(Membership.UserName))
                                                    {
                                                        var existMembership = await _MembershipService.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.UserName == Membership.UserName).FirstOrDefaultAsync();
                                                        if (existMembership != null)
                                                        {
                                                            if (string.IsNullOrEmpty(result.Message))
                                                            {
                                                                result.Message = "";
                                                            }
                                                            result.Message += "Đã tồn tại: " + Membership.UserName + " - " + existMembership.Name + "\n";
                                                        }
                                                        if (workSheet.Cells["C" + j].Value != null)
                                                        {
                                                            Membership.Name = workSheet.Cells["C" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["D" + j].Value != null)
                                                        {
                                                            Membership.Display = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["E" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMKhoiName = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["G" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMPhongBanName = workSheet.Cells["G" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["I" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMChucDanhName = workSheet.Cells["I" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["J" + j].Value != null)
                                                        {
                                                            Membership.CategoryPositionName = workSheet.Cells["J" + j].Value.ToString().Trim();

                                                            Membership.Rank = workSheet.Cells["J" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["L" + j].Value != null)
                                                        {
                                                            Membership.NgayVaoLam = GlobalHelper.CovertStringToDateTime(workSheet.Cells["L" + j].Value.ToString().Trim());
                                                        }
                                                        if (workSheet.Cells["M" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMGioiTinhName = workSheet.Cells["M" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["N" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMTrinhDoName = workSheet.Cells["N" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["O" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMChuyenNganhName = workSheet.Cells["O" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["P" + j].Value != null)
                                                        {
                                                            Membership.EmploymentType = workSheet.Cells["P" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["Q" + j].Value != null)
                                                        {
                                                            Membership.CCCDNoiSinh = workSheet.Cells["Q" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["R" + j].Value != null)
                                                        {
                                                            Membership.NgaySinh = GlobalHelper.CovertStringToDateTime(workSheet.Cells["R" + j].Value.ToString().Trim());
                                                        }
                                                        if (workSheet.Cells["S" + j].Value != null)
                                                        {
                                                            Membership.NguyenQuanName = workSheet.Cells["S" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["T" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMQuocGiaName = workSheet.Cells["T" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["U" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMDanTocName = workSheet.Cells["U" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["V" + j].Value != null)
                                                        {
                                                            Membership.CCCD = GlobalHelper.CleanText(workSheet.Cells["V" + j].Value.ToString().Trim());
                                                        }
                                                        if (workSheet.Cells["W" + j].Value != null)
                                                        {
                                                            Membership.CCCDNgayCap = GlobalHelper.CovertStringToDateTime(workSheet.Cells["W" + j].Value.ToString().Trim());
                                                        }
                                                        if (workSheet.Cells["X" + j].Value != null)
                                                        {
                                                            Membership.CCCDNgayHetHan = GlobalHelper.CovertStringToDateTime(workSheet.Cells["X" + j].Value.ToString().Trim());
                                                        }
                                                        if (workSheet.Cells["Y" + j].Value != null)
                                                        {
                                                            Membership.CCCDNoiCap = workSheet.Cells["Y" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["Z" + j].Value != null)
                                                        {
                                                            Membership.CCCDiaChi = workSheet.Cells["Z" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AA" + j].Value != null)
                                                        {
                                                            Membership.DiaChi = workSheet.Cells["AA" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AB" + j].Value != null)
                                                        {
                                                            Membership.Phone = GlobalHelper.CleanText(workSheet.Cells["AB" + j].Value.ToString().Trim());
                                                        }
                                                        if (workSheet.Cells["AC" + j].Value != null)
                                                        {
                                                            Membership.Email = workSheet.Cells["AC" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AD" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMTinhTrangLamViecName = workSheet.Cells["AD" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AE" + j].Value != null)
                                                        {
                                                            Membership.NgayNghiViec = GlobalHelper.CovertStringToDateTime(workSheet.Cells["AE" + j].Value.ToString().Trim());
                                                        }
                                                        if (workSheet.Cells["AF" + j].Value != null)
                                                        {
                                                            Membership.LyDoNghiViec = workSheet.Cells["AF" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AG" + j].Value != null)
                                                        {
                                                            Membership.Certificate = workSheet.Cells["AG" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AH" + j].Value != null)
                                                        {
                                                            Membership.OverseasExperience = workSheet.Cells["AH" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AI" + j].Value != null)
                                                        {
                                                            Membership.ForeignLanguageLevel = workSheet.Cells["AI" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AJ" + j].Value != null)
                                                        {
                                                            Membership.ContractCondition = workSheet.Cells["AJ" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AK" + j].Value != null)
                                                        {
                                                            Membership.RewardsDiscipline = workSheet.Cells["AK" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AL" + j].Value != null)
                                                        {
                                                            Membership.PromotionHistory = workSheet.Cells["AL" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AM" + j].Value != null)
                                                        {
                                                            Membership.TrainingDate = GlobalHelper.CovertStringToDateTime(workSheet.Cells["AM" + j].Value.ToString().Trim());
                                                        }
                                                        if (workSheet.Cells["AN" + j].Value != null)
                                                        {
                                                            Membership.WorkExperience = decimal.Parse(workSheet.Cells["AN" + j].Value.ToString().Trim(), System.Globalization.CultureInfo.InvariantCulture);
                                                        }
                                                        if (workSheet.Cells["AO" + j].Value != null)
                                                        {
                                                            Membership.Other = workSheet.Cells["AO" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AP" + j].Value != null)
                                                        {
                                                            Membership.Note = workSheet.Cells["AP" + j].Value.ToString().Trim();
                                                        }
                                                        if (string.IsNullOrEmpty(Membership.CategoryHRMTinhTrangLamViecName))
                                                        {
                                                            Membership.CategoryHRMTinhTrangLamViecName = "Đang làm việc";
                                                        }
                                                        Membership.CompanyID = BaseParameter.CompanyID;
                                                        Membership.Active = true;

                                                        var auditUserID = BaseParameter.MembershipID ?? BaseParameter.UpdateUserID;
                                                        Membership.CreateUserID = auditUserID;
                                                        Membership.UpdateUserID = auditUserID;
                                                        Membership.CreateUserCode = BaseParameter.UpdateUserCode;
                                                        Membership.CreateUserName = BaseParameter.UpdateUserName;
                                                        Membership.UpdateUserCode = BaseParameter.UpdateUserCode;
                                                        Membership.UpdateUserName = BaseParameter.UpdateUserName;

                                                        var BaseParameterMembership = new BaseParameter<Membership>
                                                        {
                                                            BaseModel = Membership,
                                                            MembershipID = BaseParameter.MembershipID,
                                                            UpdateUserID = BaseParameter.UpdateUserID,
                                                            UpdateUserCode = BaseParameter.UpdateUserCode,
                                                            UpdateUserName = BaseParameter.UpdateUserName
                                                        };
                                                        result = await _MembershipService.Save2026Async(BaseParameterMembership);
                                                        if (BaseParameterMembership.BaseModel.ID > 0)
                                                        {
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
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

        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveAndUploadFile20261006Async")]
        public virtual async Task<BaseResult<Membership>> SaveAndUploadFile20261006Async()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (BaseParameter.CompanyID > 0)
                    {
                        if (Request.Form.Files.Count > 0)
                        {
                            var file = Request.Form.Files[0];
                            if (file == null || file.Length == 0)
                            {
                            }
                            if (file != null)
                            {
                                //var ListMembership = await _MembershipService.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                                //for (var i = 0; i < ListMembership.Count; i++)
                                //{
                                //    ListMembership[i].IsOffice = null;
                                //}
                                //var BaseParameterUpdate = new BaseParameter<Membership>();
                                //BaseParameterUpdate.List = ListMembership;
                                //await _MembershipService.UpdateRangeAsync(BaseParameterUpdate);

                                string fileExtension = Path.GetExtension(file.FileName);
                                BaseParameter.BaseModel = new Membership();
                                BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "_" + BaseParameter.BaseModel.ID + "_" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;
                                string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, BaseParameter.BaseModel.GetType().Name);
                                bool isFolderExists = System.IO.Directory.Exists(folderPath);
                                if (!isFolderExists)
                                {
                                    System.IO.Directory.CreateDirectory(folderPath);
                                }
                                var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                                using (var stream = new FileStream(physicalPath, FileMode.Create))
                                {
                                    file.CopyTo(stream);
                                }

                                FileInfo fileLocation = new FileInfo(physicalPath);
                                if (fileLocation.Length > 0)
                                {
                                    using (ExcelPackage package = new ExcelPackage(fileLocation))
                                    {
                                        if (package.Workbook.Worksheets.Count > 0)
                                        {
                                            ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                                            if (workSheet != null)
                                            {
                                                int totalRows = workSheet.Dimension.Rows;
                                                for (int j = 3; j <= totalRows; j++)
                                                {
                                                    var Membership = new Membership();
                                                    Membership.UserName = null;
                                                    if (workSheet.Cells["B" + j].Value != null)
                                                    {
                                                        Membership.UserName = workSheet.Cells["B" + j].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(Membership.UserName))
                                                    {
                                                        var existMembership = await _MembershipService.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.UserName == Membership.UserName).FirstOrDefaultAsync();
                                                        if (existMembership != null)
                                                        {
                                                            if (string.IsNullOrEmpty(result.Message))
                                                            {
                                                                result.Message = "";
                                                            }
                                                            result.Message += "Đã tồn tại: " + Membership.UserName + " - " + existMembership.Name + "\n";
                                                        }
                                                        if (workSheet.Cells["C" + j].Value != null)
                                                        {
                                                            Membership.Name = workSheet.Cells["C" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["D" + j].Value != null)
                                                        {
                                                            Membership.Display = workSheet.Cells["D" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["E" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMKhoiName = workSheet.Cells["E" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["G" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMPhongBanName = workSheet.Cells["G" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["I" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMChucDanhName = workSheet.Cells["I" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["J" + j].Value != null)
                                                        {
                                                            Membership.CategoryPositionName = workSheet.Cells["J" + j].Value.ToString().Trim();

                                                            Membership.Rank = workSheet.Cells["J" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["L" + j].Value != null)
                                                        {
                                                            Membership.NgayVaoLam = GlobalHelper.CovertStringToDateTime(workSheet.Cells["L" + j].Value.ToString().Trim());
                                                        }
                                                        if (workSheet.Cells["M" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMGioiTinhName = workSheet.Cells["M" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["N" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMTrinhDoName = workSheet.Cells["N" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["O" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMChuyenNganhName = workSheet.Cells["O" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["P" + j].Value != null)
                                                        {
                                                            Membership.EmploymentType = workSheet.Cells["P" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["Q" + j].Value != null)
                                                        {
                                                            Membership.CCCDNoiSinh = workSheet.Cells["Q" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["R" + j].Value != null)
                                                        {
                                                            Membership.NgaySinh = GlobalHelper.CovertStringToDateTime(workSheet.Cells["R" + j].Value.ToString().Trim());
                                                        }
                                                        if (workSheet.Cells["S" + j].Value != null)
                                                        {
                                                            Membership.NguyenQuanName = workSheet.Cells["S" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["T" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMQuocGiaName = workSheet.Cells["T" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["U" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMDanTocName = workSheet.Cells["U" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["V" + j].Value != null)
                                                        {
                                                            Membership.CCCD = GlobalHelper.CleanText(workSheet.Cells["V" + j].Value.ToString().Trim());
                                                        }
                                                        if (workSheet.Cells["W" + j].Value != null)
                                                        {
                                                            Membership.CCCDNgayCap = GlobalHelper.CovertStringToDateTime(workSheet.Cells["W" + j].Value.ToString().Trim());
                                                        }
                                                        if (workSheet.Cells["X" + j].Value != null)
                                                        {
                                                            Membership.CCCDNgayHetHan = GlobalHelper.CovertStringToDateTime(workSheet.Cells["X" + j].Value.ToString().Trim());
                                                        }
                                                        if (workSheet.Cells["Y" + j].Value != null)
                                                        {
                                                            Membership.CCCDNoiCap = workSheet.Cells["Y" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["Z" + j].Value != null)
                                                        {
                                                            Membership.CCCDiaChi = workSheet.Cells["Z" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AA" + j].Value != null)
                                                        {
                                                            Membership.DiaChi = workSheet.Cells["AA" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AB" + j].Value != null)
                                                        {
                                                            Membership.Phone = GlobalHelper.CleanText(workSheet.Cells["AB" + j].Value.ToString().Trim());
                                                        }
                                                        if (workSheet.Cells["AC" + j].Value != null)
                                                        {
                                                            Membership.Email = workSheet.Cells["AC" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AD" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMTinhTrangLamViecName = workSheet.Cells["AD" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AE" + j].Value != null)
                                                        {
                                                            Membership.NgayNghiViec = GlobalHelper.CovertStringToDateTime(workSheet.Cells["AE" + j].Value.ToString().Trim());
                                                        }
                                                        if (workSheet.Cells["AF" + j].Value != null)
                                                        {
                                                            Membership.LyDoNghiViec = workSheet.Cells["AF" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AG" + j].Value != null)
                                                        {
                                                            Membership.Certificate = workSheet.Cells["AG" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AH" + j].Value != null)
                                                        {
                                                            Membership.OverseasExperience = workSheet.Cells["AH" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AI" + j].Value != null)
                                                        {
                                                            Membership.ForeignLanguageLevel = workSheet.Cells["AI" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AJ" + j].Value != null)
                                                        {
                                                            Membership.ContractCondition = workSheet.Cells["AJ" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AK" + j].Value != null)
                                                        {
                                                            Membership.RewardsDiscipline = workSheet.Cells["AK" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AL" + j].Value != null)
                                                        {
                                                            Membership.PromotionHistory = workSheet.Cells["AL" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AM" + j].Value != null)
                                                        {
                                                            Membership.TrainingDate = GlobalHelper.CovertStringToDateTime(workSheet.Cells["AM" + j].Value.ToString().Trim());
                                                        }
                                                        if (workSheet.Cells["AN" + j].Value != null)
                                                        {
                                                            Membership.WorkExperience = decimal.Parse(workSheet.Cells["AN" + j].Value.ToString().Trim(), System.Globalization.CultureInfo.InvariantCulture);
                                                        }
                                                        if (workSheet.Cells["AO" + j].Value != null)
                                                        {
                                                            Membership.Other = workSheet.Cells["AO" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AP" + j].Value != null)
                                                        {
                                                            Membership.Note = workSheet.Cells["AP" + j].Value.ToString().Trim();
                                                        }
                                                        if (string.IsNullOrEmpty(Membership.CategoryHRMTinhTrangLamViecName))
                                                        {
                                                            Membership.CategoryHRMTinhTrangLamViecName = "Đang làm việc";
                                                        }
                                                        Membership.CompanyID = BaseParameter.CompanyID;
                                                        Membership.Active = true;

                                                        if (result.List == null)
                                                        {
                                                            result.List = new List<Membership>();
                                                        }
                                                        result.List.Add(Membership);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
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



        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveAndUploadFile20260901Async")]
        public virtual async Task<BaseResult<Membership>> SaveAndUploadFile20260901Async()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (BaseParameter.CompanyID > 0)
                    {
                        if (Request.Form.Files.Count > 0)
                        {
                            var file = Request.Form.Files[0];
                            if (file == null || file.Length == 0)
                            {
                            }
                            if (file != null)
                            {
                                var ListMembership = await _MembershipService.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                                for (var i = 0; i < ListMembership.Count; i++)
                                {
                                    ListMembership[i].IsOffice = null;
                                }
                                var BaseParameterUpdate = new BaseParameter<Membership>();
                                BaseParameterUpdate.List = ListMembership;
                                await _MembershipService.UpdateRangeAsync(BaseParameterUpdate);

                                string fileExtension = Path.GetExtension(file.FileName);
                                BaseParameter.BaseModel = new Membership();
                                BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "_" + BaseParameter.BaseModel.ID + "_" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;
                                string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, BaseParameter.BaseModel.GetType().Name);
                                bool isFolderExists = System.IO.Directory.Exists(folderPath);
                                if (!isFolderExists)
                                {
                                    System.IO.Directory.CreateDirectory(folderPath);
                                }
                                var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                                using (var stream = new FileStream(physicalPath, FileMode.Create))
                                {
                                    file.CopyTo(stream);
                                }

                                FileInfo fileLocation = new FileInfo(physicalPath);
                                if (fileLocation.Length > 0)
                                {
                                    using (ExcelPackage package = new ExcelPackage(fileLocation))
                                    {
                                        if (package.Workbook.Worksheets.Count > 0)
                                        {
                                            ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                                            if (workSheet != null)
                                            {
                                                int totalRows = workSheet.Dimension.Rows;
                                                for (int j = 3; j <= totalRows; j++)
                                                {
                                                    var Membership = new Membership();

                                                    if (workSheet.Cells["B" + j].Value != null)
                                                    {
                                                        Membership.UserName = workSheet.Cells["B" + j].Value.ToString().Trim();
                                                    }
                                                    if (!string.IsNullOrEmpty(Membership.UserName))
                                                    {
                                                        var existMembership = await _MembershipService.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.UserName == Membership.UserName).FirstOrDefaultAsync();
                                                        if (existMembership != null)
                                                        {
                                                            if (string.IsNullOrEmpty(result.Message))
                                                            {
                                                                result.Message = "";
                                                            }
                                                            result.Message += "Đã tồn tại: " + Membership.UserName + " - " + existMembership.Name + "\n";
                                                        }
                                                        if (workSheet.Cells["C" + j].Value != null)
                                                        {
                                                            Membership.Name = workSheet.Cells["C" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["F" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMKhoiName = workSheet.Cells["F" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["G" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMPhongBanName = workSheet.Cells["G" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["H" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMChucDanhName = workSheet.Cells["H" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["J" + j].Value != null)
                                                        {
                                                            var DateTime = workSheet.Cells["J" + j].Value.ToString().Trim();
                                                            Membership.NgayVaoLam = GlobalHelper.CovertStringToDateTime(DateTime);
                                                        }
                                                        if (workSheet.Cells["S" + j].Value != null)
                                                        {
                                                            var DateTime = workSheet.Cells["S" + j].Value.ToString().Trim();
                                                            Membership.NgaySinh = GlobalHelper.CovertStringToDateTime(DateTime);
                                                        }
                                                        if (workSheet.Cells["T" + j].Value != null)
                                                        {
                                                            Membership.CCCDNoiSinh = workSheet.Cells["T" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["V" + j].Value != null)
                                                        {
                                                            Membership.NguyenQuanCode = workSheet.Cells["V" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["W" + j].Value != null)
                                                        {
                                                            Membership.NguyenQuanName = workSheet.Cells["W" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["Y" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMDanTocName = workSheet.Cells["Y" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["Z" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMGioiTinhName = workSheet.Cells["Z" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AA" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMTrinhDoName = workSheet.Cells["AA" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AF" + j].Value != null)
                                                        {
                                                            Membership.CCCD = GlobalHelper.CleanText(workSheet.Cells["AF" + j].Value.ToString());
                                                        }
                                                        if (workSheet.Cells["AG" + j].Value != null)
                                                        {
                                                            var DateTime = workSheet.Cells["AG" + j].Value.ToString().Trim();
                                                            Membership.CCCDNgayCap = GlobalHelper.CovertStringToDateTime(DateTime);
                                                        }
                                                        if (workSheet.Cells["AI" + j].Value != null)
                                                        {
                                                            Membership.CCCDiaChi = workSheet.Cells["AI" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AP" + j].Value != null)
                                                        {
                                                            Membership.Phone = GlobalHelper.CleanText(workSheet.Cells["AP" + j].Value.ToString());
                                                        }
                                                        if (workSheet.Cells["AS" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMChuyenNganhName = workSheet.Cells["AS" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["AT" + j].Value != null)
                                                        {
                                                            Membership.DiaChi = workSheet.Cells["AT" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["BK" + j].Value != null)
                                                        {
                                                            Membership.NganHangTaiKhoan = workSheet.Cells["BK" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["BM" + j].Value != null)
                                                        {
                                                            Membership.CategoryHRMTinhTrangLamViecName = workSheet.Cells["BM" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["BN" + j].Value != null)
                                                        {
                                                            var DateTime = workSheet.Cells["BN" + j].Value.ToString().Trim();
                                                            Membership.NgayNghiViec = GlobalHelper.CovertStringToDateTime(DateTime);
                                                        }
                                                        if (workSheet.Cells["BO" + j].Value != null)
                                                        {
                                                            Membership.LyDoNghiViec = workSheet.Cells["BO" + j].Value.ToString().Trim();
                                                        }
                                                        if (workSheet.Cells["BV" + j].Value != null)
                                                        {
                                                            var DateTime = workSheet.Cells["BV" + j].Value.ToString().Trim();
                                                            Membership.CCCDNgayHetHan = GlobalHelper.CovertStringToDateTime(DateTime);
                                                        }
                                                        Membership.CompanyID = BaseParameter.CompanyID;
                                                        Membership.Active = true;

                                                        var auditUserID = BaseParameter.MembershipID ?? BaseParameter.UpdateUserID;
                                                        Membership.CreateUserID = auditUserID;
                                                        Membership.UpdateUserID = auditUserID;
                                                        Membership.CreateUserCode = BaseParameter.UpdateUserCode;
                                                        Membership.CreateUserName = BaseParameter.UpdateUserName;
                                                        Membership.UpdateUserCode = BaseParameter.UpdateUserCode;
                                                        Membership.UpdateUserName = BaseParameter.UpdateUserName;

                                                        var BaseParameterMembership = new BaseParameter<Membership>
                                                        {
                                                            BaseModel = Membership,
                                                            MembershipID = BaseParameter.MembershipID,
                                                            UpdateUserID = BaseParameter.UpdateUserID,
                                                            UpdateUserCode = BaseParameter.UpdateUserCode,
                                                            UpdateUserName = BaseParameter.UpdateUserName
                                                        };
                                                        result = await _MembershipService.Save2026Async(BaseParameterMembership);
                                                        if (BaseParameterMembership.BaseModel.ID > 0)
                                                        {
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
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
        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("SaveAndUploadFile20260721Async")]
        public virtual async Task<BaseResult<Membership>> SaveAndUploadFile20260721Async()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                if (BaseParameter != null)
                {
                    if (Request.Form.Files.Count > 0)
                    {
                        var file = Request.Form.Files[0];
                        if (file == null || file.Length == 0)
                        {
                        }
                        if (file != null)
                        {
                            string fileExtension = Path.GetExtension(file.FileName);
                            BaseParameter.BaseModel = new Membership();
                            BaseParameter.BaseModel.FileName = BaseParameter.BaseModel.GetType().Name + "_" + BaseParameter.BaseModel.ID + "_" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;
                            string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, BaseParameter.BaseModel.GetType().Name);
                            bool isFolderExists = System.IO.Directory.Exists(folderPath);
                            if (!isFolderExists)
                            {
                                System.IO.Directory.CreateDirectory(folderPath);
                            }
                            var physicalPath = Path.Combine(folderPath, BaseParameter.BaseModel.FileName);
                            using (var stream = new FileStream(physicalPath, FileMode.Create))
                            {
                                file.CopyTo(stream);
                            }

                            FileInfo fileLocation = new FileInfo(physicalPath);
                            if (fileLocation.Length > 0)
                            {
                                using (ExcelPackage package = new ExcelPackage(fileLocation))
                                {
                                    if (package.Workbook.Worksheets.Count > 0)
                                    {
                                        ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                                        if (workSheet != null)
                                        {
                                            int totalRows = workSheet.Dimension.Rows;
                                            var ListMembership = new List<Membership>();
                                            for (int j = 2; j <= totalRows; j++)
                                            {
                                                var Membership = new Membership();
                                                if (workSheet.Cells["A" + j].Value != null)
                                                {
                                                    Membership.UserName = workSheet.Cells["A" + j].Value.ToString().Trim();
                                                }
                                                ListMembership.Add(Membership);
                                            }
                                            var ListMembershipUserName = ListMembership.Select(x => x.UserName).Distinct().ToList();
                                            var ListMembershipSave = await _MembershipService.GetByCondition(o => ListMembershipUserName.Contains(o.UserName)).ToListAsync();

                                            var BaseParameterSave = new BaseParameter<Membership>();
                                            BaseParameterSave.List = ListMembershipSave;
                                            await _MembershipService.CreateAuto2026Async(BaseParameterSave);
                                        }
                                    }
                                }
                            }
                        }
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
        [HttpPost]
        [RequestSizeLimit(512 * 1024 * 1024)]
        [Route("ReadNghiViecExcelToListAsync")]
        public virtual async Task<BaseResult<Membership>> ReadNghiViecExcelToListAsync()
        {
            var result = new BaseResult<Membership>();
            result.List = new List<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                if (Request.Form.Files.Count > 0)
                {
                    var file = Request.Form.Files[0];
                    if (file != null && file.Length > 0)
                    {
                        string fileExtension = Path.GetExtension(file.FileName);
                        string fileName = "NghiViec_" + GlobalHelper.InitializationDateTimeCode0001 + fileExtension;
                        string folderPath = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Upload, "Membership");
                        bool isFolderExists = System.IO.Directory.Exists(folderPath);
                        if (!isFolderExists)
                        {
                            System.IO.Directory.CreateDirectory(folderPath);
                        }
                        var physicalPath = Path.Combine(folderPath, fileName);
                        using (var stream = new FileStream(physicalPath, FileMode.Create))
                        {
                            file.CopyTo(stream);
                        }
                        FileInfo fileLocation = new FileInfo(physicalPath);
                        if (fileLocation.Length > 0)
                        {
                            var ListMembership = new List<Membership>();
                            using (ExcelPackage package = new ExcelPackage(fileLocation))
                            {
                                if (package.Workbook.Worksheets.Count > 0)
                                {
                                    ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                                    if (workSheet != null)
                                    {
                                        int totalRows = workSheet.Dimension.Rows;
                                        for (int j = 2; j <= totalRows; j++)
                                        {
                                            var Membership = new Membership();
                                            if (workSheet.Cells["A" + j].Value != null)
                                            {
                                                Membership.UserName = workSheet.Cells["A" + j].Value.ToString().Trim();
                                            }
                                            if (workSheet.Cells["B" + j].Value != null)
                                            {
                                                Membership.Name = workSheet.Cells["B" + j].Value.ToString().Trim();
                                            }
                                            if (workSheet.Cells["C" + j].Value != null)
                                            {
                                                Membership.NgayNghiViec = GlobalHelper.CovertStringToDateTime(workSheet.Cells["C" + j].Value.ToString().Trim());
                                            }
                                            if (workSheet.Cells["D" + j].Value != null)
                                            {
                                                Membership.LyDoNghiViec = workSheet.Cells["D" + j].Value.ToString().Trim();
                                            }
                                            if (!string.IsNullOrWhiteSpace(Membership.UserName))
                                            {
                                                ListMembership.Add(Membership);
                                            }
                                        }
                                    }
                                }
                            }
                            var BaseParameterRead = new BaseParameter<Membership>();
                            BaseParameterRead.CompanyID = BaseParameter?.CompanyID;
                            BaseParameterRead.List = ListMembership;
                            result = await _MembershipService.ReadNghiViecExcelToListAsync(BaseParameterRead);
                        }
                        if (System.IO.File.Exists(physicalPath))
                        {
                            System.IO.File.Delete(physicalPath);
                        }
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
        [HttpPost]
        [Route("SaveNghiViecListAsync")]
        public virtual async Task<BaseResult<Membership>> SaveNghiViecListAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.SaveNghiViecListAsync(BaseParameter);
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
        [HttpPost]
        [Route("GetByListUserNameToListAsync")]
        public virtual async Task<BaseResult<Membership>> GetByListUserNameToListAsync()
        {
            var result = new BaseResult<Membership>();
            try
            {
                var BaseParameter = JsonConvert.DeserializeObject<BaseParameter<Membership>>(Request.Form["BaseParameter"]);
                result = await _MembershipService.GetByListUserNameToListAsync(BaseParameter);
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

