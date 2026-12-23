namespace Repository.Implement
{
    public class HRMPhanHoiRepository : BaseRepository<HRMPhanHoi>
    , IHRMPhanHoiRepository
    {
    private readonly Context.Context.Context _context;
    public HRMPhanHoiRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

