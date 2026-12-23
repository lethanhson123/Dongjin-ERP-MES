namespace Repository.Implement
{
    public class CategoryMaterialTUBEDiameterRepository : BaseRepository<CategoryMaterialTUBEDiameter>
    , ICategoryMaterialTUBEDiameterRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialTUBEDiameterRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
}
