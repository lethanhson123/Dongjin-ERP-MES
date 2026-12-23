namespace Repository.Implement
{
    public class CategoryMaterialTUBELengthRepository : BaseRepository<CategoryMaterialTUBELength>
    , ICategoryMaterialTUBELengthRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialTUBELengthRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
}
