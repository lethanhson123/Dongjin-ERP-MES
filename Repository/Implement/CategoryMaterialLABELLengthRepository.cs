namespace Repository.Implement
{
    public class CategoryMaterialLABELLengthRepository
        : BaseRepository<CategoryMaterialLABELLength>, ICategoryMaterialLABELLengthRepository
    {
        public CategoryMaterialLABELLengthRepository(Context.Context.Context context) : base(context)
        {
        }
    }
}
