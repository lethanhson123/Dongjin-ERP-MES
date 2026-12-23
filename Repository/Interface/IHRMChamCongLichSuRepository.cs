namespace Repository.Interface
{
    public interface IHRMChamCongLichSuRepository : IBaseRepository<HRMChamCongLichSu>
    {
        Task<List<HRMChamCongLichSu>> GetByEmployeeCodesAndDateRangeAsync(
            long companyID,
            List<string> employeeCodes,
            DateTime dateBegin,
            DateTime dateEndExclusive);
    }
}

