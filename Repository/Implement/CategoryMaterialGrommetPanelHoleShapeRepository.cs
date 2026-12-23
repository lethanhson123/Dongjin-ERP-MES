namespace Repository.Implement
{
    public class CategoryMaterialGrommetPanelHoleShapeRepository
        : BaseRepository<CategoryMaterialGrommetPanelHoleShape>, ICategoryMaterialGrommetPanelHoleShapeRepository
    {
        public CategoryMaterialGrommetPanelHoleShapeRepository(Context.Context.Context context) : base(context)
        {
        }
    }
}
