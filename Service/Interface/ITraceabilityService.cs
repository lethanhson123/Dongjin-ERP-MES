namespace Service.Interface
{
    public interface ITraceabilityService : IBaseService<Traceability>
    {
        Task<BaseResult<Traceability>> GetByCompanyID_Begin_End_SearchStringToListAsync(BaseParameter<Traceability> BaseParameter);
        Task<BaseResult<Traceability>> GetByCompanyID_Begin_End_SearchString_ActionToListAsync(BaseParameter<Traceability> BaseParameter);
        Task<BaseResult<Traceability>> GetByRandomToListAsync(BaseParameter<Traceability> BaseParameter);
        Task<BaseResult<Traceability>> GetBySearchStringAsync(BaseParameter<Traceability> BaseParameter);
        Task<BaseResult<Traceability>> GetBySearchStringViaBarcodeRawMaterialToListAsync(BaseParameter<Traceability> BaseParameter);
        Task<BaseResult<Traceability>> GetByPOIDToListAsync(BaseParameter<Traceability> BaseParameter);
        Task<BaseResult<Traceability>> GetDashboardByCompanyID_ProductionOrderDetailIDToListAsync(BaseParameter<Traceability> BaseParameter);
        Task<BaseResult<Traceability>> GetDashboardByCompanyID_Date_ProductionOrderProductionPlanIDToListAsync(BaseParameter<Traceability> BaseParameter);
        Task<BaseResult<Traceability>> GetDashboardByCompanyID_DateToListAsync(BaseParameter<Traceability> BaseParameter);
        Task<BaseResult<Traceability>> GetBySearchString_ActionToListAsync(BaseParameter<Traceability> BaseParameter);
    }
}

