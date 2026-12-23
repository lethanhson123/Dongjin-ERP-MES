using Data.Model;
using RDData.Model;
using RDRepository.Interface;
using Service.Interface;
using Service.Model;

namespace Service.Implement
{
    public class HRMChamCongTongHopService : IHRMChamCongTongHopService
    {
        private readonly IHRMChamCongLichSuService _IHRMChamCongLichSuService;
        private readonly IHRMCaLamViecKeHoachService _IHRMCaLamViecKeHoachService;
        private readonly IMembershipService _IMembershipService;
        private readonly ICategoryHRMCaLamViecService _ICategoryHRMCaLamViecService;
        private readonly IApprovalOvertimeEmployeeRepository _IApprovalOvertimeEmployeeRepository;
        private readonly IHRMNgayNghiLeService _IHRMNgayNghiLeService;
        private readonly IAnnualLeaveRequestRepository _annualLeaveRequestRepository;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public HRMChamCongTongHopService(
            IHRMChamCongLichSuService IHRMChamCongLichSuService,
            IHRMCaLamViecKeHoachService IHRMCaLamViecKeHoachService,
            IMembershipService IMembershipService,
            ICategoryHRMCaLamViecService ICategoryHRMCaLamViecService,
            IApprovalOvertimeEmployeeRepository IApprovalOvertimeEmployeeRepository,
            IHRMNgayNghiLeService IHRMNgayNghiLeService,
            IAnnualLeaveRequestRepository annualLeaveRequestRepository,
            IWebHostEnvironment webHostEnvironment)
        {
            _IHRMChamCongLichSuService = IHRMChamCongLichSuService;
            _IHRMCaLamViecKeHoachService = IHRMCaLamViecKeHoachService;
            _IMembershipService = IMembershipService;
            _ICategoryHRMCaLamViecService = ICategoryHRMCaLamViecService;
            _IApprovalOvertimeEmployeeRepository = IApprovalOvertimeEmployeeRepository;
            _IHRMNgayNghiLeService = IHRMNgayNghiLeService;
            _annualLeaveRequestRepository = annualLeaveRequestRepository;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<BaseResult<HRMChamCongTongHop>> GetByCompanyID_CategoryHRMPhongBanID_DateAsyncToList(
            BaseParameter<HRMChamCongTongHop> parameter)
        {
            var result = new BaseResult<HRMChamCongTongHop>();
            var dateBegin = (parameter.DateBegin ?? parameter.Date ?? DateTime.Today).Date;
            var dateEnd = (parameter.DateEnd ?? parameter.Date ?? dateBegin).Date;
            if (dateEnd < dateBegin)
            {
                result.StatusCode = 400;
                result.Message = "DateEnd must be on or after DateBegin.";
                return result;
            }
            if ((dateEnd - dateBegin).TotalDays > 366)
            {
                result.StatusCode = 400;
                result.Message = "Date range cannot exceed 367 days.";
                return result;
            }
            var isAll = parameter.BaseModel?.IsAll == true;
            var isOffice = parameter.BaseModel?.IsOffice ?? false;

            var membershipResult = await _IMembershipService.GetByCompanyID_SearchStringToListAsync(
                new BaseParameter<Membership>
                {
                    CompanyID = parameter.CompanyID,
                    SearchString = parameter.SearchString
                });
            var memberships = (membershipResult.List ?? new List<Membership>())
                .Where(o =>
                    (isAll
                        ? (o.IsOffice == true && o.IsForeign != true) || o.IsOffice != true
                        : isOffice ? o.IsOffice == true && o.IsForeign != true : o.IsOffice != true)
                    && (!parameter.CategoryHRMPhongBanID.HasValue || parameter.CategoryHRMPhongBanID == 0
                        || o.CategoryHRMPhongBanID == parameter.CategoryHRMPhongBanID)
                    && (string.IsNullOrWhiteSpace(parameter.SearchString)
                        || ContainsMembershipSearch(o, parameter.SearchString)))
                .ToList();


            var officeShift = isOffice || isAll
                ? await _ICategoryHRMCaLamViecService.GetByCondition(o => o.ID == 15).FirstOrDefaultAsync()
                : null;

            var planParameter = new BaseParameter<HRMCaLamViecKeHoach>
            {
                CompanyID = parameter.CompanyID,
                CategoryHRMPhongBanID = parameter.CategoryHRMPhongBanID,
                DateBegin = dateBegin,
                DateEnd = dateEnd
            };
            var actualParameter = new BaseParameter<HRMChamCongLichSu>
            {
                CompanyID = parameter.CompanyID,
                CategoryHRMPhongBanID = 0,
                DateBegin = dateBegin,
                DateEnd = dateEnd.AddDays(1)
            };

            var plans = (await _IHRMCaLamViecKeHoachService.GetByCompanyIDAndCategoryPhongBanIDAndDateToListAsync(planParameter)).List
                ?? new List<HRMCaLamViecKeHoach>();
            var actuals = (await _IHRMChamCongLichSuService.GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToListAsync(actualParameter)).List
                ?? new List<HRMChamCongLichSu>();

            var membershipCodes = memberships
                .Where(o => !string.IsNullOrWhiteSpace(o.UserName))
                .Select(o => o.UserName!.Trim())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            plans = plans.Where(o => !string.IsNullOrWhiteSpace(o.MembershipCode)
                && membershipCodes.Contains(o.MembershipCode.Trim())).ToList();
            actuals = actuals.Where(o => !string.IsNullOrWhiteSpace(o.MembershipCode)
                && membershipCodes.Contains(o.MembershipCode.Trim())).ToList();

            var holidaysResult = await _IHRMNgayNghiLeService.GetByCompanyIDAndYearAsync(parameter.CompanyID, dateBegin.Year);
            var holidayList = holidaysResult.List ?? new List<HRMNgayNghiLe>();
            if (dateEnd.Year != dateBegin.Year)
            {
                var nextHolidays = await _IHRMNgayNghiLeService.GetByCompanyIDAndYearAsync(parameter.CompanyID, dateEnd.Year);
                holidayList.AddRange(nextHolidays.List ?? new List<HRMNgayNghiLe>());
            }

            result.List = new List<HRMChamCongTongHop>();
            for (var date = dateBegin; date <= dateEnd; date = date.AddDays(1))
            {
                var approvedOvertimeEmployees = await _IApprovalOvertimeEmployeeRepository
                    .GetApprovedEmployeesForAttendanceSummaryAsync(date, membershipCodes);
                var isHoliday = holidayList.Any(holiday => holiday.DateBegin?.Date <= date
                    && holiday.DateEnd?.Date >= date);
                result.List.AddRange(BuildRows(memberships, plans, actuals, approvedOvertimeEmployees, date, isOffice, isAll, officeShift, isHoliday));
            }
            result.Sum = result.List.Count;
            return result;
        }

        public async Task<BaseResult<HRMChamCongTongHop>> GetByCompanyID_CategoryHRMPhongBanID_MonthAsyncToList(
            BaseParameter<HRMChamCongTongHop> parameter)
        {
            var result = new BaseResult<HRMChamCongTongHop>();
            var selectedMonth = parameter.Month ?? (parameter.Date ?? DateTime.Today).Month;
            var selectedYear = parameter.Year ?? (parameter.Date ?? DateTime.Today).Year;
            if (selectedMonth < 1 || selectedMonth > 12)
            {
                result.StatusCode = 400;
                result.Message = "Month must be between 1 and 12.";
                return result;
            }

            var monthBegin = new DateTime(selectedYear, selectedMonth, 1);
            var monthEnd = monthBegin.AddMonths(1).AddDays(-1);
            // Trang tự tra cứu tháng chỉ dành cho membership đang đăng nhập (FE gửi username).
            var membershipResult = await _IMembershipService.GetByCompanyID_SearchStringToListAsync(
                new BaseParameter<Membership>
                {
                    CompanyID = parameter.CompanyID,
                    SearchString = parameter.SearchString
                });
            var memberships = (membershipResult.List ?? new List<Membership>())
                .Where(o => (o.IsOffice != true || o.IsForeign != true)
                    && (string.IsNullOrWhiteSpace(parameter.SearchString)
                        || string.Equals(o.UserName?.Trim(), parameter.SearchString?.Trim(), StringComparison.OrdinalIgnoreCase))
                    && (!parameter.CategoryHRMPhongBanID.HasValue || parameter.CategoryHRMPhongBanID == 0
                        || o.CategoryHRMPhongBanID == parameter.CategoryHRMPhongBanID))
                .Where(o => !string.IsNullOrWhiteSpace(o.UserName))
                .ToList();
            var isOffice = memberships.FirstOrDefault()?.IsOffice == true;

            var officeShift = isOffice
                ? await _ICategoryHRMCaLamViecService.GetByCondition(o => o.ID == 15).FirstOrDefaultAsync()
                : null;
            var planParameter = new BaseParameter<HRMCaLamViecKeHoach>
            {
                CompanyID = parameter.CompanyID,
                CategoryHRMPhongBanID = parameter.CategoryHRMPhongBanID,
                DateBegin = monthBegin,
                DateEnd = monthEnd
            };
            var actualParameter = new BaseParameter<HRMChamCongLichSu>
            {
                CompanyID = parameter.CompanyID,
                CategoryHRMPhongBanID = 0,
                DateBegin = monthBegin,
                DateEnd = monthEnd.AddDays(1)
            };
            var plans = (await _IHRMCaLamViecKeHoachService.GetByCompanyIDAndCategoryPhongBanIDAndDateToListAsync(planParameter)).List
                ?? new List<HRMCaLamViecKeHoach>();
            var actuals = (await _IHRMChamCongLichSuService.GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToListAsync(actualParameter)).List
                ?? new List<HRMChamCongLichSu>();
            var memberCodes = memberships.Select(o => o.UserName!.Trim())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            plans = plans.Where(o => !string.IsNullOrWhiteSpace(o.MembershipCode)
                && memberCodes.Contains(o.MembershipCode.Trim())).ToList();
            actuals = actuals.Where(o => !string.IsNullOrWhiteSpace(o.MembershipCode)
                && memberCodes.Contains(o.MembershipCode.Trim())).ToList();
            var approvedLeaves = await _annualLeaveRequestRepository.GetApprovedByEmployeeCodesAndDateRangeAsync(
                parameter.CompanyID ?? 0, memberCodes.ToList(), monthBegin, monthEnd.AddDays(1));

            var rows = new List<HRMChamCongTongHop>();
            for (var day = monthBegin; day <= monthEnd; day = day.AddDays(1))
            {
                var approvedOvertime = await _IApprovalOvertimeEmployeeRepository
                    .GetApprovedEmployeesForAttendanceSummaryAsync(day, memberCodes);
                var holidays = await _IHRMNgayNghiLeService.GetByCompanyIDAndYearAsync(parameter.CompanyID, day.Year);
                var isHoliday = holidays.List?.Any(holiday => holiday.DateBegin?.Date <= day
                    && holiday.DateEnd?.Date >= day) == true;
                var dailyRows = BuildRows(memberships, plans, actuals, approvedOvertime, day, isOffice, false, officeShift, isHoliday);
                foreach (var row in dailyRows)
                {
                    var leave = approvedLeaves.FirstOrDefault(request => SameCode(request.EmployeeCode, row.MembershipCode)
                        && request.FromDate.HasValue && request.ToDate.HasValue
                        && request.FromDate.Value.Date <= day.Date && request.ToDate.Value.Date >= day.Date);
                    if (leave != null)
                    {
                        row.LeaveStatus = "Nghỉ phép đã duyệt";
                        row.LeaveFromTime = leave.FromTime?.ToString(@"hh\:mm");
                        row.LeaveToTime = leave.ToTime?.ToString(@"hh\:mm");
                        if (leave.FromTime == null && leave.ToTime == null
                            && !string.IsNullOrWhiteSpace(row.CheckIn01) && !string.IsNullOrWhiteSpace(row.CheckOut01))
                        {
                            // Các đơn cũ không có giờ: tránh che mất cả ngày chấm công.
                            row.Status = "Nghỉ phép đã duyệt + Có chấm công";
                        }
                    }
                }
                rows.AddRange(dailyRows);
            }

            result.List = rows.OrderBy(o => o.Date).ThenBy(o => o.MembershipCode).ToList();
            result.Sum = result.List.Count;

            var summaryRows = result.List.Where(o => o.Date?.Date <= DateTime.Today).ToList();
            result.Count01 = (decimal)summaryRows.Sum(o => o.Workday);
            result.Count02 = summaryRows.Count(o => o.Status == "Đã đi làm" || o.Workday > 0);
            result.Count03 = summaryRows.Count(o => o.Status == "Nghỉ làm");
            result.Count04 = summaryRows.Count(o => o.LateMinutes > 0);
            result.Count05 = summaryRows.Sum(o => o.OvertimeHour);
            result.Count06 = (decimal)summaryRows.Sum(o => o.OvertimeHourThucTe);
            return result;
        }

        public async Task<BaseResult<HRMChamCongTongHop>> GetByCompanyID_CategoryHRMPhongBanID_DateAsyncToExcel(
            BaseParameter<HRMChamCongTongHop> parameter)
        {
            var result = await GetByCompanyID_CategoryHRMPhongBanID_DateAsyncToList(parameter);
            if (result.List != null && result.List.Count > 0)
            {
                var fileName = $"{GetType().Name}-{GlobalHelper.InitializationDateTimeCode0001}.xlsx";
                using var streamExport = new MemoryStream();
                InitializationExcel(result.List, streamExport);

                var physicalPath = Path.Combine(
                    _webHostEnvironment.WebRootPath,
                    GlobalHelper.Download,
                    fileName);
                using (var stream = new FileStream(physicalPath, FileMode.Create))
                {
                    streamExport.CopyTo(stream);
                }

                result.Message = $"{GlobalHelper.URLSite}/{GlobalHelper.Download}/{fileName}";
            }

            return result;
        }

        private static void InitializationExcel(List<HRMChamCongTongHop> list, MemoryStream streamExport)
        {
            using (var package = new OfficeOpenXml.ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add("DJG");
                var headers = new[]
                {
                    "STT", "Nhân viên", "Họ tên", "Phòng ban", "Trạng thái", "Ngày", "Thứ trong tuần", "Ca chuẩn",
                    "Vào chuẩn", "Ra chuẩn", "Vào thực tế", "Ra thực tế",
                    "Giờ chuẩn", "Giờ thực tế", "Trễ (phút)", "Về sớm",
                    "OT (giờ) - Duyệt", "OT thường (h) 150%", "TC sau 4h (185%)", "TC đêm (h) 210%",
                    "TC CN (h) 200%", "TC đêm CN 270%", "Tăng ca lễ 300%", "OT (giờ) - Thực tế", "Công (thực tế)"
                };

                var column = headers.Length;
                for (var i = 0; i < column; i++)
                {
                    workSheet.Cells[1, i + 1].Value = headers[i];
                    workSheet.Cells[1, i + 1].Style.Font.Bold = true;
                    workSheet.Cells[1, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.Cells[1, i + 1].Style.Font.Name = "Times New Roman";
                    workSheet.Cells[1, i + 1].Style.Font.Size = 12;
                    workSheet.Cells[1, i + 1].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i + 1].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i + 1].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i + 1].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }

                var row = 2;
                foreach (var item in list)
                {
                    workSheet.Cells[row, 1].Value = row - 1;
                    workSheet.Cells[row, 2].Value = item.MembershipCode;
                    workSheet.Cells[row, 3].Value = item.MembershipName;
                    workSheet.Cells[row, 4].Value = item.CategoryHRMPhongBanName;
                    workSheet.Cells[row, 5].Value = item.Status;
                    workSheet.Cells[row, 6].Value = item.Date.HasValue
                        ? item.Date.Value.ToString("dd/MM/yyyy")
                        : GlobalHelper.InitializationString;
                    workSheet.Cells[row, 7].Value = item.Date?.ToString("dddd", System.Globalization.CultureInfo.GetCultureInfo("vi-VN"));
                    workSheet.Cells[row, 8].Value = item.CategoryHRMCaLamViecName;
                    workSheet.Cells[row, 9].Value = item.StandardCheckIn;
                    workSheet.Cells[row, 10].Value = item.StandardCheckOut;
                    workSheet.Cells[row, 11].Value = item.CheckIn01;
                    workSheet.Cells[row, 12].Value = item.CheckOut01;
                    workSheet.Cells[row, 13].Value = item.StandardHour;
                    workSheet.Cells[row, 14].Value = item.ActualHour;
                    workSheet.Cells[row, 15].Value = item.LateMinutes;
                    workSheet.Cells[row, 16].Value = item.EarlyLeaveMinutes;
                    workSheet.Cells[row, 17].Value = item.OvertimeHour;
                    workSheet.Cells[row, 18].Value = item.OvertimeHour150;
                    workSheet.Cells[row, 19].Value = item.OvertimeHour185;
                    workSheet.Cells[row, 20].Value = item.OvertimeHour210;
                    workSheet.Cells[row, 21].Value = item.OvertimeHour200;
                    workSheet.Cells[row, 22].Value = item.OvertimeHour270;
                    workSheet.Cells[row, 23].Value = item.OvertimeHour300;
                    workSheet.Cells[row, 24].Value = item.OvertimeHourThucTe;
                    workSheet.Cells[row, 25].Value = item.Workday;

                    for (var i = 1; i <= column; i++)
                    {
                        workSheet.Cells[row, i].Style.Font.Name = "Times New Roman";
                        workSheet.Cells[row, i].Style.Font.Size = 12;
                        workSheet.Cells[row, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }

                    row++;
                }

                for (var i = 1; i <= column; i++)
                    workSheet.Column(i).AutoFit();

                package.Save();
            }

            streamExport.Position = 0;
        }

        private static List<HRMChamCongTongHop> BuildRows(
            List<Membership> memberships,
            List<HRMCaLamViecKeHoach> plans,
            List<HRMChamCongLichSu> actuals,
            Dictionary<string, decimal> approvedOvertimeHours,
            DateTime selectedDate,
            bool isOffice,
            bool isAll,
            CategoryHRMCaLamViec? officeShift,
            bool isHoliday)
        {
            var rows = new List<HRMChamCongTongHop>();
            foreach (var membership in memberships.Where(o => !string.IsNullOrWhiteSpace(o.UserName)))
            {
                var plan = plans.FirstOrDefault(o => SameCode(o.MembershipCode, membership.UserName)
                    && o.Date?.Date == selectedDate);
                // Ca qua đêm có giờ ra nhỏ hơn hoặc bằng giờ vào (ví dụ 22:00–06:00).
                // Chỉ các ca này mới lấy thêm sự kiện chấm công của ngày kế tiếp;
                // ca thường chỉ dùng dữ liệu trong chính ngày đang tổng hợp.
                var isOvernightPlan = plan != null
                    && new TimeSpan(plan.Quantity03 ?? 0, plan.Quantity04 ?? 0, 0)
                        <= new TimeSpan(plan.Quantity01 ?? 0, plan.Quantity02 ?? 0, 0);
                var events = actuals.Where(o => SameCode(o.MembershipCode, membership.UserName)
                    && o.Date.HasValue
                    && (o.Date.Value.Date == selectedDate
                        || (isOvernightPlan && o.Date.Value.Date == selectedDate.AddDays(1))))
                    .OrderBy(o => o.Date)
                    .ToList();
                var approvedOvertimeHour = !string.IsNullOrWhiteSpace(membership.UserName)
                    && approvedOvertimeHours.TryGetValue(membership.UserName.Trim(), out var totalHours)
                    ? totalHours
                    : 0m;
                var rowIsOffice = isAll
                    ? membership.IsOffice == true && membership.IsForeign != true
                    : isOffice;
                rows.Add(CreateRow(membership, plan, events, approvedOvertimeHour, selectedDate, rowIsOffice, officeShift, isHoliday));
            }
            return rows.OrderBy(o => o.MembershipCode).ToList();
        }

        private static HRMChamCongTongHop CreateRow(
            Membership membership,
            HRMCaLamViecKeHoach? plan,
            List<HRMChamCongLichSu> events,
            decimal approvedOvertimeHour,
            DateTime selectedDate,
            bool isOffice,
            CategoryHRMCaLamViec? officeShift,
            bool isHoliday)
        {
            // Nhân viên văn phòng có ca kế hoạch riêng (ví dụ thai sản) thì ưu tiên ca kế hoạch.
            // Chỉ dùng ca văn phòng mặc định ID = 15 khi không có ca kế hoạch.
            var useOfficeShift = isOffice && officeShift != null && plan == null;
            var standardShift = useOfficeShift ? officeShift : null;

            var times = events.Where(o => o.Date.HasValue).Select(o => o.Date!.Value).OrderBy(o => o).ToList();

            var standardIn = useOfficeShift
                ? new TimeSpan(officeShift!.Quantity01 ?? 0, officeShift.Quantity02 ?? 0, 0)
                : plan == null
                    ? (TimeSpan?)null
                    : new TimeSpan(plan.Quantity01 ?? 0, plan.Quantity02 ?? 0, 0);
            var standardOut = useOfficeShift
                ? new TimeSpan(officeShift!.Quantity03 ?? 0, officeShift.Quantity04 ?? 0, 0)
                : plan == null
                    ? (TimeSpan?)null
                    : new TimeSpan(plan.Quantity03 ?? 0, plan.Quantity04 ?? 0, 0);

            DateTime? actualInDate;
            DateTime? actualOutDate;
            var isOvernightShift = standardIn.HasValue && standardOut.HasValue
                && standardOut.Value <= standardIn.Value;
            if (isOvernightShift)
            {
                // Ca qua đêm: dựng mốc ngày-giờ đầy đủ để không nhầm 06:00 sáng hôm sau
                // thành giờ vào của một ngày khác. Chấp nhận chấm vào trong khoảng 6 giờ
                // quanh giờ vào chuẩn và chấm ra trong khoảng 6 giờ quanh giờ ra chuẩn;
                // nếu có nhiều mốc phù hợp, chọn mốc gần giờ chuẩn nhất.
                var plannedStart = selectedDate.Date.Add(standardIn!.Value);
                var plannedEnd = selectedDate.Date.AddDays(1).Add(standardOut!.Value);
                var overnightIn = times.Where(o => o >= plannedStart.AddHours(-6)
                        && o <= plannedStart.AddHours(6))
                    .OrderBy(o => Math.Abs((o - plannedStart).Ticks))
                    .FirstOrDefault();
                var overnightOut = times.Where(o => o > plannedStart
                        && o >= plannedEnd.AddHours(-6)
                        && o <= plannedEnd.AddHours(6))
                    .OrderBy(o => Math.Abs((o - plannedEnd).Ticks))
                    .FirstOrDefault();
                actualInDate = overnightIn == default ? null : overnightIn;
                actualOutDate = overnightOut == default ? null : overnightOut;
            }
            else
            {
                // Ca không qua đêm: tiếp tục giữ nguyên quy tắc 11:00 hiện có để phân loại
                // các mốc chấm công. Lần chấm sớm nhất trước 11:00 được xem là giờ vào;
                // nếu không có giờ vào trước 11:00 nhưng có nhiều mốc từ 11:00 trở đi,
                // lấy mốc đầu tiên làm giờ vào. Mốc cuối từ 11:00 trở đi là giờ ra.
                // Trường hợp chỉ có một mốc sau 11:00, xem đó là giờ ra vì có thể nhân viên
                // đã quên chấm công lúc vào. Quy tắc này chỉ áp dụng cho ca không qua đêm.
                var cutoff = TimeSpan.FromHours(11);
                var checkInsBeforeCutoff = times.Where(o => o.TimeOfDay < cutoff).ToList();
                var checkoutsFromCutoff = times.Where(o => o.TimeOfDay >= cutoff).ToList();
                actualInDate = checkInsBeforeCutoff.Select(o => (DateTime?)o).FirstOrDefault();
                if (!actualInDate.HasValue && checkoutsFromCutoff.Count > 1)
                    actualInDate = checkoutsFromCutoff.Select(o => (DateTime?)o).FirstOrDefault();
                actualOutDate = checkoutsFromCutoff.Select(o => (DateTime?)o).LastOrDefault();
            }

            var actualIn01 = actualInDate?.TimeOfDay;
            var actualOut01 = actualOutDate?.TimeOfDay;
            var actualIn02 = times.Count > 2 ? times[2].TimeOfDay : (TimeSpan?)null;
            var actualOut02 = times.Count > 3 ? times[3].TimeOfDay : (TimeSpan?)null;
            var actualIn03 = times.Count > 4 ? times[4].TimeOfDay : (TimeSpan?)null;
            var actualOut03 = times.Count > 5 ? times[5].TimeOfDay : (TimeSpan?)null;

            // actualIn01/actualOut01 là giờ trong ngày để hiển thị.
            // Khi tính trễ/sớm, chuẩn hóa giờ ra qua nửa đêm lên ngày kế tiếp để so sánh
            // được với giờ ra chuẩn đã chuẩn hóa bên dưới.
            var actualIn = actualIn01;
            var actualOut = actualOut01;
            if (standardIn.HasValue && standardOut.HasValue && standardOut < standardIn) standardOut = standardOut.Value.Add(TimeSpan.FromDays(1));
            if (actualIn.HasValue && actualOut.HasValue && actualOut < actualIn) actualOut = actualOut.Value.Add(TimeSpan.FromDays(1));

            // Tính giờ thực tế theo thời gian vào/ra chính, tránh ghép cặp sai
            // khi thiếu một lượt chấm công trong ngày.
            var actualHour = 0d;
            if (actualInDate.HasValue && actualOutDate.HasValue && actualOutDate > actualInDate)
            {
                actualHour = (actualOutDate.Value - actualInDate.Value).TotalHours;
                if (isOffice)
                {
                    var lunchStart = actualInDate.Value.Date.AddHours(12);
                    var lunchEnd = actualInDate.Value.Date.AddHours(13);
                    var overlapStart = actualInDate.Value > lunchStart ? actualInDate.Value : lunchStart;
                    var overlapEnd = actualOutDate.Value < lunchEnd ? actualOutDate.Value : lunchEnd;
                    if (overlapEnd > overlapStart)
                        actualHour -= (overlapEnd - overlapStart).TotalHours;
                }
            }

            var standardHour = standardIn.HasValue && standardOut.HasValue ? (standardOut.Value - standardIn.Value).TotalHours : 0;
            var late = standardIn.HasValue && actualIn.HasValue ? Math.Max(0, (actualIn.Value - standardIn.Value).TotalMinutes) : 0;
            var early = standardOut.HasValue && actualOut.HasValue ? Math.Max(0, (standardOut.Value - actualOut.Value).TotalMinutes) : 0;

            // Trừ giờ nghỉ trưa khỏi giờ chuẩn của nhân viên văn phòng nếu ca có giao với 12:00-13:00.
            if (isOffice && standardIn.HasValue && standardOut.HasValue)
            {
                var lunchStart = selectedDate.Date.AddHours(12);
                var lunchEnd = selectedDate.Date.AddHours(13);
                var shiftStart = selectedDate.Date.Add(standardIn.Value);
                var shiftEnd = selectedDate.Date.Add(standardOut.Value);
                if (shiftEnd < shiftStart) shiftEnd = shiftEnd.AddDays(1);

                var overlapStart = shiftStart > lunchStart ? shiftStart : lunchStart;
                var overlapEnd = shiftEnd < lunchEnd ? shiftEnd : lunchEnd;
                if (overlapEnd > overlapStart)
                    standardHour = Math.Max(0, standardHour - (overlapEnd - overlapStart).TotalHours);
            }

            var overtimeHour150 = approvedOvertimeHour > 0m && approvedOvertimeHour <= 4m
                ? Math.Round(approvedOvertimeHour * 1.5m, 2)
                : 0m;
            var overtimeHour185 = approvedOvertimeHour > 4m
                ? Math.Round(4m * 1.5m + (approvedOvertimeHour - 4m) * 1.85m, 2)
                : 0m;
            var overtimeHour200 = selectedDate.DayOfWeek == DayOfWeek.Sunday && approvedOvertimeHour > 0m
                ? Math.Round(approvedOvertimeHour * 2m, 2)
                : 0m;
            var overtimeHour210 = 0m;
            var overtimeHour270 = 0m;
            var overtimeHour300 = isHoliday && approvedOvertimeHour > 0m
                ? Math.Round(approvedOvertimeHour * 3m, 2)
                : 0m;

            // Công thực tế = giờ chuẩn + tổng các giá trị OT quy đổi có phát sinh.
            var actualWorkday = Math.Round((decimal)standardHour
                + overtimeHour150
                + overtimeHour185
                + overtimeHour200
                + overtimeHour300, 2);

            return new HRMChamCongTongHop
            {
                CompanyID = membership.CompanyID,
                IsOffice = isOffice,
                Date = selectedDate,
                MembershipID = membership.ID,
                MembershipCode = membership.UserName,
                MembershipName = membership.Name,
                CategoryHRMPhongBanID = membership.CategoryHRMPhongBanID.HasValue
                    ? (long?)membership.CategoryHRMPhongBanID.Value
                    : null,
                CategoryHRMPhongBanName = membership.CategoryHRMPhongBanName,
                CategoryHRMCaLamViecID = useOfficeShift
                    ? standardShift!.ID
                    : plan?.CategoryHRMCaLamViecID,
                CategoryHRMCaLamViecName = useOfficeShift
                    ? standardShift!.Name
                    : plan?.CategoryHRMCaLamViecName,
                StandardCheckIn = FormatTime(standardIn),
                StandardCheckOut = FormatTime(standardOut),
                CheckIn01 = FormatTime(actualIn01),
                CheckOut01 = FormatTime(actualOut01),
                CheckIn02 = FormatTime(actualIn02),
                CheckOut02 = FormatTime(actualOut02),
                CheckIn03 = FormatTime(actualIn03),
                CheckOut03 = FormatTime(actualOut03),
                StandardHour = Math.Round(standardHour, 2),
                ActualHour = Math.Round(actualHour, 2),
                Workday = (double)actualWorkday,
                LateMinutes = Math.Round(late, 0),
                EarlyLeaveMinutes = Math.Round(early, 0),
                OvertimeHourChamCong = Math.Round(Math.Max(0, actualHour - standardHour), 2),
                OvertimeHourThucTe = approvedOvertimeHour > 0
                    ? Math.Min(
                        Math.Floor(Math.Max(0, actualHour - standardHour) * 2) / 2d,
                        (double)approvedOvertimeHour)
                    : 0,
                OvertimeHour = approvedOvertimeHour,
                OvertimeHour150 = overtimeHour150,
                OvertimeHour185 = overtimeHour185,
                OvertimeHour210 = overtimeHour210,
                OvertimeHour200 = overtimeHour200,
                OvertimeHour270 = overtimeHour270,
                OvertimeHour300 = overtimeHour300,
                Status = selectedDate.Date > DateTime.Today
                    ? null
                    : !useOfficeShift && plan == null
                        ? "Không có ca kế hoạch"
                        : !actualIn01.HasValue && !actualOut01.HasValue
                            ? "Nghỉ làm"
                            : !actualIn01.HasValue
                                ? "Chưa chấm công giờ vào"
                                : !actualOut01.HasValue
                                    ? "Chưa chấm công giờ ra"
                                    : "Đã đi làm"
            };
        }

        private static bool ContainsMembershipSearch(Membership membership, string search)
        {
            var value = search.Trim();
            return (membership.Code?.Contains(value, StringComparison.OrdinalIgnoreCase) ?? false)
                || (membership.Name?.Contains(value, StringComparison.OrdinalIgnoreCase) ?? false)
                || (membership.UserName?.Contains(value, StringComparison.OrdinalIgnoreCase) ?? false)
                || (membership.Phone?.Contains(value, StringComparison.OrdinalIgnoreCase) ?? false);
        }

        private static bool SameCode(string? left, string? right) =>
            !string.IsNullOrWhiteSpace(left) && string.Equals(left.Trim(), right?.Trim(), StringComparison.OrdinalIgnoreCase);

        private static string? FormatTime(TimeSpan? time) => time.HasValue ? time.Value.ToString(@"hh\:mm") : null;
    }
}
