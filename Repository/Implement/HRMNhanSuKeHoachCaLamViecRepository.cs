namespace Repository.Implement
{
    public class HRMNhanSuKeHoachCaLamViecRepository : BaseRepository<HRMNhanSuKeHoachCaLamViec>
    , IHRMNhanSuKeHoachCaLamViecRepository
    {
    private readonly Context.Context.Context _context;
    public HRMNhanSuKeHoachCaLamViecRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

