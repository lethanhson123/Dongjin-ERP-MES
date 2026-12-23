namespace Repository.Interface
{
    public interface IProductionOrderOutputScheduleRepository : IBaseRepository<ProductionOrderOutputSchedule>
    {
        Task<int> UpdateActualByIDAsync(long ID);
        Task<long?> GetPlanIDByScheduleIDAsync(long scheduleID);
    }
}

