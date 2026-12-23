namespace RDRepository.Implement
{
    public class AnnualLeaveApproverRepository : BaseRepository<AnnualLeaveApprover>, IAnnualLeaveApproverRepository
    {
        private readonly RDContext.Context.Context _context;
        public AnnualLeaveApproverRepository(RDContext.Context.Context context) : base(context)
        {
            _context = context;
        }

    }
}
