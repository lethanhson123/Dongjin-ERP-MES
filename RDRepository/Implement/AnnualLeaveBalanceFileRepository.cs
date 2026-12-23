namespace RDRepository.Implement
{
    public class AnnualLeaveBalanceFileRepository : IAnnualLeaveBalanceFileRepository
    {
        private readonly RDContext.Context.Context _context;

        public AnnualLeaveBalanceFileRepository(RDContext.Context.Context context)
        {
            _context = context;
        }

        public async Task AddAsync(AnnualLeaveBalanceFile file)
        {
            _context.AnnualLeaveBalanceFile.Add(file);
            await _context.SaveChangesAsync();
        }
    }
}
