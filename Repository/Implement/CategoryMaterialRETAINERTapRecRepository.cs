namespace Repository.Implement
{
    public class CategoryMaterialRETAINERTapRecRepository : BaseRepository<CategoryMaterialRETAINERTapRec>
    , ICategoryMaterialRETAINERTapRecRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialRETAINERTapRecRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }