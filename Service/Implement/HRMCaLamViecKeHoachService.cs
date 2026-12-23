namespace Service.Implement
{
    public class HRMCaLamViecKeHoachService : BaseService<HRMCaLamViecKeHoach, IHRMCaLamViecKeHoachRepository>
    , IHRMCaLamViecKeHoachService
    {
        private readonly IHRMCaLamViecKeHoachRepository _HRMCaLamViecKeHoachRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;

        public HRMCaLamViecKeHoachService(IHRMCaLamViecKeHoachRepository HRMCaLamViecKeHoachRepository, IWebHostEnvironment webHostEnvironment) : base(HRMCaLamViecKeHoachRepository)
        {
            _HRMCaLamViecKeHoachRepository = HRMCaLamViecKeHoachRepository;
            _WebHostEnvironment = webHostEnvironment;
        }

        public async Task<BaseResult<HRMCaLamViecKeHoach>> GetByCompanyIDAndCategoryPhongBanIDAndDateToListAsync(BaseParameter<HRMCaLamViecKeHoach> BaseParameter)
        {
            var result = new BaseResult<HRMCaLamViecKeHoach>();
            if (BaseParameter.DateBegin.HasValue || BaseParameter.Date.HasValue)
            {
                var dateBegin = (BaseParameter.DateBegin ?? BaseParameter.Date)?.Date ?? DateTime.Today;
                var dateEnd = (BaseParameter.DateEnd ?? BaseParameter.DateBegin ?? BaseParameter.Date)?.Date ?? dateBegin;
                result.List = await _HRMCaLamViecKeHoachRepository.GetByCompanyIDAndCategoryPhongBanIDAndDateToListAsync(
                    BaseParameter.CompanyID ?? 0,
                    BaseParameter.CategoryHRMPhongBanID ?? 0,
                    dateBegin,
                    dateEnd);
            }
            result.ListChild = new List<HRMCaLamViecKeHoach>();
            var ListCategoryHRMCaLamViecName = result.List.Select(o => o.CategoryHRMCaLamViecName).Distinct().ToList();
            foreach (var CategoryHRMCaLamViecName in ListCategoryHRMCaLamViecName)
            {
                var ListCategoryHRMPhongBanName = result.List.Where(o => o.CategoryHRMCaLamViecName == CategoryHRMCaLamViecName).Select(o => o.CategoryHRMPhongBanName).Distinct().ToList();
                foreach (var CategoryHRMPhongBanName in ListCategoryHRMPhongBanName)
                {
                    var HRMCaLamViecKeHoachSub = new HRMCaLamViecKeHoach();
                    HRMCaLamViecKeHoachSub.CategoryHRMCaLamViecID = result.List.Where(o => o.CategoryHRMCaLamViecName == CategoryHRMCaLamViecName).Select(o => o.CategoryHRMCaLamViecID).FirstOrDefault();
                    HRMCaLamViecKeHoachSub.CategoryHRMCaLamViecName = CategoryHRMCaLamViecName;
                    HRMCaLamViecKeHoachSub.CategoryHRMPhongBanId = result.List.Where(o => o.CategoryHRMCaLamViecName == CategoryHRMCaLamViecName && o.CategoryHRMPhongBanName == CategoryHRMPhongBanName).Select(o => o.CategoryHRMPhongBanId).FirstOrDefault();
                    HRMCaLamViecKeHoachSub.CategoryHRMPhongBanName = CategoryHRMPhongBanName;
                    HRMCaLamViecKeHoachSub.Quantity01 = result.List.Where(o => o.CategoryHRMCaLamViecName == CategoryHRMCaLamViecName && o.CategoryHRMPhongBanName == CategoryHRMPhongBanName).ToList().Count;
                    result.ListChild.Add(HRMCaLamViecKeHoachSub);
                }
            }
            result.Sum = result.List.Count;
            return result;
        }

        public async Task<BaseResult<HRMCaLamViecKeHoach>> GetByCompanyIDAndCategoryPhongBanIDAndDateToExcelAsync(BaseParameter<HRMCaLamViecKeHoach> BaseParameter)
        {
            var result = new BaseResult<HRMCaLamViecKeHoach>();
            result = await GetByCompanyIDAndCategoryPhongBanIDAndDateToListAsync(BaseParameter);
            if (result.List != null && result.List.Count > 0)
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

        private void InitializationExcel(List<HRMCaLamViecKeHoach> list, MemoryStream streamExport)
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
                workSheet.Cells[row, column].Value = "Ca làm việc";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Phòng ban";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Ngày";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Bắt đầu: Giờ";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Bắt đầu: Phút";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Kết thúc: Giờ";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Kết thúc: Phút";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Ghi chú";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Hoạt động";
                for (int i = 1; i <= column; i++)
                {
                    workSheet.Cells[1, i].Style.Font.Name = "Times New Roman";
                    workSheet.Cells[1, i].Style.Font.Size = 12;
                    workSheet.Cells[1, i].Style.Font.Bold = true;
                    workSheet.Cells[1, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }
                row = row + 1;
                foreach (HRMCaLamViecKeHoach item in list)
                {
                    workSheet.Cells[row, 1].Value = item.MembershipCode;
                    workSheet.Cells[row, 2].Value = item.MembershipName;
                    workSheet.Cells[row, 3].Value = item.CategoryHRMCaLamViecName;
                    workSheet.Cells[row, 4].Value = item.CategoryHRMPhongBanName;
                    workSheet.Cells[row, 5].Value = item.Date.HasValue ? item.Date.Value.ToString("dd/MM/yyyy") : "";
                    workSheet.Cells[row, 6].Value = item.Quantity01;
                    workSheet.Cells[row, 7].Value = item.Quantity02;
                    workSheet.Cells[row, 8].Value = item.Quantity03;
                    workSheet.Cells[row, 9].Value = item.Quantity04;
                    workSheet.Cells[row, 10].Value = item.Note;
                    workSheet.Cells[row, 11].Value = item.Active == true ? "Có" : "Không";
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

        
        public async Task<BaseResult<HRMCaLamViecKeHoach>> ReadExcelToListAsync(BaseParameter<HRMCaLamViecKeHoach> BaseParameter)
        {
            var result = new BaseResult<HRMCaLamViecKeHoach>
            {
                List = new List<HRMCaLamViecKeHoach>()
            };

            var source = BaseParameter?.List ?? new List<HRMCaLamViecKeHoach>();
            if (source.Count == 0)
            {
                return result;
            }

            var codes = source
                .Where(x => !string.IsNullOrWhiteSpace(x.MembershipCode))
                .Select(x => x.MembershipCode!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            var shiftNames = source
                .Where(x => !string.IsNullOrWhiteSpace(x.CategoryHRMCaLamViecName))
                .Select(x => x.CategoryHRMCaLamViecName!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var memberships = await _HRMCaLamViecKeHoachRepository.GetMembershipByCodesAsync(codes);
            var shifts = await _HRMCaLamViecKeHoachRepository.GetCategoryHRMCaLamViecByNamesAsync(shiftNames);
            var membershipMap = memberships
                .Where(x => !string.IsNullOrWhiteSpace(x.UserName))
                .GroupBy(x => x.UserName!.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);
            var shiftMap = shifts
                .Where(x => !string.IsNullOrWhiteSpace(x.Name))
                .GroupBy(x => x.Name!.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.First(), StringComparer.OrdinalIgnoreCase);

            foreach (var item in source)
            {
                var code = item.MembershipCode?.Trim();
                var shiftName = item.CategoryHRMCaLamViecName?.Trim();
                Membership? member = null;
                CategoryHRMCaLamViec? shift = null;
                var hasMembership = !string.IsNullOrWhiteSpace(code)
                    && membershipMap.TryGetValue(code, out member);
                var hasShift = !string.IsNullOrWhiteSpace(shiftName)
                    && shiftMap.TryGetValue(shiftName, out shift);
                var dateBegin = item.Date?.Date;
                var dateEnd = item.DateEnd?.Date;
                var isDateValid = dateBegin.HasValue && dateEnd.HasValue && dateEnd.Value >= dateBegin.Value;
                var originalMembershipCode = item.MembershipCode;
                var originalShiftName = item.CategoryHRMCaLamViecName;
                var originalDate = item.Date;
                var originalDateEnd = item.DateEnd;

                item.Active = hasMembership && hasShift && isDateValid;
                item.ValidationMessage = string.Join("; ", new[]
                {
                    !hasMembership
                        ? (string.IsNullOrWhiteSpace(code) ? "Thiếu Username" : "Username không tồn tại hoặc không hoạt động")
                        : null,
                    !hasShift
                        ? (string.IsNullOrWhiteSpace(shiftName) ? "Thiếu ca làm việc" : "Ca làm việc không tồn tại hoặc không hoạt động")
                        : null,
                    !isDateValid ? "Khoảng ngày không hợp lệ" : null
                }.Where(message => message != null));
                item.MembershipValidationMessage = !hasMembership
                    ? (string.IsNullOrWhiteSpace(code) ? "Thiếu Username" : "Username không tồn tại hoặc không hoạt động")
                    : null;
                item.ShiftValidationMessage = !hasShift
                    ? (string.IsNullOrWhiteSpace(shiftName) ? "Thiếu ca làm việc" : "Ca làm việc không tồn tại hoặc không hoạt động")
                    : null;
                item.DateValidationMessage = !dateBegin.HasValue ? "Thiếu Từ Ngày" : null;
                item.DateEndValidationMessage = !dateEnd.HasValue
                    ? "Thiếu Đến Ngày"
                    : dateBegin.HasValue && dateEnd.Value < dateBegin.Value
                        ? "Đến Ngày phải lớn hơn hoặc bằng Từ Ngày"
                        : null;
                item.MembershipCode = originalMembershipCode;
                item.CategoryHRMCaLamViecName = originalShiftName;

                if (item.Active != true)
                {
                    item.MembershipName = hasMembership ? member!.Name : null;
                    item.CategoryHRMPhongBanName = null;
                    item.Date = originalDate;
                    item.DateEnd = originalDateEnd;
                    result.List.Add(item);
                    continue;
                }

                var departmentID = member.CategoryHRMPhongBanID ?? member.CategoryDepartmentID;
                var departmentName = !string.IsNullOrWhiteSpace(member.CategoryHRMPhongBanName)
                    ? member.CategoryHRMPhongBanName
                    : member.CategoryDepartmentName;

                var previewItem = new HRMCaLamViecKeHoach
                {
                    MembershipID = (int)member.ID,
                    MembershipCode = member.UserName,
                    MembershipName = member.Name,
                    CompanyID = member.CompanyID,
                    CompanyName = member.CompanyName,
                    CategoryDepartmentID = member.CategoryDepartmentID.HasValue
                        ? (int?)member.CategoryDepartmentID.Value
                        : null,
                    CategoryDepartmentName = member.CategoryDepartmentName,
                    CategoryHRMPhongBanId = departmentID.HasValue ? (int?)departmentID.Value : null,
                    CategoryHRMPhongBanName = departmentName,
                    CategoryHRMCaLamViecID = (int)shift.ID,
                    CategoryHRMCaLamViecName = shift.Name,
                    Quantity01 = shift.Quantity01,
                    Quantity02 = shift.Quantity02,
                    Quantity03 = shift.Quantity03,
                    Quantity04 = shift.Quantity04,
                    Date = dateBegin.Value,
                    DateEnd = dateEnd.Value,
                    Active = true,
                    ValidationMessage = string.Empty
                };
                result.List.Add(previewItem);
            }

            return result;
        }

        
        public async Task<BaseResult<HRMCaLamViecKeHoach>> Save20261007Async(BaseParameter<HRMCaLamViecKeHoach> BaseParameter)
        {
            var result = new BaseResult<HRMCaLamViecKeHoach>();
            result.List = new List<HRMCaLamViecKeHoach>();
            try
            {
                if (BaseParameter?.List != null && BaseParameter.List.Count > 0)
                {
                    foreach (var item in BaseParameter.List)
                    {
                        if (item.ID == 0)
                        {
                            item.CreateDate = item.CreateDate ?? DateTime.Now;
                            item.CreateUserID = item.CreateUserID ?? BaseParameter.BaseModel?.CreateUserID;
                            item.CreateUserCode = item.CreateUserCode ?? BaseParameter.BaseModel?.CreateUserCode;
                            item.CreateUserName = item.CreateUserName ?? BaseParameter.BaseModel?.CreateUserName;
                        }
                        item.UpdateDate = item.UpdateDate ?? DateTime.Now;
                        item.UpdateUserID = item.UpdateUserID ?? BaseParameter.BaseModel?.UpdateUserID;
                        item.UpdateUserCode = item.UpdateUserCode ?? BaseParameter.BaseModel?.UpdateUserCode;
                        item.UpdateUserName = item.UpdateUserName ?? BaseParameter.BaseModel?.UpdateUserName;
                        item.Active = true;
                        var saved = await _HRMCaLamViecKeHoachRepository.Save20260930Async(item);
                        if (saved != null)
                            result.List.Add(saved);
                    }
                    result.StatusCode = 200;
                    result.Message = $"Đã lưu {result.List.Count} bản ghi thành công.";
                }
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<BaseResult<HRMCaLamViecKeHoach>> Save20260930Async(BaseParameter<HRMCaLamViecKeHoach> BaseParameter)
        {
            var result = new BaseResult<HRMCaLamViecKeHoach>();
            try
            {
                BaseParameter.BaseModel.UpdateDate = DateTime.Now;
                result.BaseModel = await _HRMCaLamViecKeHoachRepository.Save20260930Async(BaseParameter.BaseModel);
                result.StatusCode = 200;
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<BaseResult<HRMCaLamViecKeHoach>> SaveListAsync(BaseParameter<HRMCaLamViecKeHoach> BaseParameter)
        {
            var result = new BaseResult<HRMCaLamViecKeHoach>
            {
                List = new List<HRMCaLamViecKeHoach>()
            };

            try
            {
                var sourceItems = BaseParameter?.List ?? new List<HRMCaLamViecKeHoach>();
                var validItems = sourceItems
                    .Where(item => item != null && item.Active == true)
                    .ToList();
                if (sourceItems.Count > 0 && validItems.Count == 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Không có dòng hợp lệ để lưu. Vui lòng kiểm tra các lỗi trong bản xem trước.";
                    return result;
                }

                var now = DateTime.Now;
                var itemsToSave = new List<HRMCaLamViecKeHoach>();
                foreach (var item in validItems)
                {
                    if (!item.Date.HasValue || !item.DateEnd.HasValue || item.DateEnd.Value.Date < item.Date.Value.Date)
                    {
                        continue;
                    }

                    for (var date = item.Date.Value.Date; date <= item.DateEnd.Value.Date; date = date.AddDays(1))
                    {
                        itemsToSave.Add(new HRMCaLamViecKeHoach
                        {
                            ID = 0,
                            Date = date,
                            Quantity01 = item.Quantity01,
                            Quantity02 = item.Quantity02,
                            Quantity03 = item.Quantity03,
                            Quantity04 = item.Quantity04,
                            MembershipID = item.MembershipID,
                            MembershipName = item.MembershipName,
                            MembershipCode = item.MembershipCode,
                            CategoryHRMCaLamViecID = item.CategoryHRMCaLamViecID,
                            CategoryHRMCaLamViecName = item.CategoryHRMCaLamViecName,
                            CategoryHRMPhongBanId = item.CategoryHRMPhongBanId,
                            CategoryHRMPhongBanName = item.CategoryHRMPhongBanName,
                            CategoryDepartmentID = item.CategoryDepartmentID,
                            CategoryDepartmentName = item.CategoryDepartmentName,
                            CompanyID = item.CompanyID ?? BaseParameter?.CompanyID,
                            CompanyName = item.CompanyName,
                            Note = item.Note,
                            Active = true,
                            CreateDate = item.CreateDate ?? now,
                            CreateUserID = item.CreateUserID ?? BaseParameter?.BaseModel?.CreateUserID,
                            CreateUserCode = item.CreateUserCode ?? BaseParameter?.BaseModel?.CreateUserCode,
                            CreateUserName = item.CreateUserName ?? BaseParameter?.BaseModel?.CreateUserName,
                            UpdateDate = now,
                            UpdateUserID = item.UpdateUserID ?? BaseParameter?.BaseModel?.UpdateUserID,
                            UpdateUserCode = item.UpdateUserCode ?? BaseParameter?.BaseModel?.UpdateUserCode,
                            UpdateUserName = item.UpdateUserName ?? BaseParameter?.BaseModel?.UpdateUserName
                        });
                    }
                }

                if (itemsToSave.Count == 0)
                {
                    result.StatusCode = 400;
                    result.Message = "Không có ngày hợp lệ để lưu.";
                    return result;
                }

                result.List = await _HRMCaLamViecKeHoachRepository.SaveRangeAsync(itemsToSave);
                result.StatusCode = 200;
                result.Message = $"Đã lưu {result.List.Count} bản ghi theo ngày thành công.";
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
