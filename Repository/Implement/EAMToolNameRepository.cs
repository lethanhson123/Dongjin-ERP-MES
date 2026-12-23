using Microsoft.EntityFrameworkCore;

namespace Repository.Implement
{
    public class EAMToolNameRepository : BaseRepository<EAMToolName>, IEAMToolNameRepository
    {
        private readonly Context.Context.Context _context;

        public EAMToolNameRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }

        public async Task<List<EAMToolName>> GetByToolIDsAsync(IEnumerable<long> toolIDs)
        {
            var idList = toolIDs?.Where(x => x > 0).Distinct().ToList() ?? new List<long>();
            if (idList.Count == 0) return new List<EAMToolName>();

            return await _context.EAMToolName.AsNoTracking()
                .Where(x => x.Active == true && x.ToolID.HasValue && idList.Contains(x.ToolID.Value))
                .OrderBy(x => x.SortOrder).ThenBy(x => x.ID)
                .ToListAsync();
        }

        public async Task ResetPrimaryAsync(long toolID, string nameType, long exceptID)
        {
            var rows = await _context.EAMToolName
                .Where(x => x.Active == true
                         && x.ToolID == toolID
                         && x.NameType == nameType
                         && x.ID != exceptID
                         && x.IsPrimary == true)
                .ToListAsync();
            if (rows.Count == 0) return;

            foreach (var row in rows) row.IsPrimary = false;
            await _context.SaveChangesAsync();
        }
    }
}
