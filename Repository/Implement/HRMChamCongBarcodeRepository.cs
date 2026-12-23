namespace Repository.Implement
{
    public class HRMChamCongBarcodeRepository : BaseRepository<HRMChamCongBarcode>
    , IHRMChamCongBarcodeRepository
    {
    private readonly Context.Context.Context _context;
    public HRMChamCongBarcodeRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

