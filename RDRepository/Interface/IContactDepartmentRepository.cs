namespace RDRepository.Interface
{
    public interface IContactDepartmentRepository : IBaseRepository<ContactDepartment>
    {
        Task<List<ContactDepartment>> GetActiveTreeNodesAsync(CancellationToken cancellationToken = default);
    }
}
