using Data.Model;
using Service.Model;

namespace Service.Interface
{
    public interface IHRMNgayNghiLeService : IBaseService<HRMNgayNghiLe>
    {
        Task<BaseResult<HRMNgayNghiLe>> GetByCompanyIDAndYearAsync(long? companyID, int year);
        Task<BaseResult<HRMNgayNghiLe>> GetByCompanyIDAndYearAndEmptyAsync(long? companyID, int year);
    }
}
