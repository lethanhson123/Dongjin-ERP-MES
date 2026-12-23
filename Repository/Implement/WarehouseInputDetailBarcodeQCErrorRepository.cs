namespace Repository.Implement
{
    public class WarehouseInputDetailBarcodeQCErrorRepository : BaseRepository<WarehouseInputDetailBarcodeQCError>
    , IWarehouseInputDetailBarcodeQCErrorRepository
    {
    private readonly Context.Context.Context _context;
    public WarehouseInputDetailBarcodeQCErrorRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

