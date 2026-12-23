namespace Service.Interface
{
    public interface IZaloPhoneService : IBaseService<ZaloPhone>
    {
        Task<BaseResult<ZaloPhone>> GetByCompanyID_DateBegin_DateEndToListAsync(BaseParameter<ZaloPhone> BaseParameter);
    }
}

