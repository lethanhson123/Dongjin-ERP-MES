namespace Repository.Implement
{
    public class CategoryMaterialProtectorShapeRepository
        : BaseRepository<CategoryMaterialProtectorShape>, ICategoryMaterialProtectorShapeRepository
    {
        public CategoryMaterialProtectorShapeRepository(Context.Context.Context context) : base(context)
        {
        }
    }
}
