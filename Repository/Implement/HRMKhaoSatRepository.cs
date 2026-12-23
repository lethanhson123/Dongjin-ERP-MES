namespace Repository.Implement
{
    public class HRMKhaoSatRepository : BaseRepository<HRMKhaoSat>
    , IHRMKhaoSatRepository
    {
    private readonly Context.Context.Context _context;
    public HRMKhaoSatRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

