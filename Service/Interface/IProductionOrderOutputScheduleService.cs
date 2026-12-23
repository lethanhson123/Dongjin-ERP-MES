namespace Service.Interface
{
    public interface IProductionOrderOutputScheduleService : IBaseService<ProductionOrderOutputSchedule>
    {
        Task<BaseResult<ProductionOrderOutputSchedule>> GetByCompanyID_Date_SearchStringToListAsync(BaseParameter<ProductionOrderOutputSchedule> BaseParameter);
        Task<BaseResult<ProductionOrderOutputSchedule>> GetByCompanyID_SearchStringToListAsync(BaseParameter<ProductionOrderOutputSchedule> BaseParameter);
        Task<BaseResult<ProductionOrderOutputSchedule>> GetByCompanyID_Begin_End_SearchStringToListAsync(BaseParameter<ProductionOrderOutputSchedule> BaseParameter);
        Task<BaseResult<ProductionOrderOutputSchedule>> GetPOByCompanyID_Begin_End_SearchStringToListAsync(BaseParameter<ProductionOrderOutputSchedule> BaseParameter);
        Task<BaseResult<ProductionOrderOutputSchedule>> CreateAutoAsync(BaseParameter<ProductionOrderOutputSchedule> BaseParameter);

    }
}

