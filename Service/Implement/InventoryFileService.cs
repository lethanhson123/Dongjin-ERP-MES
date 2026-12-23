namespace Service.Implement
{
    public class InventoryFileService : BaseService<InventoryFile, IInventoryFileRepository>
    , IInventoryFileService
    {
        private readonly IInventoryFileRepository _InventoryFileRepository;
        public InventoryFileService(IInventoryFileRepository InventoryFileRepository) : base(InventoryFileRepository)
        {
            _InventoryFileRepository = InventoryFileRepository;
        }
    }
}

