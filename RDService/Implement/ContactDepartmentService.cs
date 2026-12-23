namespace RDService.Implement
{
    public class ContactDepartmentService : BaseService<ContactDepartment, IContactDepartmentRepository>
    , IContactDepartmentService
    {
        private readonly IContactDepartmentRepository _ContactDepartmentRepository;
        public ContactDepartmentService(IContactDepartmentRepository ContactDepartmentRepository) : base(ContactDepartmentRepository)
        {
            _ContactDepartmentRepository = ContactDepartmentRepository;
        }

        public Task<List<ContactDepartment>> GetActiveTreeNodesAsync(CancellationToken cancellationToken = default)
        {
            return _ContactDepartmentRepository.GetActiveTreeNodesAsync(cancellationToken);
        }
    }
}
