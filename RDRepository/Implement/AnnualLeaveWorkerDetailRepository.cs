using RDData.Model;
using RDRepository.Interface;

namespace RDRepository.Implement
{
    public class AnnualLeaveWorkerDetailRepository : IAnnualLeaveWorkerDetailRepository
    {
        private readonly RDContext.Context.Context _context;

        public AnnualLeaveWorkerDetailRepository(RDContext.Context.Context context)
        {
            _context = context;
        }

        public async Task<List<(AnnualLeaveWorkerDetail Detail, RDModels.Entities.ApprovalRequest ApprovalRequest)>> GetApprovedWorkerLeaveForEmployeeAsync(string employeeCode)
        {
            if (string.IsNullOrWhiteSpace(employeeCode))
            {
                return new List<(AnnualLeaveWorkerDetail, RDModels.Entities.ApprovalRequest)>();
            }

            var rows = await (
                from detail in _context.AnnualLeaveWorkerDetails.AsNoTracking()
                join workerRequest in _context.AnnualLeaveWorkerRequests.AsNoTracking()
                    on detail.AnnualLeaveWorkerRequestId equals workerRequest.Id
                join approvalRequest in _context.ApprovalRequests.AsNoTracking()
                    on workerRequest.ApprovalRequestId equals approvalRequest.Id
                where detail.EmployeeCode == employeeCode
                    && approvalRequest.Status == "Approved"
                    && !approvalRequest.IsDeleted
                select new { Detail = detail, ApprovalRequest = approvalRequest }
            ).ToListAsync();

            return rows.Select(row => (row.Detail, row.ApprovalRequest)).ToList();
        }

        public Task<List<AnnualLeaveWorkerDetail>> GetByRequestIdAsync(int workerRequestId, CancellationToken cancellationToken)
        {
            return _context.AnnualLeaveWorkerDetails.AsNoTracking().Where(detail => detail.AnnualLeaveWorkerRequestId == workerRequestId)
                .OrderBy(detail => detail.SortOrder).ThenBy(detail => detail.Id).ToListAsync(cancellationToken);
        }

        public async Task RemoveByRequestIdAsync(int workerRequestId, CancellationToken cancellationToken = default)
        {
            var details = await _context.AnnualLeaveWorkerDetails
                .Where(detail => detail.AnnualLeaveWorkerRequestId == workerRequestId).ToListAsync(cancellationToken);
            _context.AnnualLeaveWorkerDetails.RemoveRange(details);
        }

        public void AddRange(List<AnnualLeaveWorkerDetail> details)
        {
            _context.AnnualLeaveWorkerDetails.AddRange(details);
        }

        public Task<List<AnnualLeaveWorkerDetail>> GetApprovedByCompanyAndDateRangeAsync(
            long companyId,
            DateTime dateBegin,
            DateTime dateEndExclusive,
            List<string> deductibleLeaveTypeCodes)
        {
            if (deductibleLeaveTypeCodes.Count == 0)
            {
                return Task.FromResult(new List<AnnualLeaveWorkerDetail>());
            }

            return (
                from detail in _context.AnnualLeaveWorkerDetails.AsNoTracking()
                join workerRequest in _context.AnnualLeaveWorkerRequests.AsNoTracking()
                    on detail.AnnualLeaveWorkerRequestId equals workerRequest.Id
                join approvalRequest in _context.ApprovalRequests.AsNoTracking()
                    on workerRequest.ApprovalRequestId equals approvalRequest.Id
                where workerRequest.CompanyId == companyId
                    && approvalRequest.Status == "Approved"
                    && !approvalRequest.IsDeleted
                    && detail.LeaveType != null
                    && deductibleLeaveTypeCodes.Contains(detail.LeaveType)
                    && detail.FromDate.HasValue
                    && detail.ToDate.HasValue
                    && detail.FromDate.Value < dateEndExclusive
                    && detail.ToDate.Value >= dateBegin
                select detail
            ).ToListAsync();
        }

        public Task<List<AnnualLeaveWorkerDetail>> GetApprovedByCompanyEmployeeCodeAndDateRangeAsync(
            long companyId,
            string employeeCode,
            DateTime dateBegin,
            DateTime dateEndExclusive)
        {
            return (
                from detail in _context.AnnualLeaveWorkerDetails.AsNoTracking()
                join workerRequest in _context.AnnualLeaveWorkerRequests.AsNoTracking()
                    on detail.AnnualLeaveWorkerRequestId equals workerRequest.Id
                join approvalRequest in _context.ApprovalRequests.AsNoTracking()
                    on workerRequest.ApprovalRequestId equals approvalRequest.Id
                where workerRequest.CompanyId == companyId
                    && detail.EmployeeCode == employeeCode
                    && approvalRequest.Status == "Approved"
                    && !approvalRequest.IsDeleted
                    && detail.LeaveDays.HasValue
                    && detail.FromDate.HasValue
                    && detail.ToDate.HasValue
                    && detail.FromDate.Value < dateEndExclusive
                    && detail.ToDate.Value >= dateBegin
                select detail
            ).ToListAsync();
        }

        public Task<List<AnnualLeaveWorkerDetail>> GetApprovedByCompanyEmployeeCodesAndDateRangeAsync(
            long companyId,
            List<string> employeeCodes,
            DateTime dateBegin,
            DateTime dateEndExclusive)
        {
            if (employeeCodes.Count == 0)
            {
                return Task.FromResult(new List<AnnualLeaveWorkerDetail>());
            }

            return _context.AnnualLeaveWorkerDetails
                .AsNoTracking()
                .Include(detail => detail.AnnualLeaveWorkerRequest)
                .ThenInclude(workerRequest => workerRequest.ApprovalRequest)
                .Where(detail => employeeCodes.Contains(detail.EmployeeCode)
                    && detail.AnnualLeaveWorkerRequest.CompanyId == companyId
                    && detail.AnnualLeaveWorkerRequest.ApprovalRequest.Status == "Approved"
                    && !detail.AnnualLeaveWorkerRequest.ApprovalRequest.IsDeleted
                    && detail.FromDate.HasValue
                    && detail.ToDate.HasValue
                    && detail.ToDate.Value >= detail.FromDate.Value
                    && detail.FromDate.Value < dateEndExclusive
                    && detail.ToDate.Value >= dateBegin)
                .ToListAsync();
        }
    }
}
