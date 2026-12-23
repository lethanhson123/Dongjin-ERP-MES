namespace Repository.Interface
{
    public interface IEAMSparePartRepository : IBaseRepository<EAMSparePart>
    {
        /// <summary>Atomically deducts stock. Returns rows affected (0 = insufficient stock).</summary>
        Task<int> DeductStockAsync(long sparePartId, int quantity);

        /// <summary>Atomically adds stock.</summary>
        Task<int> AddStockAsync(long sparePartId, int quantity);

        /// <summary>Sets stock to an absolute value.</summary>
        Task<int> AdjustStockAsync(long sparePartId, int quantity);

        /// <summary>Returns spare parts matching the given IDs.</summary>
        Task<List<EAMSparePart>> GetByIdsAsync(IEnumerable<long> ids);
    }
}
