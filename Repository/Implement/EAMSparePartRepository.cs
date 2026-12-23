using Microsoft.EntityFrameworkCore;

namespace Repository.Implement
{
    public class EAMSparePartRepository : BaseRepository<EAMSparePart>, IEAMSparePartRepository
    {
        private readonly Context.Context.Context _context;
        public EAMSparePartRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }

        public async Task<int> DeductStockAsync(long sparePartId, int quantity)
        {
            return await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE EAMSparePart SET CurrentStock = COALESCE(CurrentStock, 0) - {quantity} WHERE ID = {sparePartId} AND COALESCE(CurrentStock, 0) >= {quantity}");
        }

        public async Task<int> AddStockAsync(long sparePartId, int quantity)
        {
            return await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE EAMSparePart SET CurrentStock = COALESCE(CurrentStock, 0) + {quantity} WHERE ID = {sparePartId}");
        }

        public async Task<int> AdjustStockAsync(long sparePartId, int quantity)
        {
            return await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE EAMSparePart SET CurrentStock = {quantity} WHERE ID = {sparePartId}");
        }

        public async Task<List<EAMSparePart>> GetByIdsAsync(IEnumerable<long> ids)
        {
            var idList = ids.ToList();
            if (!idList.Any()) return new List<EAMSparePart>();
            return await _context.EAMSparePart.Where(p => idList.Contains(p.ID)).ToListAsync();
        }
    }
}
