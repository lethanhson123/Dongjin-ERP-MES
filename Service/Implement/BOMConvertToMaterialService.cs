namespace Service.Implement
{
    public class BOMConvertToMaterialService : BaseService<BOMConvertToMaterial, IBOMConvertToMaterialRepository>
    , IBOMConvertToMaterialService
    {

        private readonly IBOMConvertToMaterialRepository _BOMConvertToMaterialRepository;
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IMaterialRepository _MaterialRepository;
        private readonly IMaterialConvertRepository _MaterialConvertRepository;
        private readonly IBOMRepository _BOMRepository;
        private readonly IBOMService _BOMService;
        private readonly IBOMDetailRepository _BOMDetailRepository;
        private readonly IBOMConvertToMaterialDetailRepository _BOMConvertToMaterialDetailRepository;

        public BOMConvertToMaterialService(IBOMConvertToMaterialRepository BOMConvertToMaterialRepository
            , IWebHostEnvironment WebHostEnvironment
            , IMaterialRepository MaterialRepository
            , IMaterialConvertRepository MaterialConvertRepository
            , IBOMRepository BOMRepository
            , IBOMService BOMService
            , IBOMDetailRepository BOMDetailRepository
            , IBOMConvertToMaterialDetailRepository BOMConvertToMaterialDetailRepository


            ) : base(BOMConvertToMaterialRepository)
        {
            _BOMConvertToMaterialRepository = BOMConvertToMaterialRepository;
            _WebHostEnvironment = WebHostEnvironment;
            _MaterialRepository = MaterialRepository;
            _MaterialConvertRepository = MaterialConvertRepository;
            _BOMRepository = BOMRepository;
            _BOMService = BOMService;
            _BOMDetailRepository = BOMDetailRepository;
            _BOMConvertToMaterialDetailRepository = BOMConvertToMaterialDetailRepository;
        }

        public override void InitializationSave(BOMConvertToMaterial model)
        {
            if (model.CompanyID > 0)
            {
                if (!string.IsNullOrEmpty(model.MaterialCode))
                {
                    model.Date = model.Date ?? GlobalHelper.InitializationDateTime;
                    model.Code = model.Code ?? GlobalHelper.InitializationDateTimeCode;
                    var Material = _MaterialRepository.GetByDescription(model.MaterialCode, model.CompanyID);
                    model.MaterialID = Material.ID;
                    model.MaterialName = model.MaterialName ?? Material.Code;
                    var ListBOM = new List<BOM>();
                    if (!string.IsNullOrEmpty(model.BOMECN))
                    {
                        ListBOM = _BOMRepository.GetByCondition(o => o.CompanyID == model.CompanyID && o.Active == true && o.MaterialCode == model.MaterialCode && o.Code == model.BOMECN).OrderByDescending(o => o.Date).ToList();
                    }
                    else
                    {
                        ListBOM = _BOMRepository.GetByCondition(o => o.CompanyID == model.CompanyID && o.Active == true && o.MaterialCode == model.MaterialCode).OrderByDescending(o => o.Date).ToList();
                    }
                    model.BOMECN = GlobalHelper.InitializationString;
                    var BOM = new BOM();
                    if (ListBOM.Count > 0)
                    {
                        BOM = ListBOM[0];
                    }
                    if (BOM != null && BOM.ID > 0)
                    {
                        model.BOMID = BOM.ID;
                        model.BOMECN = BOM.Code;
                        model.BOMVersion = BOM.Version;
                        model.Display = BOM.OriginalEquipmentManufacturer;
                    }
                }
            }
        }

        public override async Task<BaseResult<BOMConvertToMaterial>> SaveAsync(BaseParameter<BOMConvertToMaterial> BaseParameter)
        {
            var result = new BaseResult<BOMConvertToMaterial>();
            if (BaseParameter != null && BaseParameter.BaseModel != null && BaseParameter.BaseModel.CompanyID > 0 && !string.IsNullOrEmpty(BaseParameter.BaseModel.MaterialCode))
            {
                InitializationSave(BaseParameter.BaseModel);
                if (BaseParameter.BaseModel.ID > 0)
                {
                    result = await UpdateAsync(BaseParameter);
                }
                else
                {
                    result = await AddAsync(BaseParameter);
                }
                if (result.BaseModel.ID > 0)
                {
                    try
                    {
                        BaseParameter.BaseModel = result.BaseModel;
                        await SyncAsync(BaseParameter);
                    }
                    catch (Exception ex)
                    {
                        string mes = ex.Message;
                    }
                }
            }
            return result;
        }

        public async Task<BaseResult<BOMConvertToMaterial>> SaveAsync20261120(BaseParameter<BOMConvertToMaterial> BaseParameter,
            List<BOMConvertToMaterial> ListBOMConvertToMaterial, Func<int, int, Task> ReportProgress)
        {
            var result = new BaseResult<BOMConvertToMaterial>();
            if (BaseParameter == null || ListBOMConvertToMaterial == null || ListBOMConvertToMaterial.Count == 0)
            {
                return result;
            }

            bool isAll = (BaseParameter.CompanyID ?? 0) == 0;
            long djgCompanyID = GlobalHelper.CompanyID ?? 16;
            var Code = ListBOMConvertToMaterial[0].Code;
            // Bổ sung định mức cho toàn đợt, chỉ chạy một lần thay vì mỗi mã hàng một lần
            var sql = @"UPDATE BOMDetail SET QuantityActual=Quantity02 WHERE ParentID >0 AND QuantityActual IS NULL";
            await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);

            const int ChunkSize = 100;
            int processed = 0;
            for (int start = 0; start < ListBOMConvertToMaterial.Count; start += ChunkSize)
            {
                var ListChunk = ListBOMConvertToMaterial.Skip(start).Take(ChunkSize).ToList();
                var ListMaterialCode = ListChunk.Where(o => !string.IsNullOrEmpty(o.MaterialCode))
                    .Select(o => o.MaterialCode.Trim()).Distinct().ToList();

                // Khi chọn All, lấy BOM của mọi công ty để ưu tiên DJG rồi fallback BOM mới nhất
                var ListBOMCandidate = _BOMRepository.GetByCondition(o => (isAll ? o.CompanyID > 0 : o.CompanyID == BaseParameter.CompanyID)
                    && o.Active == true && ListMaterialCode.Contains(o.MaterialCode ?? string.Empty)).ToList();
                var CompanyByMaterialCode = new Dictionary<string, long>();
                foreach (var MaterialCode in ListMaterialCode)
                {
                    var ListBOMByCode = ListBOMCandidate.Where(o => o.MaterialCode == MaterialCode).ToList();
                    var CompanyID = BaseParameter.CompanyID ?? djgCompanyID;
                    if (isAll)
                    {
                        var BOM = ListBOMByCode.FirstOrDefault(o => o.CompanyID == djgCompanyID)
                            ?? ListBOMByCode.OrderByDescending(o => o.Date).FirstOrDefault();
                        CompanyID = BOM?.CompanyID ?? djgCompanyID;
                    }
                    CompanyByMaterialCode[MaterialCode] = CompanyID;
                }

                // Tra Material theo công ty đã resolve, một lần cho mỗi mã khác nhau
                var DictionaryMaterialByCode = new Dictionary<string, Material>();
                foreach (var MaterialCode in ListMaterialCode)
                {
                    DictionaryMaterialByCode[MaterialCode] = _MaterialRepository.GetByDescription(MaterialCode, CompanyByMaterialCode[MaterialCode]);
                }

                foreach (var item in ListChunk)
                {
                    if (string.IsNullOrEmpty(item.MaterialCode))
                    {
                        continue;
                    }
                    var MaterialCode = item.MaterialCode.Trim();
                    item.MaterialCode = MaterialCode;
                    var Material = DictionaryMaterialByCode.ContainsKey(MaterialCode) ? DictionaryMaterialByCode[MaterialCode] : new Material();
                    item.MaterialID = Material.ID;
                    var resolvedCompanyID = CompanyByMaterialCode[MaterialCode];
                    item.CompanyID = resolvedCompanyID;
                    item.MaterialName = item.MaterialName ?? Material.Code;
                    var BOMECNInput = item.BOMECN?.Trim();
                    item.BOMECN = GlobalHelper.InitializationString;
                    var ListBOMByCode = ListBOMCandidate.Where(o => o.MaterialCode == MaterialCode
                        && o.CompanyID == resolvedCompanyID).ToList();
                    var BOM = string.IsNullOrEmpty(BOMECNInput)
                        ? null
                        : ListBOMByCode.Where(o => o.Code == BOMECNInput).OrderByDescending(o => o.Date).FirstOrDefault();
                    if (BOM == null)
                    {
                        BOM = ListBOMByCode.OrderByDescending(o => o.Date).FirstOrDefault();
                    }
                    if (BOM != null && BOM.ID > 0)
                    {
                        item.BOMID = BOM.ID;
                        item.BOMECN = BOM.Code;
                        item.BOMVersion = BOM.Version;
                        item.Display = BOM.OriginalEquipmentManufacturer;
                        Console.WriteLine($"[BOMConvertToMaterial.Process] Selected MaterialCode={MaterialCode} RequestedECN={BOMECNInput ?? "<empty>"} ResolvedCompanyID={resolvedCompanyID} BOMID={BOM.ID} BOMCode={BOM.Code ?? "<empty>"} BOMVersion={BOM.Version ?? "<empty>"}");
                    }
                    else
                    {
                        item.Note = "Không tìm thấy BOM";
                        Console.WriteLine($"[BOMConvertToMaterial.Process] NoBOM MaterialCode={MaterialCode} RequestedECN={BOMECNInput ?? "<empty>"} ResolvedCompanyID={resolvedCompanyID} CandidatesForCompany={ListBOMByCode.Count}");
                    }
                    item.Date = item.Date ?? GlobalHelper.InitializationDateTime;
                    item.Code = item.Code ?? GlobalHelper.InitializationDateTimeCode;
                }

                var SelectedBOMIDs = ListChunk.Where(o => o.BOMID > 0).Select(o => o.BOMID.GetValueOrDefault()).Distinct().ToList();
                await _BOMService.SyncAutoCodeByBOMIDsAsync(SelectedBOMIDs, overwriteExisting: true);

                // AddRangeAsync không gọi Initialization như AddAsync; gọi để giữ nguyên audit fields
                foreach (var item in ListChunk)
                {
                    _BOMConvertToMaterialRepository.Initialization(item);
                }
                await AddRangeAsync(new BaseParameter<BOMConvertToMaterial> { List = ListChunk });

                // Đọc định mức của cả chunk bằng một truy vấn, kèm nhánh BOM liên quan khi bỏ tick Finish Goods
                var ListBOMID = ListChunk.Where(o => o.BOMID != null && o.BOMID > 0).Select(o => o.BOMID.GetValueOrDefault()).Distinct().ToList();
                var ListBOMDetailAll = _BOMDetailRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0) && o.Active == true).ToList();
                var BOMDetailByBOMID = ListBOMDetailAll.GroupBy(o => o.ParentID ?? 0).ToDictionary(o => o.Key, o => o.ToList());
                var ListBOMIDNeedRelated = ListChunk.Where(o => o.BOMID != null && o.BOMID > 0
                    && (!BOMDetailByBOMID.ContainsKey(o.BOMID.GetValueOrDefault()) || BOMDetailByBOMID[o.BOMID.GetValueOrDefault()].Count == 0)
                    && BaseParameter.Active != true).Select(o => o.BOMID.GetValueOrDefault()).Distinct().ToList();
                // Mỗi BOMID phải lấy đúng BOM liên quan của chính nó, không dùng chung cả chunk
                var RelatedDetailByBOMID = new Dictionary<long, List<BOMDetail>>();
                if (ListBOMIDNeedRelated.Count > 0)
                {
                    var ListBOMRelated = await _BOMRepository.GetByCondition(o => o.Active == true
                        && (ListBOMIDNeedRelated.Contains(o.ParentID ?? 0) || ListBOMIDNeedRelated.Contains(o.ParentID01 ?? 0)
                        || ListBOMIDNeedRelated.Contains(o.ParentID02 ?? 0) || ListBOMIDNeedRelated.Contains(o.ParentID03 ?? 0)
                        || ListBOMIDNeedRelated.Contains(o.ParentID04 ?? 0))).ToListAsync();
                    var ListBOMRelatedID = ListBOMRelated.Select(o => o.ID).Distinct().ToList();
                    var ListBOMDetailRelatedAll = _BOMDetailRepository.GetByCondition(o => ListBOMRelatedID.Contains(o.ParentID ?? 0) && o.Active == true).ToList();
                    var BOMDetailByRelatedID = ListBOMDetailRelatedAll.GroupBy(o => o.ParentID ?? 0).ToDictionary(o => o.Key, o => o.ToList());
                    foreach (var BOMID in ListBOMIDNeedRelated)
                    {
                        var ListRelatedIDOfBOM = ListBOMRelated.Where(o => o.ParentID == BOMID || o.ParentID01 == BOMID
                            || o.ParentID02 == BOMID || o.ParentID03 == BOMID || o.ParentID04 == BOMID)
                            .Select(o => o.ID).Distinct().ToList();
                        var ListDetailOfBOM = new List<BOMDetail>();
                        foreach (var RelatedID in ListRelatedIDOfBOM)
                        {
                            if (BOMDetailByRelatedID.ContainsKey(RelatedID))
                            {
                                ListDetailOfBOM.AddRange(BOMDetailByRelatedID[RelatedID]);
                            }
                        }
                        RelatedDetailByBOMID[BOMID] = ListDetailOfBOM;
                    }
                }

                var ListDetailToAdd = new List<BOMConvertToMaterialDetail>();
                var ListDetailMaterialID = new List<long?>();
                foreach (var item in ListChunk)
                {
                    if (item.ID <= 0 || item.BOMID <= 0 || item.Quantity <= 0 || string.IsNullOrEmpty(item.Code))
                    {
                        Console.WriteLine($"[BOMConvertToMaterial.Process] SkipDetailGeneration MaterialCode={item.MaterialCode ?? "<empty>"} ImportID={item.ID} BOMID={item.BOMID} Quantity={item.Quantity} BatchCode={item.Code ?? "<empty>"} Reason=PreconditionFailed");
                        continue;
                    }
                    var ListBOMDetail = BOMDetailByBOMID.ContainsKey(item.BOMID.GetValueOrDefault()) ? BOMDetailByBOMID[item.BOMID.GetValueOrDefault()] : new List<BOMDetail>();
                    bool usedRelatedDetails = false;
                    if (ListBOMDetail.Count == 0 && BaseParameter.Active != true && RelatedDetailByBOMID.ContainsKey(item.BOMID.GetValueOrDefault()))
                    {
                        ListBOMDetail = RelatedDetailByBOMID[item.BOMID.GetValueOrDefault()];
                        usedRelatedDetails = ListBOMDetail.Count > 0;
                    }
                    Console.WriteLine($"[BOMConvertToMaterial.Process] BOMDetails MaterialCode={item.MaterialCode} ImportID={item.ID} BOMID={item.BOMID} DirectCount={BOMDetailByBOMID.GetValueOrDefault(item.BOMID.GetValueOrDefault(), new List<BOMDetail>()).Count} RelatedCount={(usedRelatedDetails ? ListBOMDetail.Count : 0)} SelectedCount={ListBOMDetail.Count} UsedRelated={usedRelatedDetails} ActiveOption={BaseParameter.Active}");
                    foreach (var BOMDetail in ListBOMDetail)
                    {
                        var BOMConvertToMaterialDetail = new BOMConvertToMaterialDetail();
                        BOMConvertToMaterialDetail.FileName = item.FileName;
                        BOMConvertToMaterialDetail.Display = item.Display;
                        BOMConvertToMaterialDetail.Code = item.Code;
                        BOMConvertToMaterialDetail.ParentID = item.ID;
                        BOMConvertToMaterialDetail.ParentName = item.MaterialCode;
                        BOMConvertToMaterialDetail.Name = item.BOMECN;
                        BOMConvertToMaterialDetail.Description = item.BOMVersion;
                        BOMConvertToMaterialDetail.Quantity01 = item.Quantity;
                        BOMConvertToMaterialDetail.MaterialID = BOMDetail.MaterialID02;
                        BOMConvertToMaterialDetail.MaterialCode = BOMDetail.MaterialCode02;
                        BOMConvertToMaterialDetail.MaterialName = BOMDetail.MaterialName02;
                        var CategoryUnitName02 = "EA";
                        if (!string.IsNullOrEmpty(BOMDetail.Note) && BOMDetail.Note.Contains("WIRE"))
                        {
                            CategoryUnitName02 = "mm";
                        }
                        BOMDetail.CategoryUnitName02 = BOMDetail.CategoryUnitName02 ?? CategoryUnitName02;
                        BOMConvertToMaterialDetail.Note = BOMDetail.CategoryUnitName02;
                        BOMConvertToMaterialDetail.Quantity = BOMConvertToMaterialDetail.Quantity01 * BOMDetail.QuantityActual;
                        ListDetailToAdd.Add(BOMConvertToMaterialDetail);
                        ListDetailMaterialID.Add(BOMDetail.MaterialID02);
                    }
                }

                var OriginalDetailCountByImportID = ListDetailToAdd
                    .GroupBy(o => o.ParentID.GetValueOrDefault())
                    .ToDictionary(o => o.Key, o => o.Count());

                // Đọc cấu hình chuyển đổi một lần cho cả chunk rồi lọc theo MaterialID của từng dòng
                var ListMaterialIDConvert = ListDetailMaterialID.Where(o => o.HasValue && o > 0).Select(o => o.GetValueOrDefault()).Distinct().ToList();
                var ListMaterialConvert = await _MaterialConvertRepository.GetByCondition(o => ListMaterialIDConvert.Contains(o.ParentID ?? 0) && o.Active == true && o.Quantity > 0).ToListAsync();
                if (ListMaterialConvert.Count > 0)
                {
                    foreach (var item in ListChunk)
                    {
                        var ListDetailByParent = ListDetailToAdd.Where(o => o.ParentID == item.ID).ToList();
                        if (ListDetailByParent.Count == 0)
                        {
                            continue;
                        }
                        var ListMaterialIDOfRow = ListDetailByParent.Where(o => o.MaterialID != null && o.MaterialID > 0).Select(o => o.MaterialID.GetValueOrDefault()).Distinct().ToList();
                        var ListMaterialConvertOfRow = ListMaterialConvert.Where(o => ListMaterialIDOfRow.Contains(o.ParentID ?? 0)).ToList();
                        if (ListMaterialConvertOfRow.Count == 0)
                        {
                            continue;
                        }
                        var ListMaterialConvertParentName = ListMaterialConvertOfRow.Select(o => o.ParentName).Distinct().ToList();
                        foreach (var ParentName in ListMaterialConvertParentName)
                        {
                            var BOMConvertToMaterialDetail = ListDetailByParent.Where(o => o.MaterialCode == ParentName).FirstOrDefault();
                            if (BOMConvertToMaterialDetail != null)
                            {
                                var MaterialCode = GlobalHelper.InitializationString;
                                for (int i = ListDetailByParent.Count - 1; i >= 0; i--)
                                {
                                    var MaterialConvert = ListMaterialConvertOfRow.Where(o => o.ParentName == ParentName && o.Code == ListDetailByParent[i].MaterialCode).FirstOrDefault();
                                    if (MaterialConvert != null && MaterialConvert.ID > 0 && ListDetailByParent[i].MaterialCode != MaterialCode)
                                    {
                                        MaterialCode = ListDetailByParent[i].MaterialCode;
                                        if (MaterialCode != "HVMC2P12FV-22")
                                        {
                                            ListDetailByParent[i].Quantity = ListDetailByParent[i].Quantity - BOMConvertToMaterialDetail.Quantity * MaterialConvert.Quantity;
                                            if (ListDetailByParent[i].Quantity <= 0)
                                            {
                                                ListDetailToAdd.Remove(ListDetailByParent[i]);
                                                ListDetailByParent.RemoveAt(i);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                foreach (var item in ListChunk)
                {
                    var generatedCount = ListDetailToAdd.Count(o => o.ParentID == item.ID);
                    var originalCount = OriginalDetailCountByImportID.GetValueOrDefault(item.ID);
                    var reason = generatedCount == 0
                        ? originalCount == 0 ? "NoBOMDetailsOrPreconditionsFailed" : "AllRemovedByMaterialConversion"
                        : generatedCount < originalCount ? "SomeRemovedByMaterialConversion" : "Generated";
                    Console.WriteLine($"[BOMConvertToMaterial.Process] GeneratedDetails MaterialCode={item.MaterialCode ?? "<empty>"} ImportID={item.ID} BOMID={item.BOMID} BeforeConversion={originalCount} AfterConversion={generatedCount} Reason={reason}");
                }
                await _BOMConvertToMaterialDetailRepository.AddRangeAsync(ListDetailToAdd);

                // Báo theo từng mã thay vì cả chunk để UI có tiến độ trung gian
                foreach (var item in ListChunk)
                {
                    processed++;
                    if (ReportProgress != null)
                    {
                        await ReportProgress(processed, ListBOMConvertToMaterial.Count);
                    }
                }
            }

            // Tổng hợp chi tiết theo mã vật tư cho toàn đợt
            var ListSummaryDetail = await _BOMConvertToMaterialDetailRepository.GetByCondition(o => o.Code == Code && o.ParentID > 0).ToListAsync();
            var ListSummary = new List<BOMConvertToMaterialDetail>();
            foreach (var Group in ListSummaryDetail.GroupBy(o => o.MaterialCode))
            {
                var First = Group.FirstOrDefault();
                if (First != null)
                {
                    ListSummary.Add(new BOMConvertToMaterialDetail
                    {
                        Code = Code,
                        MaterialID = First.MaterialID,
                        MaterialCode = First.MaterialCode,
                        MaterialName = First.MaterialName,
                        Note = First.Note,
                        Quantity = Group.Sum(o => o.Quantity)
                    });
                }
            }
            await _BOMConvertToMaterialDetailRepository.AddRangeAsync(ListSummary);
            result.Message = Code;
            return result;
        }

        public virtual async Task<BaseResult<BOMConvertToMaterial>> SyncAsync(BaseParameter<BOMConvertToMaterial> BaseParameter)
        {
            var result = new BaseResult<BOMConvertToMaterial>();
            await SyncBOMConvertToMaterialDetailAsync(BaseParameter);
            return result;
        }

        public virtual async Task<BaseResult<BOMConvertToMaterial>> SyncBOMConvertToMaterialDetailAsync(BaseParameter<BOMConvertToMaterial> BaseParameter)
        {
            var result = new BaseResult<BOMConvertToMaterial>();
            if (BaseParameter.BaseModel != null)
            {
                if (BaseParameter.BaseModel.ID > 0)
                {
                    if (BaseParameter.BaseModel.BOMID > 0)
                    {
                        if (BaseParameter.BaseModel.Quantity > 0)
                        {
                            if (!string.IsNullOrEmpty(BaseParameter.BaseModel.Code))
                            {
                                var sql = @"UPDATE BOMDetail SET QuantityActual=Quantity02 WHERE ParentID >0 AND QuantityActual IS NULL";
                                await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);

                                var ListBOMConvertToMaterialDetail = new List<BOMConvertToMaterialDetail>();
                                var ListBOMDetail = _BOMDetailRepository.GetByCondition(o => o.ParentID == BaseParameter.BaseModel.BOMID && o.Active == true).ToList();
                                if (ListBOMDetail.Count == 0)
                                {
                                    if (BaseParameter.Active == true)
                                    {
                                    }
                                    else
                                    {
                                        var ListBOM = await _BOMRepository.GetByCondition(o => o.Active == true && (o.ParentID == BaseParameter.BaseModel.BOMID || o.ParentID01 == BaseParameter.BaseModel.BOMID || o.ParentID02 == BaseParameter.BaseModel.BOMID || o.ParentID03 == BaseParameter.BaseModel.BOMID || o.ParentID04 == BaseParameter.BaseModel.BOMID)).ToListAsync();
                                        var ListBOMID = ListBOM.Select(o => o.ID).Distinct().ToList();
                                        ListBOMDetail = _BOMDetailRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0) && o.Active == true).ToList();
                                    }
                                }
                                foreach (var BOMDetail in ListBOMDetail)
                                {
                                    var BOMConvertToMaterialDetail = new BOMConvertToMaterialDetail();
                                    BOMConvertToMaterialDetail.FileName = BaseParameter.BaseModel.FileName;
                                    BOMConvertToMaterialDetail.Display = BaseParameter.BaseModel.Display;
                                    BOMConvertToMaterialDetail.Code = BaseParameter.BaseModel.Code;
                                    BOMConvertToMaterialDetail.ParentID = BaseParameter.BaseModel.ID;
                                    BOMConvertToMaterialDetail.ParentName = BaseParameter.BaseModel.MaterialCode;
                                    BOMConvertToMaterialDetail.Name = BaseParameter.BaseModel.BOMECN;
                                    BOMConvertToMaterialDetail.Description = BaseParameter.BaseModel.BOMVersion;
                                    BOMConvertToMaterialDetail.Quantity01 = BaseParameter.BaseModel.Quantity;
                                    BOMConvertToMaterialDetail.MaterialID = BOMDetail.MaterialID02;
                                    BOMConvertToMaterialDetail.MaterialCode = BOMDetail.MaterialCode02;
                                    BOMConvertToMaterialDetail.MaterialName = BOMDetail.MaterialName02;
                                    var CategoryUnitName02 = "EA";
                                    if (!string.IsNullOrEmpty(BOMDetail.Note) && BOMDetail.Note.Contains("WIRE"))
                                    {
                                        CategoryUnitName02 = "mm";
                                    }
                                    BOMDetail.CategoryUnitName02 = BOMDetail.CategoryUnitName02 ?? CategoryUnitName02;
                                    BOMConvertToMaterialDetail.Note = BOMDetail.CategoryUnitName02;
                                    BOMConvertToMaterialDetail.Quantity = BOMConvertToMaterialDetail.Quantity01 * BOMDetail.QuantityActual;
                                    ListBOMConvertToMaterialDetail.Add(BOMConvertToMaterialDetail);
                                }

                                var ListBOMConvertToMaterialDetailMaterialID = ListBOMConvertToMaterialDetail.Select(o => o.MaterialID).Distinct().ToList();
                                var ListMaterialConvert = await _MaterialConvertRepository.GetByCondition(o => ListBOMConvertToMaterialDetailMaterialID.Contains(o.ParentID) && o.Active == true && o.Quantity > 0).ToListAsync();
                                if (ListMaterialConvert.Count > 0)
                                {
                                    var ListMaterialConvertParentName = ListMaterialConvert.Select(o => o.ParentName).Distinct().ToList();
                                    foreach (var ParentName in ListMaterialConvertParentName)
                                    {
                                        var BOMConvertToMaterialDetail = ListBOMConvertToMaterialDetail.Where(o => o.MaterialCode == ParentName).FirstOrDefault();
                                        if (BOMConvertToMaterialDetail != null)
                                        {
                                            var ListMaterialConvertCode = ListMaterialConvert.Where(o => o.ParentName == ParentName).Select(o => o.Code).Distinct().ToList();
                                            var MaterialCode = GlobalHelper.InitializationString;
                                            for (int i = ListBOMConvertToMaterialDetail.Count - 1; i >= 0; i--)
                                            {
                                                var MaterialConvert = ListMaterialConvert.Where(o => o.ParentName == ParentName && o.Code == ListBOMConvertToMaterialDetail[i].MaterialCode).FirstOrDefault();
                                                if (MaterialConvert != null && MaterialConvert.ID > 0)
                                                {
                                                    if (ListBOMConvertToMaterialDetail[i].MaterialCode != MaterialCode)
                                                    {
                                                        MaterialCode = ListBOMConvertToMaterialDetail[i].MaterialCode;
                                                        ListBOMConvertToMaterialDetail[i].Quantity = ListBOMConvertToMaterialDetail[i].Quantity - BOMConvertToMaterialDetail.Quantity * MaterialConvert.Quantity;
                                                        if (ListBOMConvertToMaterialDetail[i].Quantity <= 0)
                                                        {
                                                            ListBOMConvertToMaterialDetail.RemoveAt(i);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }

                                await _BOMConvertToMaterialDetailRepository.AddRangeAsync(ListBOMConvertToMaterialDetail);
                            }
                        }
                    }
                }
            }
            return result;
        }

        public virtual async Task<BaseResult<BOMConvertToMaterial>> ExportByCodeToExcelAsync(BaseParameter<BOMConvertToMaterial> BaseParameter)
        {
            var result = new BaseResult<BOMConvertToMaterial>();
            result.List = new List<BOMConvertToMaterial>();
            if (!string.IsNullOrEmpty(BaseParameter.Code))
            {
                BaseParameter.Code = BaseParameter.Code.Trim();
                var ListBOMConvertToMaterialDetail = await _BOMConvertToMaterialDetailRepository.GetByCondition(o => o.Code == BaseParameter.Code).ToListAsync();
                var ListImport = await GetByCondition(o => o.Code == BaseParameter.Code).ToListAsync();
                var ListBOMID = ListImport.Where(o => o.BOMID > 0).Select(o => o.BOMID.GetValueOrDefault()).Distinct().ToList();
                var ListBOM = await _BOMRepository.GetByCondition(o => ListBOMID.Contains(o.ID)).ToListAsync();
                var ListBOMDetail = await _BOMDetailRepository.GetByCondition(o => ListBOMID.Contains(o.ParentID ?? 0) && o.Active == true).ToListAsync();
                var ListBOMIDNeedRelated = ListBOMID.Where(o => !ListBOMDetail.Any(p => p.ParentID == o)).ToList();
                var ListBOMRelated = await _BOMRepository.GetByCondition(o => o.Active == true
                    && (ListBOMIDNeedRelated.Contains(o.ParentID ?? 0) || ListBOMIDNeedRelated.Contains(o.ParentID01 ?? 0)
                    || ListBOMIDNeedRelated.Contains(o.ParentID02 ?? 0) || ListBOMIDNeedRelated.Contains(o.ParentID03 ?? 0)
                    || ListBOMIDNeedRelated.Contains(o.ParentID04 ?? 0))).ToListAsync();
                var ListRelatedID = ListBOMRelated.Select(o => o.ID).Distinct().ToList();
                var ListBOMDetailRelated = await _BOMDetailRepository.GetByCondition(o => ListRelatedID.Contains(o.ParentID ?? 0) && o.Active == true).ToListAsync();
                var PartNoByDetailID = new Dictionary<long, string>();
                var PartNoByMaterialCode = new Dictionary<string, List<string>>();
                var VehicleByDetailID = new Dictionary<long, string>();
                foreach (var Import in ListImport)
                {
                    var Vehicle = ListBOM.Where(o => o.ID == Import.BOMID).Select(o => o.Code05).FirstOrDefault();
                    var ListDetailOfBOM = ListBOMDetail.Where(o => o.ParentID == Import.BOMID).ToList();
                    if (Import.BOMID > 0 && ListDetailOfBOM.Count == 0)
                    {
                        var ListRelatedIDOfBOM = ListBOMRelated.Where(o => o.ParentID == Import.BOMID || o.ParentID01 == Import.BOMID
                            || o.ParentID02 == Import.BOMID || o.ParentID03 == Import.BOMID || o.ParentID04 == Import.BOMID)
                            .Select(o => o.ID).ToList();
                        ListDetailOfBOM = ListBOMDetailRelated.Where(o => ListRelatedIDOfBOM.Contains(o.ParentID ?? 0)).ToList();
                    }
                    foreach (var Detail in ListBOMConvertToMaterialDetail.Where(o => o.ParentID == Import.ID))
                    {
                        var ListPartNo = ListDetailOfBOM.Where(o => o.MaterialID02 == Detail.MaterialID && o.MaterialCode02 == Detail.MaterialCode
                            && !string.IsNullOrWhiteSpace(o.Name)).Select(o => o.Name).Distinct().ToList();
                        if (ListPartNo.Count > 1)
                        {
                            ListPartNo = ListPartNo.Where(o => o != Detail.MaterialCode).ToList();
                        }
                        PartNoByDetailID[Detail.ID] = string.Join(", ", ListPartNo);
                        if (!string.IsNullOrEmpty(Detail.MaterialCode))
                        {
                            if (!PartNoByMaterialCode.ContainsKey(Detail.MaterialCode))
                            {
                                PartNoByMaterialCode[Detail.MaterialCode] = new List<string>();
                            }
                            PartNoByMaterialCode[Detail.MaterialCode].AddRange(ListPartNo);
                        }
                        VehicleByDetailID[Detail.ID] = Vehicle ?? string.Empty;
                    }
                }
                foreach (var Summary in ListBOMConvertToMaterialDetail.Where(o => o.ParentID == null || o.ParentID <= 0))
                {
                    if (!string.IsNullOrEmpty(Summary.MaterialCode) && PartNoByMaterialCode.ContainsKey(Summary.MaterialCode))
                    {
                        var ListPartNo = PartNoByMaterialCode[Summary.MaterialCode].Distinct().ToList();
                        if (ListPartNo.Count > 1)
                        {
                            ListPartNo = ListPartNo.Where(o => o != Summary.MaterialCode).ToList();
                        }
                        PartNoByDetailID[Summary.ID] = string.Join(", ", ListPartNo);
                    }
                }
                string fileName = "BOMConvertToMaterial-" + GlobalHelper.InitializationDateTimeCode0001 + ".xlsx";
                var streamExport = new MemoryStream();
                InitializationExcel(ListBOMConvertToMaterialDetail, PartNoByDetailID, VehicleByDetailID, streamExport);
                var physicalPathCreate = Path.Combine(_WebHostEnvironment.WebRootPath, GlobalHelper.Download, fileName);
                using (var stream = new FileStream(physicalPathCreate, FileMode.Create))
                {
                    streamExport.CopyTo(stream);
                }
                result.Message = GlobalHelper.URLSite + "/" + GlobalHelper.Download + "/" + fileName;

            }
            return result;
        }

        private void InitializationExcel(List<BOMConvertToMaterialDetail> list, Dictionary<long, string> PartNoByDetailID, Dictionary<long, string> VehicleByDetailID, MemoryStream streamExport)
        {
            using (var package = new ExcelPackage(streamExport))
            {
                var workSheet = package.Workbook.Worksheets.Add("BOM Convert To Material");
                int row = 1;
                int column = 1;
                workSheet.Cells[row, column].Value = "OEM";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Vehicle";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Code";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Quantity";
                column = column + 1;
                workSheet.Cells[row, column].Value = "ECN";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Version";
                column = column + 1;
                workSheet.Cells[row, column].Value = "DONGJIN";
                column = column + 1;
                workSheet.Cells[row, column].Value = "PART NO";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Quantity";
                column = column + 1;
                workSheet.Cells[row, column].Value = "Unit";

                for (int i = 1; i <= column; i++)
                {
                    workSheet.Cells[1, i].Style.Font.Bold = true;
                    workSheet.Cells[1, i].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    workSheet.Cells[1, i].Style.Font.Name = "Times New Roman";
                    workSheet.Cells[1, i].Style.Font.Size = 12;
                    workSheet.Cells[1, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    workSheet.Cells[1, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }
                row = row + 1;
                list = list.OrderBy(o => o.ParentID).ThenBy(o => o.MaterialCode).ToList();
                foreach (BOMConvertToMaterialDetail item in list)
                {
                    workSheet.Cells[row, 1].Value = item.Display;
                    workSheet.Cells[row, 2].Value = VehicleByDetailID.ContainsKey(item.ID) ? VehicleByDetailID[item.ID] : string.Empty;
                    workSheet.Cells[row, 3].Value = item.ParentName;
                    workSheet.Cells[row, 4].Value = item.Quantity01;
                    workSheet.Cells[row, 5].Value = item.Name;
                    workSheet.Cells[row, 6].Value = item.Description;
                    workSheet.Cells[row, 7].Value = item.MaterialCode;
                    workSheet.Cells[row, 8].Value = PartNoByDetailID.ContainsKey(item.ID) ? PartNoByDetailID[item.ID] : string.Empty;
                    workSheet.Cells[row, 9].Value = item.Quantity;
                    workSheet.Cells[row, 10].Value = item.Note;

                    for (int i = 1; i <= column; i++)
                    {
                        workSheet.Cells[row, i].Style.Font.Name = "Times New Roman";
                        workSheet.Cells[row, i].Style.Font.Size = 12;
                        workSheet.Cells[row, i].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        workSheet.Cells[row, i].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    }
                    row = row + 1;
                }
                for (int i = 1; i <= column; i++)
                {
                    workSheet.Column(i).AutoFit();
                }
                package.Save();
            }
            streamExport.Position = 0;
        }
        public virtual async Task<BaseResult<BOMConvertToMaterial>> GetByBegin_EndToListAsync(BaseParameter<BOMConvertToMaterial> BaseParameter)
        {
            var result = new BaseResult<BOMConvertToMaterial>();
            BaseParameter.DateBegin = BaseParameter.DateBegin ?? GlobalHelper.InitializationDateTime;
            BaseParameter.DateEnd = BaseParameter.DateEnd ?? BaseParameter.DateBegin.Value.AddDays(1);
            result.List = await GetByCondition(o => o.Date != null && o.Date.Value.Date >= BaseParameter.DateBegin.Value.Date && o.Date.Value.Date <= BaseParameter.DateEnd.Value.Date).ToListAsync();
            return result;
        }

    }
}

