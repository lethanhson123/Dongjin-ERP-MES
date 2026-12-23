using ZXing;

namespace Service.Implement
{
    public class HRMChamCongNhaAnService : BaseService<HRMChamCongNhaAn, IHRMChamCongNhaAnRepository>
    , IHRMChamCongNhaAnService
    {
        private readonly IHRMChamCongNhaAnRepository _HRMChamCongNhaAnRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IMembershipRepository _MembershipRepository;
        private readonly ICategoryHRMSuatAnRepository _CategoryHRMSuatAnRepository;
        private readonly ICategoryDepartmentRepository _CategoryDepartmentRepository;
        private readonly ICategoryProcessRepository _CategoryProcessRepository;
        private readonly ICategoryHRMCaLamViecRepository _CategoryHRMCaLamViecRepository;
        private readonly IHRMChamCongNhatKyRepository _HRMChamCongNhatKyRepository;
        public HRMChamCongNhaAnService(IHRMChamCongNhaAnRepository HRMChamCongNhaAnRepository
            , IWebHostEnvironment webHostEnvironment
            , IMembershipRepository MembershipRepository
            , ICategoryHRMSuatAnRepository CategoryHRMSuatAnRepository
            , ICategoryDepartmentRepository CategoryDepartmentRepository
            , ICategoryProcessRepository CategoryProcessRepository
            , ICategoryHRMCaLamViecRepository CategoryHRMCaLamViecRepository
            , IHRMChamCongNhatKyRepository HRMChamCongNhatKyRepository

            ) : base(HRMChamCongNhaAnRepository)
        {
            _HRMChamCongNhaAnRepository = HRMChamCongNhaAnRepository;
            _WebHostEnvironment = webHostEnvironment;
            _MembershipRepository = MembershipRepository;
            _CategoryHRMSuatAnRepository = CategoryHRMSuatAnRepository;
            _CategoryDepartmentRepository = CategoryDepartmentRepository;
            _CategoryProcessRepository = CategoryProcessRepository;
            _CategoryHRMCaLamViecRepository = CategoryHRMCaLamViecRepository;
            _HRMChamCongNhatKyRepository = HRMChamCongNhatKyRepository;
        }
        public override void InitializationSave(HRMChamCongNhaAn model)
        {
            model.Active = model.Active ?? true;
            model.Date = model.Date ?? GlobalHelper.InitializationDateTime;
            var Membership = new Membership();
            if (model.ParentID > 0)
            {
                Membership = _MembershipRepository.GetByID(model.ParentID.Value);

            }
            else
            {
                if (!string.IsNullOrEmpty(model.MembershipCode))
                {
                    model.MembershipCode = model.MembershipCode.Trim();
                    Membership = _MembershipRepository.GetByCondition(o => o.UserName == model.MembershipCode).FirstOrDefault();

                }
            }
            if (Membership != null && Membership.ID > 0)
            {
                model.ParentName = Membership.UserName;
                model.MembershipCode = Membership.UserName;
                model.MembershipName = Membership.Name;
                model.MembershipFileName = Membership.FileName;
                model.MembershipPhone = Membership.Phone;
                model.MembershipCCCD = Membership.CCCD;
                model.CompanyID = model.CompanyID ?? Membership.CompanyID;
            }
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            switch (model.CompanyID)
            {
                case 16:
                    model.CompanyName = "DJG";
                    break;
                case 17:
                    model.CompanyName = "DJM";
                    break;
            }
            if (model.CategoryDepartmentID > 0)
            {
                var CategoryDepartment = _CategoryDepartmentRepository.GetByID(model.CategoryDepartmentID.Value);
                model.CategoryDepartmentName = CategoryDepartment.Name;
            }
            if (model.CategoryProcessID > 0)
            {
                var CategoryProcess = _CategoryProcessRepository.GetByID(model.CategoryProcessID.Value);
                model.CategoryProcessName = CategoryProcess.Name;
            }
            if (model.CategoryHRMCaLamViecID > 0)
            {
                var CategoryHRMCaLamViec = _CategoryHRMCaLamViecRepository.GetByID(model.CategoryHRMCaLamViecID.Value);
                model.CategoryHRMCaLamViecName = CategoryHRMCaLamViec.Name;
            }
            model.CategoryHRMSuatAnID = model.CategoryHRMSuatAnID ?? 25;
            if (model.CategoryHRMSuatAnID > 0)
            {
                var CategoryHRMSuatAn = _CategoryHRMSuatAnRepository.GetByID(model.CategoryHRMSuatAnID.Value);
                model.CategoryHRMSuatAnName = CategoryHRMSuatAn.Name;
            }
            //var ListHRMChamCongNhaAn = _HRMChamCongNhaAnRepository.GetByCondition(o => o.ParentID == model.ParentID).ToList();
            //model.RowVersion = ListHRMChamCongNhaAn.Count + 1;
        }
        public override async Task<BaseResult<HRMChamCongNhaAn>> SaveAsync(BaseParameter<HRMChamCongNhaAn> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            InitializationSave(BaseParameter.BaseModel);
            if (BaseParameter.BaseModel.ID > 0)
            {
                result = await UpdateAsync(BaseParameter);
            }
            else
            {
                result = await AddAsync(BaseParameter);
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongNhaAn>> SaveByBarcodeAsync(BaseParameter<HRMChamCongNhaAn> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            result.BaseModel = new HRMChamCongNhaAn();
            result.BaseModel.Date = GlobalHelper.InitializationDateTime;
            result.BaseModel.Active = false;
            result.BaseModel.Note = "Chưa xác định";
            result.BaseModel.Description = "Unknown";
            result.BaseModel.MembershipCode = BaseParameter.UserName;

            if (!string.IsNullOrEmpty(BaseParameter.Barcode))
            {
                BaseParameter.Barcode = BaseParameter.Barcode.Trim();
                var HRMChamCongNhaAnCheck = await _HRMChamCongNhaAnRepository.GetByCondition(o => o.Barcode == BaseParameter.Barcode).FirstOrDefaultAsync();
                if (HRMChamCongNhaAnCheck != null && HRMChamCongNhaAnCheck.ID > 0)
                {
                    result.BaseModel.ID = HRMChamCongNhaAnCheck.ID;
                    result.BaseModel.Active = false;
                    result.BaseModel.Note = "Barcode đã sử dụng";
                    result.BaseModel.Description = "The barcode has been used";
                }
                if (HRMChamCongNhaAnCheck == null)
                {
                    if (!string.IsNullOrEmpty(BaseParameter.UserName))
                    {
                        BaseParameter.UserName = BaseParameter.UserName.Trim();
                        var Membership = await _MembershipRepository.GetByCondition(o => o.UserName == BaseParameter.UserName).FirstOrDefaultAsync();
                        if (Membership == null)
                        {
                            result.BaseModel.Active = false;
                            result.BaseModel.Note = "Mã nhân viên không tồn tại";
                            result.BaseModel.Description = "The employee code does not exist";
                        }
                        if (Membership != null && Membership.ID > 0)
                        {
                            result.BaseModel = new HRMChamCongNhaAn();
                            result.BaseModel.Active = true;
                            result.BaseModel.Note = "Thành công";
                            result.BaseModel.Description = "Success";
                            result.BaseModel.Barcode = BaseParameter.Barcode;
                            result.BaseModel.ParentID = Membership.ID;
                            BaseParameter.BaseModel = result.BaseModel;
                            result = await SaveAsync(BaseParameter);
                        }
                    }
                }
            }

            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongNhaAn>> SaveByUserNameAsync(BaseParameter<HRMChamCongNhaAn> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            result.BaseModel = new HRMChamCongNhaAn();
            result.BaseModel.Date = GlobalHelper.InitializationDateTime;
            result.BaseModel.Active = false;
            result.BaseModel.Note = "Chưa xác định";
            result.BaseModel.Description = "Unknown";
            if (!string.IsNullOrEmpty(BaseParameter.UserName))
            {
                BaseParameter.UserName = BaseParameter.UserName.Trim();
                BaseParameter.UserName = BaseParameter.UserName.Split('/')[BaseParameter.UserName.Split('/').Length - 1];
                var Membership = await _MembershipRepository.GetByCondition(o => o.UserName == BaseParameter.UserName).FirstOrDefaultAsync();
                if (Membership == null)
                {
                    result.BaseModel.Active = false;
                    result.BaseModel.Note = "Mã nhân viên không tồn tại";
                    result.BaseModel.Description = "The employee code does not exist";
                }
                if (Membership != null && Membership.ID > 0)
                {
                    result.BaseModel = new HRMChamCongNhaAn();
                    result.BaseModel.Active = BaseParameter.Active;
                    result.BaseModel.Note = "Thành công";
                    result.BaseModel.Description = "Success";
                    result.BaseModel.ParentID = Membership.ID;
                    result.BaseModel.MembershipCode = Membership.UserName;
                    result.BaseModel.MembershipName = Membership.Name;
                    result.BaseModel.MembershipFileName = Membership.FileName;
                    result.BaseModel.CategoryHRMSuatAnID = BaseParameter.ID;
                    result.BaseModel.Date = GlobalHelper.InitializationDateTime;
                    bool IsCheck = true;
                    var HRMChamCongNhaAnCheck = await GetByCondition(o => o.Active == result.BaseModel.Active && o.ParentID == result.BaseModel.ParentID && o.Date != null && o.Date.Value.Date == result.BaseModel.Date.Value.Date && result.BaseModel.Date.Value.Hour - o.Date.Value.Hour < 3).OrderByDescending(o => o.Date).FirstOrDefaultAsync();
                    if (HRMChamCongNhaAnCheck != null && HRMChamCongNhaAnCheck.ID > 0)
                    {
                        IsCheck = false;
                    }
                    if (IsCheck == true)
                    {
                        BaseParameter.BaseModel = result.BaseModel;
                        result = await SaveAsync(BaseParameter);
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongNhaAn>> SaveByUserName20261116Async(BaseParameter<HRMChamCongNhaAn> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            result.BaseModel = new HRMChamCongNhaAn();
            result.BaseModel.Date = GlobalHelper.InitializationDateTime;
            result.BaseModel.Active = false;
            result.BaseModel.Note = "Chưa xác định";
            result.BaseModel.Description = "Unknown";
            if (!string.IsNullOrEmpty(BaseParameter.UserName))
            {
                BaseParameter.UserName = BaseParameter.UserName.Trim();
                BaseParameter.UserName = BaseParameter.UserName.Split('/')[BaseParameter.UserName.Split('/').Length - 1];
                var Membership = await _MembershipRepository.GetByCondition(o => o.UserName == BaseParameter.UserName).FirstOrDefaultAsync();
                if (Membership == null)
                {
                    result.BaseModel.Active = false;
                    result.BaseModel.Note = "Mã nhân viên không tồn tại";
                    result.BaseModel.Description = "The employee code does not exist";
                }
                if (Membership != null && Membership.ID > 0)
                {
                    result.BaseModel = new HRMChamCongNhaAn();
                    result.BaseModel.Active = BaseParameter.Active;
                    result.BaseModel.Note = "Thành công";
                    result.BaseModel.Description = "Success";
                    result.BaseModel.ParentID = Membership.ID;
                    result.BaseModel.MembershipCode = Membership.UserName;
                    result.BaseModel.MembershipName = Membership.Name;
                    result.BaseModel.MembershipFileName = Membership.FileName;
                    result.BaseModel.CategoryHRMSuatAnID = BaseParameter.ID;
                    result.BaseModel.Date = GlobalHelper.InitializationDateTime;
                    bool IsCheck = true;
                    var HRMChamCongNhaAnCheck = await GetByCondition(o => o.Active == result.BaseModel.Active && o.ParentID == result.BaseModel.ParentID && o.Date != null && o.Date.Value.Date == result.BaseModel.Date.Value.Date).OrderByDescending(o => o.Date).FirstOrDefaultAsync();
                    if (HRMChamCongNhaAnCheck != null && HRMChamCongNhaAnCheck.ID > 0)
                    {
                        result.BaseModel.ID = HRMChamCongNhaAnCheck.ID;
                    }
                    if (IsCheck == true)
                    {
                        BaseParameter.BaseModel = result.BaseModel;
                        result = await SaveAsync(BaseParameter);
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongNhaAn>> SaveByUserName20261013Async(BaseParameter<HRMChamCongNhaAn> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            result.BaseModel = new HRMChamCongNhaAn();
            result.BaseModel.Date = GlobalHelper.InitializationDateTime;
            result.BaseModel.Active = false;
            result.BaseModel.Note = "Chưa xác định";
            result.BaseModel.Description = "Unknown";
            if (!string.IsNullOrEmpty(BaseParameter.UserName))
            {
                BaseParameter.UserName = BaseParameter.UserName.Trim();
                BaseParameter.UserName = BaseParameter.UserName.Split('/')[BaseParameter.UserName.Split('/').Length - 1];
                var Membership = await _MembershipRepository.GetByCondition(o => o.UserName == BaseParameter.UserName).FirstOrDefaultAsync();
                if (Membership == null)
                {
                    result.BaseModel.Active = false;
                    result.BaseModel.Note = "Mã nhân viên không tồn tại";
                    result.BaseModel.Description = "The employee code does not exist";
                }
                if (Membership != null && Membership.ID > 0)
                {
                    result.BaseModel = new HRMChamCongNhaAn();
                    result.BaseModel.Active = true;
                    result.BaseModel.Note = "Thành công";
                    result.BaseModel.Description = "Success";
                    result.BaseModel.ParentID = Membership.ID;
                    result.BaseModel.MembershipCode = Membership.UserName;
                    result.BaseModel.MembershipName = Membership.Name;
                    result.BaseModel.MembershipFileName = Membership.FileName;
                    result.BaseModel.CategoryHRMSuatAnID = BaseParameter.ID;
                    result.BaseModel.Date = GlobalHelper.InitializationDateTime;
                    bool IsCheck = true;
                    var HRMChamCongNhaAnCheck = await GetByCondition(o => o.ParentID == result.BaseModel.ParentID && o.Date != null && o.Date.Value.Date == result.BaseModel.Date.Value.Date && result.BaseModel.Date.Value.Hour - o.Date.Value.Hour < 3).OrderByDescending(o => o.Date).FirstOrDefaultAsync();
                    if (HRMChamCongNhaAnCheck != null && HRMChamCongNhaAnCheck.ID > 0)
                    {
                        IsCheck = false;
                    }
                    if (IsCheck == true)
                    {
                        BaseParameter.BaseModel = result.BaseModel;
                        result = await SaveAsync(BaseParameter);
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongNhaAn>> CreateAutoAsync(BaseParameter<HRMChamCongNhaAn> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            var ListHRMChamCongNhatKy = await _HRMChamCongNhatKyRepository.GetAllToListAsync();
            var ListHRMChamCongNhaAn = new List<HRMChamCongNhaAn>();
            //foreach (var HRMChamCongNhatKy in ListHRMChamCongNhatKy)
            //{
            //    if (HRMChamCongNhatKy.DateBegin != null)
            //    {
            //        var HRMChamCongNhaAn = new HRMChamCongNhaAn();
            //        HRMChamCongNhaAn.Active = true;
            //        HRMChamCongNhaAn.ParentID = HRMChamCongNhatKy.MembershipID;
            //        HRMChamCongNhaAn.ParentName = HRMChamCongNhatKy.MembershipCode;
            //        HRMChamCongNhaAn.MembershipCode = HRMChamCongNhatKy.MembershipCode;
            //        HRMChamCongNhaAn.MembershipName = HRMChamCongNhatKy.MembershipName;
            //        HRMChamCongNhaAn.MembershipPhone = HRMChamCongNhatKy.MembershipPhone;
            //        HRMChamCongNhaAn.MembershipCCCD = HRMChamCongNhatKy.MembershipCCCD;
            //        HRMChamCongNhaAn.CategoryHRMCaLamViecName = HRMChamCongNhatKy.CategoryHRMCaLamViecName;
            //        HRMChamCongNhaAn.CategoryHRMCaLamViecID = HRMChamCongNhatKy.CategoryHRMCaLamViecID;
            //        HRMChamCongNhaAn.CategoryDepartmentID = HRMChamCongNhatKy.CategoryDepartmentIDBegin;
            //        HRMChamCongNhaAn.CategoryDepartmentName = HRMChamCongNhatKy.CategoryDepartmentNameBegin;

            //        HRMChamCongNhaAn.Date = HRMChamCongNhatKy.DateBegin;
            //        HRMChamCongNhaAn.Barcode = HRMChamCongNhatKy.Description;
            //        ListHRMChamCongNhaAn.Add(HRMChamCongNhaAn);
            //    }

            //    if (HRMChamCongNhatKy.DateEnd != null)
            //    {
            //        var HRMChamCongNhaAn = new HRMChamCongNhaAn();
            //        HRMChamCongNhaAn.Active = true;
            //        HRMChamCongNhaAn.ParentID = HRMChamCongNhatKy.MembershipID;
            //        HRMChamCongNhaAn.ParentName = HRMChamCongNhatKy.MembershipCode;
            //        HRMChamCongNhaAn.MembershipCode = HRMChamCongNhatKy.MembershipCode;
            //        HRMChamCongNhaAn.MembershipName = HRMChamCongNhatKy.MembershipName;
            //        HRMChamCongNhaAn.MembershipPhone = HRMChamCongNhatKy.MembershipPhone;
            //        HRMChamCongNhaAn.MembershipCCCD = HRMChamCongNhatKy.MembershipCCCD;
            //        HRMChamCongNhaAn.CategoryHRMCaLamViecName = HRMChamCongNhatKy.CategoryHRMCaLamViecName;
            //        HRMChamCongNhaAn.CategoryHRMCaLamViecID = HRMChamCongNhatKy.CategoryHRMCaLamViecID;
            //        HRMChamCongNhaAn.CategoryDepartmentID = HRMChamCongNhatKy.CategoryDepartmentIDBegin;
            //        HRMChamCongNhaAn.CategoryDepartmentName = HRMChamCongNhatKy.CategoryDepartmentNameBegin;

            //        HRMChamCongNhaAn.Date = HRMChamCongNhatKy.DateEnd;
            //        HRMChamCongNhaAn.Barcode = HRMChamCongNhatKy.Display;
            //        ListHRMChamCongNhaAn.Add(HRMChamCongNhaAn);
            //    }
            //}

            //await _HRMChamCongNhaAnRepository.AddRangeAsync(ListHRMChamCongNhaAn);
            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongNhaAn>> GetMyHistoryPagedAsync(long membershipID, int pageIndex, int pageSize)
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            pageIndex = Math.Max(pageIndex, 0);
            pageSize = Math.Clamp(pageSize, 1, 100);
            var Membership = await _MembershipRepository.GetByIDAsync(membershipID);
            if (Membership == null || Membership.ID <= 0)
            {
                result.StatusCode = 404;
                result.Message = "Không tìm thấy nhân viên của tài khoản đăng nhập.";
                return result;
            }
            var page = await _HRMChamCongNhaAnRepository.GetByMembershipIDPagedAsync(membershipID, pageIndex, pageSize);
            result.List = page.Items;
            result.TotalCount = page.TotalCount;
            result.PageIndex = pageIndex;
            result.PageSize = pageSize;
            return result;
        }

        public virtual async Task<BaseResult<HRMChamCongNhaAn>> GetByCompanyID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter<HRMChamCongNhaAn> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            result.List = new List<HRMChamCongNhaAn>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.DateBegin != null && BaseParameter.DateEnd != null)
            {
                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                    result.List = await GetByCondition(o => o.MembershipCode == BaseParameter.SearchString && o.Date != null && o.Date.Value.Date >= BaseParameter.DateBegin.Value.Date && o.Date.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                }
                else
                {
                    result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Date != null && o.Date.Value.Date >= BaseParameter.DateBegin.Value.Date && o.Date.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                }
            }
            result.List = result.List.OrderByDescending(o => o.Date).ThenBy(o => o.MembershipCode).ToList();
            var ListCategoryHRMSuatAnName = result.List.Select(o => o.CategoryHRMSuatAnName).Distinct().ToList();

            result.ListFilter = new List<HRMChamCongNhaAn>();
            foreach (var CategoryHRMSuatAnName in ListCategoryHRMSuatAnName)
            {
                var HRMChamCongNhaAn = new HRMChamCongNhaAn();
                HRMChamCongNhaAn.CategoryHRMSuatAnName = CategoryHRMSuatAnName;
                HRMChamCongNhaAn.SortOrder = result.List.Where(o => o.CategoryHRMSuatAnName == CategoryHRMSuatAnName).Count();
                result.ListFilter.Add(HRMChamCongNhaAn);
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongNhaAn>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter<HRMChamCongNhaAn> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            result.List = new List<HRMChamCongNhaAn>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.DateBegin != null && BaseParameter.DateEnd != null)
            {
                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                    result.List = await GetByCondition(o => o.MembershipCode == BaseParameter.SearchString && o.Date != null && o.Date.Value.Date >= BaseParameter.DateBegin.Value.Date && o.Date.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                }
                else
                {
                    if (BaseParameter.CategoryDepartmentID > 0)
                    {
                        result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && (o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID) && o.Date != null && o.Date.Value.Date >= BaseParameter.DateBegin.Value.Date && o.Date.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                    }
                    else
                    {
                        result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Date != null && o.Date.Value.Date >= BaseParameter.DateBegin.Value.Date && o.Date.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
                    }
                }
            }
            result.List = result.List.OrderByDescending(o => o.Date).ThenBy(o => o.MembershipCode).ToList();
            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongNhaAn>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToExcelAsync(BaseParameter<HRMChamCongNhaAn> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            result = await GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter);
            if (result.List.Count > 0)
            {
                string fileName = this.GetType().Name + "-" + GlobalHelper.InitializationDateTimeCode0001 + ".xlsx";
                var streamExport = new MemoryStream();
                InitializationExcel(result.List, streamExport);
                var physicalPathCreate = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, fileName);
                using (var stream = new FileStream(physicalPathCreate, FileMode.Create))
                {
                    streamExport.CopyTo(stream);
                }
                result.Message = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/" + fileName;
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMChamCongNhaAn>> GetByCompanyID_DateBegin_DateEnd_SearchStringToExcelAsync(BaseParameter<HRMChamCongNhaAn> BaseParameter)
        {
            var result = new BaseResult<HRMChamCongNhaAn>();
            result = await GetByCompanyID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter);
            if (result.List != null && result.List.Count > 0)
            {
                string fileName = "HRMChamCongNhaAn-" + GlobalHelper.InitializationDateTimeCode0001 + ".xlsx";
                var streamExport = new MemoryStream();
                InitializationExcel(result.List, streamExport);
                var physicalPathCreate = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, fileName);
                using (var stream = new FileStream(physicalPathCreate, FileMode.Create))
                {
                    streamExport.CopyTo(stream);
                }
                result.Message = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/" + fileName;
            }
            return result;
        }
        private void InitializationExcel(List<HRMChamCongNhaAn> list, MemoryStream streamExport)
        {
            using (var package = new ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add("ChamCongNhaAn");
                int row = 1;
                int column = 1;
                workSheet.Cells[row, column].Value = "STT";
                column++;
                workSheet.Cells[row, column].Value = "Mã nhân viên";
                column++;
                workSheet.Cells[row, column].Value = "Tên nhân viên";
                column++;
                workSheet.Cells[row, column].Value = "Thời gian";
                column++;
                workSheet.Cells[row, column].Value = "Suất ăn";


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
                row++;
                var data = list.OrderBy(o => string.IsNullOrEmpty(o.CategoryHRMSuatAnName)).ThenBy(o => o.MembershipCode).ThenBy(o => o.Date).ToList();
                int no = 1;
                foreach (var item in data)
                {
                    workSheet.Cells[row, 1].Value = no;
                    workSheet.Cells[row, 2].Value = item.MembershipCode;
                    workSheet.Cells[row, 3].Value = item.MembershipName;
                    try
                    {
                        workSheet.Cells[row, 4].Value = item.Date.Value.ToString("dd/MM/yyyy HH:mm:ss");
                    }
                    catch
                    {
                        workSheet.Cells[row, 4].Value = "";
                    }
                    workSheet.Cells[row, 5].Value = item.CategoryHRMSuatAnName;

                    for (int i = 1; i <= column; i++)
                    {
                        workSheet.Cells[row, i].Style.Font.Name = "Times New Roman";
                        workSheet.Cells[row, i].Style.Font.Size = 12;
                        workSheet.Cells[row, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }
                    row++;
                    no++;
                }
                for (int i = 1; i <= column; i++)
                {
                    workSheet.Column(i).AutoFit();
                }
                package.Save();
            }
            streamExport.Position = 0;
        }
    }
}

