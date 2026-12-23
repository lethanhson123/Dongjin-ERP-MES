namespace Service.Interface
{
    public interface IHRMCaLamViecKeHoachService : IBaseService<HRMCaLamViecKeHoach>
    {
        Task<BaseResult<HRMCaLamViecKeHoach>> GetByCompanyIDAndCategoryPhongBanIDAndDateToListAsync(BaseParameter<HRMCaLamViecKeHoach> BaseParameter);
        Task<BaseResult<HRMCaLamViecKeHoach>> GetByCompanyIDAndCategoryPhongBanIDAndDateToExcelAsync(BaseParameter<HRMCaLamViecKeHoach> BaseParameter);
        Task<BaseResult<HRMCaLamViecKeHoach>> Save20260930Async(BaseParameter<HRMCaLamViecKeHoach> BaseParameter);
        Task<BaseResult<HRMCaLamViecKeHoach>> SaveListAsync(BaseParameter<HRMCaLamViecKeHoach> BaseParameter);
        Task<BaseResult<HRMCaLamViecKeHoach>> ReadExcelToListAsync(BaseParameter<HRMCaLamViecKeHoach> BaseParameter);
        Task<BaseResult<HRMCaLamViecKeHoach>> Save20261007Async(BaseParameter<HRMCaLamViecKeHoach> BaseParameter);
    }
}
