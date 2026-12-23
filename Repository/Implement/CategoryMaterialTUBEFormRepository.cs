namespace Repository.Implement
{
    public class CategoryMaterialTUBEFormRepository : BaseRepository<CategoryMaterialTUBEForm>
    , ICategoryMaterialTUBEFormRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialTUBEFormRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
}
