namespace Repository.Implement
{
    public class EAMLookupItemRepository : BaseRepository<EAMLookupItem>, IEAMLookupItemRepository
    {
        private readonly Context.Context.Context _context;
        public EAMLookupItemRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
