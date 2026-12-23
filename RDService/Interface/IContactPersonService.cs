namespace RDService.Interface
{
    public interface IContactPersonService : IBaseService<ContactPerson>
    {
        Task<List<string>> GetEmployeeCodesByDepartmentCodeAsync(string deptCode);
        Task<Dictionary<string, string>> GetEmployeeNamesByCodesAsync(List<string> codes);
        Task<List<ContactPerson>> GetAllActiveToListAsync();
        Task<List<ContactPerson>> GetInactiveByEmployeeCodesAsync(IEnumerable<string> employeeCodes);
        Task<List<ContactPerson>> GetByEmployeeCodesAsync(IEnumerable<string> employeeCodes);
        Task<List<ContactDepartment>> GetDepartmentsToListAsync();
        Task<Dictionary<int, string>> GetDepartmentMapAsync();
        Task<Dictionary<int, (string NameVn, string NameEn, string NameKr)>> GetDepartmentMapMultiLangAsync();
        Task SoftDeleteAsync(long id);
    }
}
