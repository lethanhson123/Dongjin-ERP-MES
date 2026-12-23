namespace Repository.Implement
{
    public class CategoryMaterialRETAINERFormRepository : BaseRepository<CategoryMaterialRETAINERForm>
    , ICategoryMaterialRETAINERFormRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialRETAINERFormRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }