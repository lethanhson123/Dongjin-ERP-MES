namespace Service.Interface
{
    public interface IHRMPhanHoiService : IBaseService<HRMPhanHoi>
    {
        Task<BaseResult<HRMPhanHoi>> GetByCompanyID_Begin_EndToListAsync(BaseParameter<HRMPhanHoi> BaseParameter);
        Task<BaseResult<HRMPhanHoi>> GetByMembershipID_DateBegin_DateEndToListAsync(BaseParameter<HRMPhanHoi> BaseParameter);
    }
}

