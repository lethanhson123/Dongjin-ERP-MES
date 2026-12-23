namespace Repository.Implement
{
    public class BOMCuttingListConvertJointTerminalRepository : BaseRepository<BOMCuttingListConvertJointTerminal>
    , IBOMCuttingListConvertJointTerminalRepository
    {
        private readonly Context.Context.Context _context;

        public BOMCuttingListConvertJointTerminalRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }

        public async Task<int> SaveImportRowsAsync(List<BOMCuttingListConvertJointTerminal> records, long? membershipID)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var existingRows = await _context.BOMCuttingListConvertJointTerminal.ToListAsync();
                foreach (var importedRow in records)
                {
                    var existingRow = existingRows.FirstOrDefault(o => string.Equals(o.Code, importedRow.Code, StringComparison.OrdinalIgnoreCase));
                    if (existingRow != null)
                    {
                        if (!string.IsNullOrWhiteSpace(importedRow.Description))
                        {
                            existingRow.Description = importedRow.Description;
                            existingRow.UpdateDate = DateTime.Now;
                            existingRow.UpdateUserID = membershipID;
                        }
                    }
                    else
                    {
                        importedRow.CreateDate = DateTime.Now;
                        importedRow.UpdateDate = DateTime.Now;
                        importedRow.CreateUserID = membershipID;
                        importedRow.UpdateUserID = membershipID;
                        importedRow.Active = true;
                        importedRow.SortOrder = existingRows.Count + 1;
                        _context.BOMCuttingListConvertJointTerminal.Add(importedRow);
                        existingRows.Add(importedRow);
                    }
                }

                int result = await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return result;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
