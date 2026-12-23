namespace Repository.Implement
{
    public class HRMKhaoSatPhanHoiRepository : BaseRepository<HRMKhaoSatPhanHoi>
    , IHRMKhaoSatPhanHoiRepository
    {
    private readonly Context.Context.Context _context;
    public HRMKhaoSatPhanHoiRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

