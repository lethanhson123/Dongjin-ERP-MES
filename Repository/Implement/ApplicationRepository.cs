namespace Repository.Implement
{
    public class ApplicationRepository : BaseRepository<Application>
    , IApplicationRepository
    {
        private readonly Context.Context.Context _context;
        public ApplicationRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}

