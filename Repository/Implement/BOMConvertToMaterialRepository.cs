namespace Repository.Implement
{
    public class BOMConvertToMaterialRepository : BaseRepository<BOMConvertToMaterial>
    , IBOMConvertToMaterialRepository
    {
    private readonly Context.Context.Context _context;
    public BOMConvertToMaterialRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

