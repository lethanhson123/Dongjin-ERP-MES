namespace Repository.Implement
{
    public class CategoryHRMCaLamViecRepository : BaseRepository<CategoryHRMCaLamViec>
    , ICategoryHRMCaLamViecRepository
    {
        private readonly Context.Context.Context _context;
        public CategoryHRMCaLamViecRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}

