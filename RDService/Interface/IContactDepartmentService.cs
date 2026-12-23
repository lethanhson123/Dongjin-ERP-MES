namespace RDService.Interface
{
    public interface IContactDepartmentService : IBaseService<ContactDepartment>
    {
        Task<List<ContactDepartment>> GetActiveTreeNodesAsync(CancellationToken cancellationToken = default);
    }
}
