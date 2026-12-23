namespace Repository.Implement
{
    public class MaterialConvertQuantityBarcodeRepository : BaseRepository<MaterialConvertQuantityBarcode>
    , IMaterialConvertQuantityBarcodeRepository
    {
    private readonly Context.Context.Context _context;
    public MaterialConvertQuantityBarcodeRepository(Context.Context.Context context) : base(context)
    {
    _context = context;
    }
    }
    }

