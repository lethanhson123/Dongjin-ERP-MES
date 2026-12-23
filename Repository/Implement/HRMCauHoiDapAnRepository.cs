namespace Repository.Implement
{
    public class HRMCauHoiDapAnRepository : BaseRepository<HRMCauHoiDapAn>
    , IHRMCauHoiDapAnRepository
    {
    private readonly Context.Context.Context _context;
    public HRMCauHoiDapAnRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

