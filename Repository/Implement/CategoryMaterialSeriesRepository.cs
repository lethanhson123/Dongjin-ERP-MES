namespace Repository.Implement
{
    public class CategoryMaterialSeriesRepository : BaseRepository<CategoryMaterialSeries>
    , ICategoryMaterialSeriesRepository
    {
    private readonly Context.Context.Context _context;
    public CategoryMaterialSeriesRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }
