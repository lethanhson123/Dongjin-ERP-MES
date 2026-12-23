namespace Repository.Implement
{
    public class HRMKhaoSatCauHoiRepository : BaseRepository<HRMKhaoSatCauHoi>
    , IHRMKhaoSatCauHoiRepository
    {
    private readonly Context.Context.Context _context;
    public HRMKhaoSatCauHoiRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

