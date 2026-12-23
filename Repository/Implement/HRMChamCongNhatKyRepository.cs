namespace Repository.Implement
{
    public class HRMChamCongNhatKyRepository : BaseRepository<HRMChamCongNhatKy>
    , IHRMChamCongNhatKyRepository
    {
    private readonly Context.Context.Context _context;
    public HRMChamCongNhatKyRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

