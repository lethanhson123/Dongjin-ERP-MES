using RDData.Model;

namespace RDRepository.Interface
{
    public interface IAnnualLeaveWorkerDetailRepository
    {
        Task<List<AnnualLeaveWorkerDetail>> GetByRequestIdAsync(int workerRequestId, CancellationToken cancellationToken);
        Task<List<(AnnualLeaveWorkerDetail Detail, RDModels.Entities.ApprovalRequest ApprovalRequest)>> GetApprovedWorkerLeaveForEmployeeAsync(string employeeCode);
        Task RemoveByRequestIdAsync(int workerRequestId, CancellationToken cancellationToken = default);
        void AddRange(List<AnnualLeaveWorkerDetail> details);
        Task<List<AnnualLeaveWorkerDetail>> GetApprovedByCompanyAndDateRangeAsync(
            long companyId,
            DateTime dateBegin,
            DateTime dateEndExclusive,
            List<string> deductibleLeaveTypeCodes);

        Task<List<AnnualLeaveWorkerDetail>> GetApprovedByCompanyEmployeeCodeAndDateRangeAsync(
            long companyId,
            string employeeCode,
            DateTime dateBegin,
            DateTime dateEndExclusive);

        Task<List<AnnualLeaveWorkerDetail>> GetApprovedByCompanyEmployeeCodesAndDateRangeAsync(
            long companyId,
            List<string> employeeCodes,
            DateTime dateBegin,
            DateTime dateEndExclusive);
    }
}
