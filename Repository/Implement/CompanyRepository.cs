namespace Repository.Implement
{
    public class CompanyRepository : BaseRepository<Company>
    , ICompanyRepository
    {
    private readonly Context.Context.Context _context;
    public CompanyRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }

    public async Task<List<Company>> GetActiveCompaniesAsync(long? companyId = null)
    {
        var query = _context.Company
            .AsNoTracking()
            .Where(company => company.Active == true);

        if (companyId.HasValue)
            query = query.Where(company => company.CompanyID == companyId.Value);

        return await query.OrderBy(company => company.SortOrder).ToListAsync();
    }
    }
    }

