namespace Service.Interface
{
    public interface IHRMKyNangService : IBaseService<HRMKyNang>
    {
        Task<BaseResult<HRMKyNang>> GetByCategoryDepartmentIDToListAsync(BaseParameter<HRMKyNang> BaseParameter);
    }
}

