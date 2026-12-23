namespace Service.Implement
{
    public class MaterialConvertQuantityBarcodeService : BaseService<MaterialConvertQuantityBarcode, IMaterialConvertQuantityBarcodeRepository>
    , IMaterialConvertQuantityBarcodeService
    {
        private readonly IMaterialConvertQuantityBarcodeRepository _MaterialConvertQuantityBarcodeRepository;
        private readonly IMaterialRepository _MaterialRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        public MaterialConvertQuantityBarcodeService(IMaterialConvertQuantityBarcodeRepository MaterialConvertQuantityBarcodeRepository
            , IMaterialRepository materialRepository
            , IWebHostEnvironment webHostEnvironment

            ) : base(MaterialConvertQuantityBarcodeRepository)
        {
            _MaterialConvertQuantityBarcodeRepository = MaterialConvertQuantityBarcodeRepository;
            _MaterialRepository = materialRepository;
            _WebHostEnvironment = webHostEnvironment;
        }        
    }
}

