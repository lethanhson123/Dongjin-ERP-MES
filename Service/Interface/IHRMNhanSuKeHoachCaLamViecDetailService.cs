namespace Service.Interface
{
    public interface IHRMNhanSuKeHoachCaLamViecDetailService : IBaseService<HRMNhanSuKeHoachCaLamViecDetail>
    {
        Task<BaseResult<HRMNhanSuKeHoachCaLamViecDetail>> SaveListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViecDetail> BaseParameter);
    }
}

