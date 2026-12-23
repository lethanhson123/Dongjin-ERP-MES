namespace RDRepository.Implement
{
    public class AnnualLeaveDetailsRepository : BaseRepository<AnnualLeaveDetails>
    , IAnnualLeaveDetailsRepository
    {
    private readonly RDContext.Context.Context _context;
    public AnnualLeaveDetailsRepository(RDContext.Context.Context context) : base(context)
    {
    _context = context;
    }

        public Task<List<AnnualLeaveDetails>> GetByRequestIdsAndDateRangeAsync(
            List<int> requestIds,
            DateTime dateBegin,
            DateTime dateEndExclusive)
        {
            if (requestIds.Count == 0)
            {
                return Task.FromResult(new List<AnnualLeaveDetails>());
            }

            return _context.AnnualLeaveDetails
                .AsNoTracking()
                .Where(detail => detail.AnnualLeaveRequestId.HasValue
                    && requestIds.Contains(detail.AnnualLeaveRequestId.Value)
                    && detail.FromDate.HasValue
                    && detail.ToDate.HasValue
                    && detail.ToDate.Value >= detail.FromDate.Value
                    && detail.FromDate.Value < dateEndExclusive
                    && detail.ToDate.Value >= dateBegin)
                .Select(detail => new AnnualLeaveDetails
                {
                    AnnualLeaveRequestId = detail.AnnualLeaveRequestId,
                    FromDate = detail.FromDate,
                    FromTime = detail.FromTime,
                    ToDate = detail.ToDate,
                    ToTime = detail.ToTime,
                    LeaveType = detail.LeaveType,
                    LeaveDays = detail.LeaveDays,
                    LeaveReason = detail.LeaveReason
                })
                .ToListAsync();
        }
    }
    }

