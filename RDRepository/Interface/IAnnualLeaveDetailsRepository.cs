namespace RDRepository.Interface
{
    public interface IAnnualLeaveDetailsRepository : IBaseRepository<AnnualLeaveDetails>
    {
        Task<List<AnnualLeaveDetails>> GetByRequestIdsAndDateRangeAsync(
            List<int> requestIds,
            DateTime dateBegin,
            DateTime dateEndExclusive);
    }
    }

