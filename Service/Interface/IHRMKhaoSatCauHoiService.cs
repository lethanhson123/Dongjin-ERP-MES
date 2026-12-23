namespace Service.Interface
{
    public interface IHRMKhaoSatCauHoiService : IBaseService<HRMKhaoSatCauHoi>
    {
        Task<BaseResult<HRMKhaoSatCauHoi>> SyncAsync(BaseParameter<HRMKhaoSatCauHoi> BaseParameter);
    }
}

