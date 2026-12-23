
namespace RDRepository.Implement
{
    public class AnnualLeaveViewerRepository : BaseRepository<AnnualLeaveViewer>, IAnnualLeaveViewerRepository
    {
        private readonly RDContext.Context.Context _context;
        public AnnualLeaveViewerRepository(RDContext.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
