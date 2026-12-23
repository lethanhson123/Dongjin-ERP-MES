namespace Repository.Implement
{
    public class HRMCauHoiRepository : BaseRepository<HRMCauHoi>
    , IHRMCauHoiRepository
    {
    private readonly Context.Context.Context _context;
    public HRMCauHoiRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

