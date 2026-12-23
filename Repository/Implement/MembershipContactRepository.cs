namespace Repository.Implement
{
    public class MembershipContactRepository : BaseRepository<MembershipContact>
    , IMembershipContactRepository
    {
        private readonly Context.Context.Context _context;
        public MembershipContactRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
