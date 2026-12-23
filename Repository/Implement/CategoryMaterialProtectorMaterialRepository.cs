namespace Repository.Implement
{
    public class CategoryMaterialProtectorMaterialRepository
        : BaseRepository<CategoryMaterialProtectorMaterial>, ICategoryMaterialProtectorMaterialRepository
    {
        public CategoryMaterialProtectorMaterialRepository(Context.Context.Context context) : base(context)
        {
        }
    }
}
