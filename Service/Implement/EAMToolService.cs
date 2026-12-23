namespace Service.Implement
{
    using System.Text.Json;
    using Microsoft.Extensions.Logging;
    using MySqlConnector;

    public class EAMToolService : BaseService<EAMTool, IEAMToolRepository>, IEAMToolService
    {
        private readonly IEAMToolRepository _EAMToolRepository;
        private readonly IEAMToolSeqService _EAMToolSeqService;
        private readonly Context.Context.Context _erpContext;
        private readonly ILogger<EAMToolService> _logger;

        public EAMToolService(
            IEAMToolRepository EAMToolRepository,
            IEAMToolSeqService EAMToolSeqService,
            ILogger<EAMToolService> logger,
            Context.Context.Context erpContext) : base(EAMToolRepository)
        {
            _EAMToolRepository = EAMToolRepository;
            _EAMToolSeqService = EAMToolSeqService;
            _logger = logger;
            _erpContext = erpContext;
        }

        public override void InitializationSave(EAMTool model)
        {
            BaseInitialization(model);
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
        }

        public override async Task<BaseResult<EAMTool>> SaveAsync(BaseParameter<EAMTool> BaseParameter)
        {
            var result = new BaseResult<EAMTool>();

            if (BaseParameter == null || BaseParameter.BaseModel == null)
            {
                result.StatusCode = 400;
                result.Message = "Invalid request: BaseParameter or BaseModel is null.";
                return result;
            }

            var model = BaseParameter.BaseModel;
            var isUpdate = model.ID > 0;

            if (!string.IsNullOrWhiteSpace(model.Applicator))
            {
                model.Applicator = System.Text.RegularExpressions.Regex.Replace(model.Applicator.Trim(), "<[^>]*>", string.Empty);
                if (model.Applicator.Length > 100)
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: Validation failed: Applicator is too long (max 100).";
                    return result;
                }
            }

            // #6: loai bo the HTML trong cac truong text nguoi dung nhap (chong luu raw HTML
            // va giam rui ro injection khi hien thi/export). Strip tag, sau do Trim.
            if (!string.IsNullOrWhiteSpace(model.Name))
            {
                model.Name = System.Text.RegularExpressions.Regex.Replace(model.Name, "<[^>]*>", string.Empty).Trim();
            }
            if (!string.IsNullOrWhiteSpace(model.Description))
            {
                model.Description = System.Text.RegularExpressions.Regex.Replace(model.Description, "<[^>]*>", string.Empty).Trim();
            }
            if (!string.IsNullOrWhiteSpace(model.Note))
            {
                model.Note = System.Text.RegularExpressions.Regex.Replace(model.Note, "<[^>]*>", string.Empty).Trim();
            }

            // B4: chan vuot do dai cot o backend (khong chi dua vao maxlength cua FE).
            if (model.Seq != null && model.Seq.Length > 50) { result.StatusCode = 400; result.Message = "Validation failed: Seq is too long (max 50)."; return result; }
            if (model.Type != null && model.Type.Length > 50) { result.StatusCode = 400; result.Message = "Validation failed: Type is too long (max 50)."; return result; }
            if (model.Gauge != null && model.Gauge.Length > 50) { result.StatusCode = 400; result.Message = "Validation failed: Gauge is too long (max 50)."; return result; }
            if (model.Supplier != null && model.Supplier.Length > 200) { result.StatusCode = 400; result.Message = "Validation failed: Supplier is too long (max 200)."; return result; }
            if (model.SppNo != null && model.SppNo.Length > 100) { result.StatusCode = 400; result.Message = "Validation failed: SppNo is too long (max 100)."; return result; }
            if (model.CoplNor != null && model.CoplNor.Length > 100) { result.StatusCode = 400; result.Message = "Validation failed: CoplNor is too long (max 100)."; return result; }
            if (model.AnvilNor != null && model.AnvilNor.Length > 100) { result.StatusCode = 400; result.Message = "Validation failed: AnvilNor is too long (max 100)."; return result; }
            if (model.CombCode != null && model.CombCode.Length > 100) { result.StatusCode = 400; result.Message = "Validation failed: CombCode is too long (max 100)."; return result; }
            if (model.Description != null && model.Description.Length > 500) { result.StatusCode = 400; result.Message = "Validation failed: Description is too long (max 500)."; return result; }
            if (model.Name != null && model.Name.Length > 200) { result.StatusCode = 400; result.Message = "Validation failed: Name is too long (max 200)."; return result; }
            if (model.Note != null && model.Note.Length > 2000) { result.StatusCode = 400; result.Message = "Validation failed: Note is too long (max 2000)."; return result; }

            // Field bổ sung từ file PKI ASSET (định danh / nhập kho / tài chính).
            if (model.NameEn != null && model.NameEn.Length > 200) { result.StatusCode = 400; result.Message = "Validation failed: NameEn is too long (max 200)."; return result; }
            if (model.SerialNumber != null && model.SerialNumber.Length > 100) { result.StatusCode = 400; result.Message = "Validation failed: SerialNumber is too long (max 100)."; return result; }
            if (model.Unit != null && model.Unit.Length > 50) { result.StatusCode = 400; result.Message = "Validation failed: Unit is too long (max 50)."; return result; }
            if (model.InvoiceNumber != null && model.InvoiceNumber.Length > 100) { result.StatusCode = 400; result.Message = "Validation failed: InvoiceNumber is too long (max 100)."; return result; }
            if (model.DeclarationNumber != null && model.DeclarationNumber.Length > 100) { result.StatusCode = 400; result.Message = "Validation failed: DeclarationNumber is too long (max 100)."; return result; }
            if (model.Quantity.HasValue && model.Quantity.Value < 0) { result.StatusCode = 400; result.Message = "Validation failed: Quantity cannot be negative."; return result; }
            if (model.Amount.HasValue && model.Amount.Value < 0) { result.StatusCode = 400; result.Message = "Validation failed: Amount cannot be negative."; return result; }
            if (model.PriceUSD.HasValue && model.PriceUSD.Value < 0) { result.StatusCode = 400; result.Message = "Validation failed: PriceUSD cannot be negative."; return result; }

            // B5: whitelist Status (Working / Available / NULL).
            if (!string.IsNullOrWhiteSpace(model.Status))
            {
                var st = model.Status.Trim();
                if (!st.Equals("Working", StringComparison.OrdinalIgnoreCase) &&
                    !st.Equals("Available", StringComparison.OrdinalIgnoreCase))
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: Status must be 'Working', 'Available' or empty.";
                    return result;
                }
                model.Status = st.Equals("Working", StringComparison.OrdinalIgnoreCase) ? "Working" : "Available";
            }
            else
            {
                model.Status = null;
            }

            if (model.WkCnt.HasValue && model.WkCnt.Value < 0)
            {
                result.StatusCode = 400;
                result.Message = "Validation failed: WkCnt cannot be negative.";
                return result;
            }
            if (model.MaxCnt.HasValue && model.MaxCnt.Value < 0)
            {
                result.StatusCode = 400;
                result.Message = "Validation failed: MaxCnt cannot be negative.";
                return result;
            }
            if (model.TotWkCnt.HasValue && model.TotWkCnt.Value < 0)
            {
                result.StatusCode = 400;
                result.Message = "Validation failed: TotWkCnt cannot be negative.";
                return result;
            }

            // #cap: gioi han tren hop ly cho cac bo dem (tranh gia tri rac/vo nghia nhu 999,999,999).
            // MES chi dung so dem <= 999,999,999 (9 chu so).
            const long MAX_COUNTER = 999999999L;
            if (model.WkCnt.HasValue && model.WkCnt.Value > MAX_COUNTER)
            {
                result.StatusCode = 400;
                result.Message = $"Validation failed: WkCnt is too large (max {MAX_COUNTER}).";
                return result;
            }
            if (model.MaxCnt.HasValue && model.MaxCnt.Value > MAX_COUNTER)
            {
                result.StatusCode = 400;
                result.Message = $"Validation failed: MaxCnt is too large (max {MAX_COUNTER}).";
                return result;
            }
            if (model.TotWkCnt.HasValue && model.TotWkCnt.Value > MAX_COUNTER)
            {
                result.StatusCode = 400;
                result.Message = $"Validation failed: TotWkCnt is too large (max {MAX_COUNTER}).";
                return result;
            }

            // A Tool variant is uniquely identified by Applicator + Seq within a company.
            // Normalize the comparison so values such as "8K1660"/"a" cannot create a second active variant.
            if (!string.IsNullOrWhiteSpace(model.Applicator) && !string.IsNullOrWhiteSpace(model.Seq))
            {
                var appKey = model.Applicator.Trim().ToUpper();
                var seqKey = model.Seq.Trim().ToUpper();
                var companyId = model.CompanyID ?? BaseParameter.CompanyID ?? GlobalHelper.CompanyID;
                var duplicateVariant = _EAMToolRepository.GetByCondition(o =>
                    o.Active == true && o.ID != model.ID &&
                    (companyId == null || o.CompanyID == null || o.CompanyID == companyId) &&
                    o.Applicator != null && o.Seq != null &&
                    o.Applicator.Trim().ToUpper() == appKey &&
                    o.Seq.Trim().ToUpper() == seqKey).Any();
                if (duplicateVariant)
                {
                    result.StatusCode = 409;
                    result.Message = "Applicator and SEQ already exist.";
                    return result;
                }
            }

            // B2: chi bat buoc Applicator/Code khi TAO MOI. Update/Delete (ID>0, vd Active=false)
            // chi can ID la du - khong duoc chan nhu truoc.
            if (!isUpdate)
            {
                if (string.IsNullOrWhiteSpace(model.Code) && string.IsNullOrWhiteSpace(model.Applicator))
                {
                    result.StatusCode = 400;
                    result.Message = "Validation failed: Applicator (or Code) is required.";
                    return result;
                }

                // Sinh Code theo convention MES: Applicator-Seq (Seq rong thi chi Applicator)
                if (string.IsNullOrWhiteSpace(model.Code))
                {
                    var app = model.Applicator!.Trim();
                    model.Code = string.IsNullOrWhiteSpace(model.Seq)
                        ? app
                        : $"{app}-{model.Seq.Trim()}";
                }

                // #5: Neu nguoi dung khong nhap Name thi lay fallback tu Applicator/Seq
                // (giong SyncFromMes) de cot Name khong con trong.
                if (string.IsNullOrWhiteSpace(model.Name))
                {
                    model.Name = string.IsNullOrWhiteSpace(model.Seq)
                        ? model.Applicator!.Trim()
                        : $"{model.Applicator!.Trim()} ({model.Seq.Trim()})";
                }

                // #3: Cho phep nhieu don vi cung mot Applicator, mien la khac Code
                // (Code da bao gom Seq -> 8K1660-A, 8K1660-B... van tao duoc).
                // Chi chan khi trung DUNG Code (ban ghi nhap tay, khong phai tu MES).
                if (!model.SourceToolMasterIdx.HasValue)
                {
                    var dupCode = model.Code;
                    var duplicate = _EAMToolRepository
                        .GetByCondition(o => o.Active == true && o.Code == dupCode && o.SourceToolMasterIdx == null)
                        .Any();
                    if (duplicate)
                    {
                        result.StatusCode = 400;
                        result.Message = $"Tool code '{dupCode}' already exists. Doi 'Seq' de tao don vi khac cua cung Applicator.";
                        return result;
                    }
                }
            }
            // FIX #1: Tren duong UPDATE: KHONG duoc ghi de Code = Applicator khi FE da gui Code.
            // Chi sinh Code khi thuc su thieu (va khi do dung convention Applicator-Seq).
            // Neu da co Code (tu MES hoac nguoi dung) thi giu nguyen de khong pha dinh danh bien the.
            else if (string.IsNullOrWhiteSpace(model.Code) && !string.IsNullOrWhiteSpace(model.Applicator))
            {
                var app = model.Applicator!.Trim();
                model.Code = string.IsNullOrWhiteSpace(model.Seq)
                    ? app
                    : $"{app}-{model.Seq.Trim()}";
            }

            InitializationSave(model);

            if (!string.IsNullOrWhiteSpace(model.Applicator) && !string.IsNullOrWhiteSpace(model.Seq))
            {
                await _EAMToolSeqService.ResolveOrCreateAsync(model.Applicator, model.Seq, model.CompanyID, model.UpdateUserName ?? model.CreateUserName);
            }

            if (model.ID > 0)
            {
                result = await UpdateAsync(BaseParameter);
            }
            else
            {
                result = await AddAsync(BaseParameter);
                if (result.StatusCode != 400 && !string.IsNullOrEmpty(model.Code))
                {
                    var saved = _EAMToolRepository.GetByCode(model.Code);
                    if (saved != null && saved.ID > 0)
                    {
                        result.BaseModel = saved;
                    }
                }
            }

            return result;
        }

        public virtual async Task<BaseResult<EAMTool>> DeletePhysicalFromMesAsync(long eamToolId, int? sourceToolIdx, long? companyId)
        {
            var result = new BaseResult<EAMTool>();
            if (eamToolId <= 0 || !sourceToolIdx.HasValue || sourceToolIdx.Value <= 0)
            {
                result.StatusCode = 400;
                result.Message = "EAM Tool ID and stable SourceToolIdx are required.";
                return result;
            }

            try
            {
                var eamTool = await _EAMToolRepository.GetByIDAsync(eamToolId);
                if (eamTool == null || eamTool.Active != true || eamTool.SourceToolIdx != sourceToolIdx ||
                    (companyId.HasValue && companyId.Value > 0 && eamTool.CompanyID != companyId.Value))
                {
                    result.StatusCode = 409;
                    result.Message = "EAM Tool not found or MES source identity is stale.";
                    return result;
                }

                var mesConn = GlobalHelper.MESConectionStringByCompanyID(companyId ?? GlobalHelper.CompanyID.GetValueOrDefault(16));
                const string verify = @"SELECT COUNT(*) FROM TTOOLMASTER WHERE TOOL_IDX = @TOOL_IDX";
                var exists = await MySQLHelperV2.ExecuteScalarOrDefaultAsync<int>(mesConn, verify, 0,
                    new MySqlParameter("@TOOL_IDX", sourceToolIdx.Value));
                if (exists != 1)
                {
                    result.StatusCode = 409;
                    result.Message = "MES source identity is missing or stale.";
                    return result;
                }

                // History is retained permanently; refuse deletion if any history or checklist
                // row references this master. Also inspect all FK metadata before any MES writes.
                const string history = @"SELECT
 (SELECT COUNT(*) FROM TTOOLHISTORY WHERE TOOL_IDX = @TOOL_IDX) +
 (SELECT COUNT(*) FROM TTOOLCHECK WHERE TOOL_IDX = @TOOL_IDX)";
                var historyCount = await MySQLHelperV2.ExecuteScalarOrDefaultAsync<int>(mesConn, history, 0,
                    new MySqlParameter("@TOOL_IDX", sourceToolIdx.Value));
                var referenceTables = await MySQLHelperV2.QueryToListAsync<Dictionary<string, object>>(mesConn, @"SELECT TABLE_NAME FROM information_schema.KEY_COLUMN_USAGE
WHERE REFERENCED_TABLE_SCHEMA = DATABASE() AND REFERENCED_TABLE_NAME = 'TTOOLMASTER'
  AND REFERENCED_COLUMN_NAME = 'TOOL_IDX' AND TABLE_NAME <> 'ttoolmaster2'");
                if (historyCount > 0)
                {
                    result.StatusCode = 409;
                    result.Message = "Tool has MES history; history is never deleted.";
                    return result;
                }
                if (referenceTables.Count > 0)
                {
                    result.StatusCode = 409;
                    result.Message = "Tool has dependent MES references and cannot be deleted.";
                    return result;
                }

                const string seqs = @"SELECT COUNT(*) FROM ttoolmaster2 WHERE TOOL_IDX = @TOOL_IDX";
                var seqCount = await MySQLHelperV2.ExecuteScalarOrDefaultAsync<int>(mesConn, seqs, 0,
                    new MySqlParameter("@TOOL_IDX", sourceToolIdx.Value));
                if (seqCount > 0)
                {
                    result.StatusCode = 409;
                    result.Message = "Tool still has MES SEQ rows and cannot be deleted.";
                    return result;
                }

                const string deleteMaster = @"DELETE FROM TTOOLMASTER WHERE TOOL_IDX = @TOOL_IDX";
                var deleted = await MySQLHelperV2.ExecuteNonQueryAsync(mesConn, deleteMaster,
                    new MySqlParameter("@TOOL_IDX", sourceToolIdx.Value));
                if (deleted != 1)
                {
                    result.StatusCode = 409;
                    result.Message = "MES source identity changed before deletion.";
                    return result;
                }

                var eamDeleted = await _EAMToolRepository.RemoveAsync(eamTool.ID);
                if (eamDeleted != 1)
                {
                    result.StatusCode = 500;
                    result.Message = "MES Tool was deleted, but EAM deletion failed; reconcile the EAM row before retrying.";
                    return result;
                }
                result.StatusCode = 200;
                result.Count = 1;
                result.BaseModel = eamTool;
                result.Message = "MES Tool and EAM Tool were deleted.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "EAMTool.DeletePhysicalFromMes failed for EAM ID {EamToolId} / MES ID {SourceToolIdx}", eamToolId, sourceToolIdx);
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        private const int MAX_APPLICATOR_LENGTH = 20;

        private async Task<BaseResult<EAMTool>> SyncSeqChildToMesAsync(EAMTool model)
        {
            var result = new BaseResult<EAMTool>();
            var applicator = model.Applicator?.Trim();
            var seq = model.Seq?.Trim();
            if (string.IsNullOrWhiteSpace(applicator) || string.IsNullOrWhiteSpace(seq))
                return new BaseResult<EAMTool> { StatusCode = 400, Message = "Child Applicator and SEQ are required." };
            if (applicator.Length > MAX_APPLICATOR_LENGTH)
                return new BaseResult<EAMTool> { StatusCode = 400, Message = $"TTOOLMASTER.APPLICATOR allows at most {MAX_APPLICATOR_LENGTH} characters." };
            if (seq.Length > 1)
                return new BaseResult<EAMTool> { StatusCode = 400, Message = "ttoolmaster2.SEQ allows one character." };

            var companyId = model.CompanyID ?? GlobalHelper.CompanyID.GetValueOrDefault(16);
            var mesConn = GlobalHelper.MESConectionStringByCompanyID((int)companyId);
            var parent = await _EAMToolRepository.GetByIDAsync(model.ParentID.GetValueOrDefault());
            if (parent == null || parent.Active != true || !parent.SourceToolIdx.HasValue || parent.SourceToolIdx <= 0)
                return new BaseResult<EAMTool> { StatusCode = 409, Message = "Parent EAM Tool has no valid MES source identity." };

            var existingSeq = model.SeqMasterID.GetValueOrDefault() > 0
                ? await _erpContext.EAMToolSeq.FirstOrDefaultAsync(x => x.ID == model.SeqMasterID && x.Active == true)
                : null;
            if (model.SeqMasterID.GetValueOrDefault() > 0 && existingSeq == null)
                return new BaseResult<EAMTool> { StatusCode = 404, Message = "EAM SEQ not found." };
            if (existingSeq != null && existingSeq.ToolID != parent.ID)
                return new BaseResult<EAMTool> { StatusCode = 409, Message = "Child SEQ is linked to a different EAM parent." };
            if (existingSeq != null &&
                ((model.SourceToolIdx.HasValue && existingSeq.SourceToolIdx != model.SourceToolIdx) ||
                 (model.SourceToolMasterIdx.HasValue && existingSeq.SourceToolMasterIdx != model.SourceToolMasterIdx)))
                return new BaseResult<EAMTool> { StatusCode = 409, Message = "Child MES source identity does not match stored EAM SEQ." };

            var childToolIdx = existingSeq?.SourceToolIdx ?? model.SourceToolIdx;
            var masterIdx = existingSeq?.SourceToolMasterIdx ?? model.SourceToolMasterIdx;
            if (model.SeqMasterID.GetValueOrDefault() > 0 && existingSeq != null && (!childToolIdx.HasValue || !masterIdx.HasValue))
                return new BaseResult<EAMTool> { StatusCode = 409, Message = "Stable child MES source identities are required for editing an existing SEQ." };
            var isStableEdit = existingSeq != null && childToolIdx.HasValue && masterIdx.HasValue;
            var createdMesChild = false;
            var eamMappingSaved = false;
            try
            {
                if (isStableEdit)
                {
                    const string verify = @"SELECT COUNT(*) FROM TTOOLMASTER m INNER JOIN ttoolmaster2 m2 ON m2.TOOL_IDX = m.TOOL_IDX
WHERE m.TOOL_IDX = @TOOL_IDX AND m2.TOOLMASTER_IDX = @MASTER_IDX AND m.APPLICATOR = @CURRENT_APPLICATOR";
                    var matches = await MySQLHelperV2.ExecuteScalarOrDefaultAsync<int>(mesConn, verify, 0,
                        new MySqlParameter("@TOOL_IDX", childToolIdx!.Value), new MySqlParameter("@MASTER_IDX", masterIdx!.Value),
                        new MySqlParameter("@CURRENT_APPLICATOR", existingSeq!.Applicator));
                    if (matches != 1) return new BaseResult<EAMTool> { StatusCode = 409, Message = "Stored child MES identity is stale." };
                }

                const string collisionSql = @"SELECT COUNT(*) FROM TTOOLMASTER WHERE APPLICATOR = @APPLICATOR AND (@TOOL_IDX IS NULL OR TOOL_IDX <> @TOOL_IDX)";
                var collision = await MySQLHelperV2.ExecuteScalarOrDefaultAsync<int>(mesConn, collisionSql, 0,
                    new MySqlParameter("@APPLICATOR", applicator), new MySqlParameter("@TOOL_IDX", (object?)childToolIdx ?? DBNull.Value));
                if (collision > 0)
                    return new BaseResult<EAMTool> { StatusCode = 409, Message = "Applicator collision: another MES Tool already owns this exact Applicator." };

                const string findSupplier = @"SELECT TOO_SUPPLY FROM TTOOLMASTER WHERE TOOL_IDX = @TOOL_IDX LIMIT 1";
                var supplierIdx = isStableEdit
                    ? await MySQLHelperV2.ExecuteScalarOrDefaultAsync<int>(mesConn, findSupplier, 0, new MySqlParameter("@TOOL_IDX", childToolIdx!.Value))
                    : await MySQLHelperV2.ExecuteScalarOrDefaultAsync<int>(mesConn,
                        @"SELECT CD_IDX FROM TSCODE WHERE CDGR_IDX = '2' AND TRIM(CD_SYS_NOTE) = 'HKMC' LIMIT 1", 0);
                if (supplierIdx <= 0) return new BaseResult<EAMTool> { StatusCode = 409, Message = "MES supplier/customer mapping is missing." };

                if (!isStableEdit)
                {
                    await using var mesConnection = new MySqlConnection(mesConn);
                    await mesConnection.OpenAsync();
                    await using var mesTransaction = await mesConnection.BeginTransactionAsync();
                    var found = await MySQLHelperV2.ExecuteScalarOrDefaultAsync<int>(mesConn,
                        @"SELECT TOOL_IDX FROM TTOOLMASTER WHERE APPLICATOR = @APPLICATOR LIMIT 1", 0,
                        new MySqlParameter("@APPLICATOR", applicator));
                    if (found > 0)
                        return new BaseResult<EAMTool> { StatusCode = 409, Message = "Applicator collision: this Applicator already exists in MES without a stored EAM child link." };
                    var existingChildSeq = await _erpContext.EAMToolSeq.FirstOrDefaultAsync(x =>
                        x.Active == true && x.CompanyID == companyId && x.ToolID == parent.ID &&
                        x.SourceToolIdx == null && x.SourceToolMasterIdx == null && x.Seq == seq);
                    if (existingChildSeq != null)
                        return new BaseResult<EAMTool> { StatusCode = 409, Message = "An unmapped EAM SEQ already exists for this parent and SEQ. Resolve its MES identity before creating a child Applicator." };

                    const string insertMaster = @"INSERT INTO TTOOLMASTER
(APPLICATOR, TYPE, GAUGE, MAX_CNT, TOO_SUPPLY, SPP_NO, COPL_NOR, ANVIL_NOR, COMB_CODE, `DESC`, CREATE_DTM, CREATE_USER)
VALUES (@APPLICATOR, @TYPE, @GAUGE, @MAX_CNT, @TOO_SUPPLY, @SPP_NO, @COPL_NOR, @ANVIL_NOR, @COMB_CODE, @DESCRIPTION, NOW(), @USER)";
                    await using (var command = new MySqlCommand(insertMaster, mesConnection, mesTransaction))
                    {
                        command.Parameters.AddRange(new[]
                        {
                            new MySqlParameter("@APPLICATOR", applicator), new MySqlParameter("@TYPE", (object?)model.Type ?? DBNull.Value),
                            new MySqlParameter("@GAUGE", (object?)model.Gauge ?? DBNull.Value), new MySqlParameter("@MAX_CNT", model.MaxCnt ?? 0),
                            new MySqlParameter("@TOO_SUPPLY", supplierIdx), new MySqlParameter("@SPP_NO", (object?)model.SppNo ?? DBNull.Value),
                            new MySqlParameter("@COPL_NOR", (object?)model.CoplNor ?? DBNull.Value), new MySqlParameter("@ANVIL_NOR", (object?)model.AnvilNor ?? DBNull.Value),
                            new MySqlParameter("@COMB_CODE", (object?)model.CombCode ?? DBNull.Value), new MySqlParameter("@DESCRIPTION", (object?)model.Description ?? DBNull.Value),
                            new MySqlParameter("@USER", model.UpdateUserName ?? "EAM")
                        });
                        await command.ExecuteNonQueryAsync();
                        childToolIdx = (int)command.LastInsertedId;
                    }
                    if (childToolIdx <= 0) throw new InvalidOperationException("MES child Tool was not created.");
                    createdMesChild = true;
                    const string insertSeq = @"INSERT INTO ttoolmaster2 (TOOL_IDX, SEQ, TOT_WK_CNT, WK_CNT, CREATE_DTM, CREATE_USER)
VALUES (@TOOL_IDX, @SEQ, 0, 0, NOW(), @USER)";
                    await using (var command = new MySqlCommand(insertSeq, mesConnection, mesTransaction))
                    {
                        command.Parameters.AddRange(new[]
                        {
                            new MySqlParameter("@TOOL_IDX", childToolIdx.Value), new MySqlParameter("@SEQ", seq),
                            new MySqlParameter("@USER", model.UpdateUserName ?? "EAM")
                        });
                        await command.ExecuteNonQueryAsync();
                        masterIdx = (int)command.LastInsertedId;
                    }
                    if (masterIdx <= 0) throw new InvalidOperationException("MES child SEQ was not created.");
                    var newSeq = new EAMToolSeq
                    {
                        Applicator = applicator,
                        Seq = seq,
                        Name = model.Name,
                        ToolID = parent.ID,
                        SourceToolIdx = childToolIdx,
                        SourceToolMasterIdx = masterIdx,
                        SourceSeq = seq,
                        Status = null,
                        WkCnt = 0,
                        TotWkCnt = 0,
                        LastSyncDate = DateTime.Now,
                        CompanyID = model.CompanyID ?? parent.CompanyID ?? companyId,
                        Active = true
                    };
                    _erpContext.EAMToolSeq.Add(newSeq);
                    try
                    {
                        await _erpContext.SaveChangesAsync();
                        eamMappingSaved = true;
                        await mesTransaction.CommitAsync();
                        existingSeq = newSeq;
                    }
                    catch
                    {
                        await mesTransaction.RollbackAsync();
                        _erpContext.Entry(newSeq).State = EntityState.Detached;
                        createdMesChild = false;
                        childToolIdx = null;
                        masterIdx = null;
                        throw;
                    }
                }
                else
                {
                    var currentDescription = await MySQLHelperV2.ExecuteScalarOrDefaultAsync<string>(mesConn,
                        @"SELECT `DESC` FROM TTOOLMASTER WHERE TOOL_IDX = @TOOL_IDX LIMIT 1", string.Empty,
                        new MySqlParameter("@TOOL_IDX", childToolIdx!.Value));
                    var description = string.IsNullOrWhiteSpace(model.Description) ? currentDescription : model.Description;
                    const string updateMaster = @"UPDATE TTOOLMASTER SET APPLICATOR = @APPLICATOR, TYPE = @TYPE, GAUGE = @GAUGE,
MAX_CNT = @MAX_CNT, SPP_NO = @SPP_NO, COPL_NOR = @COPL_NOR, ANVIL_NOR = @ANVIL_NOR, COMB_CODE = @COMB_CODE,
`DESC` = @DESCRIPTION, UPDATE_DTM = NOW(), UPDATE_USER = @USER WHERE TOOL_IDX = @TOOL_IDX";
                    var updatedMaster = await MySQLHelperV2.ExecuteNonQueryAsync(mesConn, updateMaster,
                        new MySqlParameter("@APPLICATOR", applicator), new MySqlParameter("@TYPE", (object?)model.Type ?? DBNull.Value),
                        new MySqlParameter("@GAUGE", (object?)model.Gauge ?? DBNull.Value), new MySqlParameter("@MAX_CNT", model.MaxCnt ?? 0),
                        new MySqlParameter("@SPP_NO", (object?)model.SppNo ?? DBNull.Value), new MySqlParameter("@COPL_NOR", (object?)model.CoplNor ?? DBNull.Value),
                        new MySqlParameter("@ANVIL_NOR", (object?)model.AnvilNor ?? DBNull.Value), new MySqlParameter("@COMB_CODE", (object?)model.CombCode ?? DBNull.Value),
                        new MySqlParameter("@DESCRIPTION", (object?)description ?? DBNull.Value), new MySqlParameter("@USER", model.UpdateUserName ?? "EAM"),
                        new MySqlParameter("@TOOL_IDX", childToolIdx!.Value));
                    if (updatedMaster == 0 && !string.Equals(existingSeq!.Applicator, applicator, StringComparison.Ordinal))
                        return new BaseResult<EAMTool> { StatusCode = 409, Message = "Stored child MES Tool identity is stale." };

                    const string updateSeq = @"UPDATE ttoolmaster2 SET SEQ = @SEQ, UPDATE_DTM = NOW(), UPDATE_USER = @USER
WHERE TOOLMASTER_IDX = @MASTER_IDX AND TOOL_IDX = @TOOL_IDX";
                    var updatedSeq = await MySQLHelperV2.ExecuteNonQueryAsync(mesConn, updateSeq,
                        new MySqlParameter("@SEQ", seq), new MySqlParameter("@USER", model.UpdateUserName ?? "EAM"),
                        new MySqlParameter("@MASTER_IDX", masterIdx!.Value), new MySqlParameter("@TOOL_IDX", childToolIdx.Value));
                    if (updatedSeq == 0 && !string.Equals(existingSeq!.Seq, seq, StringComparison.Ordinal))
                        return new BaseResult<EAMTool> { StatusCode = 409, Message = "Stored child MES SEQ identity is stale." };
                }

                model.SourceToolIdx = childToolIdx;
                model.SourceToolMasterIdx = masterIdx;
                model.SourceSeq = seq;
                model.Applicator = applicator;
                model.Seq = seq;
                model.Code = $"{applicator}-{seq}";
                const string readOps = @"SELECT `Status`, IFNULL(WK_CNT,0), IFNULL(TOT_WK_CNT,0) FROM ttoolmaster2 WHERE TOOLMASTER_IDX = @MASTER_IDX";
                var ds = await MySQLHelper.FillDataSetBySQLAsync(mesConn, readOps, new MySqlParameter("@MASTER_IDX", masterIdx!.Value));
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    model.Status = ds.Tables[0].Rows[0][0] == DBNull.Value ? null : ds.Tables[0].Rows[0][0]?.ToString();
                    model.WkCnt = Convert.ToInt64(ds.Tables[0].Rows[0][1]);
                    model.TotWkCnt = Convert.ToInt64(ds.Tables[0].Rows[0][2]);
                }
                if (existingSeq == null)
                {
                    existingSeq = new EAMToolSeq
                    {
                        Applicator = applicator,
                        Seq = seq,
                        Name = model.Name,
                        ToolID = parent.ID,
                        SourceToolIdx = childToolIdx,
                        SourceToolMasterIdx = masterIdx,
                        SourceSeq = seq,
                        Status = model.Status,
                        WkCnt = model.WkCnt,
                        TotWkCnt = model.TotWkCnt,
                        LastSyncDate = DateTime.Now,
                        CompanyID = model.CompanyID ?? parent.CompanyID ?? companyId,
                        Active = true
                    };
                    _erpContext.EAMToolSeq.Add(existingSeq);
                }
                else
                {
                    existingSeq.Applicator = applicator;
                    existingSeq.Seq = seq;
                    existingSeq.Name = model.Name;
                    existingSeq.SourceToolIdx = childToolIdx;
                    existingSeq.SourceToolMasterIdx = masterIdx;
                    existingSeq.SourceSeq = seq;
                    existingSeq.Status = model.Status;
                    existingSeq.WkCnt = model.WkCnt;
                    existingSeq.TotWkCnt = model.TotWkCnt;
                    existingSeq.LastSyncDate = DateTime.Now;
                    existingSeq.UpdateDate = DateTime.Now;
                }
                await _erpContext.SaveChangesAsync();
                eamMappingSaved = true;
                if (isStableEdit && !string.Equals(existingSeq!.Seq, seq, StringComparison.OrdinalIgnoreCase))
                {
                    const string duplicateSeq = @"SELECT COUNT(*) FROM ttoolmaster2 WHERE TOOL_IDX = @TOOL_IDX AND SEQ = @SEQ AND TOOLMASTER_IDX <> @MASTER_IDX";
                    var duplicateCount = await MySQLHelperV2.ExecuteScalarOrDefaultAsync<int>(mesConn, duplicateSeq, 0,
                        new MySqlParameter("@TOOL_IDX", childToolIdx!.Value),
                        new MySqlParameter("@SEQ", seq),
                        new MySqlParameter("@MASTER_IDX", masterIdx!.Value));
                    if (duplicateCount > 0)
                        return new BaseResult<EAMTool> { StatusCode = 409, Message = "The child Tool already has another MES SEQ with this value." };
                }
                result.BaseModel = model;
                result.StatusCode = 200;
                result.Message = "Child MES Tool and SEQ synchronization completed.";
                return result;
            }
            catch (Exception ex)
            {
                if (!eamMappingSaved && childToolIdx.HasValue && masterIdx.HasValue)
                {
                    try
                    {
                        const string cleanupSeq = @"DELETE FROM ttoolmaster2 WHERE TOOLMASTER_IDX = @MASTER_IDX AND TOOL_IDX = @TOOL_IDX";
                        if (masterIdx.HasValue)
                            await MySQLHelperV2.ExecuteNonQueryAsync(mesConn, cleanupSeq,
                                new MySqlParameter("@MASTER_IDX", masterIdx.Value),
                                new MySqlParameter("@TOOL_IDX", childToolIdx.Value));
                        const string cleanupMaster = @"DELETE FROM TTOOLMASTER WHERE TOOL_IDX = @TOOL_IDX AND NOT EXISTS (SELECT 1 FROM ttoolmaster2 WHERE TOOL_IDX = @TOOL_IDX)";
                        await MySQLHelperV2.ExecuteNonQueryAsync(mesConn, cleanupMaster,
                            new MySqlParameter("@TOOL_IDX", childToolIdx.Value));
                    }
                    catch (Exception cleanupException)
                    {
                        _logger.LogError(cleanupException, "Failed to rollback orphan MES child Tool {ToolIdx} for {Applicator}/{Seq}", childToolIdx, applicator, seq);
                    }
                }
                _logger.LogError(ex, "EAMTool child SEQ synchronization failed for {Applicator}/{Seq}", applicator, seq);
                return new BaseResult<EAMTool> { StatusCode = 500, Message = ex.Message };
            }
        }

        public virtual async Task<BaseResult<EAMTool>> SyncToMesAsync(EAMTool model)
        {
            if (model?.IsSeqChild == true)
            {
                if (model.SeqMasterID.GetValueOrDefault() > 0)
                {
                    var storedSeq = await _erpContext.EAMToolSeq.FirstOrDefaultAsync(x => x.ID == model.SeqMasterID && x.Active == true);
                    if (storedSeq == null) return new BaseResult<EAMTool> { StatusCode = 404, Message = "EAM SEQ not found." };
                    var parent = storedSeq.ToolID.HasValue ? await _EAMToolRepository.GetByIDAsync(storedSeq.ToolID.Value) : null;
                    if (parent == null) return new BaseResult<EAMTool> { StatusCode = 409, Message = "Parent EAM Tool link is invalid." };
                    model.ParentID = parent.ID;
                    model.SourceToolIdx = storedSeq.SourceToolIdx;
                    model.SourceToolMasterIdx = storedSeq.SourceToolMasterIdx;
                }
                return await SyncSeqChildToMesAsync(model);
            }

            var result = new BaseResult<EAMTool>();
            if (model == null || string.IsNullOrWhiteSpace(model.Applicator))
            {
                result.StatusCode = 400;
                result.Message = "Applicator is required.";
                return result;
            }

            var applicator = model.Applicator.Trim();
            var seq = model.Seq?.Trim() ?? string.Empty;
            // MES TTOOLMASTER.APPLICATOR is VARCHAR(20); return a validation error before issuing SQL.
            if (applicator.Length > 20)
            {
                result.StatusCode = 400;
                result.Message = "Applicator is too long (max 20, per MES TTOOLMASTER).";
                return result;
            }
            try
            {
                var mesConn = GlobalHelper.MESConectionStringByCompanyID(GlobalHelper.CompanyID.GetValueOrDefault(16));
                var existingEam = model.ID > 0 && model.SeqMasterID.GetValueOrDefault() <= 0 ? await _EAMToolRepository.GetByIDAsync(model.ID) : null;
                if (model.ID > 0 && model.SeqMasterID.GetValueOrDefault() <= 0 && existingEam == null)
                {
                    result.StatusCode = 404;
                    result.Message = "EAM tool not found.";
                    return result;
                }
                if (existingEam != null &&
                    ((model.SourceToolIdx.HasValue && model.SourceToolIdx != existingEam.SourceToolIdx) ||
                     (model.SourceToolMasterIdx.HasValue && model.SourceToolMasterIdx != existingEam.SourceToolMasterIdx)))
                {
                    result.StatusCode = 409;
                    result.Message = "MES source identity does not match the stored EAM tool.";
                    return result;
                }
                // Persisted EAM source keys are authoritative for updates. Reject client
                // attempts to retarget a different MES master or SEQ.
                var stableToolIdx = model.ID > 0 ? existingEam?.SourceToolIdx : model.SourceToolIdx;
                var stableMasterIdx = model.ID > 0 ? existingEam?.SourceToolMasterIdx : model.SourceToolMasterIdx;
                var stableEdit = existingEam != null && (existingEam.SourceToolIdx.HasValue || existingEam.SourceToolMasterIdx.HasValue);
                var originalSeq = existingEam?.SourceSeq ?? existingEam?.Seq;
                var seqWasRenamed = !string.IsNullOrWhiteSpace(originalSeq) &&
                    !string.Equals(originalSeq.Trim(), seq, StringComparison.OrdinalIgnoreCase);
                if (stableEdit && !string.IsNullOrWhiteSpace(seq) && !stableMasterIdx.HasValue)
                {
                    result.StatusCode = 409;
                    result.Message = "MES SEQ source identity is required for a stable edit.";
                    return result;
                }
                if (stableEdit)
                {
                    if (!stableToolIdx.HasValue || stableToolIdx.Value <= 0 ||
                        (model.SourceToolMasterIdx.HasValue && !stableMasterIdx.HasValue))
                    {
                        result.StatusCode = 409;
                        result.Message = "MES source identity is incomplete or stale.";
                        return result;
                    }
                    const string verifySource = @"SELECT COUNT(*) FROM TTOOLMASTER m
LEFT JOIN ttoolmaster2 m2 ON m2.TOOL_IDX = m.TOOL_IDX
WHERE m.TOOL_IDX = @TOOL_IDX
  AND ((@MASTER_IDX IS NOT NULL AND m2.TOOLMASTER_IDX = @MASTER_IDX)
       OR (@MASTER_IDX IS NULL AND @SEQ_WAS_RENAMED = 0 AND @SEQ = ''))";
                    var sourceExists = await MySQLHelperV2.ExecuteScalarOrDefaultAsync<int>(mesConn, verifySource, 0,
                        new MySqlParameter("@TOOL_IDX", stableToolIdx.Value),
                        new MySqlParameter("@MASTER_IDX", (object?)stableMasterIdx ?? DBNull.Value),
                        new MySqlParameter("@SEQ_WAS_RENAMED", seqWasRenamed ? 1 : 0),
                        new MySqlParameter("@SEQ", seq));
                    if (sourceExists <= 0)
                    {
                        result.StatusCode = 409;
                        result.Message = "MES source identity is stale.";
                        return result;
                    }
                }
                var selectedMesCustomer = model.Supplier?.Trim();
                if (!stableEdit)
                {
                    selectedMesCustomer = string.IsNullOrWhiteSpace(selectedMesCustomer) ? "HKMC" : selectedMesCustomer;
                }
                else
                {
                    // Customer is not synchronized from the EAM editor. Preserve MES TOO_SUPPLY on updates.
                    selectedMesCustomer = null;
                }
                const string findSupplier = @"SELECT CD_IDX FROM TSCODE WHERE CDGR_IDX = '2' AND TRIM(CD_SYS_NOTE) = @SUPPLIER LIMIT 1";
                var supplierIdx = 0;
                if (!stableEdit)
                {
                    supplierIdx = await MySQLHelperV2.ExecuteScalarOrDefaultAsync<int>(mesConn, findSupplier, 0,
                        new MySqlParameter("@SUPPLIER", selectedMesCustomer));
                    if (supplierIdx <= 0)
                    {
                        result.StatusCode = 400;
                        result.Message = $"Customer/supplier '{selectedMesCustomer}' was not found in MES.";
                        return result;
                    }
                }
                else
                {
                    const string readExistingSupplier = @"SELECT TOO_SUPPLY FROM TTOOLMASTER WHERE TOOL_IDX = @TOOL_IDX LIMIT 1";
                    supplierIdx = await MySQLHelperV2.ExecuteScalarOrDefaultAsync<int>(mesConn, readExistingSupplier, 0,
                        new MySqlParameter("@TOOL_IDX", stableToolIdx!.Value));
                    if (supplierIdx <= 0)
                    {
                        result.StatusCode = 409;
                        result.Message = "Existing MES customer/supplier mapping is missing.";
                        return result;
                    }
                }
                if (supplierIdx <= 0)
                {
                    result.StatusCode = 400;
                    result.Message = $"Customer/supplier '{selectedMesCustomer ?? model.Supplier?.Trim() ?? string.Empty}' was not found in MES.";
                    return result;
                }

                const string findMaster = @"SELECT TOOL_IDX FROM TTOOLMASTER WHERE APPLICATOR = @APPLICATOR LIMIT 1";
                var toolIdx = stableEdit
                    ? stableToolIdx!.Value
                    : await MySQLHelperV2.ExecuteScalarOrDefaultAsync<int>(mesConn, findMaster, 0,
                        new MySqlParameter("@APPLICATOR", applicator));

                if (toolIdx <= 0)
                {
                    const string insertMaster = @"INSERT INTO TTOOLMASTER
(APPLICATOR, TYPE, GAUGE, MAX_CNT, TOO_SUPPLY, SPP_NO, COPL_NOR, ANVIL_NOR, COMB_CODE, `DESC`, CREATE_DTM, CREATE_USER)
VALUES (@APPLICATOR, @TYPE, @GAUGE, @MAX_CNT, @TOO_SUPPLY, @SPP_NO, @COPL_NOR, @ANVIL_NOR, @COMB_CODE, @DESCRIPTION, NOW(), @USER)";
                    await MySQLHelperV2.ExecuteNonQueryAsync(mesConn, insertMaster,
                        new MySqlParameter("@APPLICATOR", applicator), new MySqlParameter("@TYPE", (object?)model.Type ?? DBNull.Value),
                        new MySqlParameter("@GAUGE", (object?)model.Gauge ?? DBNull.Value), new MySqlParameter("@MAX_CNT", model.MaxCnt ?? 0),
                        new MySqlParameter("@TOO_SUPPLY", supplierIdx),
                        new MySqlParameter("@SPP_NO", (object?)model.SppNo ?? DBNull.Value), new MySqlParameter("@COPL_NOR", (object?)model.CoplNor ?? DBNull.Value),
                        new MySqlParameter("@ANVIL_NOR", (object?)model.AnvilNor ?? DBNull.Value), new MySqlParameter("@COMB_CODE", (object?)model.CombCode ?? DBNull.Value),
                        new MySqlParameter("@DESCRIPTION", (object?)model.Description ?? DBNull.Value), new MySqlParameter("@USER", model.UpdateUserName ?? "EAM"));
                    toolIdx = await MySQLHelperV2.ExecuteScalarOrDefaultAsync<int>(mesConn, findMaster, 0,
                        new MySqlParameter("@APPLICATOR", applicator));
                }
                else
                {
                    // EAM owns the technical master fields. Never touch MES operational
                    // counters (WK_CNT/TOT_WK_CNT) or maintenance/history columns here.
                    const string updateMaster = @"UPDATE TTOOLMASTER SET
APPLICATOR = @APPLICATOR, TYPE = @TYPE, GAUGE = @GAUGE, MAX_CNT = @MAX_CNT, TOO_SUPPLY = @TOO_SUPPLY, SPP_NO = @SPP_NO,
COPL_NOR = @COPL_NOR, ANVIL_NOR = @ANVIL_NOR, COMB_CODE = @COMB_CODE,
`DESC` = @DESCRIPTION, UPDATE_DTM = NOW(), UPDATE_USER = @USER
WHERE TOOL_IDX = @TOOL_IDX";
                    var masterUpdated = await MySQLHelperV2.ExecuteNonQueryAsync(mesConn, updateMaster,
                        new MySqlParameter("@APPLICATOR", applicator),
                        new MySqlParameter("@TYPE", (object?)model.Type ?? DBNull.Value),
                        new MySqlParameter("@GAUGE", (object?)model.Gauge ?? DBNull.Value),
                        new MySqlParameter("@MAX_CNT", model.MaxCnt ?? 0),
                        new MySqlParameter("@TOO_SUPPLY", supplierIdx),
                        new MySqlParameter("@SPP_NO", (object?)model.SppNo ?? DBNull.Value),
                        new MySqlParameter("@COPL_NOR", (object?)model.CoplNor ?? DBNull.Value),
                        new MySqlParameter("@ANVIL_NOR", (object?)model.AnvilNor ?? DBNull.Value),
                        new MySqlParameter("@COMB_CODE", (object?)model.CombCode ?? DBNull.Value),
                        new MySqlParameter("@DESCRIPTION", (object?)model.Description ?? DBNull.Value),
                        new MySqlParameter("@USER", model.UpdateUserName ?? "EAM"),
                        new MySqlParameter("@TOOL_IDX", toolIdx));
                    if (stableEdit && masterUpdated == 0)
                    {
                        result.StatusCode = 409;
                        result.Message = "MES source identity is stale.";
                        return result;
                    }
                }

                if (toolIdx <= 0) throw new InvalidOperationException("MES TTOOLMASTER was not created.");
                int toolMasterIdx = 0;
                if (!string.IsNullOrWhiteSpace(seq))
                {
                    const string findSeq = @"SELECT TOOLMASTER_IDX FROM ttoolmaster2 WHERE TOOL_IDX = @TOOL_IDX AND SEQ = @SEQ LIMIT 1";
                    toolMasterIdx = stableEdit && stableMasterIdx.HasValue
                        ? stableMasterIdx.Value
                        : await MySQLHelperV2.ExecuteScalarOrDefaultAsync<int>(mesConn, findSeq, 0,
                            new MySqlParameter("@TOOL_IDX", toolIdx), new MySqlParameter("@SEQ", seq));
                    if (toolMasterIdx <= 0 && stableEdit)
                    {
                        result.StatusCode = 409;
                        result.Message = "MES SEQ identity is stale.";
                        return result;
                    }
                    if (stableEdit && stableMasterIdx.HasValue)
                    {
                        const string updateSeq = @"UPDATE ttoolmaster2 SET SEQ = @SEQ, UPDATE_DTM = NOW(), UPDATE_USER = @USER
WHERE TOOLMASTER_IDX = @MASTER_IDX AND TOOL_IDX = @TOOL_IDX";
                        var seqUpdated = await MySQLHelperV2.ExecuteNonQueryAsync(mesConn, updateSeq,
                            new MySqlParameter("@SEQ", seq),
                            new MySqlParameter("@USER", model.UpdateUserName ?? "EAM"),
                            new MySqlParameter("@MASTER_IDX", stableMasterIdx.Value),
                            new MySqlParameter("@TOOL_IDX", toolIdx));
                        if (seqUpdated == 0 && seqWasRenamed)
                        {
                            result.StatusCode = 409;
                            result.Message = "MES SEQ identity is stale.";
                            return result;
                        }
                    }
                    if (toolMasterIdx <= 0)
                    {
                        const string insertSeq = @"INSERT INTO ttoolmaster2 (TOOL_IDX, SEQ, TOT_WK_CNT, WK_CNT, CREATE_DTM, CREATE_USER)
VALUES (@TOOL_IDX, @SEQ, @TOT_WK_CNT, @WK_CNT, NOW(), @USER)";
                        await MySQLHelperV2.ExecuteNonQueryAsync(mesConn, insertSeq,
                            new MySqlParameter("@TOOL_IDX", toolIdx), new MySqlParameter("@SEQ", seq),
                            new MySqlParameter("@TOT_WK_CNT", model.TotWkCnt ?? 0), new MySqlParameter("@WK_CNT", model.WkCnt ?? 0),
                            new MySqlParameter("@USER", model.UpdateUserName ?? "EAM"));
                        toolMasterIdx = await MySQLHelperV2.ExecuteScalarOrDefaultAsync<int>(mesConn, findSeq, 0,
                            new MySqlParameter("@TOOL_IDX", toolIdx), new MySqlParameter("@SEQ", seq));
                    }

                    // MES E01 owns operational status and counters. Read them back after
                    // creating/updating the mapping: Scan In sets Available, Scan Out sets Working.
                    const string readSeq = @"SELECT `Status`, IFNULL(WK_CNT, 0), IFNULL(TOT_WK_CNT, 0)
FROM ttoolmaster2 WHERE TOOLMASTER_IDX = @TOOLMASTER_IDX LIMIT 1";
                    var seqDataSet = await MySQLHelper.FillDataSetBySQLAsync(mesConn, readSeq,
                        new MySqlParameter("@TOOLMASTER_IDX", toolMasterIdx));
                    if (seqDataSet.Tables.Count > 0 && seqDataSet.Tables[0].Rows.Count > 0)
                    {
                        var row = seqDataSet.Tables[0].Rows[0];
                        model.Status = row[0] == DBNull.Value ? null : row[0]?.ToString();
                        model.WkCnt = Convert.ToInt64(row[1]);
                        model.TotWkCnt = Convert.ToInt64(row[2]);
                    }
                }

                model.SourceToolIdx = toolIdx;
                model.SourceToolMasterIdx = toolMasterIdx > 0 ? toolMasterIdx : null;
                model.SourceSeq = seq;
                model.LastSyncDate = DateTime.Now;
                var eam = model.ID > 0 ? await _EAMToolRepository.GetByIDAsync(model.ID) : null;
                if (eam == null)
                {
                    eam = _EAMToolRepository.GetByCondition(x => x.Active == true && x.Applicator == applicator &&
                        (x.Seq ?? string.Empty) == seq).FirstOrDefault();
                }
                if (eam != null)
                {
                    eam.SourceToolIdx = model.SourceToolIdx;
                    eam.SourceToolMasterIdx = model.SourceToolMasterIdx;
                    eam.SourceSeq = model.SourceSeq;
                    eam.Status = model.Status;
                    eam.WkCnt = model.WkCnt;
                    eam.TotWkCnt = model.TotWkCnt;
                    eam.LastSyncDate = model.LastSyncDate;
                    eam.UpdateDate = model.LastSyncDate;
                    await _EAMToolRepository.UpdateAsync(eam);
                    model = eam;
                }

                await _EAMToolSeqService.UpdateOperationalFromMesAsync(
                    applicator, seq, toolMasterIdx > 0 ? toolMasterIdx : null,
                    model.Status, model.WkCnt, model.TotWkCnt, model.LastSyncDate.Value);

                result.BaseModel = model;
                result.StatusCode = 200;
                result.Message = "MES synchronization completed.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "EAMTool.SyncToMes failed for {Applicator}/{Seq}", applicator, seq);
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }

        public override async Task<BaseResult<EAMTool>> GetAllToListAsync()
        {
            var result = new BaseResult<EAMTool>();
            result.List = await GetByCondition(o => o.Active == true)
                .OrderByDescending(o => o.UpdateDate).ToListAsync();
            return result;
        }

        public override async Task<BaseResult<EAMTool>> GetBySearchStringToListAsync(BaseParameter<EAMTool> BaseParameter)
        {
            var result = new BaseResult<EAMTool>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                var s = BaseParameter.SearchString.Trim();
                result.List = await GetByCondition(o => o.Active == true &&
                    ((!string.IsNullOrEmpty(o.Code) && o.Code.Contains(s)) ||
                     (!string.IsNullOrEmpty(o.Applicator) && o.Applicator.Contains(s)) ||
                     (!string.IsNullOrEmpty(o.Name) && o.Name.Contains(s))))
                    .OrderBy(o => o.Applicator).ToListAsync();
            }
            return result;
        }

        public virtual async Task<BaseResult<EAMTool>> GetByCompanyID_SearchStringToListAsync(BaseParameter<EAMTool> BaseParameter)
        {
            var result = new BaseResult<EAMTool>();
            result.List = new List<EAMTool>();
            if (!string.IsNullOrEmpty(BaseParameter.SearchString) && BaseParameter.CompanyID > 0)
            {
                var s = BaseParameter.SearchString.Trim().ToLower();
                result.List = await GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID &&
                    ((!string.IsNullOrEmpty(o.Code) && o.Code.ToLower().Contains(s)) ||
                     (!string.IsNullOrEmpty(o.Applicator) && o.Applicator.ToLower().Contains(s))))
                    .OrderByDescending(o => o.UpdateDate).ToListAsync();
            }
            return result;
        }

        /// <summary>
        /// Lọc nâng cao phía server. Filter được nhận qua SearchStringFilter (JSON EAMToolFilter).
        /// </summary>
        public virtual async Task<BaseResult<EAMTool>> GetFilteredToListAsync(BaseParameter<EAMTool> BaseParameter)
        {
            var result = new BaseResult<EAMTool>();
            EAMToolFilter filter = new EAMToolFilter();

            var raw = BaseParameter?.SearchStringFilter;
            if (!string.IsNullOrWhiteSpace(raw))
            {
                try
                {
                    filter = JsonSerializer.Deserialize<EAMToolFilter>(raw, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new EAMToolFilter();
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "EAMTool.GetFiltered: cannot parse filter JSON, using empty filter.");
                }
            }

            // B9: chi lay du lieu thuoc CompanyID cua nguoi dung (truoc day bo qua -> ro ri du lieu da cong ty).
            var companyID = BaseParameter?.CompanyID ?? 0;

            var query = GetByCondition(o => o.Active == true &&
                (companyID <= 0 || o.CompanyID == null || o.CompanyID == companyID));

            if (!string.IsNullOrWhiteSpace(filter.Applicator))
            {
                var s = filter.Applicator.Trim();
                query = query.Where(o =>
                    (o.Applicator != null && o.Applicator.Contains(s)) ||
                    (o.Code != null && o.Code.Contains(s)));
            }

            if (!string.IsNullOrWhiteSpace(filter.Seq))
            {
                var seq = filter.Seq.Trim();
                query = query.Where(o =>
                    (o.Seq != null && o.Seq.Contains(seq)) ||
                    (o.Code != null && o.Code.Contains(seq)));
            }

            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                if (filter.Status.Equals("null", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(o => o.Status == null || o.Status.Trim() == "");
                }
                else
                {
                    var st = filter.Status.Trim();
                    query = query.Where(o => o.Status == st);
                }
            }

            if (!string.IsNullOrWhiteSpace(filter.Supplier))
            {
                var sup = filter.Supplier.Trim();
                query = query.Where(o => o.Supplier == sup);
            }

            if (!string.IsNullOrWhiteSpace(filter.RiskFilter) &&
                !filter.RiskFilter.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                if (filter.RiskFilter.Equals("Overdue", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(o => o.MaxCnt > 0 && o.WkCnt >= o.MaxCnt);
                }
                else if (filter.RiskFilter.Equals("Warning", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(o => o.MaxCnt > 0 && o.WkCnt < o.MaxCnt && (o.WkCnt * 100 / o.MaxCnt) >= 80);
                }
                else if (filter.RiskFilter.Equals("Normal", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(o => !(o.MaxCnt > 0) || (o.WkCnt * 100 / o.MaxCnt) < 80);
                }
            }

            if (filter.FromDate.HasValue)
            {
                var from = filter.FromDate.Value.Date;
                query = query.Where(o => o.CreateDate >= from);
            }
            if (filter.ToDate.HasValue)
            {
                var to = filter.ToDate.Value.Date.AddDays(1).AddSeconds(-1);
                query = query.Where(o => o.CreateDate <= to);
            }

            // Sắp xếp giống RADWebApp: Available -> Working -> khác, rồi theo Applicator/Seq
            var ordered = query
                .OrderBy(o => o.Status == "Available" ? 0 : (o.Status == "Working" ? 1 : 2))
                .ThenBy(o => o.Applicator)
                .ThenBy(o => o.Seq);

            var list = filter.Limit > 0
                ? await ordered.Take(filter.Limit).ToListAsync()
                : await ordered.ToListAsync();

            result.List = list;
            return result;
        }

        /// <summary>Đọc danh sách nhà cung cấp từ MES (TSCODE). Trả rỗng nếu lỗi để không chặn UI.</summary>
        public virtual async Task<List<string>> GetSupplierListAsync()
        {
            var result = new List<string>();
            try
            {
                var mesConn = GlobalHelper.MESConectionStringByCompanyID(GlobalHelper.CompanyID.GetValueOrDefault(16));
                string sql = @"SELECT DISTINCT CD_SYS_NOTE FROM TSCODE
                               WHERE CDGR_IDX = '2' AND CD_SYS_NOTE IS NOT NULL AND TRIM(CD_SYS_NOTE) != ''
                               ORDER BY CD_SYS_NOTE ASC";
                var ds = await MySQLHelper.FillDataSetBySQLAsync(mesConn, sql);
                if (ds != null && ds.Tables.Count > 0)
                {
                    foreach (System.Data.DataRow row in ds.Tables[0].Rows)
                    {
                        var val = row["CD_SYS_NOTE"]?.ToString()?.Trim();
                        if (!string.IsNullOrEmpty(val) && !result.Contains(val))
                        {
                            result.Add(val);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "EAMTool.GetSupplierList: cannot read supplier list from MES.");
            }
            return result;
        }

        /// <summary>Lấy lịch sử phiếu kiểm tra E01 từ MES TTOOLCHECK.</summary>
        public virtual async Task<BaseResult<EAMToolCheckHistory>> GetMaintenanceHistoryAsync(string applicator, string seq, int? sourceToolIdx, int? sourceToolMasterIdx)
        {
            var result = new BaseResult<EAMToolCheckHistory>();
            if (string.IsNullOrWhiteSpace(applicator) || string.IsNullOrWhiteSpace(seq))
            {
                result.StatusCode = 400;
                result.Message = "Applicator and SEQ are required.";
                return result;
            }
            try
            {
                var mesConn = GlobalHelper.MESConectionStringByCompanyID(GlobalHelper.CompanyID.GetValueOrDefault(16));
                const string sql = @"SELECT c.TTOOLCHECK_IDX, c.TOOL_HIS_IDX, c.TOOL_IDX,
    m.APPLICATOR, t.SEQ, c.TERMINAL_NO, c.CAR_TYPE, c.WIRE_TYPE,
    c.TERM_SUPPLIER, c.WIRE_SUPPLIER, c.STANDARD_COUNT, c.CURRENT_COUNT,
    c.FINAL_RESULT, c.STATUS, c.PREPARED_BY, c.UPDATE_DTM, h.WORK_DTM
FROM TTOOLCHECK c
INNER JOIN TTOOLHISTORY h ON h.TOOL_HIS_IDX = c.TOOL_HIS_IDX
INNER JOIN ttoolmaster2 t ON t.TOOLMASTER_IDX = h.TOOL_IDX
INNER JOIN TTOOLMASTER m ON m.TOOL_IDX = t.TOOL_IDX
WHERE m.APPLICATOR = @APPLICATOR
  AND t.SEQ = @SEQ
  AND (@SOURCE_TOOL_IDX IS NULL OR m.TOOL_IDX = @SOURCE_TOOL_IDX)
  AND (@SOURCE_TOOL_MASTER_IDX IS NULL OR t.TOOLMASTER_IDX = @SOURCE_TOOL_MASTER_IDX)
ORDER BY c.UPDATE_DTM DESC, c.TTOOLCHECK_IDX DESC LIMIT 100";
                result.List = await MySQLHelperV2.QueryToListAsync<EAMToolCheckHistory>(mesConn, sql,
                    new MySqlParameter("@SOURCE_TOOL_IDX", (object?)sourceToolIdx ?? DBNull.Value),
                    new MySqlParameter("@SOURCE_TOOL_MASTER_IDX", (object?)sourceToolMasterIdx ?? DBNull.Value));
                result.StatusCode = 200;
            }
            catch (Exception ex) { result.StatusCode = 500; result.Message = ex.Message; }
            return result;
        }

        /// <summary>Lấy toàn bộ cột chi tiết của một phiếu TTOOLCHECK.</summary>
        public virtual async Task<BaseResult<EAMToolCheckDetail>> GetMaintenanceDetailAsync(long checkId)
        {
            var result = new BaseResult<EAMToolCheckDetail>();
            try
            {
                var mesConn = GlobalHelper.MESConectionStringByCompanyID(GlobalHelper.CompanyID.GetValueOrDefault(16));
                const string sql = "SELECT * FROM TTOOLCHECK WHERE TTOOLCHECK_IDX = @CHECK_ID LIMIT 1";
                var rows = await MySQLHelperV2.QueryToListAsync<EAMToolCheckDetail>(mesConn, sql,
                    new MySqlParameter("@CHECK_ID", checkId));
                result.BaseModel = rows.FirstOrDefault();
                result.StatusCode = result.BaseModel == null ? 404 : 200;
                result.Message = result.BaseModel == null ? "Maintenance record not found." : null;
            }
            catch (Exception ex) { result.StatusCode = 500; result.Message = ex.Message; }
            return result;
        }

        /// <summary>
        /// Đồng bộ tool từ MES legacy (TTOOLMASTER LEFT JOIN ttoolmaster2, join TSCODE lấy Supplier)
        /// vào bảng ERP.EAMTool. Chỉ cập nhật field thuộc MES, giữ Name/Description/Note do người dùng nhập.
        /// </summary>
        public virtual async Task<BaseResult<EAMTool>> SyncFromMesAsync()
        {
            var result = new BaseResult<EAMTool>();
            try
            {
                var mesConn = GlobalHelper.MESConectionStringByCompanyID(GlobalHelper.CompanyID.GetValueOrDefault(16));

                string sql = @"
                    SELECT
                        m.TOOL_IDX            AS SourceToolIdx,
                        NULL                  AS SourceToolMasterIdx,
                        m.APPLICATOR          AS Applicator,
                        ''                    AS Seq,
                        m.TYPE                AS Type,
                        m.GAUGE               AS Gauge,
                        (SELECT CD_SYS_NOTE FROM TSCODE WHERE CD_IDX = m.TOO_SUPPLY AND CDGR_IDX = '2') AS Supplier,
                        NULL                  AS Status,
                        IFNULL(m.WK_CNT, 0)    AS WkCnt,
                        IFNULL(m.MAX_CNT, 0)   AS MaxCnt,
                        IFNULL(m.TOT_WK_CNT, 0) AS TotWkCnt,
                        m.SPP_NO              AS SppNo,
                        m.COPL_NOR            AS CoplNor,
                        m.ANVIL_NOR           AS AnvilNor,
                        m.COMB_CODE           AS CombCode,
                        m.DESC                AS Description,
                        m.CREATE_DTM          AS CreateDtm
                    FROM TTOOLMASTER m
                    UNION ALL
                    SELECT
                        m.TOOL_IDX            AS SourceToolIdx,
                        m2.TOOLMASTER_IDX     AS SourceToolMasterIdx,
                        m.APPLICATOR          AS Applicator,
                        IFNULL(m2.SEQ, '')    AS Seq,
                        m.TYPE                AS Type,
                        m.GAUGE               AS Gauge,
                        (SELECT CD_SYS_NOTE FROM TSCODE WHERE CD_IDX = m.TOO_SUPPLY AND CDGR_IDX = '2') AS Supplier,
                        IFNULL(m2.Status, 'Available') AS Status,
                        IFNULL(m2.WK_CNT, 0)    AS WkCnt,
                        IFNULL(m.MAX_CNT, 0)  AS MaxCnt,
                        IFNULL(m2.TOT_WK_CNT, 0) AS TotWkCnt,
                        m.SPP_NO              AS SppNo,
                        m.COPL_NOR            AS CoplNor,
                        m.ANVIL_NOR           AS AnvilNor,
                        m.COMB_CODE           AS CombCode,
                        m.DESC                AS Description,
                        m.CREATE_DTM          AS CreateDtm
                    FROM TTOOLMASTER m
                    INNER JOIN ttoolmaster2 m2 ON m.TOOL_IDX = m2.TOOL_IDX
                    WHERE TRIM(COALESCE(m2.SEQ, '')) <> ''
                    ORDER BY Applicator ASC, Seq ASC";

                var ds = await MySQLHelper.FillDataSetBySQLAsync(mesConn, sql);
                var tools = new List<EAMTool>();

                if (ds != null && ds.Tables.Count > 0)
                {
                    foreach (System.Data.DataRow row in ds.Tables[0].Rows)
                    {
                        var tool = new EAMTool
                        {
                            SourceToolIdx = row["SourceToolIdx"] != DBNull.Value ? Convert.ToInt32(row["SourceToolIdx"]) : null,
                            SourceToolMasterIdx = row["SourceToolMasterIdx"] != DBNull.Value ? Convert.ToInt32(row["SourceToolMasterIdx"]) : null,
                            Applicator = row["Applicator"]?.ToString(),
                            Seq = row["Seq"]?.ToString(),
                            Type = row["Type"]?.ToString(),
                            Gauge = row["Gauge"]?.ToString(),
                            Supplier = row["Supplier"] != DBNull.Value ? row["Supplier"]?.ToString() : null,
                            Status = row["Status"] != DBNull.Value ? row["Status"]?.ToString() : null,
                            WkCnt = row["WkCnt"] != DBNull.Value ? Convert.ToInt64(row["WkCnt"]) : 0,
                            MaxCnt = row["MaxCnt"] != DBNull.Value ? Convert.ToInt64(row["MaxCnt"]) : 0,
                            TotWkCnt = row["TotWkCnt"] != DBNull.Value ? Convert.ToInt64(row["TotWkCnt"]) : 0,
                            SppNo = row["SppNo"]?.ToString(),
                            CoplNor = row["CoplNor"]?.ToString(),
                            AnvilNor = row["AnvilNor"]?.ToString(),
                            CombCode = row["CombCode"]?.ToString(),
                            LastSyncDate = GlobalHelper.InitializationDateTime,
                            Active = true,
                            CompanyID = GlobalHelper.CompanyID
                        };

                        var desc = row["Description"]?.ToString();
                        tool.Description = desc;
                        tool.Name = !string.IsNullOrWhiteSpace(desc)
                            ? desc
                            : (!string.IsNullOrWhiteSpace(tool.Applicator) && !string.IsNullOrWhiteSpace(tool.Seq)
                                ? $"{tool.Applicator} ({tool.Seq})"
                                : tool.Applicator);
                        tool.Code = !string.IsNullOrWhiteSpace(tool.Applicator)
                            ? (string.IsNullOrWhiteSpace(tool.Seq) ? tool.Applicator : $"{tool.Applicator}-{tool.Seq}")
                            : $"TOOL-{tool.SourceToolIdx}";
                        tool.SourceSeq = tool.Seq;
                        tool.CreateDate = row["CreateDtm"] != DBNull.Value ? Convert.ToDateTime(row["CreateDtm"]) : null;

                        tools.Add(tool);
                    }
                }

                if (tools.Count == 0)
                {
                    result.StatusCode = 200;
                    result.Message = "No tool found in MES.";
                    result.List = new List<EAMTool>();
                    return result;
                }

                var masters = await _EAMToolRepository.GetByCondition(x =>
                    x.Active == true && string.IsNullOrWhiteSpace(x.Seq) && x.Applicator != null)
                    .ToListAsync();
                static string Key(string? value) => (value ?? string.Empty).Trim().ToUpperInvariant();
                var masterByKey = masters
                    .GroupBy(x => (Company: x.CompanyID, Applicator: Key(x.Applicator)))
                    .ToDictionary(x => x.Key, x => x.First());

                var masterTools = tools
                    .Where(x => string.IsNullOrWhiteSpace(x.Seq) &&
                        masterByKey.ContainsKey((x.CompanyID, Key(x.Applicator))))
                    .ToList();

                var seqRows = new List<EAMToolSeq>();
                foreach (var tool in tools.Where(x => !string.IsNullOrWhiteSpace(x.Seq)))
                {
                    var seq = tool.Seq!.Trim();
                    var directKey = (Company: tool.CompanyID, Applicator: Key(tool.Applicator));
                    EAMTool? master = masterByKey.TryGetValue(directKey, out var direct) ? direct : null;
                    var normalizedApplicator = master?.Applicator ?? tool.Applicator?.Trim();

                    if (master == null)
                    {
                        var suffix = $"-{seq}";
                        master = masters
                            .Where(x => x.CompanyID == tool.CompanyID &&
                                !string.IsNullOrWhiteSpace(x.Applicator) &&
                                Key(tool.Applicator) == Key(x.Applicator) + Key(suffix))
                            .OrderByDescending(x => x.Applicator!.Length)
                            .FirstOrDefault();
                        if (master != null) normalizedApplicator = master.Applicator;
                    }

                    if (master == null || string.IsNullOrWhiteSpace(normalizedApplicator))
                        continue;

                    seqRows.Add(new EAMToolSeq
                    {
                        Applicator = normalizedApplicator,
                        Seq = seq,
                        SourceToolMasterIdx = tool.SourceToolMasterIdx,
                        SourceSeq = tool.SourceSeq ?? seq,
                        Status = tool.Status,
                        WkCnt = tool.WkCnt,
                        TotWkCnt = tool.TotWkCnt,
                        LastSyncDate = tool.LastSyncDate,
                        ToolID = master.ID,
                        CompanyID = tool.CompanyID,
                        CompanyName = tool.CompanyName,
                        Active = true
                    });
                }

                var toolUpsert = await _EAMToolRepository.UpdateExistingFromMesAsync(masterTools);
                var seqUpsert = await _EAMToolSeqService.UpsertFromMesAsync(seqRows);

                result.StatusCode = 200;
                result.Count = toolUpsert.Inserted + toolUpsert.Updated + seqUpsert.Inserted + seqUpsert.Updated;
                result.Message = $"Đồng bộ thành công: Tool thêm {toolUpsert.Inserted}, cập nhật {toolUpsert.Updated}; SEQ thêm {seqUpsert.Inserted}, cập nhật {seqUpsert.Updated}.";
                result.List = await GetByCondition(o => o.Active == true && string.IsNullOrWhiteSpace(o.Seq))
                    .OrderByDescending(o => o.UpdateDate).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "EAMTool.SyncFromMes failed.");
                result.StatusCode = 500;
                result.Message = ex.Message;
            }
            return result;
        }
    }
}
