namespace Repository.Implement

{
    public class EAMLicenseDetailRepository : BaseRepository<EAMLicenseDetail>, IEAMLicenseDetailRepository
    {
        private readonly Context.Context.Context _context;
        public EAMLicenseDetailRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
