namespace Service.Interface
{
    public interface IHRMNhanSuKeHoachCaLamViecService : IBaseService<HRMNhanSuKeHoachCaLamViec>
    {
        Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> SaveListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter);
        Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByCompanyID_DateToListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter);
        Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByCategoryDepartmentID_ActionToListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter);
        Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByCompanyID_ActionToListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter);
        Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByID_ActionToListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter);
        Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByTEST01ToListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter);
        Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByTEST02ToListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter);
        Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByTEST03ToListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter);
        Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByTEST04ToListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter);
        Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByTEST05ToListAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter);
        Task<BaseResult<HRMNhanSuKeHoachCaLamViec>> GetByID_ActionToExcelAsync(BaseParameter<HRMNhanSuKeHoachCaLamViec> BaseParameter);
    }
}

