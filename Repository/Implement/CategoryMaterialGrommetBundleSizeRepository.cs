namespace Repository.Implement
{
    public class CategoryMaterialGrommetBundleSizeRepository
        : BaseRepository<CategoryMaterialGrommetBundleSize>, ICategoryMaterialGrommetBundleSizeRepository
    {
        public CategoryMaterialGrommetBundleSizeRepository(Context.Context.Context context) : base(context)
        {
        }
    }
}
