namespace Repository.Implement
{
    public class MembershipHopDongRepository : BaseRepository<MembershipHopDong>
    , IMembershipHopDongRepository
    {
        private readonly Context.Context.Context _context;
        public MembershipHopDongRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}

