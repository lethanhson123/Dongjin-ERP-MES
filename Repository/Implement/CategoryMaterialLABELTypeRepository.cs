namespace Repository.Implement
{
    public class CategoryMaterialLABELTypeRepository
        : BaseRepository<CategoryMaterialLABELType>, ICategoryMaterialLABELTypeRepository
    {
        public CategoryMaterialLABELTypeRepository(Context.Context.Context context) : base(context)
        {
        }
    }
}
