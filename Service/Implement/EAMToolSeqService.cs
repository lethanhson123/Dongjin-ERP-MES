using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Repository.Implement;
using Repository.Interface;

namespace Service.Implement
{
    public class EAMToolSeqService : BaseService<EAMToolSeq, IEAMToolSeqRepository>, IEAMToolSeqService
    {
        private readonly IEAMToolSeqRepository _repository;
        private readonly Context.Context.Context _context;
        private readonly IEAMToolRepository _toolRepository;

        public EAMToolSeqService(IEAMToolSeqRepository repository, Context.Context.Context context, IEAMToolRepository? toolRepository = null) : base(repository)
        {
            _repository = repository;
            _context = context;
            _toolRepository = toolRepository ?? new EAMToolRepository(context);
        }

        public async Task<BaseResult<EAMToolSeq>> GetFilteredToListAsync(BaseParameter<EAMToolSeq> parameter)
        {
            var result = new BaseResult<EAMToolSeq>();
            var filter = new EAMToolSeqFilter();
            if (!string.IsNullOrWhiteSpace(parameter?.SearchStringFilter))
            {
                try
                {
                    filter = System.Text.Json.JsonSerializer.Deserialize<EAMToolSeqFilter>(parameter.SearchStringFilter,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? filter;
                }
                catch { }
            }

            var companyId = parameter?.CompanyID;
            var active = filter.Active ?? true;
            var query = _repository.GetByCondition(x => x.Active == active &&
                (!companyId.HasValue || companyId <= 0 || x.CompanyID == null || x.CompanyID == companyId));

            if (!string.IsNullOrWhiteSpace(filter.Applicator))
            {
                var s = filter.Applicator.Trim();
                query = query.Where(x => x.Applicator != null && x.Applicator.Contains(s));
            }
            if (!string.IsNullOrWhiteSpace(filter.Seq))
            {
                var s = filter.Seq.Trim();
                query = query.Where(x => x.Seq != null && x.Seq.Contains(s));
            }
            result.List = await query.OrderBy(x => x.Applicator).ThenBy(x => x.Seq).ToListAsync();
            result.StatusCode = 200;
            return result;
        }

        public override async Task<BaseResult<EAMToolSeq>> SaveAsync(BaseParameter<EAMToolSeq> parameter)
        {
            var result = new BaseResult<EAMToolSeq>();
            if (parameter?.BaseModel == null)
                return Error(400, "Invalid request: BaseParameter or BaseModel is null.");

            var model = parameter.BaseModel;
            model.Applicator = model.Applicator?.Trim();
            model.Seq = model.Seq?.Trim();
            if (string.IsNullOrWhiteSpace(model.Applicator)) return Error(400, "Applicator is required.");
            if (string.IsNullOrWhiteSpace(model.Seq)) return Error(400, "Seq is required.");
            if (model.SourceToolIdx.HasValue && model.ToolID.HasValue && model.SourceToolIdx == model.ToolID)
                return Error(400, "Child MES Tool identity must remain separate from the parent EAM Tool ID.");
            if (model.ToolID.HasValue && !await _context.EAMTool.AnyAsync(x => x.ID == model.ToolID && x.Active == true))
                return Error(409, "Parent EAM Tool link is invalid.");
            if (model.SourceToolIdx.HasValue)
            {
                var childTool = await _toolRepository.GetByCondition(x => x.Active == true && x.SourceToolIdx == model.SourceToolIdx).FirstOrDefaultAsync();
                var isParentTool = childTool != null && childTool.ID == model.ToolID;
                if (childTool != null && !isParentTool && string.Equals(childTool.Applicator?.Trim(), model.Applicator, StringComparison.OrdinalIgnoreCase))
                    return Error(409, "Applicator collision: child Applicator is already owned by an EAM Tool master.");
            }
            if (model.Applicator.Length > 100) return Error(400, "Applicator is too long (max 100).");
            if (model.Seq.Length > 50) return Error(400, "Seq is too long (max 50).");

            var companyId = model.CompanyID ?? parameter.CompanyID ?? GlobalHelper.CompanyID;
            model.CompanyID = companyId;
            var app = model.Applicator.ToUpper();
            var seq = model.Seq.ToUpper();
            var duplicate = await _context.EAMToolSeq.AnyAsync(x => x.Active == true && x.ID != model.ID &&
                (x.CompanyID == null || x.CompanyID == companyId) &&
                x.Applicator != null && x.Seq != null && x.Applicator.Trim().ToUpper() == app && x.Seq.Trim().ToUpper() == seq);
            if (duplicate) return Error(409, "Applicator and Seq already exist.");

            var used = model.ID > 0 && await IsUsedByActiveToolAsync(model.ID);
            if (used)
            {
                var old = await _context.EAMToolSeq.AsNoTracking().FirstOrDefaultAsync(x => x.ID == model.ID);
                if (old != null && (!string.Equals(old.Applicator?.Trim(), model.Applicator, StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals(old.Seq?.Trim(), model.Seq, StringComparison.OrdinalIgnoreCase)))
                    return Error(409, "Applicator and Seq cannot be changed because this SEQ is in use.");
            }

            model.Active ??= true;
            model.Name = model.Name?.Trim();
            model.Description = model.Description?.Trim();
            model.Note = model.Note?.Trim();
            result = await base.SaveAsync(parameter);
            result.StatusCode = 200;
            return result;
        }

        public async Task<BaseResult<EAMToolSeq>> DeleteFromMesAsync(long id, long? companyId)
        {
            var result = new BaseResult<EAMToolSeq>();
            var row = await _context.EAMToolSeq.FirstOrDefaultAsync(x => x.ID == id && x.Active == true &&
                (!companyId.HasValue || companyId <= 0 || x.CompanyID == null || x.CompanyID == companyId));
            if (row == null) return Error(404, "SEQ not found.");
            var companyRow = row.CompanyID ?? companyId ?? GlobalHelper.CompanyID;
            var mesCompanyId = companyRow.GetValueOrDefault(16);
            if (!row.SourceToolMasterIdx.HasValue || row.SourceToolMasterIdx.Value <= 0)
                return Error(409, "SEQ MES source identity is incomplete; physical MES deletion is unavailable.");
            int? mesToolIdx = row.SourceToolIdx;
            if (!mesToolIdx.HasValue && row.ToolID.HasValue)
            {
                // Legacy rows have no child master identity; retain their historical parent-shared mapping.
                var parentTool = await _context.EAMTool.FirstOrDefaultAsync(x => x.ID == row.ToolID.Value && x.Active == true);
                mesToolIdx = parentTool?.SourceToolIdx;
            }
            if (!mesToolIdx.HasValue || mesToolIdx.Value <= 0)
                return Error(409, "SEQ has no valid MES Tool source identity; physical MES deletion is unavailable.");

            try
            {
                var mesConn = GlobalHelper.MESConectionStringByCompanyID(mesCompanyId);
                const string verifySql = @"SELECT COUNT(*) FROM ttoolmaster2 m2
INNER JOIN TTOOLMASTER m ON m.TOOL_IDX = m2.TOOL_IDX
WHERE m2.TOOLMASTER_IDX = @MASTER_IDX AND m2.TOOL_IDX = @TOOL_IDX";
                var matches = await MySQLHelperV2.ExecuteScalarOrDefaultAsync<int>(mesConn, verifySql, 0,
                    new MySqlParameter("@MASTER_IDX", row.SourceToolMasterIdx.Value),
                    new MySqlParameter("@TOOL_IDX", mesToolIdx.Value));
                if (matches != 1) return Error(409, $"SEQ was not deleted: MES identity is stale or ambiguous (SEQ {row.SourceToolMasterIdx}, MES Tool {mesToolIdx}).");

                const string deleteSql = @"DELETE m2 FROM ttoolmaster2 m2
WHERE m2.TOOLMASTER_IDX = @MASTER_IDX AND m2.TOOL_IDX = @TOOL_IDX
AND NOT EXISTS (SELECT 1 FROM TTOOLHISTORY h WHERE h.TOOL_IDX = m2.TOOLMASTER_IDX)";
                var deleted = await MySQLHelperV2.ExecuteNonQueryAsync(mesConn, deleteSql,
                    new MySqlParameter("@MASTER_IDX", row.SourceToolMasterIdx.Value),
                    new MySqlParameter("@TOOL_IDX", mesToolIdx.Value));
                if (deleted != 1) return Error(409, $"SEQ was not deleted: MES history exists or the MES identity is stale (SEQ {row.SourceToolMasterIdx}, MES Tool {mesToolIdx}).");

                _context.EAMToolSeq.Remove(row);
                var eamDeleted = await _context.SaveChangesAsync();
                if (eamDeleted != 1)
                    return Error(500, "MES SEQ was deleted, but the EAM row could not be removed; reconcile the EAM row before retrying.");
                result.StatusCode = 200;
                result.BaseModel = row;
                result.Count = 1;
                return result;
            }
            catch (Exception ex)
            {
                return Error(500, $"MES SEQ deletion failed: {ex.Message}");
            }
        }

        public async Task<BaseResult<EAMToolSeq>> DeleteSoftAsync(long id, long? companyId)
        {
            var result = new BaseResult<EAMToolSeq>();
            var model = await _context.EAMToolSeq.FirstOrDefaultAsync(x => x.ID == id && x.Active == true &&
                (!companyId.HasValue || companyId <= 0 || x.CompanyID == null || x.CompanyID == companyId));
            if (model == null) return Error(404, "SEQ not found.");
            model.Active = false;
            model.UpdateDate = DateTime.Now;
            await _context.SaveChangesAsync();
            result.StatusCode = 200;
            result.BaseModel = model;
            result.Count = 1;
            return result;
        }

        public async Task<(int Inserted, int Updated)> UpsertFromMesAsync(List<EAMToolSeq> sequences)
        {
            var inserted = 0;
            var updated = 0;
            if (sequences == null || sequences.Count == 0) return (0, 0);

            var existing = await _context.EAMToolSeq.Where(x => x.Active == true).ToListAsync();
            static string Key(string? value) => (value ?? string.Empty).Trim().ToUpperInvariant();

            foreach (var incoming in sequences)
            {
                var app = Key(incoming.Applicator);
                var seq = Key(incoming.Seq);
                if (string.IsNullOrWhiteSpace(app) || string.IsNullOrWhiteSpace(seq)) continue;

                var current = incoming.SourceToolMasterIdx.HasValue
                    ? existing.FirstOrDefault(x => x.SourceToolMasterIdx == incoming.SourceToolMasterIdx &&
                        (x.CompanyID == incoming.CompanyID || x.CompanyID == null || incoming.CompanyID == null))
                    : null;
                current ??= existing.FirstOrDefault(x => Key(x.Applicator) == app && Key(x.Seq) == seq &&
                    (x.CompanyID == incoming.CompanyID || x.CompanyID == null || incoming.CompanyID == null));

                if (current == null)
                {
                    incoming.ID = 0;
                    incoming.Applicator = incoming.Applicator?.Trim();
                    incoming.Seq = incoming.Seq?.Trim();
                    incoming.SourceSeq ??= incoming.Seq;
                    incoming.Active = true;
                    incoming.CreateDate ??= DateTime.Now;
                    incoming.UpdateDate = DateTime.Now;
                    incoming.CreateUserName ??= "MES_SYNC";
                    incoming.UpdateUserName ??= "MES_SYNC";
                    _context.EAMToolSeq.Add(incoming);
                    existing.Add(incoming);
                    inserted++;
                }
                else
                {
                    current.Applicator = incoming.Applicator?.Trim() ?? current.Applicator;
                    current.Seq = incoming.Seq?.Trim() ?? current.Seq;
                    current.SourceToolIdx = incoming.SourceToolIdx ?? current.SourceToolIdx;
                    current.SourceToolMasterIdx = incoming.SourceToolMasterIdx ?? current.SourceToolMasterIdx;
                    current.SourceSeq = incoming.SourceSeq ?? incoming.Seq ?? current.SourceSeq;
                    current.ToolID = incoming.ToolID ?? current.ToolID;
                    current.Status = incoming.Status ?? current.Status;
                    current.WkCnt = incoming.WkCnt;
                    current.TotWkCnt = incoming.TotWkCnt;
                    current.LastSyncDate = incoming.LastSyncDate ?? DateTime.Now;
                    current.UpdateDate = DateTime.Now;
                    current.Active = true;
                    updated++;
                }
            }

            await _context.SaveChangesAsync();
            return (inserted, updated);
        }

        public async Task<EAMToolSeq?> ResolveOrCreateAsync(string applicator, string seq, long? companyId, string? userName = null)
        {
            var app = applicator?.Trim();
            var value = seq?.Trim();
            if (string.IsNullOrWhiteSpace(app) || string.IsNullOrWhiteSpace(value)) return null;
            var found = await _context.EAMToolSeq.FirstOrDefaultAsync(x => x.Active == true &&
                (x.CompanyID == null || x.CompanyID == companyId) && x.Applicator != null && x.Seq != null &&
                x.Applicator.Trim().ToUpper() == app.ToUpper() && x.Seq.Trim().ToUpper() == value.ToUpper());
            if (found != null) return found;
            var created = new EAMToolSeq { Applicator = app, Seq = value, CompanyID = companyId ?? GlobalHelper.CompanyID, Active = true, CreateDate = DateTime.Now, UpdateDate = DateTime.Now, CreateUserName = userName, UpdateUserName = userName };
            _context.EAMToolSeq.Add(created);
            await _context.SaveChangesAsync();
            return created;
        }

        public async Task UpdateOperationalFromMesAsync(string applicator, string seq, int? sourceToolMasterIdx, string? status, long? wkCnt, long? totWkCnt, DateTime lastSyncDate)
        {
            var app = applicator?.Trim().ToUpperInvariant();
            var seqValue = seq?.Trim().ToUpperInvariant();
            var entity = sourceToolMasterIdx.HasValue
                ? await _context.EAMToolSeq.FirstOrDefaultAsync(x => x.Active == true && x.SourceToolMasterIdx == sourceToolMasterIdx)
                : null;
            entity ??= await _context.EAMToolSeq.FirstOrDefaultAsync(x => x.Active == true &&
                x.Applicator != null && x.Seq != null && x.Applicator.Trim().ToUpper() == app && x.Seq.Trim().ToUpper() == seqValue);
            if (entity == null) return;
            entity.Status = status;
            entity.WkCnt = wkCnt;
            entity.TotWkCnt = totWkCnt;
            entity.SourceToolMasterIdx = sourceToolMasterIdx ?? entity.SourceToolMasterIdx;
            entity.LastSyncDate = lastSyncDate;
            entity.UpdateDate = lastSyncDate;
            await _context.SaveChangesAsync();
        }

        private async Task<bool> IsUsedByActiveToolAsync(long seqId)
        {
            var master = await _context.EAMToolSeq.AsNoTracking().FirstOrDefaultAsync(x => x.ID == seqId);
            if (master == null) return false;
            var app = master.Applicator!.Trim().ToUpper();
            var seq = master.Seq!.Trim().ToUpper();
            return await _context.EAMTool.AnyAsync(x => x.Active == true && x.Applicator != null && x.Seq != null && x.Applicator.Trim().ToUpper() == app && x.Seq.Trim().ToUpper() == seq);
        }

        private static BaseResult<EAMToolSeq> Error(int status, string message) => new() { StatusCode = status, Message = message };
    }

    public class EAMToolSeqFilter
    {
        public string? Applicator { get; set; }
        public string? Seq { get; set; }
        public bool? Active { get; set; }
    }
}
