namespace Service.Implement
{
    public class HRMQuanLyCongViecService : BaseService<HRMQuanLyCongViec, IHRMQuanLyCongViecRepository>
    , IHRMQuanLyCongViecService
    {
        private readonly IHRMQuanLyCongViecRepository _HRMQuanLyCongViecRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IMembershipRepository _MembershipRepository;
        private readonly ICategoryDepartmentRepository _CategoryDepartmentRepository;
        private readonly ICategoryPositionRepository _CategoryPositionRepository;
        private readonly ICategoryStatusRepository _CategoryStatusRepository;
        public HRMQuanLyCongViecService(IHRMQuanLyCongViecRepository HRMQuanLyCongViecRepository
            , IWebHostEnvironment webHostEnvironment
            , IMembershipRepository MembershipRepository
            , ICategoryDepartmentRepository CategoryDepartmentRepository
            , ICategoryPositionRepository CategoryPositionRepository
            , ICategoryStatusRepository CategoryStatusRepository
            ) : base(HRMQuanLyCongViecRepository)
        {
            _HRMQuanLyCongViecRepository = HRMQuanLyCongViecRepository;
            _WebHostEnvironment = webHostEnvironment;
            _MembershipRepository = MembershipRepository;
            _CategoryDepartmentRepository = CategoryDepartmentRepository;
            _CategoryPositionRepository = CategoryPositionRepository;
            _CategoryStatusRepository = CategoryStatusRepository;
        }
        public override void InitializationSave(HRMQuanLyCongViec model)
        {
            model.Active = model.Active ?? true;
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            if (model.MembershipID > 0)
            {
                var Membership = _MembershipRepository.GetByID(model.MembershipID.Value);
                if (Membership.ID > 0)
                {
                    model.ParentID = Membership.ID;
                    model.ParentName = Membership.UserName;
                    model.MembershipCode = Membership.UserName;
                    model.MembershipName = Membership.Name;
                    model.MembershipFileName = Membership.FileName;
                    model.CompanyID = model.CompanyID ?? Membership.CompanyID;
                    model.CategoryDepartmentID = model.CategoryDepartmentID ?? Membership.CategoryDepartmentID;
                    model.CategoryDepartmentName = model.CategoryDepartmentName ?? Membership.CategoryDepartmentName;
                    model.CategoryPositionID = model.CategoryPositionID ?? Membership.CategoryPositionID;
                    model.CategoryPositionName = model.CategoryPositionName ?? Membership.CategoryPositionName;
                    model.DateBegin = model.DateBegin ?? DateTime.Now;
                    model.DateEnd = model.DateEnd ?? null;
                }
            }
            if (model.CategoryDepartmentID != null && model.CategoryDepartmentID > 0)
            {
                var CategoryDepartment = _CategoryDepartmentRepository.GetByCondition(o => o.ID == model.CategoryDepartmentID).FirstOrDefault();
                if (CategoryDepartment != null)
                {
                    model.CategoryDepartmentName = CategoryDepartment.Name;
                }
            }
            if (model.CategoryPositionID != null && model.CategoryPositionID > 0)
            {
                var CategoryPosition = _CategoryPositionRepository.GetByCondition(o => o.ID == model.CategoryPositionID).FirstOrDefault();
                if (CategoryPosition != null)
                {
                    model.CategoryPositionName = CategoryPosition.Name;
                }
            }
            if (model.CategoryStatusID != null && model.CategoryStatusID > 0)
            {
                var CategoryStatus = _CategoryStatusRepository.GetByCondition(o => o.ID == model.CategoryStatusID).FirstOrDefault();
                if (CategoryStatus != null)
                {
                    model.CategoryStatusName = CategoryStatus.Code;
                }
            }
        }
        public override async Task<BaseResult<HRMQuanLyCongViec>> SaveAsync(BaseParameter<HRMQuanLyCongViec> BaseParameter)
        {
            var result = new BaseResult<HRMQuanLyCongViec>();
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
        public override async Task<BaseResult<HRMQuanLyCongViec>> RemoveAsync(BaseParameter<HRMQuanLyCongViec> BaseParameter)
        {
            var result = new BaseResult<HRMQuanLyCongViec>();
            var HRMQuanLyCongViec = await _HRMQuanLyCongViecRepository.GetByCondition(o => o.ID == BaseParameter.ID).FirstOrDefaultAsync();
            if (HRMQuanLyCongViec == null || HRMQuanLyCongViec.ID == 0)
            {
                result.StatusCode = 404;
                result.Message = "Không tìm thấy công việc cần xóa.";
                return result;
            }
          
            if (HRMQuanLyCongViec.CreateUserID != BaseParameter.UpdateUserID)
            {
                result.StatusCode = 403;
                result.Message = "Chỉ người giao việc mới được xóa công việc này.";
                return result;
            }
            
            if (HRMQuanLyCongViec.Complete == 100)
            {
                result.StatusCode = 403;
                result.Message = "Công việc đã hoàn thành 100% nên không được xóa.";
                return result;
            }

            
            result = await base.RemoveAsync(BaseParameter);
            return result;
        }
        public virtual async Task<BaseResult<HRMQuanLyCongViec>> CreateAutoAsync(BaseParameter<HRMQuanLyCongViec> BaseParameter)
        {
            var result = new BaseResult<HRMQuanLyCongViec>();
            result.List = new List<HRMQuanLyCongViec>();
            if (BaseParameter.CompanyID > 0)
            {
                var ListMembership = await _MembershipRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Active == true).ToListAsync();
                var ListHRMQuanLyCongViec = await _HRMQuanLyCongViecRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                var ListHRMQuanLyCongViecAdd = new List<HRMQuanLyCongViec>();
                foreach (var Membership in ListMembership)
                {
                    var HRMQuanLyCongViecCheck = ListHRMQuanLyCongViec.Where(o => o.ParentID == Membership.ID).FirstOrDefault();
                    if (HRMQuanLyCongViecCheck == null)
                    {
                        var HRMQuanLyCongViec = new HRMQuanLyCongViec();
                        HRMQuanLyCongViec.Active = true;
                        HRMQuanLyCongViec.ParentID = Membership.ID;
                        HRMQuanLyCongViec.ParentName = Membership.UserName;
                        HRMQuanLyCongViec.MembershipCode = Membership.UserName;
                        HRMQuanLyCongViec.MembershipName = Membership.Name;
                        HRMQuanLyCongViec.MembershipFileName = Membership.FileName;
                        HRMQuanLyCongViec.CompanyID = Membership.CompanyID;
                        HRMQuanLyCongViec.CompanyName = Membership.CompanyName;
                        HRMQuanLyCongViec.CategoryDepartmentID = Membership.CategoryDepartmentID;
                        HRMQuanLyCongViec.CategoryDepartmentName = Membership.CategoryDepartmentName;
                        HRMQuanLyCongViec.CategoryPositionID = Membership.CategoryPositionID;
                        HRMQuanLyCongViec.CategoryPositionName = Membership.CategoryPositionName;
                        ListHRMQuanLyCongViecAdd.Add(HRMQuanLyCongViec);
                    }
                    else
                    {
                        HRMQuanLyCongViecCheck.MembershipCode = Membership.UserName;
                        HRMQuanLyCongViecCheck.MembershipName = Membership.Name;
                        HRMQuanLyCongViecCheck.MembershipFileName = Membership.FileName;
                        HRMQuanLyCongViecCheck.CategoryDepartmentID = Membership.CategoryDepartmentID;
                        HRMQuanLyCongViecCheck.CategoryDepartmentName = Membership.CategoryDepartmentName;
                        HRMQuanLyCongViecCheck.CategoryPositionID = Membership.CategoryPositionID;
                        HRMQuanLyCongViecCheck.CategoryPositionName = Membership.CategoryPositionName;
                    }
                }
                if (ListHRMQuanLyCongViecAdd.Count > 0)
                {
                    await _HRMQuanLyCongViecRepository.AddRangeAsync(ListHRMQuanLyCongViecAdd);
                }
                await _HRMQuanLyCongViecRepository.UpdateRangeAsync(ListHRMQuanLyCongViec);
            }
            result = await GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter);
            return result;
        }
        public virtual async Task<BaseResult<HRMQuanLyCongViec>> SaveAndUploadFileAsync(BaseParameter<HRMQuanLyCongViec> BaseParameter, string physicalPath)
        {
            var result = new BaseResult<HRMQuanLyCongViec>();
            FileInfo fileLocation = new FileInfo(physicalPath);
            if (fileLocation.Length > 0)
            {
                using (ExcelPackage package = new ExcelPackage(fileLocation))
                {
                    if (package.Workbook.Worksheets.Count > 0)
                    {
                        ExcelWorksheet workSheet = package.Workbook.Worksheets[1];
                        if (workSheet != null && workSheet.Dimension != null)
                        {
                            int totalRows = workSheet.Dimension.Rows;
                            for (int j = 2; j <= totalRows; j++)
                            {
                                var HRMQuanLyCongViec = new HRMQuanLyCongViec();
                                if (workSheet.Cells["A" + j].Value != null)
                                {
                                    HRMQuanLyCongViec.MembershipCode = workSheet.Cells["A" + j].Value.ToString().Trim();
                                }
                                if (!string.IsNullOrEmpty(HRMQuanLyCongViec.MembershipCode))
                                {
                                    if (workSheet.Cells["B" + j].Value != null)
                                    {
                                        HRMQuanLyCongViec.MembershipName = workSheet.Cells["B" + j].Value.ToString().Trim();
                                    }
                                    if (workSheet.Cells["C" + j].Value != null)
                                    {
                                        HRMQuanLyCongViec.CategoryDepartmentName = workSheet.Cells["C" + j].Value.ToString().Trim();
                                    }
                                    if (workSheet.Cells["D" + j].Value != null)
                                    {
                                        HRMQuanLyCongViec.CategoryPositionName = workSheet.Cells["D" + j].Value.ToString().Trim();
                                    }
                                    if (workSheet.Cells["E" + j].Value != null)
                                    {
                                        HRMQuanLyCongViec.CategoryStatusName = workSheet.Cells["E" + j].Value.ToString().Trim();
                                    }
                                    if (workSheet.Cells["F" + j].Value != null)
                                    {
                                        int Complete = 0;
                                        int.TryParse(workSheet.Cells["F" + j].Value.ToString().Trim(), out Complete);
                                        HRMQuanLyCongViec.Complete = Complete;
                                    }
                                    if (workSheet.Cells["G" + j].Value != null)
                                    {
                                        int Point = 0;
                                        int.TryParse(workSheet.Cells["G" + j].Value.ToString().Trim(), out Point);
                                        HRMQuanLyCongViec.Point = Point;
                                    }
                                    if (workSheet.Cells["H" + j].Value != null)
                                    {
                                        HRMQuanLyCongViec.Note = workSheet.Cells["H" + j].Value.ToString().Trim();
                                    }
                                    HRMQuanLyCongViec.Active = true;
                                    if (workSheet.Cells["I" + j].Value != null)
                                    {
                                        var Active = workSheet.Cells["I" + j].Value.ToString().Trim().ToLower();
                                        HRMQuanLyCongViec.Active = Active == "x" || Active == "true" || Active == "1";
                                    }
                                    HRMQuanLyCongViec.CompanyID = BaseParameter.CompanyID;
                                    var HRMQuanLyCongViecCheck = await _HRMQuanLyCongViecRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.MembershipCode == HRMQuanLyCongViec.MembershipCode).FirstOrDefaultAsync();
                                    if (HRMQuanLyCongViecCheck != null && HRMQuanLyCongViecCheck.ID > 0)
                                    {
                                        HRMQuanLyCongViec.ID = HRMQuanLyCongViecCheck.ID;
                                    }
                                    var BaseParameterHRMQuanLyCongViec = new BaseParameter<HRMQuanLyCongViec>();
                                    BaseParameterHRMQuanLyCongViec.BaseModel = HRMQuanLyCongViec;
                                    result = await SaveAsync(BaseParameterHRMQuanLyCongViec);
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<HRMQuanLyCongViec>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync(BaseParameter<HRMQuanLyCongViec> BaseParameter)
        {
            var result = new BaseResult<HRMQuanLyCongViec>();
            result.List = new List<HRMQuanLyCongViec>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                if (BaseParameter.CompanyID > 0)
                {
                    result.List = await _HRMQuanLyCongViecRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && (o.MembershipCode.Contains(BaseParameter.SearchString) || o.MembershipName.Contains(BaseParameter.SearchString) || o.CategoryStatusName.Contains(BaseParameter.SearchString))).ToListAsync();
                }
                else
                {
                    result.List = await _HRMQuanLyCongViecRepository.GetByCondition(o => o.MembershipCode.Contains(BaseParameter.SearchString) || o.MembershipName.Contains(BaseParameter.SearchString) || o.CategoryStatusName.Contains(BaseParameter.SearchString)).ToListAsync();
                }
            }
            else
            {
                if (BaseParameter.CompanyID > 0)
                {
                    if (BaseParameter.CategoryDepartmentID > 0 && BaseParameter.CategoryStatusID > 0)
                    {
                        result.List = await _HRMQuanLyCongViecRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.CategoryStatusID == BaseParameter.CategoryStatusID).ToListAsync();
                    }
                    else if (BaseParameter.CategoryDepartmentID > 0)
                    {
                        result.List = await _HRMQuanLyCongViecRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID).ToListAsync();
                    }
                    else if (BaseParameter.CategoryStatusID > 0)
                    {
                        result.List = await _HRMQuanLyCongViecRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.CategoryStatusID == BaseParameter.CategoryStatusID).ToListAsync();
                    }
                    else
                    {
                        result.List = await _HRMQuanLyCongViecRepository.GetByCondition(o => o.CompanyID == BaseParameter.CompanyID).ToListAsync();
                    }
                }
                else
                {
                    if (BaseParameter.CategoryDepartmentID > 0 && BaseParameter.CategoryStatusID > 0)
                    {
                        result.List = await _HRMQuanLyCongViecRepository.GetByCondition(o => o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.CategoryStatusID == BaseParameter.CategoryStatusID).ToListAsync();
                    }
                    else if (BaseParameter.CategoryDepartmentID > 0)
                    {
                        result.List = await _HRMQuanLyCongViecRepository.GetByCondition(o => o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID).ToListAsync();
                    }
                    else if (BaseParameter.CategoryStatusID > 0)
                    {
                        result.List = await _HRMQuanLyCongViecRepository.GetByCondition(o => o.CategoryStatusID == BaseParameter.CategoryStatusID).ToListAsync();
                    }
                    else
                    {
                        result.List = await _HRMQuanLyCongViecRepository.GetAllToListAsync();
                    }
                }
            }
            result.List = result.List.OrderBy(o => o.MembershipCode).ToList();


            result.ListFilter = new List<HRMQuanLyCongViec>();
            var ListCategoryStatusName = result.List.Select(o => o.CategoryStatusName).Distinct().OrderBy(o => o).ToList();
            foreach (var statusName in ListCategoryStatusName)
            {
                var item = new HRMQuanLyCongViec();
                item.CategoryStatusName = statusName ?? "Chưa có";
                item.SortOrder = result.List.Where(o => o.CategoryStatusName == statusName).Count();
                result.ListFilter.Add(item);
            }


            result.ListChild = new List<HRMQuanLyCongViec>();
            var ListCategoryDepartmentName = result.List.Select(o => o.CategoryDepartmentName).Distinct().OrderBy(o => o).ToList();
            foreach (var deptName in ListCategoryDepartmentName)
            {
                var item = new HRMQuanLyCongViec();
                item.CategoryStatusName = deptName ?? "Chưa có";
                item.SortOrder = result.List.Where(o => o.CategoryDepartmentName == deptName).Count();
                result.ListChild.Add(item);
            }

            result.List02 = new List<HRMQuanLyCongViec>();
            var ListCreateUserName = result.List.Select(o => o.CreateUserName).Distinct().OrderBy(o => o).ToList();
            foreach (var createUserName in ListCreateUserName)
            {
                var item = new HRMQuanLyCongViec();
                item.CategoryStatusName = createUserName ?? "Chưa có";
                item.SortOrder = result.List.Where(o => o.CreateUserName == createUserName).Count();
                result.List02.Add(item);
            }

            result.List03 = new List<HRMQuanLyCongViec>();
            var ListMembershipName = result.List.Select(o => o.MembershipName).Distinct().OrderBy(o => o).ToList();
            foreach (var membershipName in ListMembershipName)
            {
                var item = new HRMQuanLyCongViec();
                item.CategoryStatusName = membershipName ?? "Chưa có";
                item.SortOrder = result.List.Where(o => o.MembershipName == membershipName).Count();
                result.List03.Add(item);
            }


            result.ListParent = new List<HRMQuanLyCongViec>();
            var now = DateTime.Now;
            var overdueCount = result.List.Where(o => o.DateEnd != null && o.DateEnd.Value.Date < now.Date && o.Complete < 100).Count();
            var soonCount = result.List.Where(o => o.DateEnd != null && o.DateEnd.Value.Date >= now.Date && o.DateEnd.Value.Date <= now.Date.AddDays(3) && o.Complete < 100).Count();
            var onTrackCount = result.List.Where(o => o.DateEnd == null || o.DateEnd.Value.Date > now.Date.AddDays(3) || o.Complete >= 100).Count();
            var noDeadlineCount = result.List.Where(o => o.DateEnd == null && o.Complete < 100).Count();

            var itemOverdue = new HRMQuanLyCongViec();
            itemOverdue.CategoryStatusName = "Đã quá hạn / 기한 초과";
            itemOverdue.SortOrder = overdueCount;
            result.ListParent.Add(itemOverdue);

            var itemSoon = new HRMQuanLyCongViec();
            itemSoon.CategoryStatusName = "Sắp hết hạn (≤3 ngày) / 마감 임박";
            itemSoon.SortOrder = soonCount;
            result.ListParent.Add(itemSoon);

            var itemOnTrack = new HRMQuanLyCongViec();
            itemOnTrack.CategoryStatusName = "Còn hạn / 기한 여유";
            itemOnTrack.SortOrder = onTrackCount;
            result.ListParent.Add(itemOnTrack);

            var itemNoDeadline = new HRMQuanLyCongViec();
            itemNoDeadline.CategoryStatusName = "Không có hạn / 기한 없음";
            itemNoDeadline.SortOrder = noDeadlineCount;
            result.ListParent.Add(itemNoDeadline);

            return result;
        }
        public virtual async Task<BaseResult<HRMQuanLyCongViec>> GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToExcelAsync(BaseParameter<HRMQuanLyCongViec> BaseParameter)
        {
            var result = new BaseResult<HRMQuanLyCongViec>();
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
        private void InitializationExcel(List<HRMQuanLyCongViec> list, MemoryStream streamExport)
        {
            var Company = "DJG";
            if (list.Count > 0 && !string.IsNullOrEmpty(list[0].CompanyName))
            {
                Company = list[0].CompanyName;
            }
            using (var package = new ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add(Company);
                int row = 1;
                int column = 1;
                workSheet.Cells[row, column].Value = "Mã nhân viên";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Tên nhân viên";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Phòng ban";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Chức vụ";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Trạng thái";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Hoàn thành";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Điểm";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Công việc";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Ghi chú";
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
                foreach (HRMQuanLyCongViec item in list)
                {
                    workSheet.Cells[row, 1].Value = item.MembershipCode;
                    workSheet.Cells[row, 2].Value = item.MembershipName;
                    workSheet.Cells[row, 3].Value = item.CategoryDepartmentName;
                    workSheet.Cells[row, 4].Value = item.CategoryPositionName;
                    workSheet.Cells[row, 5].Value = item.CategoryStatusName;
                    workSheet.Cells[row, 6].Value = item.Complete;
                    workSheet.Cells[row, 7].Value = item.Point;
                    workSheet.Cells[row, 8].Value = item.Description;
                    workSheet.Cells[row, 9].Value = item.Note;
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
    }
}
