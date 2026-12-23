namespace Repository.Implement
{
    public class CategoryMaterialGrommetMaterialRepository
        : BaseRepository<CategoryMaterialGrommetMaterial>, ICategoryMaterialGrommetMaterialRepository
    {
        public CategoryMaterialGrommetMaterialRepository(Context.Context.Context context) : base(context)
        {
        }
    }
}
