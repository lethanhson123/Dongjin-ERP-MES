namespace Repository.Implement
{
    public class WarehouseInputDetailBarcodeQCErrorFileRepository : BaseRepository<WarehouseInputDetailBarcodeQCErrorFile>
    , IWarehouseInputDetailBarcodeQCErrorFileRepository
    {
    private readonly Context.Context.Context _context;
    public WarehouseInputDetailBarcodeQCErrorFileRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

