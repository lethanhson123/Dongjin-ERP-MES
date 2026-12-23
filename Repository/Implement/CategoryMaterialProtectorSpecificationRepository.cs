namespace Repository.Implement
{
    public class CategoryMaterialProtectorSpecificationRepository
        : BaseRepository<CategoryMaterialProtectorSpecification>, ICategoryMaterialProtectorSpecificationRepository
    {
        public CategoryMaterialProtectorSpecificationRepository(Context.Context.Context context) : base(context)
        {
        }
    }
}
