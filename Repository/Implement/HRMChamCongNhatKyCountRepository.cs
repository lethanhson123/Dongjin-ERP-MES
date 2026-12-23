namespace Repository.Implement
{
    public class HRMChamCongNhatKyCountRepository : BaseRepository<HRMChamCongNhatKyCount>
    , IHRMChamCongNhatKyCountRepository
    {
    private readonly Context.Context.Context _context;
    public HRMChamCongNhatKyCountRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

