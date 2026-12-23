using Data.Model;
using Service.Model;

namespace Service.Interface
{
    public interface IHRMChamCongTongHopService
    {
        Task<BaseResult<HRMChamCongTongHop>> GetByCompanyID_CategoryHRMPhongBanID_DateAsyncToList(
            BaseParameter<HRMChamCongTongHop> BaseParameter);

        Task<BaseResult<HRMChamCongTongHop>> GetByCompanyID_CategoryHRMPhongBanID_DateAsyncToExcel(
            BaseParameter<HRMChamCongTongHop> BaseParameter);

        Task<BaseResult<HRMChamCongTongHop>> GetByCompanyID_CategoryHRMPhongBanID_MonthAsyncToList(
            BaseParameter<HRMChamCongTongHop> BaseParameter);
    }
}
