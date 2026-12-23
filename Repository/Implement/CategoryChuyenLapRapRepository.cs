namespace Repository.Implement
{
    public class CategoryChuyenLapRapRepository : BaseRepository<CategoryChuyenLapRap>
    , ICategoryChuyenLapRapRepository
    {
        private readonly Context.Context.Context _context;
        public CategoryChuyenLapRapRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}

