namespace Repository.Implement
{
    public class CategoryMaterialPADLengthRepository : BaseRepository<CategoryMaterialPADLength>
    , ICategoryMaterialPADLengthRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialPADLengthRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }