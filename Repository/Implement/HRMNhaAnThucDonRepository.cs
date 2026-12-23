namespace Repository.Implement
{
    public class HRMNhaAnThucDonRepository : BaseRepository<HRMNhaAnThucDon>
    , IHRMNhaAnThucDonRepository
    {
    private readonly Context.Context.Context _context;
    public HRMNhaAnThucDonRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

