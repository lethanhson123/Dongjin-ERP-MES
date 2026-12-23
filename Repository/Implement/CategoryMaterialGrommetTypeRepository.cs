namespace Repository.Implement
{
    public class CategoryMaterialGrommetTypeRepository
        : BaseRepository<CategoryMaterialGrommetType>, ICategoryMaterialGrommetTypeRepository
    {
        public CategoryMaterialGrommetTypeRepository(Context.Context.Context context) : base(context)
        {
        }
    }
}
