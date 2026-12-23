namespace Repository.Implement
{
    public class MembershipMenuGroupDetailRepository : BaseRepository<MembershipMenuGroupDetail>
    , IMembershipMenuGroupDetailRepository
    {
        private readonly Context.Context.Context _context;
        public MembershipMenuGroupDetailRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
