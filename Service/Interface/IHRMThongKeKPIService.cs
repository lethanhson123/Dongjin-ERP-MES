namespace Service.Interface
{
    public interface IHRMThongKeKPIService : IBaseService<HRMThongKeKPI>
    {
        Task<BaseResult<HRMThongKeKPI>> GetByCompanyID_CategoryDepartmentID_SearchStringToListAsync(BaseParameter<HRMThongKeKPI> BaseParameter);
        Task<BaseResult<HRMThongKeKPI>> GetByCompanyID_CategoryDepartmentID_SearchStringToExcelAsync(BaseParameter<HRMThongKeKPI> BaseParameter);
    }
}
