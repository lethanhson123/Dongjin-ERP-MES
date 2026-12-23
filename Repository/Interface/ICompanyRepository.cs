namespace Repository.Interface
{
    public interface ICompanyRepository : IBaseRepository<Company>
    {
        Task<List<Company>> GetActiveCompaniesAsync(long? companyId = null);
    }
    }

