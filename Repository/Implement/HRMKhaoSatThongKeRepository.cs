namespace Repository.Implement
{
    public class HRMKhaoSatThongKeRepository : BaseRepository<HRMKhaoSatThongKe>
    , IHRMKhaoSatThongKeRepository
    {
    private readonly Context.Context.Context _context;
    public HRMKhaoSatThongKeRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

