namespace Repository.Implement
{
    public class HRMChamCongNhaAnRepository : BaseRepository<HRMChamCongNhaAn>
    , IHRMChamCongNhaAnRepository
    {
        private readonly Context.Context.Context _context;
        public HRMChamCongNhaAnRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }

        public async Task<(List<HRMChamCongNhaAn> Items, int TotalCount)> GetByMembershipIDPagedAsync(long membershipID, int pageIndex, int pageSize)
        {
            var Query = _context.Set<HRMChamCongNhaAn>()
                .AsNoTracking()
                .Where(o => o.ParentID == membershipID);
            var TotalCount = await Query.CountAsync();
            var Items = await Query
                .OrderByDescending(o => o.Date)
                .ThenByDescending(o => o.ID)
                .Skip(pageIndex * pageSize)
                .Take(pageSize)
                .ToListAsync();
            return (Items, TotalCount);
        }
    }
}

