namespace Repository.Implement
{
    public class EAMLookupCategoryRepository : BaseRepository<EAMLookupCategory>, IEAMLookupCategoryRepository
    {
        private readonly Context.Context.Context _context;
        public EAMLookupCategoryRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
