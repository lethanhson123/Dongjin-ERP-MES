namespace Repository.Implement
{
    public class BOMConvertToMaterialDetailRepository : BaseRepository<BOMConvertToMaterialDetail>
    , IBOMConvertToMaterialDetailRepository
    {
    private readonly Context.Context.Context _context;
    public BOMConvertToMaterialDetailRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

