namespace Repository.Implement
{
    public class MaterialConvertQuantityRepository : BaseRepository<MaterialConvertQuantity>
    , IMaterialConvertQuantityRepository
    {
    private readonly Context.Context.Context _context;
    public MaterialConvertQuantityRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

