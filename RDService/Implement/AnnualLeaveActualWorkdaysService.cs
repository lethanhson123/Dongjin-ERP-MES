namespace RDService.Implement;

public sealed class AnnualLeaveActualWorkdaysService : IAnnualLeaveActualWorkdaysService
{
    private readonly IMembershipRepository _membershipRepository;
    private readonly IHRMCaLamViecKeHoachRepository _workScheduleRepository;
    private readonly IHRMChamCongLichSuRepository _attendanceRepository;
    private readonly IAnnualLeaveRequestRepository _requestRepository;
    private readonly IAnnualLeaveDetailsRepository _detailsRepository;
    private readonly IAnnualLeaveWorkerDetailRepository _workerDetailRepository;
    private readonly IAnnualLeaveTypeService _annualLeaveTypeService;

    public AnnualLeaveActualWorkdaysService(
        IMembershipRepository membershipRepository,
        IHRMCaLamViecKeHoachRepository workScheduleRepository,
        IHRMChamCongLichSuRepository attendanceRepository,
        IAnnualLeaveRequestRepository requestRepository,
        IAnnualLeaveDetailsRepository detailsRepository,
        IAnnualLeaveWorkerDetailRepository workerDetailRepository,
        IAnnualLeaveTypeService annualLeaveTypeService)
    {
        _membershipRepository = membershipRepository;
        _workScheduleRepository = workScheduleRepository;
        _attendanceRepository = attendanceRepository;
        _requestRepository = requestRepository;
        _detailsRepository = detailsRepository;
        _workerDetailRepository = workerDetailRepository;
        _annualLeaveTypeService = annualLeaveTypeService;
    }

    public async Task<BaseResult<AnnualLeaveActualWorkdaysEmployeeDto>> GetEmployeesAsync(
        AnnualLeaveActualWorkdaysEmployeeFilter filter,
        CancellationToken cancellationToken = default)
    {
        var result = new BaseResult<AnnualLeaveActualWorkdaysEmployeeDto>();
        if (filter == null)
        {
            result.StatusCode = 400;
            result.Message = "Bộ lọc danh sách nhân viên không hợp lệ.";
            return result;
        }

        try
        {
            var pageSize = filter.PageSize switch
            {
                50 => 50,
                100 => 100,
                _ => 20
            };
            var (employees, count) = await _membershipRepository.GetActiveEmployeesPagedAsync(
                filter.SearchString,
                Math.Max(0, filter.PageIndex),
                pageSize);

            result.List = employees.Select(employee => new AnnualLeaveActualWorkdaysEmployeeDto
            {
                MembershipId = employee.ID,
                EmployeeCode = employee.UserName,
                EmployeeName = employee.Name,
                DepartmentName = employee.CategoryHRMPhongBanName
            }).ToList();
            result.Count = count;
            result.StatusCode = 200;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            result.StatusCode = 500;
            result.Message = exception.Message;
        }

        return result;
    }

    public async Task<BaseResult<AnnualLeaveActualWorkdayDto>> GetCalendarAsync(
        AnnualLeaveActualWorkdaysCalendarFilter filter,
        CancellationToken cancellationToken = default)
    {
        var result = new BaseResult<AnnualLeaveActualWorkdayDto>();
        if (filter == null || filter.MembershipId <= 0
            || filter.Year <= 0 || filter.Year >= DateTime.MaxValue.Year
            || filter.Month < 1 || filter.Month > 12)
        {
            result.StatusCode = 400;
            result.Message = "Thông tin nhân viên hoặc tháng xem lịch không hợp lệ.";
            return result;
        }

        try
        {
            var membership = await _membershipRepository.GetByCondition(employee =>
                    employee.ID == filter.MembershipId && employee.Active == true)
                .FirstOrDefaultAsync(cancellationToken);
            if (membership == null || string.IsNullOrWhiteSpace(membership.UserName)
                || !membership.CompanyID.HasValue || membership.CompanyID.Value <= 0)
            {
                result.StatusCode = 404;
                result.Message = "Không tìm thấy nhân viên Active có mã và công ty hợp lệ.";
                return result;
            }

            var monthBegin = new DateTime(filter.Year, filter.Month, 1);
            var monthEndExclusive = monthBegin.AddMonths(1);
            var attendanceBegin = monthBegin == DateTime.MinValue ? monthBegin : monthBegin.AddDays(-1);
            var attendanceEndExclusive = monthEndExclusive.AddDays(1);
            var employeeCode = membership.UserName.Trim();
            var employeeCodes = new List<string> { employeeCode };

            // Các truy vấn ERP được gọi tuần tự vì dùng chung DbContext Scoped.
            var schedules = await _workScheduleRepository.GetByEmployeeCodesAndDateRangeAsync(
                membership.CompanyID.Value,
                employeeCodes,
                monthBegin,
                monthEndExclusive);
            var attendanceLogs = await _attendanceRepository.GetByEmployeeCodesAndDateRangeAsync(
                membership.CompanyID.Value,
                employeeCodes,
                attendanceBegin,
                attendanceEndExclusive);

            var workedDates = AnnualLeaveWorkdayCalculator
                .CalculateWorkedDays(schedules, attendanceLogs)
                .Concat(AnnualLeaveWorkdayCalculator.CalculateFallbackWorkedDays(schedules, attendanceLogs))
                .Where(workedDay => string.Equals(
                    workedDay.EmployeeCode,
                    employeeCode,
                    StringComparison.OrdinalIgnoreCase))
                .Select(workedDay => workedDay.WorkDate.Date)
                .ToHashSet();

            // Các truy vấn RD cũng gọi tuần tự; repository request và details dùng chung DbContext.
            var approvedRequests = await _requestRepository.GetApprovedByEmployeeCodeAsync(employeeCode);
            var requestIds = approvedRequests
                .Select(request => checked((int)request.Id))
                .Distinct()
                .ToList();
            var approvedDetails = await _detailsRepository.GetByRequestIdsAndDateRangeAsync(
                requestIds,
                monthBegin,
                monthEndExclusive);
            var approvedWorkerDetails = await _workerDetailRepository
                .GetApprovedByCompanyEmployeeCodeAndDateRangeAsync(
                    membership.CompanyID.Value,
                    employeeCode,
                    monthBegin,
                    monthEndExclusive);

            var leaveTypeResult = await _annualLeaveTypeService.GetAllAndEmptyToListAsync(cancellationToken);
            if (leaveTypeResult.StatusCode >= 400)
            {
                result.StatusCode = leaveTypeResult.StatusCode;
                result.Message = leaveTypeResult.Message;
                return result;
            }

            var leaveTypeByCode = (leaveTypeResult.List ?? new List<AnnualLeaveTypeItem>())
                .Where(leaveType => !string.IsNullOrWhiteSpace(leaveType.Code))
                .GroupBy(leaveType => leaveType.Code, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);

            var allApprovedDetails = approvedDetails
                .Concat(approvedWorkerDetails.Select(detail => new AnnualLeaveDetails
                {
                    FromDate = detail.FromDate,
                    FromTime = detail.FromTime,
                    ToDate = detail.ToDate,
                    ToTime = detail.ToTime,
                    LeaveType = detail.LeaveType,
                    LeaveDays = detail.LeaveDays
                }))
                .ToList();
            var leaveByDate = CreateLeaveByDate(allApprovedDetails, leaveTypeByCode, monthBegin, monthEndExclusive);
            result.List = Enumerable.Range(0, DateTime.DaysInMonth(filter.Year, filter.Month))
                .Select(dayNumber =>
                {
                    var workDate = monthBegin.AddDays(dayNumber);
                    var isWorked = workedDates.Contains(workDate);
                    return new AnnualLeaveActualWorkdayDto
                    {
                        WorkDate = workDate,
                        IsWorked = isWorked,
                        Leaves = !isWorked && leaveByDate.TryGetValue(workDate, out var leaves)
                            ? leaves
                            : new List<AnnualLeaveActualWorkdayLeaveDto>()
                    };
                })
                .ToList();
            result.Count = result.List.Count;
            result.StatusCode = 200;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            result.StatusCode = 500;
            result.Message = exception.Message;
        }

        return result;
    }

    private static Dictionary<DateTime, List<AnnualLeaveActualWorkdayLeaveDto>> CreateLeaveByDate(
        List<AnnualLeaveDetails> leaveDetails,
        Dictionary<string, AnnualLeaveTypeItem> leaveTypeByCode,
        DateTime monthBegin,
        DateTime monthEndExclusive)
    {
        var leaveByDate = new Dictionary<DateTime, List<AnnualLeaveActualWorkdayLeaveDto>>();
        foreach (var leaveDetail in leaveDetails)
        {
            if (!leaveDetail.FromDate.HasValue || !leaveDetail.ToDate.HasValue)
            {
                continue;
            }

            var leaveStart = leaveDetail.FromDate.Value.Date;
            var leaveEnd = leaveDetail.ToDate.Value.Date;
            if (leaveEnd < leaveStart)
            {
                continue;
            }

            var leaveTypeCode = leaveDetail.LeaveType?.Trim();
            leaveTypeByCode.TryGetValue(leaveTypeCode ?? string.Empty, out var leaveType);
            var leave = new AnnualLeaveActualWorkdayLeaveDto
            {
                LeaveTypeCode = leaveTypeCode,
                LeaveTypeNameVN = leaveType?.NameVN ?? leaveTypeCode,
                LeaveTypeNameEN = leaveType?.NameEN ?? leaveTypeCode,
                LeaveTypeNameKR = leaveType?.NameKR ?? leaveTypeCode,
                IsDeduct = leaveType?.IsDeduct ?? false,
                LeaveDays = leaveDetail.LeaveDays ?? 0,
                FromTime = leaveDetail.FromTime,
                ToTime = leaveDetail.ToTime
            };

            var firstDateInMonth = leaveStart < monthBegin ? monthBegin : leaveStart;
            var lastDateInMonth = leaveEnd >= monthEndExclusive
                ? monthEndExclusive.AddDays(-1)
                : leaveEnd;
            for (var workDate = firstDateInMonth; workDate <= lastDateInMonth; workDate = workDate.AddDays(1))
            {
                if (!leaveByDate.TryGetValue(workDate, out var leaves))
                {
                    leaves = new List<AnnualLeaveActualWorkdayLeaveDto>();
                    leaveByDate.Add(workDate, leaves);
                }

                leaves.Add(leave);
            }
        }

        return leaveByDate;
    }
}
