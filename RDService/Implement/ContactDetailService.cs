namespace RDService.Implement
{
    public class ContactDetailService : BaseService<ContactDetail, IContactDetailRepository>
    , IContactDetailService
    {
        private readonly IContactDetailRepository _ContactDetailRepository;
        public ContactDetailService(IContactDetailRepository ContactDetailRepository) : base(ContactDetailRepository)
        {
            _ContactDetailRepository = ContactDetailRepository;
        }
    }
}
