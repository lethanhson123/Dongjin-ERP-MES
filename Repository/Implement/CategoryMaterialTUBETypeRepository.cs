namespace Repository.Implement
{
    public class CategoryMaterialTUBETypeRepository : BaseRepository<CategoryMaterialTUBEType>
    , ICategoryMaterialTUBETypeRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialTUBETypeRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
}
