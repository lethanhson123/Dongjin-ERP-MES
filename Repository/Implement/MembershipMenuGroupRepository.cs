namespace Repository.Implement
{
    public class MembershipMenuGroupRepository : BaseRepository<MembershipMenuGroup>
    , IMembershipMenuGroupRepository
    {
        private readonly Context.Context.Context _context;
        public MembershipMenuGroupRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
