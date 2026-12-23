using Microsoft.EntityFrameworkCore;

namespace Repository.Implement
{
    public class EAMToolRepository : BaseRepository<EAMTool>, IEAMToolRepository
    {
        private readonly Context.Context.Context _context;

        public EAMToolRepository(Context.Context.Context context) : base(context)
        {
            _context = context;
        }

        public async Task<List<EAMTool>> GetBySourceKeysAsync(IEnumerable<(int? ToolIdx, int? ToolMasterIdx)> keys)
        {
            var keyList = keys.ToList();
            if (!keyList.Any()) return new List<EAMTool>();

            var toolIdxs = keyList.Where(k => k.ToolIdx.HasValue).Select(k => k.ToolIdx!.Value).Distinct().ToList();
            var masterIdxs = keyList.Where(k => k.ToolMasterIdx.HasValue).Select(k => k.ToolMasterIdx!.Value).Distinct().ToList();

            return await _context.EAMTool
                .Where(t => (t.SourceToolIdx.HasValue && toolIdxs.Contains(t.SourceToolIdx.Value))
                         || (t.SourceToolMasterIdx.HasValue && masterIdxs.Contains(t.SourceToolMasterIdx.Value)))
                .ToListAsync();
        }

        public async Task<(int Inserted, int Updated)> UpdateExistingFromMesAsync(List<EAMTool> tools)
        {
            int updated = 0;
            if (tools == null || tools.Count == 0) return (0, 0);

            var existingTools = await _context.EAMTool
                .Where(t => t.Active == true && string.IsNullOrWhiteSpace(t.Seq))
                .ToListAsync();

            static string Key(string? value) => (value ?? string.Empty).Trim().ToUpperInvariant();
            var byApplicator = existingTools
                .Where(t => !string.IsNullOrWhiteSpace(t.Applicator))
                .GroupBy(t => (Company: t.CompanyID, Applicator: Key(t.Applicator)))
                .ToDictionary(g => g.Key, g => g.First());

            foreach (var mes in tools)
            {
                if (!string.IsNullOrWhiteSpace(mes.Seq)) continue;
                var key = (Company: mes.CompanyID, Applicator: Key(mes.Applicator));
                if (string.IsNullOrWhiteSpace(key.Applicator) || !byApplicator.TryGetValue(key, out var current))
                    continue;

                current.SourceToolIdx = mes.SourceToolIdx ?? current.SourceToolIdx;
                current.Applicator = mes.Applicator?.Trim() ?? current.Applicator;
                current.SppNo = mes.SppNo ?? current.SppNo;
                current.Type = mes.Type ?? current.Type;
                current.Gauge = mes.Gauge ?? current.Gauge;
                current.Supplier = mes.Supplier ?? current.Supplier;
                current.Status = mes.Status ?? current.Status;
                current.WkCnt = mes.WkCnt;
                current.MaxCnt = mes.MaxCnt;
                current.TotWkCnt = mes.TotWkCnt;
                current.CoplNor = mes.CoplNor ?? current.CoplNor;
                current.AnvilNor = mes.AnvilNor ?? current.AnvilNor;
                current.CombCode = mes.CombCode ?? current.CombCode;
                current.LastSyncDate = mes.LastSyncDate ?? DateTime.Now;
                current.UpdateDate = DateTime.Now;
                updated++;
            }

            await _context.SaveChangesAsync();
            return (0, updated);
        }

        public async Task<(int Inserted, int Updated)> UpsertFromMesAsync(List<EAMTool> tools)
        {
            int inserted = 0, updated = 0;
            if (tools == null || tools.Count == 0) return (0, 0);

            var existingTools = await _context.EAMTool
                .Where(t => t.Active == true)
                .ToListAsync();

            static string Key(string? value) => (value ?? string.Empty).Trim().ToUpperInvariant();
            static bool IsCommon(EAMTool tool) => string.IsNullOrWhiteSpace(tool.Seq);

            foreach (var mes in tools)
            {
                var mesApp = Key(mes.Applicator);
                if (string.IsNullOrWhiteSpace(mesApp)) continue;

                // A blank SEQ is the Applicator master. It may only match another blank SEQ.
                // A populated SEQ is a separate Tool variant and may never consume the master row.
                var mesIsCommon = IsCommon(mes);
                var mesSeq = Key(mes.Seq);
                var candidates = existingTools.Where(current =>
                    Key(current.Applicator) == mesApp
                    && IsCommon(current) == mesIsCommon
                    && (mesIsCommon || Key(current.Seq) == mesSeq));

                var hasSourceKey = mes.SourceToolIdx.HasValue || mes.SourceToolMasterIdx.HasValue;
                EAMTool? current = null;
                if (hasSourceKey)
                {
                    current = candidates.FirstOrDefault(x =>
                        (!mes.SourceToolIdx.HasValue || x.SourceToolIdx == mes.SourceToolIdx)
                        && (!mes.SourceToolMasterIdx.HasValue || x.SourceToolMasterIdx == mes.SourceToolMasterIdx));
                }
                if (current == null && !hasSourceKey)
                {
                    current = candidates.FirstOrDefault(x => x.ID > 0);
                }

                if (current == null)
                {
                    current = mes;
                    current.ID = 0;
                    current.Active = true;
                    current.CreateDate ??= DateTime.Now;
                    current.CreateUserName ??= "MES_SYNC";
                    existingTools.Add(current);
                    _context.EAMTool.Add(current);
                    inserted++;
                }
                else
                {
                    // MES owns technical/source fields; preserve EAM intake fields and the blank SEQ identity.
                    current.SourceToolIdx = mes.SourceToolIdx ?? current.SourceToolIdx;
                    current.SourceToolMasterIdx = mes.SourceToolMasterIdx ?? current.SourceToolMasterIdx;
                    current.SourceSeq = mes.Seq ?? current.SourceSeq;
                    current.Applicator = mes.Applicator ?? current.Applicator;
                    if (!IsCommon(current)) current.Seq = mes.Seq ?? current.Seq;
                    current.SppNo = mes.SppNo ?? current.SppNo;
                    current.Type = mes.Type ?? current.Type;
                    current.Gauge = mes.Gauge ?? current.Gauge;
                    current.Supplier = mes.Supplier ?? current.Supplier;
                    current.Status = mes.Status ?? current.Status;
                    current.WkCnt = mes.WkCnt;
                    current.MaxCnt = mes.MaxCnt;
                    current.TotWkCnt = mes.TotWkCnt;
                    current.CoplNor = mes.CoplNor ?? current.CoplNor;
                    current.AnvilNor = mes.AnvilNor ?? current.AnvilNor;
                    current.CombCode = mes.CombCode ?? current.CombCode;
                    current.Description = mes.Description ?? current.Description;
                    current.LastSyncDate = mes.LastSyncDate ?? DateTime.Now;
                    current.UpdateDate = DateTime.Now;
                    current.Active = true;
                    _context.EAMTool.Update(current);
                    updated++;
                }
            }

            await _context.SaveChangesAsync();
            return (inserted, updated);
        }
    }
}
