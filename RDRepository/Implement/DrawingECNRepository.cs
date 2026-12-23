namespace RDRepository.Implement
{
    public class DrawingECNRepository : BaseRepository<DrawingECN>
    , IDrawingECNRepository
    {
    private readonly RDContext.Context.Context _context;
    public DrawingECNRepository(RDContext.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

