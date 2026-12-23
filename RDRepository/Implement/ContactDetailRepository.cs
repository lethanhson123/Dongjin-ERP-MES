namespace RDRepository.Implement
{
    public class ContactDetailRepository : BaseRepository<ContactDetail>
    , IContactDetailRepository
    {
        private readonly RDContext.Context.Context _context;
        public ContactDetailRepository(RDContext.Context.Context context) : base(context)
        {
            _context = context;
        }
    }
}
