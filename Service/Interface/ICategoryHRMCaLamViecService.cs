namespace Service.Interface
{
    public interface ICategoryHRMCaLamViecService : IBaseService<CategoryHRMCaLamViec>
    {
        Task<BaseResult<CategoryHRMCaLamViec>> GetByActiveAndOfficeToListAsync(BaseParameter<CategoryHRMCaLamViec> BaseParameter);
    }
    }

