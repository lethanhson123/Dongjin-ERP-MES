namespace Repository.Implement
{
    public class HRMNhanSuKeHoachCaLamViecDetailRepository : BaseRepository<HRMNhanSuKeHoachCaLamViecDetail>
    , IHRMNhanSuKeHoachCaLamViecDetailRepository
    {
    private readonly Context.Context.Context _context;
    public HRMNhanSuKeHoachCaLamViecDetailRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

