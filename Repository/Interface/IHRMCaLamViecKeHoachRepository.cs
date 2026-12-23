namespace Repository.Interface
{
    public interface IHRMCaLamViecKeHoachRepository : IBaseRepository<HRMCaLamViecKeHoach>
    {
        Task<List<HRMCaLamViecKeHoach>> GetByEmployeeCodesAndDateRangeAsync(
            long companyID,
            List<string> employeeCodes,
            DateTime dateBegin,
            DateTime dateEndExclusive);
        Task<List<HRMCaLamViecKeHoach>> GetByCompanyIDAndCategoryPhongBanIDAndDateToListAsync(long CompanyID, long CategoryHRMPhongBanID, DateTime DateBegin, DateTime DateEnd);
        Task<HRMCaLamViecKeHoach> Save20260930Async(HRMCaLamViecKeHoach model);
        Task<List<HRMCaLamViecKeHoach>> SaveRangeAsync(List<HRMCaLamViecKeHoach> models);
        Task<List<Membership>> GetMembershipByCodesAsync(List<string> codes);
        Task<List<CategoryHRMCaLamViec>> GetCategoryHRMCaLamViecByNamesAsync(List<string> names);
        Task<int?> GetCategoryHRMPhongBanIDByNameAsync(string name, long? companyID);
    }
}
