namespace Service.Implement
{
    public class WarehouseInputDetailBarcodeQCErrorFileService : BaseService<WarehouseInputDetailBarcodeQCErrorFile, IWarehouseInputDetailBarcodeQCErrorFileRepository>
    , IWarehouseInputDetailBarcodeQCErrorFileService
    {
        private readonly IWarehouseInputDetailBarcodeQCErrorFileRepository _WarehouseInputDetailBarcodeQCErrorFileRepository;
        
        public WarehouseInputDetailBarcodeQCErrorFileService(IWarehouseInputDetailBarcodeQCErrorFileRepository WarehouseInputDetailBarcodeQCErrorFileRepository) : base(WarehouseInputDetailBarcodeQCErrorFileRepository)
        {
            _WarehouseInputDetailBarcodeQCErrorFileRepository = WarehouseInputDetailBarcodeQCErrorFileRepository;           
        }
        public virtual async Task<BaseResult<WarehouseInputDetailBarcodeQCErrorFile>> GetByWarehouseInputDetailBarcodeIDToListAsync(BaseParameter<WarehouseInputDetailBarcodeQCErrorFile> BaseParameter)
        {
            var result = new BaseResult<WarehouseInputDetailBarcodeQCErrorFile>();
            if (BaseParameter.ID > 0)
            {
                result.List = await GetByCondition(o => o.WarehouseInputDetailBarcodeID == BaseParameter.ID).OrderBy(o => o.SortOrder).ToListAsync();                
            }
            return result;
        }      
    }
}

