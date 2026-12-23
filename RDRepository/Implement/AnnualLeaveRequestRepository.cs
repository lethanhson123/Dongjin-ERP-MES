namespace RDRepository.Implement
{
    public class AnnualLeaveRequestRepository : BaseRepository<AnnualLeaveRequest>
    , IAnnualLeaveRequestRepository
    {
    private readonly RDContext.Context.Context _context;
    public AnnualLeaveRequestRepository(RDContext.Context.Context context) : base(context)
    {
    _context = context;
    }

        public Task<List<AnnualLeaveRequest>> GetApprovedByEmployeeCodesAndDateRangeAsync(
            long companyId, List<string> employeeCodes, DateTime dateBegin, DateTime dateEndExclusive)
        {
            if (employeeCodes.Count == 0)
                return Task.FromResult(new List<AnnualLeaveRequest>());

            return _context.AnnualLeaveRequest.AsNoTracking()
                .Where(request => employeeCodes.Contains(request.EmployeeCode ?? string.Empty)
                    && (request.CompanyID == null || request.CompanyID == companyId)
                    && request.Status == "Approved"
                    && request.LeaveType == "PN"
                    && request.IsDeleted == 0
                    && request.FromDate.HasValue && request.ToDate.HasValue
                    && request.FromDate.Value < dateEndExclusive
                    && request.ToDate.Value >= dateBegin)
                .Select(request => new AnnualLeaveRequest
                {
                    Id = request.Id,
                    EmployeeCode = request.EmployeeCode,
                    FromDate = request.FromDate,
                    FromTime = request.FromTime,
                    ToDate = request.ToDate,
                    ToTime = request.ToTime,
                    LeaveType = request.LeaveType,
                    LeaveReason = request.LeaveReason,
                    LeaveDays = request.LeaveDays,
                    Status = request.Status
                })
                .ToListAsync();
        }

        public Task<List<AnnualLeaveRequest>> GetApprovedByEmployeeCodeAsync(string employeeCode)
        {
            return GetApprovedForOverviewAsync(employeeCode);
        }

        public Task<List<AnnualLeaveRequest>> GetApprovedForOverviewAsync(string employeeCode)
        {
            if (string.IsNullOrWhiteSpace(employeeCode))
                return Task.FromResult(new List<AnnualLeaveRequest>());

            return _context.AnnualLeaveRequest
                .AsNoTracking()
                .Where(request => request.EmployeeCode == employeeCode
                    && request.Status == "Approved"
                    && request.IsDeleted == 0)
                .OrderByDescending(request => request.CompletedDate ?? request.SubmitDate ?? request.CreatedDate)
                .Select(request => new AnnualLeaveRequest
                {
                    Id = request.Id,
                    RequestCode = request.RequestCode,
                    EmployeeCode = request.EmployeeCode,
                    EmployeeName = request.EmployeeName,
                    Status = request.Status,
                    FromDate = request.FromDate,
                    ToDate = request.ToDate,
                    LeaveType = request.LeaveType,
                    LeaveDays = request.LeaveDays,
                    SubmitDate = request.SubmitDate,
                    CompletedDate = request.CompletedDate
                })
                .ToListAsync();
        }
    }
    }

