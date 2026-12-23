namespace Service.Implement
{
    public class WarehouseStockService : BaseService<WarehouseStock, IWarehouseStockRepository>
    , IWarehouseStockService
    {
        private readonly IWebHostEnvironment _WebHostEnvironment;
        private readonly IWarehouseStockDetailService _WarehouseStockDetailService;
        private readonly IWarehouseStockRepository _WarehouseStockRepository;
        private readonly IWarehouseInputRepository _WarehouseInputRepository;
        private readonly IWarehouseInputDetailRepository _WarehouseInputDetailRepository;
        private readonly IWarehouseOutputRepository _WarehouseOutputRepository;
        private readonly IWarehouseInputDetailBarcodeRepository _WarehouseInputDetailBarcodeRepository;
        private readonly IWarehouseOutputDetailBarcodeRepository _WarehouseOutputDetailBarcodeRepository;
        private readonly ICategoryDepartmentRepository _CategoryDepartmentRepository;
        private readonly IMaterialRepository _MaterialRepository;
        private readonly IInvoiceInputRepository _InvoiceInputRepository;
        private readonly IInvoiceInputDetailRepository _InvoiceInputDetailRepository;
        private readonly IWarehouseRequestRepository _WarehouseRequestRepository;
        private readonly IBOMRepository _BOMRepository;

        public WarehouseStockService(IWarehouseStockRepository WarehouseStockRepository
            , IWebHostEnvironment WebHostEnvironment
            , IWarehouseStockDetailService WarehouseStockDetailService
            , IWarehouseInputRepository warehouseInputRepository
            , IWarehouseInputDetailRepository WarehouseInputDetailRepository
            , IWarehouseOutputRepository warehouseOutputRepository
            , IWarehouseInputDetailBarcodeRepository WarehouseInputDetailBarcodeRepository
            , IWarehouseOutputDetailBarcodeRepository WarehouseOutputDetailBarcodeRepository
            , ICategoryDepartmentRepository categoryDepartmentRepository
            , IMaterialRepository materialRepository
            , IInvoiceInputRepository InvoiceInputRepository
            , IInvoiceInputDetailRepository InvoiceInputDetailRepository
            , IWarehouseRequestRepository WarehouseRequestRepository
            , IBOMRepository BOMRepository


            ) : base(WarehouseStockRepository)
        {
            _WebHostEnvironment = WebHostEnvironment;
            _WarehouseStockDetailService = WarehouseStockDetailService;
            _WarehouseStockRepository = WarehouseStockRepository;
            _WarehouseInputRepository = warehouseInputRepository;
            _WarehouseInputDetailRepository = WarehouseInputDetailRepository;
            _WarehouseOutputRepository = warehouseOutputRepository;
            _WarehouseInputDetailBarcodeRepository = WarehouseInputDetailBarcodeRepository;
            _WarehouseOutputDetailBarcodeRepository = WarehouseOutputDetailBarcodeRepository;
            _CategoryDepartmentRepository = categoryDepartmentRepository;
            _MaterialRepository = materialRepository;
            _InvoiceInputRepository = InvoiceInputRepository;
            _InvoiceInputDetailRepository = InvoiceInputDetailRepository;
            _WarehouseRequestRepository = WarehouseRequestRepository;
            _BOMRepository = BOMRepository;

        }
        public override void InitializationSave(WarehouseStock model)
        {
            BaseInitialization(model);
            model.Action = model.Action ?? 1;
            model.Active = model.Active ?? true;
            model.CategoryDepartmentID = model.CategoryDepartmentID ?? 0;
            if (model.CategoryDepartmentID > 0)
            {
                var CategoryDepartment = _CategoryDepartmentRepository.GetByID(model.CategoryDepartmentID.Value);
                model.CategoryDepartmentName = CategoryDepartment.Name;
                model.CompanyID = CategoryDepartment.CompanyID;
            }
            model.CompanyID = model.CompanyID ?? GlobalHelper.CompanyID;
            if (!string.IsNullOrEmpty(model.Code))
            {
                var Material = _MaterialRepository.GetByDescription(model.Code, model.CompanyID);
                model.ParentID = Material.ID;
            }
            if (model.ParentID > 0)
            {
                var Parent = _MaterialRepository.GetByID(model.ParentID.Value);
                model.Code = Parent.Code;
                model.ParentName = Parent.Name;
                model.Name = Parent.Name;
                model.FileName = Parent.CategoryLineName;
                model.Description = model.Description ?? Parent.CategoryLocationName;
            }


            model.QuantityInput00 = model.QuantityInput00 ?? 0;
            model.QuantityOutput00 = model.QuantityOutput00 ?? 0;
            model.Quantity00 = model.Quantity00 ?? model.QuantityInput00 - model.QuantityOutput00;
            model.QuantityBegin = model.QuantityBegin ?? 0;
            model.QuantityEnd = model.QuantityBegin + model.Quantity00;

        }
        public virtual WarehouseStock SetModelByModelCheck(WarehouseStock Model, WarehouseStock ModelCheck)
        {
            if (ModelCheck != null)
            {
                if (ModelCheck.ID > 0)
                {
                    Model.ID = ModelCheck.ID;
                    Model.CreateUserID = ModelCheck.CreateUserID;
                    Model.CreateUserName = ModelCheck.CreateUserName;
                    Model.CreateUserCode = ModelCheck.CreateUserCode;
                    Model.CreateDate = ModelCheck.CreateDate;
                    Model.Active = Model.Active ?? ModelCheck.Active;
                    Model.SortOrder = Model.SortOrder ?? ModelCheck.SortOrder;
                    switch (Model.ProductionOrderID)
                    {
                        case 0:
                            Model.QuantityInput00 = Model.QuantityInput00 + ModelCheck.QuantityInput00;
                            Model.QuantityOutput00 = ModelCheck.QuantityOutput00;
                            break;
                        case 1:
                            Model.QuantityInput00 = ModelCheck.QuantityInput00;
                            Model.QuantityOutput00 = Model.QuantityOutput00 + ModelCheck.QuantityOutput00;
                            break;
                    }
                    //switch (Model.Action)
                    //{
                    //    case 3:
                    //        Model.Quantity01 = ModelCheck.Quantity01;
                    //        break;
                    //}
                }
            }
            return Model;
        }
        public override async Task<BaseResult<WarehouseStock>> SaveAsync(BaseParameter<WarehouseStock> BaseParameter)
        {
            var result = new BaseResult<WarehouseStock>();
            InitializationSave(BaseParameter.BaseModel);
            var ModelCheck = await GetByCondition(o => o.Code == BaseParameter.BaseModel.Code && o.CategoryDepartmentID == BaseParameter.BaseModel.CategoryDepartmentID && o.Action == BaseParameter.BaseModel.Action && o.Year == BaseParameter.BaseModel.Year && o.Month == BaseParameter.BaseModel.Month && o.Day == BaseParameter.BaseModel.Day).FirstOrDefaultAsync();
            SetModelByModelCheck(BaseParameter.BaseModel, ModelCheck);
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
                }
                catch (Exception ex)
                {
                    string mes = ex.Message;
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseStock>> GetByCompanyIDAndCategoryDepartmentIDAndYearAndMonthAndDayAndActionToListAsync(BaseParameter<WarehouseStock> BaseParameter)
        {
            var result = new BaseResult<WarehouseStock>();
            result.List = new List<WarehouseStock>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.CategoryDepartmentID > 0 && BaseParameter.Action > 0)
            {
                if (BaseParameter.Action == 1 && BaseParameter.CategoryDepartmentID > 0)
                {
                    result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Action == BaseParameter.Action && o.Year == BaseParameter.Year && o.Month == BaseParameter.Month && o.Day == BaseParameter.Day && o.Active == BaseParameter.Active).OrderByDescending(o => o.QuantityOutput00).ToListAsync();
                }
                if (BaseParameter.Action == 2)
                {
                    result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Action == BaseParameter.Action && o.Year == BaseParameter.Year && o.Month == BaseParameter.Month && o.Day == BaseParameter.Day).OrderBy(o => o.Display).ThenBy(o => o.Code).ToListAsync();
                }
                if (BaseParameter.Action == 3)
                {
                    result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Action == BaseParameter.Action).OrderByDescending(o => o.Quantity02).ThenByDescending(o => o.Quantity01).ToListAsync();
                }
                if (BaseParameter.Action == 4)
                {
                    result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.Action == BaseParameter.Action).OrderBy(o => o.Code).ToListAsync();
                    if (BaseParameter.Active == true)
                    {
                        if (result.List.Count > 0)
                        {
                            var ListWarehouseStockID = result.List.Select(o => o.ID).ToList();
                            var ListWarehouseStockDetail = await _WarehouseStockDetailService.GetByCondition(o => ListWarehouseStockID.Contains(o.ParentID ?? 0) && o.Quantity > 0).ToListAsync();
                            if (ListWarehouseStockDetail.Count > 0)
                            {
                                var ListWarehouseStockDetailID = ListWarehouseStockDetail.Select(o => o.ParentID ?? 0).Distinct().ToList();
                                result.List = result.List.Where(o => ListWarehouseStockDetailID.Contains(o.ID)).ToList();
                            }
                            else
                            {
                                result.List = new List<WarehouseStock>();
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseStockByMaterial>> GetStockByMaterialRealtimeToListAsync(BaseParameter<WarehouseStock> BaseParameter)
        {
            var result = new BaseResult<WarehouseStockByMaterial>();
            result.List = new List<WarehouseStockByMaterial>();
            if (BaseParameter.CategoryDepartmentID > 0)
            {
                var SearchStringPreFilter = string.Empty;
                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    SearchStringPreFilter = BaseParameter.SearchString.Trim();
                }
                var ListMaterialSearchID = new List<long?>();
                if (!string.IsNullOrEmpty(SearchStringPreFilter))
                {
                    if (BaseParameter.CompanyID > 0)
                    {
                        var ListMaterialSearch = await _MaterialRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID && (o.Code.Contains(SearchStringPreFilter) || o.Name.Contains(SearchStringPreFilter) || o.CategoryFamilyName.Contains(SearchStringPreFilter))).ToListAsync();
                        ListMaterialSearchID = ListMaterialSearch.Select(o => (long?)o.ID).Distinct().ToList();
                    }
                    else
                    {
                        var ListMaterialSearch = await _MaterialRepository.GetByCondition(o => o.Active == true && (o.Code.Contains(SearchStringPreFilter) || o.Name.Contains(SearchStringPreFilter) || o.CategoryFamilyName.Contains(SearchStringPreFilter))).ToListAsync();
                        ListMaterialSearchID = ListMaterialSearch.Select(o => (long?)o.ID).Distinct().ToList();
                    }
                }
                // Chỉ lấy barcode đang hoạt động thuộc kho đang chọn.
                var QueryBarcode = _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.IsStock != true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.MaterialID > 0 && (o.Quantity ?? 0) - (o.QuantityOutput ?? 0) != 0);
                if (!string.IsNullOrEmpty(SearchStringPreFilter))
                {
                    if (ListMaterialSearchID.Count > 0)
                    {
                        QueryBarcode = QueryBarcode.Where(o => ListMaterialSearchID.Contains(o.MaterialID) || o.MaterialName.Contains(SearchStringPreFilter) || o.OriginalEquipmentManufacturer.Contains(SearchStringPreFilter) || o.CategoryLocationName.Contains(SearchStringPreFilter));
                    }
                    else
                    {
                        QueryBarcode = QueryBarcode.Where(o => o.MaterialName.Contains(SearchStringPreFilter) || o.OriginalEquipmentManufacturer.Contains(SearchStringPreFilter) || o.CategoryLocationName.Contains(SearchStringPreFilter));
                    }
                }
                if (BaseParameter.IsSplitLocation == true)
                {
                    // DB tổng hợp nhóm theo cặp MaterialID và CategoryLocationName khi có yêu cầu phân tách vị trí
                    var ListStockGroupWithLocation = await QueryBarcode.GroupBy(o => new { o.MaterialID, CategoryLocationName = o.CategoryLocationName ?? string.Empty }).Select(o => new
                    {
                        MaterialID = o.Key.MaterialID,
                        CategoryLocationName = o.Key.CategoryLocationName,
                        QuantityInput00 = o.Sum(x => x.Quantity),
                        QuantityOutput00 = o.Sum(x => x.QuantityOutput),
                        DateScan = o.Min(x => x.DateScan)
                    }).ToListAsync();
                    if (ListStockGroupWithLocation.Count > 0)
                    {
                        var ListMaterialID = ListStockGroupWithLocation.Select(o => o.MaterialID).Distinct().ToList();
                        var ListMaterial = new List<Material>();
                        if (BaseParameter.GeneralID > 0)
                        {
                            ListMaterial = await _MaterialRepository.GetByCondition(o => ListMaterialID.Contains(o.ID) && o.CategoryFamilyID == BaseParameter.GeneralID).ToListAsync();
                        }
                        else
                        {
                            ListMaterial = await _MaterialRepository.GetByCondition(o => ListMaterialID.Contains(o.ID)).ToListAsync();
                        }
                        ListMaterialID = ListMaterial.Select(o => (long?)o.ID).Distinct().ToList();
                        var ListBarcodeInfo = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.IsStock != true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && ListMaterialID.Contains(o.MaterialID) && (o.Quantity ?? 0) - (o.QuantityOutput ?? 0) != 0).Select(o => new
                        {
                            o.ID,
                            o.ParentID,
                            o.MaterialID,
                            o.OriginalEquipmentManufacturer,
                            CategoryLocationName = o.CategoryLocationName ?? string.Empty
                        }).ToListAsync();
                        // Lấy supplier theo luồng chứng từ để dùng cho bước build dòng stock.
                        var ListWarehouseInputID = ListBarcodeInfo.Where(o => o.ParentID > 0).Select(o => o.ParentID.Value).Distinct().ToList();
                        var InvoiceInputIDByWarehouseInputID = new Dictionary<long, long>();
                        if (ListWarehouseInputID.Count > 0)
                        {
                            var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => ListWarehouseInputID.Contains(o.ID)).Select(o => new { o.ID, o.InvoiceInputID }).ToListAsync();
                            foreach (var WarehouseInput in ListWarehouseInput)
                            {
                                if (WarehouseInput.InvoiceInputID > 0)
                                {
                                    InvoiceInputIDByWarehouseInputID[WarehouseInput.ID] = WarehouseInput.InvoiceInputID.Value;
                                }
                            }
                        }
                        var ListInvoiceInputID = InvoiceInputIDByWarehouseInputID.Values.Distinct().ToList();
                        var InvoiceInputByID = new Dictionary<long, InvoiceInput>();
                        if (ListInvoiceInputID.Count > 0)
                        {
                            var ListInvoiceInput = await _InvoiceInputRepository.GetByCondition(o => ListInvoiceInputID.Contains(o.ID)).ToListAsync();
                            InvoiceInputByID = ListInvoiceInput.ToDictionary(o => o.ID);
                        }
                        var BarcodeInfoByMaterialLocation = ListBarcodeInfo.GroupBy(o => new { o.MaterialID, o.CategoryLocationName }).ToDictionary(o => o.Key, o => o.ToList());
                        var MaterialByID = ListMaterial.ToDictionary(o => (long?)o.ID);
                        foreach (var StockGroup in ListStockGroupWithLocation)
                        {
                            if (MaterialByID.TryGetValue(StockGroup.MaterialID, out var Material) && Material != null)
                            {
                                var KeyLocation = new { MaterialID = StockGroup.MaterialID, CategoryLocationName = StockGroup.CategoryLocationName };
                                BarcodeInfoByMaterialLocation.TryGetValue(KeyLocation, out var ListBarcodeSub);
                                if (ListBarcodeSub != null && ListBarcodeSub.Count > 0)
                                {
                                    var WarehouseStock = new WarehouseStockByMaterial();
                                    WarehouseStock.ID = Material.ID;
                                    WarehouseStock.ParentID = Material.ID;
                                    WarehouseStock.CompanyID = BaseParameter.CompanyID;
                                    WarehouseStock.CategoryDepartmentID = BaseParameter.CategoryDepartmentID;
                                    WarehouseStock.Action = BaseParameter.Action;
                                    WarehouseStock.Code = Material.Code;
                                    WarehouseStock.Name = Material.Name;
                                    WarehouseStock.CategoryFamilyID = Material.CategoryFamilyID;
                                    WarehouseStock.CategoryFamilyName = Material.CategoryFamilyName;
                                    WarehouseStock.QuantitySNP = Material.QuantitySNP != null ? (decimal?)Material.QuantitySNP.Value : null;
                                    // Lấy supplier theo luồng chứng từ của barcode cùng vị trí
                                    var ListSupplierIDSub = new List<long>();
                                    var ListSupplierNameSub = new List<string>();
                                    foreach (var Barcode in ListBarcodeSub)
                                    {
                                        if (Barcode.ParentID > 0 && InvoiceInputIDByWarehouseInputID.TryGetValue(Barcode.ParentID.Value, out var InvoiceInputID))
                                        {
                                            if (InvoiceInputByID.TryGetValue(InvoiceInputID, out var InvoiceInput))
                                            {
                                                if (InvoiceInput.SupplierID > 0 && !ListSupplierIDSub.Contains(InvoiceInput.SupplierID.Value))
                                                {
                                                    ListSupplierIDSub.Add(InvoiceInput.SupplierID.Value);
                                                }
                                                if (!string.IsNullOrEmpty(InvoiceInput.SupplierName) && !ListSupplierNameSub.Contains(InvoiceInput.SupplierName))
                                                {
                                                    ListSupplierNameSub.Add(InvoiceInput.SupplierName);
                                                }
                                            }
                                        }
                                    }
                                    ListSupplierIDSub = ListSupplierIDSub.Distinct().OrderBy(o => o).ToList();
                                    ListSupplierNameSub = ListSupplierNameSub.Distinct().OrderBy(o => o).ToList();
                                    WarehouseStock.SupplierID = ListSupplierIDSub.Count > 0 ? ListSupplierIDSub[0] : null;
                                    WarehouseStock.SupplierName = ListSupplierNameSub.Count > 0 ? string.Join(",", ListSupplierNameSub) : null;
                                    WarehouseStock.QuantityInput00 = StockGroup.QuantityInput00;
                                    WarehouseStock.QuantityOutput00 = StockGroup.QuantityOutput00;
                                    WarehouseStock.Quantity00 = WarehouseStock.QuantityInput00 - WarehouseStock.QuantityOutput00;
                                    WarehouseStock.FileName = string.Join(",", ListBarcodeSub.Where(o => !string.IsNullOrEmpty(o.OriginalEquipmentManufacturer)).Select(o => o.OriginalEquipmentManufacturer).Distinct().OrderBy(o => o).ToList());
                                    WarehouseStock.Description = StockGroup.CategoryLocationName;
                                    WarehouseStock.DateScan = StockGroup.DateScan;
                                    result.List.Add(WarehouseStock);
                                }
                            }
                        }
                        result.List = result.List.OrderByDescending(o => o.QuantityOutput00).ToList();
                    }
                }
                else
                {
                    // DB tổng hợp trước để tránh load toàn bộ barcode về API. Group chỉ theo MaterialID để mỗi vật liệu chỉ còn một dòng.
                    var ListStockGroup = await QueryBarcode.GroupBy(o => o.MaterialID).Select(o => new
                        {
                            MaterialID = o.Key,
                            QuantityInput00 = o.Sum(x => x.Quantity),
                            QuantityOutput00 = o.Sum(x => x.QuantityOutput),
                            DateScan = o.Min(x => x.DateScan)
                        }).ToListAsync();
                    if (ListStockGroup.Count > 0)
                    {
                        var ListMaterialID = ListStockGroup.Select(o => o.MaterialID).Distinct().ToList();
                        var ListMaterial = new List<Material>();
                        if (BaseParameter.GeneralID > 0)
                        {
                            ListMaterial = await _MaterialRepository.GetByCondition(o => ListMaterialID.Contains(o.ID) && o.CategoryFamilyID == BaseParameter.GeneralID).ToListAsync();
                        }
                        else
                        {
                            ListMaterial = await _MaterialRepository.GetByCondition(o => ListMaterialID.Contains(o.ID)).ToListAsync();
                        }
                        ListMaterialID = ListMaterial.Select(o => (long?)o.ID).Distinct().ToList();
                        var ListBarcodeInfo = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.IsStock != true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && ListMaterialID.Contains(o.MaterialID) && (o.Quantity ?? 0) - (o.QuantityOutput ?? 0) != 0).Select(o => new
                        {
                            o.ID,
                            o.ParentID,
                            o.MaterialID,
                            o.OriginalEquipmentManufacturer,
                            o.CategoryLocationName
                        }).ToListAsync();
                        // Lấy supplier theo luồng chứng từ để dùng cho bước build dòng stock.
                        var ListWarehouseInputID = ListBarcodeInfo.Where(o => o.ParentID > 0).Select(o => o.ParentID.Value).Distinct().ToList();
                        var InvoiceInputIDByWarehouseInputID = new Dictionary<long, long>();
                        if (ListWarehouseInputID.Count > 0)
                        {
                            var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => ListWarehouseInputID.Contains(o.ID)).Select(o => new { o.ID, o.InvoiceInputID }).ToListAsync();
                            foreach (var WarehouseInput in ListWarehouseInput)
                            {
                                if (WarehouseInput.InvoiceInputID > 0)
                                {
                                    InvoiceInputIDByWarehouseInputID[WarehouseInput.ID] = WarehouseInput.InvoiceInputID.Value;
                                }
                            }
                        }
                        var ListInvoiceInputID = InvoiceInputIDByWarehouseInputID.Values.Distinct().ToList();
                        var InvoiceInputByID = new Dictionary<long, InvoiceInput>();
                        if (ListInvoiceInputID.Count > 0)
                        {
                            var ListInvoiceInput = await _InvoiceInputRepository.GetByCondition(o => ListInvoiceInputID.Contains(o.ID)).ToListAsync();
                            InvoiceInputByID = ListInvoiceInput.ToDictionary(o => o.ID);
                        }
                        // Tạo lookup theo MaterialID để mỗi material lấy đúng dữ liệu cần dùng, không phải quét lại toàn bộ danh sách trong từng vòng lặp.
                        var StockGroupByMaterialID = ListStockGroup.ToDictionary(o => o.MaterialID);
                        var BarcodeInfoByMaterialID = ListBarcodeInfo.GroupBy(o => o.MaterialID).ToDictionary(o => o.Key, o => o.ToList());
                        foreach (var Material in ListMaterial)
                        {
                            if (StockGroupByMaterialID.TryGetValue((long?)Material.ID, out var StockGroup) && StockGroup != null)
                            {
                                BarcodeInfoByMaterialID.TryGetValue((long?)Material.ID, out var ListBarcodeSub);
                                if (ListBarcodeSub != null && ListBarcodeSub.Count > 0)
                                {
                                    var WarehouseStock = new WarehouseStockByMaterial();
                                    WarehouseStock.ID = Material.ID;
                                    WarehouseStock.ParentID = Material.ID;
                                    WarehouseStock.CompanyID = BaseParameter.CompanyID;
                                    WarehouseStock.CategoryDepartmentID = BaseParameter.CategoryDepartmentID;
                                    WarehouseStock.Action = BaseParameter.Action;
                                    WarehouseStock.Code = Material.Code;
                                    WarehouseStock.Name = Material.Name;
                                    WarehouseStock.CategoryFamilyID = Material.CategoryFamilyID;
                                    WarehouseStock.CategoryFamilyName = Material.CategoryFamilyName;
                                    WarehouseStock.QuantitySNP = Material.QuantitySNP != null ? (decimal?)Material.QuantitySNP.Value : null;
                                    // Lấy supplier theo luồng chứng từ, gom distinct theo nhóm barcode để giữ một dòng theo material.
                                    var ListSupplierIDSub = new List<long>();
                                    var ListSupplierNameSub = new List<string>();
                                    foreach (var Barcode in ListBarcodeSub)
                                    {
                                        if (Barcode.ParentID > 0 && InvoiceInputIDByWarehouseInputID.TryGetValue(Barcode.ParentID.Value, out var InvoiceInputID))
                                        {
                                            if (InvoiceInputByID.TryGetValue(InvoiceInputID, out var InvoiceInput))
                                            {
                                                if (InvoiceInput.SupplierID > 0 && !ListSupplierIDSub.Contains(InvoiceInput.SupplierID.Value))
                                                {
                                                    ListSupplierIDSub.Add(InvoiceInput.SupplierID.Value);
                                                }
                                                if (!string.IsNullOrEmpty(InvoiceInput.SupplierName) && !ListSupplierNameSub.Contains(InvoiceInput.SupplierName))
                                                {
                                                    ListSupplierNameSub.Add(InvoiceInput.SupplierName);
                                                }
                                            }
                                        }
                                    }
                                    ListSupplierIDSub = ListSupplierIDSub.Distinct().OrderBy(o => o).ToList();
                                    ListSupplierNameSub = ListSupplierNameSub.Distinct().OrderBy(o => o).ToList();
                                    WarehouseStock.SupplierID = ListSupplierIDSub.Count > 0 ? ListSupplierIDSub[0] : null;
                                    WarehouseStock.SupplierName = ListSupplierNameSub.Count > 0 ? string.Join(",", ListSupplierNameSub) : null;
                                    WarehouseStock.QuantityInput00 = StockGroup.QuantityInput00;
                                    WarehouseStock.QuantityOutput00 = StockGroup.QuantityOutput00;
                                    WarehouseStock.Quantity00 = WarehouseStock.QuantityInput00 - WarehouseStock.QuantityOutput00;
                                    WarehouseStock.FileName = string.Join(",", ListBarcodeSub.Where(o => !string.IsNullOrEmpty(o.OriginalEquipmentManufacturer)).Select(o => o.OriginalEquipmentManufacturer).Distinct().OrderBy(o => o).ToList());
                                    WarehouseStock.Description = string.Join(",", ListBarcodeSub.Where(o => !string.IsNullOrEmpty(o.CategoryLocationName)).Select(o => o.CategoryLocationName).Distinct().OrderBy(o => o).ToList());
                                    WarehouseStock.DateScan = StockGroup.DateScan;
                                    result.List.Add(WarehouseStock);
                                }
                            }
                        }
                        result.List = result.List.OrderByDescending(o => o.QuantityOutput00).ToList();
                    }
                }
            }
            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                var SearchString = BaseParameter.SearchString.Trim().ToLower();
                if (!string.IsNullOrEmpty(SearchString))
                {
                    result.List = result.List.Where(o => (!string.IsNullOrEmpty(o.Code) && o.Code.ToLower().Contains(SearchString)) || (!string.IsNullOrEmpty(o.Name) && o.Name.ToLower().Contains(SearchString)) || (!string.IsNullOrEmpty(o.SupplierName) && o.SupplierName.ToLower().Contains(SearchString)) || (!string.IsNullOrEmpty(o.CategoryFamilyName) && o.CategoryFamilyName.ToLower().Contains(SearchString)) || (!string.IsNullOrEmpty(o.FileName) && o.FileName.ToLower().Contains(SearchString)) || (!string.IsNullOrEmpty(o.Description) && o.Description.ToLower().Contains(SearchString))).ToList();
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseStockByValue>> GetStockByValueRealtimeToListAsync(BaseParameter<WarehouseStock> BaseParameter)
        {
            var result = new BaseResult<WarehouseStockByValue>();
            result.List = new List<WarehouseStockByValue>();
            if (BaseParameter.CategoryDepartmentID > 0)
            {
                var SearchStringPreFilter = string.Empty;
                if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                {
                    SearchStringPreFilter = BaseParameter.SearchString.Trim();
                }

                var ListMaterialSearchID = new List<long?>();
                if (!string.IsNullOrEmpty(SearchStringPreFilter))
                {
                    if (BaseParameter.CompanyID > 0)
                    {
                        var ListMaterialSearch = await _MaterialRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID && (o.Code.Contains(SearchStringPreFilter) || o.Name.Contains(SearchStringPreFilter) || o.CategoryFamilyName.Contains(SearchStringPreFilter))).ToListAsync();
                        ListMaterialSearchID = ListMaterialSearch.Select(o => (long?)o.ID).Distinct().ToList();
                    }
                    else
                    {
                        var ListMaterialSearch = await _MaterialRepository.GetByCondition(o => o.Active == true && (o.Code.Contains(SearchStringPreFilter) || o.Name.Contains(SearchStringPreFilter) || o.CategoryFamilyName.Contains(SearchStringPreFilter))).ToListAsync();
                        ListMaterialSearchID = ListMaterialSearch.Select(o => (long?)o.ID).Distinct().ToList();
                    }
                }

                // Kiểm tra IsShowZeroStock để quyết định có lấy barcode đã xuất hết tồn hay không.
                var QueryBarcode = _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.IsStock != true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.MaterialID > 0);
                if (BaseParameter.IsShowZeroStock != true)
                {
                    QueryBarcode = QueryBarcode.Where(o => (o.Quantity ?? 0) - (o.QuantityOutput ?? 0) != 0);
                }
                if (!string.IsNullOrEmpty(SearchStringPreFilter))
                {
                    if (ListMaterialSearchID.Count > 0)
                    {
                        QueryBarcode = QueryBarcode.Where(o => ListMaterialSearchID.Contains(o.MaterialID) || o.MaterialName.Contains(SearchStringPreFilter) || o.OriginalEquipmentManufacturer.Contains(SearchStringPreFilter));
                    }
                    else
                    {
                        QueryBarcode = QueryBarcode.Where(o => o.MaterialName.Contains(SearchStringPreFilter) || o.OriginalEquipmentManufacturer.Contains(SearchStringPreFilter));
                    }
                }

                // Gộp chỉ theo MaterialID để mỗi vật liệu chỉ còn một dòng.
                var ListStockGroup = await QueryBarcode.GroupBy(o => o.MaterialID).Select(o => new
                    {
                        MaterialID = o.Key,
                        QuantityInput00 = o.Sum(x => x.Quantity),
                        QuantityOutput00 = o.Sum(x => x.QuantityOutput),
                    }).ToListAsync();

                if (ListStockGroup.Count > 0)
                {
                    var ListMaterialID = ListStockGroup.Select(o => o.MaterialID).Distinct().ToList();
                    var ListMaterial = new List<Material>();
                    if (BaseParameter.GeneralID > 0)
                    {
                        ListMaterial = await _MaterialRepository.GetByCondition(o => ListMaterialID.Contains(o.ID) && o.CategoryFamilyID == BaseParameter.GeneralID).ToListAsync();
                    }
                    else
                    {
                        ListMaterial = await _MaterialRepository.GetByCondition(o => ListMaterialID.Contains(o.ID)).ToListAsync();
                    }

                    ListMaterialID = ListMaterial.Select(o => (long?)o.ID).Distinct().ToList();
                    var ListBarcodeInfo = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.IsStock != true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && ListMaterialID.Contains(o.MaterialID) && (o.Quantity ?? 0) - (o.QuantityOutput ?? 0) != 0).Select(o => new
                    {
                        o.ID,
                        o.ParentID,
                        o.MaterialID,
                        o.OriginalEquipmentManufacturer,
                        o.CategoryUnitID,
                        o.CategoryUnitName
                    }).ToListAsync();

                    var ListWarehouseInputID = ListBarcodeInfo.Where(o => o.ParentID > 0).Select(o => o.ParentID.Value).Distinct().ToList();
                    var InvoiceInputIDByWarehouseInputID = new Dictionary<long, long>();
                    if (ListWarehouseInputID.Count > 0)
                    {
                        var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => ListWarehouseInputID.Contains(o.ID)).Select(o => new { o.ID, o.InvoiceInputID }).ToListAsync();
                        foreach (var WarehouseInput in ListWarehouseInput)
                        {
                            if (WarehouseInput.InvoiceInputID > 0)
                            {
                                InvoiceInputIDByWarehouseInputID[WarehouseInput.ID] = WarehouseInput.InvoiceInputID.Value;
                            }
                        }
                    }
                    var ListInvoiceInputID = InvoiceInputIDByWarehouseInputID.Values.Distinct().ToList();
                    var InvoiceInputByID = new Dictionary<long, InvoiceInput>();
                    if (ListInvoiceInputID.Count > 0)
                    {
                        var ListInvoiceInput = await _InvoiceInputRepository.GetByCondition(o => ListInvoiceInputID.Contains(o.ID)).ToListAsync();
                        InvoiceInputByID = ListInvoiceInput.ToDictionary(o => o.ID);
                    }

                    // Lấy tất cả barcode con để tính tổng giá trị, có filter tồn khi IsShowZeroStock không bật 
                    var QueryBarcodeValue = _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && ListMaterialID.Contains(o.MaterialID) && (o.ProductID ?? 0) > 0);
                    if (BaseParameter.IsShowZeroStock != true)
                    {
                        QueryBarcodeValue = QueryBarcodeValue.Where(o => (o.QuantityInventory ?? 0) != 0);
                    }
                    var ListBarcodeValueInfo = await QueryBarcodeValue.Select(o => new
                    {
                        o.ID,
                        o.ParentID,
                        o.MaterialID,
                        o.QuantityInventory,
                        o.Price,
                        o.TotalFinal
                    }).ToListAsync();
                    // Bổ sung mapping phiếu nhập kho cho các barcode đã xuất hết để tính đủ tổng modal.
                    var ListValueParentID = ListBarcodeValueInfo.Where(o => o.ParentID > 0).Select(o => o.ParentID.Value).Distinct().ToList();
                    var ListMissingParentID = ListValueParentID.Where(o => !InvoiceInputIDByWarehouseInputID.ContainsKey(o)).ToList();
                    if (ListMissingParentID.Count > 0)
                    {
                        var ListMissingWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => ListMissingParentID.Contains(o.ID)).Select(o => new { o.ID, o.InvoiceInputID }).ToListAsync();
                        foreach (var WarehouseInput in ListMissingWarehouseInput)
                        {
                            if (WarehouseInput.InvoiceInputID > 0)
                            {
                                InvoiceInputIDByWarehouseInputID[WarehouseInput.ID] = WarehouseInput.InvoiceInputID.Value;
                            }
                        }
                    }
                    var BarcodeValueByMaterialID = ListBarcodeValueInfo.GroupBy(o => o.MaterialID).ToDictionary(o => o.Key, o => o.ToList());

                    // Lấy toàn bộ InvoiceInputDetail liên quan đến các Material và Invoice trong phạm vi để đồng bộ giá hóa đơn
                    var ListAllInvoiceInputID = InvoiceInputIDByWarehouseInputID.Values.Distinct().ToList();
                    var ListAllInvoiceInputDetail = await _InvoiceInputDetailRepository.GetByCondition(o => o.Active == true && o.ParentID > 0 && ListAllInvoiceInputID.Contains(o.ParentID.Value) && ListMaterialID.Contains(o.MaterialID)).Select(o => new { o.ParentID, o.MaterialID, o.Price }).ToListAsync();
                    var PriceByInvoiceAndMaterial = new Dictionary<string, decimal?>();
                    foreach (var InvoiceInputDetail in ListAllInvoiceInputDetail)
                    {
                        if (InvoiceInputDetail.ParentID > 0 && InvoiceInputDetail.MaterialID > 0)
                        {
                            var Key = InvoiceInputDetail.ParentID.Value + "_" + InvoiceInputDetail.MaterialID.Value;
                            if (!PriceByInvoiceAndMaterial.ContainsKey(Key) || (InvoiceInputDetail.Price != null && InvoiceInputDetail.Price > 0))
                            {
                                PriceByInvoiceAndMaterial[Key] = InvoiceInputDetail.Price;
                            }
                        }
                    }

                    var StockGroupByMaterialID = ListStockGroup.ToDictionary(o => o.MaterialID);
                    var BarcodeInfoByMaterialID = ListBarcodeInfo.GroupBy(o => o.MaterialID).ToDictionary(o => o.Key, o => o.ToList());

                    foreach (var Material in ListMaterial)
                    {
                        if (StockGroupByMaterialID.TryGetValue((long?)Material.ID, out var StockGroup) && StockGroup != null)
                        {
                            BarcodeInfoByMaterialID.TryGetValue((long?)Material.ID, out var ListBarcodeSub);
                            if (ListBarcodeSub != null && ListBarcodeSub.Count > 0)
                            {
                                var WarehouseStock = new WarehouseStockByValue();
                                WarehouseStock.ID = Material.ID;
                                WarehouseStock.ParentID = Material.ID;
                                WarehouseStock.CompanyID = BaseParameter.CompanyID;
                                WarehouseStock.CategoryDepartmentID = BaseParameter.CategoryDepartmentID;
                                WarehouseStock.Action = BaseParameter.Action;
                                WarehouseStock.Code = Material.Code;
                                WarehouseStock.Name = Material.Name;
                                WarehouseStock.CategoryFamilyID = Material.CategoryFamilyID;
                                WarehouseStock.CategoryFamilyName = Material.CategoryFamilyName;
                                WarehouseStock.QuantitySNP = Material.QuantitySNP != null ? (decimal?)Material.QuantitySNP.Value : null;

                                var ListSupplierIDSub = new List<long>();
                                var ListSupplierNameSub = new List<string>();
                                var ListInvoiceInputIDSub = new List<long>();
                                var ListCategoryUnitIDSub = new List<long>();
                                var ListCategoryUnitNameSub = new List<string>();
                                foreach (var Barcode in ListBarcodeSub)
                                {
                                    if (Barcode.CategoryUnitID > 0 && !ListCategoryUnitIDSub.Contains(Barcode.CategoryUnitID.Value))
                                    {
                                        ListCategoryUnitIDSub.Add(Barcode.CategoryUnitID.Value);
                                    }
                                    if (!string.IsNullOrEmpty(Barcode.CategoryUnitName) && !ListCategoryUnitNameSub.Contains(Barcode.CategoryUnitName))
                                    {
                                        ListCategoryUnitNameSub.Add(Barcode.CategoryUnitName);
                                    }
                                    if (Barcode.ParentID > 0 && InvoiceInputIDByWarehouseInputID.TryGetValue(Barcode.ParentID.Value, out var InvoiceInputID))
                                    {
                                        if (InvoiceInputByID.TryGetValue(InvoiceInputID, out var InvoiceInput))
                                        {
                                            if (!ListInvoiceInputIDSub.Contains(InvoiceInputID))
                                            {
                                                ListInvoiceInputIDSub.Add(InvoiceInputID);
                                            }
                                            if (InvoiceInput.SupplierID > 0 && !ListSupplierIDSub.Contains(InvoiceInput.SupplierID.Value))
                                            {
                                                ListSupplierIDSub.Add(InvoiceInput.SupplierID.Value);
                                            }
                                            if (!string.IsNullOrEmpty(InvoiceInput.SupplierName) && !ListSupplierNameSub.Contains(InvoiceInput.SupplierName))
                                            {
                                                ListSupplierNameSub.Add(InvoiceInput.SupplierName);
                                            }
                                        }
                                    }
                                }
                                ListSupplierIDSub = ListSupplierIDSub.Distinct().OrderBy(o => o).ToList();
                                ListSupplierNameSub = ListSupplierNameSub.Distinct().OrderBy(o => o).ToList();
                                ListInvoiceInputIDSub = ListInvoiceInputIDSub.Distinct().OrderBy(o => o).ToList();
                                ListCategoryUnitIDSub = ListCategoryUnitIDSub.Distinct().OrderBy(o => o).ToList();
                                ListCategoryUnitNameSub = ListCategoryUnitNameSub.Distinct().OrderBy(o => o).ToList();
                                WarehouseStock.SupplierID = ListSupplierIDSub.Count > 0 ? ListSupplierIDSub[0] : null;
                                WarehouseStock.InvoiceInputID = ListInvoiceInputIDSub.Count > 0 ? ListInvoiceInputIDSub[0] : null;
                                WarehouseStock.InvoiceInputIDList = ListInvoiceInputIDSub.Count > 0 ? string.Join(",", ListInvoiceInputIDSub) : null;
                                WarehouseStock.InvoiceInputCodeList = ListInvoiceInputIDSub.Count > 0 ? string.Join("|", ListInvoiceInputIDSub.Select(invoiceInputID => InvoiceInputByID.ContainsKey(invoiceInputID) ? (InvoiceInputByID[invoiceInputID].Code ?? string.Empty) : string.Empty)) : null;
                                WarehouseStock.CategoryUnitID = ListCategoryUnitIDSub.Count > 0 ? ListCategoryUnitIDSub[0] : null;
                                WarehouseStock.CategoryUnitName = ListCategoryUnitNameSub.Count > 0 ? string.Join(",", ListCategoryUnitNameSub) : null;
                                WarehouseStock.SupplierName = string.Join(",", ListSupplierNameSub);
                                WarehouseStock.QuantityInput00 = StockGroup.QuantityInput00;
                                WarehouseStock.QuantityOutput00 = StockGroup.QuantityOutput00;
                                WarehouseStock.Quantity00 = WarehouseStock.QuantityInput00 - WarehouseStock.QuantityOutput00;
                                // Tổng giá trị theo modal detail: sum TotalFinal các barcode con thuộc các invoice của material.
                                WarehouseStock.TotalPrice = 0;
                                WarehouseStock.Price = null;
                                if (BarcodeValueByMaterialID.TryGetValue((long?)Material.ID, out var ListBarcodeValueSub) && ListBarcodeValueSub != null && ListBarcodeValueSub.Count > 0)
                                {
                                    var TotalPriceSub = 0m;
                                    var LatestInvoiceInputID = -1L;
                                    var LatestBarcodeID = -1L;
                                    decimal? LatestPrice = null;

                                    foreach (var BarcodeValue in ListBarcodeValueSub)
                                    {
                                        if (BarcodeValue.ParentID > 0 && InvoiceInputIDByWarehouseInputID.TryGetValue(BarcodeValue.ParentID.Value, out var ValueInvoiceInputID) && ListInvoiceInputIDSub.Contains(ValueInvoiceInputID))
                                        {
                                            // Lấy đơn giá thực tế từ InvoiceInputDetail
                                            var InvoiceMaterialKey = ValueInvoiceInputID + "_" + Material.ID;
                                            decimal? BarcodeRealPrice = null;
                                            if (PriceByInvoiceAndMaterial.TryGetValue(InvoiceMaterialKey, out var InvoiceDetailPrice))
                                            {
                                                BarcodeRealPrice = InvoiceDetailPrice;
                                            }
                                            var BarcodeRealTotalFinal = (BarcodeValue.QuantityInventory ?? 0) * (BarcodeRealPrice ?? 0);
                                            TotalPriceSub += BarcodeRealTotalFinal;

                                            // Lấy đơn giá Price của Invoice gần nhất (InvoiceInputID lớn nhất, nếu cùng Invoice thì BarcodeID lớn nhất)
                                            if (BarcodeRealPrice != null && BarcodeRealPrice > 0)
                                            {
                                                if (ValueInvoiceInputID > LatestInvoiceInputID || (ValueInvoiceInputID == LatestInvoiceInputID && BarcodeValue.ID > LatestBarcodeID))
                                                {
                                                    LatestInvoiceInputID = ValueInvoiceInputID;
                                                    LatestBarcodeID = BarcodeValue.ID;
                                                    LatestPrice = BarcodeRealPrice;
                                                }
                                            }
                                        }
                                    }
                                    WarehouseStock.TotalPrice = TotalPriceSub;
                                    WarehouseStock.Price = LatestPrice;
                                }
                                WarehouseStock.FileName = string.Join(",", ListBarcodeSub.Where(o => !string.IsNullOrEmpty(o.OriginalEquipmentManufacturer)).Select(o => o.OriginalEquipmentManufacturer).Distinct().OrderBy(o => o).ToList());
                                result.List.Add(WarehouseStock);
                            }
                        }
                    }

                    result.List = result.List.OrderByDescending(o => o.QuantityOutput00).ToList();
                }
            }

            if (!string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                var SearchString = BaseParameter.SearchString.Trim().ToLower();
                if (!string.IsNullOrEmpty(SearchString))
                {
                    result.List = result.List.Where(o => (!string.IsNullOrEmpty(o.Code) && o.Code.ToLower().Contains(SearchString)) || (!string.IsNullOrEmpty(o.Name) && o.Name.ToLower().Contains(SearchString)) || (!string.IsNullOrEmpty(o.SupplierName) && o.SupplierName.ToLower().Contains(SearchString)) || (!string.IsNullOrEmpty(o.CategoryFamilyName) && o.CategoryFamilyName.ToLower().Contains(SearchString)) || (!string.IsNullOrEmpty(o.FileName) && o.FileName.ToLower().Contains(SearchString))).ToList();
                }
            }

            // Tính Tổng Giá Trị Tồn Kho Thực Tế Chuẩn Xác (NowStock) trả về cho màn hình qua Count01
            if (BaseParameter.CategoryDepartmentID > 0)
            {
                var QueryRealtimeStock = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o =>
                    o.Active == true &&
                    o.IsStock != true &&
                    o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID &&
                    o.MaterialID > 0 &&
                    (o.ProductID ?? 0) > 0 &&
                    (o.QuantityInventory ?? 0) > 0
                ).Select(o => new
                {
                    o.ParentID,
                    o.MaterialID,
                    o.QuantityInventory
                }).ToListAsync();

                var ListRealtimeStockParentID = QueryRealtimeStock.Where(o => o.ParentID > 0).Select(o => o.ParentID!.Value).Distinct().ToList();
                var InvoiceInputIDByWarehouseInputID_Realtime = new Dictionary<long, long>();

                if (ListRealtimeStockParentID.Count > 0)
                {
                    var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => ListRealtimeStockParentID.Contains(o.ID))
                        .Select(o => new { o.ID, o.InvoiceInputID }).ToListAsync();

                    foreach (var Item in ListWarehouseInput)
                    {
                        if (Item.InvoiceInputID > 0)
                        {
                            InvoiceInputIDByWarehouseInputID_Realtime[Item.ID] = Item.InvoiceInputID.Value;
                        }
                    }
                }

                var ListRealtimeInvoiceInputID = InvoiceInputIDByWarehouseInputID_Realtime.Values.Distinct().ToList();
                var PriceByInvoiceAndMaterial_Realtime = new Dictionary<string, decimal>();

                if (ListRealtimeInvoiceInputID.Count > 0)
                {
                    var ListInvoiceDetail = await _InvoiceInputDetailRepository.GetByCondition(o =>
                        o.Active == true &&
                        o.ParentID > 0 &&
                        ListRealtimeInvoiceInputID.Contains(o.ParentID!.Value) &&
                        (o.Price ?? 0) > 0
                    ).Select(o => new { o.ParentID, o.MaterialID, o.Price }).ToListAsync();

                    foreach (var Item in ListInvoiceDetail)
                    {
                        if (Item.ParentID > 0 && Item.MaterialID > 0)
                        {
                            var Key = Item.ParentID!.Value + "_" + Item.MaterialID!.Value;
                            if (!PriceByInvoiceAndMaterial_Realtime.ContainsKey(Key) || Item.Price!.Value > PriceByInvoiceAndMaterial_Realtime[Key])
                            {
                                PriceByInvoiceAndMaterial_Realtime[Key] = Item.Price!.Value;
                            }
                        }
                    }
                }

                decimal TotalRealStockValue = 0m;
                foreach (var Item in QueryRealtimeStock)
                {
                    decimal RealPrice = 0m;
                    if (Item.ParentID > 0 && InvoiceInputIDByWarehouseInputID_Realtime.TryGetValue(Item.ParentID.Value, out var InvoiceInputID))
                    {
                        var Key = InvoiceInputID + "_" + Item.MaterialID;
                        if (PriceByInvoiceAndMaterial_Realtime.TryGetValue(Key, out var InvoicePrice) && InvoicePrice > 0)
                        {
                            RealPrice = InvoicePrice;
                        }
                    }
                    TotalRealStockValue += (Item.QuantityInventory ?? 0m) * RealPrice;
                }

                result.Count01 = Math.Round(TotalRealStockValue, 2);
            }

            return result;
        }
        public virtual async Task<BaseResult<WarehouseInvoiceQuantityVariance>> GetInvoiceQuantityVarianceToListAsync(BaseParameter<WarehouseStock> BaseParameter)
        {
            var result = new BaseResult<WarehouseInvoiceQuantityVariance>();
            result.List = new List<WarehouseInvoiceQuantityVariance>();

            if (BaseParameter.CompanyID <= 0)
            {
                return result;
            }

            if (BaseParameter.DateBegin == null || BaseParameter.DateEnd == null)
            {
                return result;
            }

            var DateBegin = BaseParameter.DateBegin.Value;
            var DateEnd = BaseParameter.DateEnd.Value;
            var ListInvoiceInputByCompany = await _InvoiceInputRepository.GetByCondition(o =>
                o.Active == true &&
                o.CompanyID == BaseParameter.CompanyID
            ).Select(o => new { o.ID, o.SupplierID, o.SupplierName }).ToListAsync();

            if (ListInvoiceInputByCompany.Count == 0)
            {
                return result;
            }

            var ListInvoiceInputIDByCompany = ListInvoiceInputByCompany.Select(o => o.ID).ToList();
            var InvoiceInputByID = ListInvoiceInputByCompany.ToDictionary(o => o.ID);
            var ListWarehouseInputForDateRange = await _WarehouseInputRepository.GetByCondition(o =>
                o.Active == true &&
                o.InvoiceInputID > 0 &&
                ListInvoiceInputIDByCompany.Contains(o.InvoiceInputID.Value) &&
                o.Date != null &&
                o.Date.Value.Date >= DateBegin.Date &&
                o.Date.Value.Date <= DateEnd.Date
            ).ToListAsync();

            if (ListWarehouseInputForDateRange.Count == 0)
            {
                return result;
            }

            var ListWarehouseInputIDForDateRange = ListWarehouseInputForDateRange.Select(o => o.ID).ToList();
            var ListWarehouseInputDetail = await _WarehouseInputDetailRepository.GetByCondition(o =>
                o.Active == true &&
                o.ParentID > 0 &&
                ListWarehouseInputIDForDateRange.Contains(o.ParentID.Value) &&
                o.MaterialID > 0
            ).ToListAsync();

            if (ListWarehouseInputDetail.Count == 0)
            {
                return result;
            }

            var ListWarehouseInputDetailByInputAndMaterial = ListWarehouseInputDetail
                .GroupBy(o => new { WarehouseInputID = o.ParentID!.Value, MaterialID = o.MaterialID!.Value })
                .Select(o => new
                {
                    o.Key.WarehouseInputID,
                    o.Key.MaterialID,
                    WarehouseInputDetail = o.First(),
                    QuantityActual = o.Sum(item => item.QuantityActual ?? 0),
                    QuantityInvoice = o.Sum(item => item.QuantityInvoice ?? 0)
                })
                .Where(o => o.QuantityActual != o.QuantityInvoice)
                .ToList();

            if (ListWarehouseInputDetailByInputAndMaterial.Count == 0)
            {
                return result;
            }

            var ListWarehouseInputID = ListWarehouseInputDetailByInputAndMaterial
                .Select(o => o.WarehouseInputID)
                .Distinct()
                .ToList();
            var ListMaterialID = ListWarehouseInputDetailByInputAndMaterial
                .Where(o => o.MaterialID > 0)
                .Select(o => o.MaterialID)
                .Distinct()
                .ToList();

            var ListWarehouseInput = ListWarehouseInputForDateRange
                .Where(o => ListWarehouseInputID.Contains(o.ID))
                .ToList();
            var WarehouseInputByID = ListWarehouseInput.ToDictionary(o => o.ID);

            var ListInvoiceInputID = ListWarehouseInput
                .Where(o => o.InvoiceInputID > 0)
                .Select(o => o.InvoiceInputID!.Value)
                .Distinct()
                .ToList();
            var QueryMaterial = _MaterialRepository.GetByCondition(o => ListMaterialID.Contains(o.ID));
            if (BaseParameter.GeneralID > 0)
            {
                QueryMaterial = QueryMaterial.Where(o => o.CategoryFamilyID == BaseParameter.GeneralID);
            }
            var ListMaterial = await QueryMaterial.ToListAsync();
            var MaterialByID = ListMaterial.ToDictionary(o => o.ID);

            var PriceByInvoiceAndMaterial = new Dictionary<string, decimal?>();
            if (ListInvoiceInputID.Count > 0)
            {
                var ListInvoiceInputDetail = await _InvoiceInputDetailRepository.GetByCondition(o =>
                    o.Active == true &&
                    o.ParentID > 0 &&
                    ListInvoiceInputID.Contains(o.ParentID.Value) &&
                    o.MaterialID > 0 &&
                    ListMaterialID.Contains(o.MaterialID.Value)
                ).Select(o => new { o.ParentID, o.MaterialID, o.Price }).ToListAsync();

                foreach (var InvoiceInputDetail in ListInvoiceInputDetail)
                {
                    if (InvoiceInputDetail.ParentID > 0 && InvoiceInputDetail.MaterialID > 0)
                    {
                        var InvoiceMaterialKey = InvoiceInputDetail.ParentID!.Value + "_" + InvoiceInputDetail.MaterialID!.Value;
                        PriceByInvoiceAndMaterial[InvoiceMaterialKey] = InvoiceInputDetail.Price;
                    }
                }
            }

            foreach (var WarehouseInputDetailGroup in ListWarehouseInputDetailByInputAndMaterial)
            {
                var WarehouseInputDetail = WarehouseInputDetailGroup.WarehouseInputDetail;
                var WarehouseInputID = WarehouseInputDetailGroup.WarehouseInputID;
                var MaterialID = WarehouseInputDetailGroup.MaterialID;
                if (!WarehouseInputByID.TryGetValue(WarehouseInputID, out var WarehouseInput))
                {
                    continue;
                }

                if (!InvoiceInputByID.TryGetValue(WarehouseInput.InvoiceInputID ?? 0, out var InvoiceInput))
                {
                    continue;
                }

                if (!MaterialByID.TryGetValue(MaterialID, out var Material))
                {
                    continue;
                }

                var InvoiceMaterialKey = (WarehouseInput.InvoiceInputID ?? 0) + "_" + MaterialID;
                PriceByInvoiceAndMaterial.TryGetValue(InvoiceMaterialKey, out var InvoicePrice);
                var Price = InvoicePrice ?? WarehouseInputDetail.Price;
                var OriginalEquipmentManufacturer = WarehouseInputDetail.OriginalEquipmentManufacturer ?? Material.OriginalEquipmentManufacturer;

                result.List.Add(new WarehouseInvoiceQuantityVariance
                {
                    ID = Material.ID,
                    WarehouseInputID = WarehouseInput.ID,
                    WarehouseInputCode = WarehouseInput.Code,
                    MaterialID = Material.ID,
                    Code = Material.Code,
                    Name = Material.Name,
                    CategoryFamilyID = Material.CategoryFamilyID,
                    CategoryFamilyName = Material.CategoryFamilyName,
                    FileName = OriginalEquipmentManufacturer,
                    OriginalEquipmentManufacturer = OriginalEquipmentManufacturer,
                    SupplierID = InvoiceInput.SupplierID,
                    SupplierName = InvoiceInput.SupplierName,
                    InvoiceInputID = WarehouseInput.InvoiceInputID,
                    Price = Price,
                    TotalPrice = (WarehouseInputDetailGroup.QuantityActual - WarehouseInputDetailGroup.QuantityInvoice) * (Price ?? 0),
                    QuantityActual = WarehouseInputDetailGroup.QuantityActual,
                    QuantityInvoice = WarehouseInputDetailGroup.QuantityInvoice,
                    CategoryDepartmentID = WarehouseInputDetail.CategoryDepartmentID
                });
            }

            return result;
        }
        public virtual async Task<BaseResult<WarehouseStockByValue>> GetStockByValueTotalPriceDetailToListAsync(BaseParameter<WarehouseStock> BaseParameter)
        {
            var result = new BaseResult<WarehouseStockByValue>();
            result.List = new List<WarehouseStockByValue>();
            // Chỉ lấy detail khi có material và danh sách invoice từ modal.
            if (BaseParameter.ID > 0 && BaseParameter.ListID != null && BaseParameter.ListID.Count > 0)
            {
                // Tìm phiếu nhập kho thuộc các invoice đang mở modal.
                var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.InvoiceInputID > 0 && BaseParameter.ListID.Contains(o.InvoiceInputID.Value)).Select(o => new { o.ID, o.InvoiceInputID }).ToListAsync();
                if (ListWarehouseInput.Count > 0)
                {
                    var InvoiceInputIDByWarehouseInputID = new Dictionary<long, long>();
                    foreach (var WarehouseInput in ListWarehouseInput)
                    {
                        if (WarehouseInput.InvoiceInputID > 0)
                        {
                            InvoiceInputIDByWarehouseInputID[WarehouseInput.ID] = WarehouseInput.InvoiceInputID.Value;
                        }
                    }
                    var ListWarehouseInputID = InvoiceInputIDByWarehouseInputID.Keys.ToList();
                    var ListInvoiceInputID = BaseParameter.ListID.Distinct().ToList();
                    var ListInvoiceInput = await _InvoiceInputRepository.GetByCondition(o => ListInvoiceInputID.Contains(o.ID)).ToListAsync();
                    var InvoiceInputByID = ListInvoiceInput.ToDictionary(o => o.ID);
                    // Lấy chi tiết hóa đơn theo MaterialID và danh sách Invoice để lấy giá gốc thực tế.
                    var ListInvoiceInputDetail = await _InvoiceInputDetailRepository.GetByCondition(o => o.Active == true && o.ParentID > 0 && ListInvoiceInputID.Contains(o.ParentID.Value) && o.MaterialID == BaseParameter.ID).Select(o => new { o.ParentID, o.MaterialID, o.Price }).ToListAsync();
                    var PriceByInvoiceInputID = new Dictionary<long, decimal?>();
                    foreach (var InvoiceInputDetail in ListInvoiceInputDetail)
                    {
                        if (InvoiceInputDetail.ParentID > 0)
                        {
                            var InvoiceID = InvoiceInputDetail.ParentID.Value;
                            if (!PriceByInvoiceInputID.ContainsKey(InvoiceID) || (InvoiceInputDetail.Price != null && InvoiceInputDetail.Price > 0))
                            {
                                PriceByInvoiceInputID[InvoiceID] = InvoiceInputDetail.Price;
                            }
                        }
                    }
                    // Lấy từng dòng barcode con, bỏ tem lớn, ẩn dòng tồn bằng 0 khi IsShowZeroStock không bật.
                    var QueryBarcode = _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.ParentID > 0 && ListWarehouseInputID.Contains(o.ParentID ?? 0) && o.MaterialID == BaseParameter.ID && (o.ProductID ?? 0) > 0);
                    if (BaseParameter.CategoryDepartmentID > 0)
                    {
                        QueryBarcode = QueryBarcode.Where(o => o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID);
                    }
                    if (BaseParameter.IsShowZeroStock != true)
                    {
                        QueryBarcode = QueryBarcode.Where(o => (o.QuantityInventory ?? 0) != 0);
                    }
                    var ListBarcode = await QueryBarcode.OrderBy(o => o.ParentID).ThenBy(o => o.ID).ToListAsync();
                    foreach (var Barcode in ListBarcode)
                    {
                        var Detail = new WarehouseStockByValue();
                        if (Barcode.ParentID > 0 && InvoiceInputIDByWarehouseInputID.TryGetValue(Barcode.ParentID.Value, out var InvoiceInputID))
                        {
                            Detail.InvoiceInputID = InvoiceInputID;
                            if (InvoiceInputByID.TryGetValue(InvoiceInputID, out var InvoiceInput))
                            {
                                Detail.InvoiceInputCode = InvoiceInput.Code;
                            }
                        }
                        Detail.BarcodeID = Barcode.ID;
                        Detail.Barcode = Barcode.Barcode;
                        Detail.ProductID = Barcode.ProductID;
                        Detail.DateScan = Barcode.DateScan;
                        Detail.QuantitySNP = Barcode.QuantitySNP;
                        Detail.QuantityInventory = Barcode.QuantityInventory;
                        Detail.QuantityOutput = Barcode.QuantityOutput;
                        Detail.Quantity = Barcode.Quantity;
                        Detail.CategoryUnitName = Barcode.CategoryUnitName;
                        // Lấy giá trực tiếp từ InvoiceInputDetail thông qua InvoiceInputID của tem
                        if (Detail.InvoiceInputID != null && PriceByInvoiceInputID.TryGetValue(Detail.InvoiceInputID.Value, out var InvoicePrice))
                        {
                            Detail.Price = InvoicePrice;
                        }
                        else
                        {
                            Detail.Price = null;
                        }
                        // Tính lại thành tiền TotalFinal = tồn kho * đơn giá hóa đơn
                        Detail.TotalFinal = (Detail.QuantityInventory ?? 0) * (Detail.Price ?? 0);
                        result.List.Add(Detail);
                    }
                    result.List = result.List.OrderBy(o => o.InvoiceInputID).ThenBy(o => o.BarcodeID).ToList();
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseStockByValue>> GetStockByValueStockDetailToListAsync(BaseParameter<WarehouseStock> BaseParameter)
        {
            var result = new BaseResult<WarehouseStockByValue>();
            result.List = new List<WarehouseStockByValue>();
            // Chi tiết barcode của vật liệu tại kho đang chọn, theo đúng nguồn dữ liệu người dùng đối chiếu trên màn hình Barcode.
            if (BaseParameter.ID > 0 && BaseParameter.CategoryDepartmentID > 0)
            {
                var QueryBarcode = _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.IsStock != true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.MaterialID == BaseParameter.ID);
                // Mặc định ẩn dòng Stock bằng 0, chỉ hiển thị thêm khi checkbox được bật.
                if (BaseParameter.IsShowZeroStock != true)
                {
                    QueryBarcode = QueryBarcode.Where(o => (o.Quantity ?? 0) - (o.QuantityOutput ?? 0) != 0);
                }
                var ListBarcode = await QueryBarcode.OrderBy(o => o.ParentID).ThenBy(o => o.ID).ToListAsync();
                if (ListBarcode.Count > 0)
                {
                    var ListWarehouseInputID = ListBarcode.Where(o => o.ParentID > 0).Select(o => o.ParentID.Value).Distinct().ToList();
                    var InvoiceInputIDByWarehouseInputID = new Dictionary<long, long>();
                    if (ListWarehouseInputID.Count > 0)
                    {
                        var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => ListWarehouseInputID.Contains(o.ID)).Select(o => new { o.ID, o.InvoiceInputID }).ToListAsync();
                        foreach (var WarehouseInput in ListWarehouseInput)
                        {
                            if (WarehouseInput.InvoiceInputID > 0)
                            {
                                InvoiceInputIDByWarehouseInputID[WarehouseInput.ID] = WarehouseInput.InvoiceInputID.Value;
                            }
                        }
                    }
                    foreach (var Barcode in ListBarcode)
                    {
                        var Detail = new WarehouseStockByValue();
                        if (Barcode.ParentID > 0 && InvoiceInputIDByWarehouseInputID.TryGetValue(Barcode.ParentID.Value, out var InvoiceInputID))
                        {
                            Detail.InvoiceInputID = InvoiceInputID;
                        }
                        Detail.BarcodeID = Barcode.ID;
                        Detail.UpdateDate = Barcode.UpdateDate;
                        Detail.DateScan = Barcode.DateScan;
                        Detail.Barcode = Barcode.Barcode;
                        Detail.ProductionCode = Barcode.ProductionCode;
                        Detail.MaterialName = Barcode.MaterialName;
                        Detail.Quantity = Barcode.Quantity;
                        Detail.QuantityOutput = Barcode.QuantityOutput;
                        Detail.QuantityInventory = (Barcode.Quantity ?? 0) - (Barcode.QuantityOutput ?? 0);
                        Detail.CategoryUnitName = Barcode.CategoryUnitName;
                        result.List.Add(Detail);
                    }
                    result.List = result.List.OrderBy(o => o.InvoiceInputID).ThenBy(o => o.BarcodeID).ToList();
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseStockByTime>> GetStockByTimeToListAsync(BaseParameter<WarehouseStock> BaseParameter)
        {
            var swTotal = System.Diagnostics.Stopwatch.StartNew();
            var swStep = System.Diagnostics.Stopwatch.StartNew();

            var result = new BaseResult<WarehouseStockByTime>();
            result.List = new List<WarehouseStockByTime>();

            if (BaseParameter.CategoryDepartmentID <= 0)
            {
                return result;
            }

            var PeriodType = string.IsNullOrEmpty(BaseParameter.SearchStringFilter02) ? "week" : BaseParameter.SearchStringFilter02.Trim().ToLower();
            var ReportMode = string.IsNullOrEmpty(BaseParameter.SearchStringFilter01) ? "value" : BaseParameter.SearchStringFilter01.Trim().ToLower();

            // Nếu có tìm kiếm theo mã nguyên vật liệu (SearchString)
            var SearchMaterialCode = !string.IsNullOrEmpty(BaseParameter.SearchString) ? BaseParameter.SearchString.Trim() : null;
            List<long>? FilterMaterialIDs = null;
            if (!string.IsNullOrEmpty(SearchMaterialCode))
            {
                FilterMaterialIDs = await _MaterialRepository.GetByCondition(o => o.Active == true && (o.Code == SearchMaterialCode || (BaseParameter.CompanyID > 0 && o.CompanyID == BaseParameter.CompanyID && o.Code == SearchMaterialCode)))
                    .Select(o => o.ID).ToListAsync();

                // Nếu nhập mã nhưng không tìm thấy nguyên vật liệu nào khớp -> trả về kết quả rỗng
                if (FilterMaterialIDs.Count == 0)
                {
                    return result;
                }
            }

            // 1. Xác định mốc thời gian Filter DateBegin và DateEnd
            var DateBegin = BaseParameter.DateBegin ?? new DateTime(DateTime.Now.Year, 1, 1);
            var DateEnd = BaseParameter.DateEnd ?? DateTime.Now;

            if (DateBegin > DateEnd)
            {
                var TempDate = DateBegin;
                DateBegin = DateEnd;
                DateEnd = TempDate;
            }

            DateBegin = new DateTime(DateBegin.Year, DateBegin.Month, DateBegin.Day, 0, 0, 0);
            DateEnd = new DateTime(DateEnd.Year, DateEnd.Month, DateEnd.Day, 23, 59, 59);

            // 2. Tìm ngày scan phát sinh đầu tiên thực tế của kho (Dynamic Min Date)
            swStep.Restart();
            var minDateScan = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o =>
                o.Active == true &&
                // o.IsStock != true &&
                o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID &&
                (FilterMaterialIDs == null || (o.MaterialID != null && FilterMaterialIDs.Contains(o.MaterialID.Value))) &&
                o.DateScan != null
            )
            .OrderBy(o => o.DateScan)
            .Select(o => (DateTime?)o.DateScan)
            .FirstOrDefaultAsync();

            Console.WriteLine($"⏱️ [Step 1 - MinDateScan]: {swStep.ElapsedMilliseconds} ms (minDate: {minDateScan})");

            // Nếu kho chưa từng có phát sinh giao dịch nào -> trả về danh sách rỗng
            if (minDateScan == null || DateEnd < minDateScan.Value.Date)
            {
                return result;
            }

            // Nếu DateBegin nhỏ hơn minDateScan, tự động co DateBegin về minDateScan để không sinh ra các bucket trống trước ngày kho có dữ liệu
            if (DateBegin < minDateScan.Value.Date)
            {
                DateBegin = new DateTime(minDateScan.Value.Year, minDateScan.Value.Month, minDateScan.Value.Day, 0, 0, 0);
            }

            // Mốc bắt đầu thực tế để tính toán tích lũy: lấy max giữa mốc đầu năm 2025 và ngày phát sinh thực tế đầu tiên của kho
            var SystemStartDate = new DateTime(2025, 1, 1, 0, 0, 0);
            if (minDateScan.Value > SystemStartDate)
            {
                SystemStartDate = new DateTime(minDateScan.Value.Year, minDateScan.Value.Month, minDateScan.Value.Day, 0, 0, 0);
            }

            // 3. Query dữ liệu Nhập kho trong khoảng [DateBegin, DateEnd]
            swStep.Restart();
            var RawInputList = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o =>
                o.Active == true &&
                // o.IsStock != true &&
                o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID &&
                (FilterMaterialIDs == null || (o.MaterialID != null && FilterMaterialIDs.Contains(o.MaterialID.Value))) &&
                o.DateScan != null &&
                o.DateScan >= DateBegin &&
                o.DateScan <= DateEnd
            ).Select(o => new
            {
                o.ID,
                ParentID = ReportMode == "quantity" ? 0L : o.ParentID,
                o.MaterialID,
                o.DateScan,
                o.Quantity,
                Price = ReportMode == "quantity" ? 0m : o.Price
            }).ToListAsync();

            Console.WriteLine($"⏱️ [Step 2 - RawInput Query]: {swStep.ElapsedMilliseconds} ms (Rows: {RawInputList.Count})");

            // Lấy danh sách ParentID để map InvoiceInputID (chỉ cần chạy khi tính giá trị tiền tệ)
            swStep.Restart();
            var InvoiceInputIDByWarehouseInputID = new Dictionary<long, long>();
            var PriceByInvoiceAndMaterial = new Dictionary<string, decimal>();

            if (ReportMode != "quantity")
            {
                var ListInputParentID = RawInputList.Where(o => o.ParentID > 0)
                    .Select(o => o.ParentID!.Value).Distinct().ToList();

                if (ListInputParentID.Count > 0)
                {
                    var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => ListInputParentID.Contains(o.ID))
                        .Select(o => new { o.ID, o.InvoiceInputID }).ToListAsync();

                    foreach (var Item in ListWarehouseInput)
                    {
                        if (Item.InvoiceInputID > 0)
                        {
                            InvoiceInputIDByWarehouseInputID[Item.ID] = Item.InvoiceInputID.Value;
                        }
                    }
                }

                // Lấy danh bạ Đơn giá từ Hóa đơn đầu vào (InvoiceInputDetail)
                var ListAllInvoiceInputID = InvoiceInputIDByWarehouseInputID.Values.Distinct().ToList();

                if (ListAllInvoiceInputID.Count > 0)
                {
                    var ListInvoiceDetail = await _InvoiceInputDetailRepository.GetByCondition(o =>
                        o.Active == true &&
                        o.ParentID > 0 &&
                        ListAllInvoiceInputID.Contains(o.ParentID!.Value) &&
                        (o.Price ?? 0) > 0
                    ).Select(o => new { o.ParentID, o.MaterialID, o.Price }).ToListAsync();

                    foreach (var Item in ListInvoiceDetail)
                    {
                        if (Item.ParentID > 0 && Item.MaterialID > 0)
                        {
                            var Key = Item.ParentID!.Value + "_" + Item.MaterialID!.Value;
                            if (!PriceByInvoiceAndMaterial.ContainsKey(Key) || Item.Price!.Value > PriceByInvoiceAndMaterial[Key])
                            {
                                PriceByInvoiceAndMaterial[Key] = Item.Price!.Value;
                            }
                        }
                    }
                }
            }

            Console.WriteLine($"⏱️ [Step 3 - Map Price Input]: {swStep.ElapsedMilliseconds} ms (Bypassed in quantity mode: {ReportMode == "quantity"})");

            // 4. Query dữ liệu Xuất kho trong khoảng [DateBegin, DateEnd]
            swStep.Restart();
            var RawOutputList = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o =>
                o.Active == true &&
                o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID &&
                (FilterMaterialIDs == null || (o.MaterialID != null && FilterMaterialIDs.Contains(o.MaterialID.Value))) &&
                o.DateScan != null &&
                o.DateScan >= DateBegin &&
                o.DateScan <= DateEnd
            ).Select(o => new
            {
                o.ID,
                Barcode = ReportMode == "quantity" ? null : o.Barcode,
                InvoiceInputID = ReportMode == "quantity" ? 0L : o.InvoiceInputID,
                o.MaterialID,
                o.DateScan,
                o.Quantity,
                Price = ReportMode == "quantity" ? 0m : o.Price
            }).ToListAsync();

            Console.WriteLine($"⏱️ [Step 4 - RawOutput Query]: {swStep.ElapsedMilliseconds} ms (Rows: {RawOutputList.Count})");

            // Trace ngược từ Barcode xuất kho sang WarehouseInputDetailBarcode để lấy phiếu nhập gốc (chỉ cần chạy khi tính giá trị tiền tệ)
            swStep.Restart();
            var OutputWarehouseInputIDByBarcode = new Dictionary<string, long>();

            if (ReportMode != "quantity")
            {
                var ListOutputBarcodeString = RawOutputList.Where(o => !string.IsNullOrEmpty(o.Barcode)).Select(o => o.Barcode!).Distinct().ToList();

                if (ListOutputBarcodeString.Count > 0)
                {
                    var ListOutputInputBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o =>
                        o.Active == true &&
                        // o.IsStock != true &&
                        o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID &&
                        ListOutputBarcodeString.Contains(o.Barcode ?? "")
                    ).Select(o => new { o.Barcode, o.ParentID }).ToListAsync();

                    foreach (var Item in ListOutputInputBarcode)
                    {
                        if (!string.IsNullOrEmpty(Item.Barcode) && Item.ParentID > 0 && !OutputWarehouseInputIDByBarcode.ContainsKey(Item.Barcode))
                        {
                            OutputWarehouseInputIDByBarcode[Item.Barcode] = Item.ParentID!.Value;
                        }
                    }
                }

                var ListOutputWarehouseInputID = OutputWarehouseInputIDByBarcode.Values.Distinct().ToList();
                var MissingOutputWarehouseInputID = ListOutputWarehouseInputID.Where(id => !InvoiceInputIDByWarehouseInputID.ContainsKey(id)).ToList();

                if (MissingOutputWarehouseInputID.Count > 0)
                {
                    var ListOutputWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => MissingOutputWarehouseInputID.Contains(o.ID))
                        .Select(o => new { o.ID, o.InvoiceInputID }).ToListAsync();

                    var ListNewOutputInvoiceInputID = new List<long>();
                    foreach (var Item in ListOutputWarehouseInput)
                    {
                        if (Item.InvoiceInputID > 0)
                        {
                            InvoiceInputIDByWarehouseInputID[Item.ID] = Item.InvoiceInputID.Value;
                            ListNewOutputInvoiceInputID.Add(Item.InvoiceInputID.Value);
                        }
                    }

                    if (ListNewOutputInvoiceInputID.Count > 0)
                    {
                        var ListInvoiceDetailOutput = await _InvoiceInputDetailRepository.GetByCondition(o =>
                            o.Active == true &&
                            o.ParentID > 0 &&
                            ListNewOutputInvoiceInputID.Contains(o.ParentID!.Value) &&
                            (o.Price ?? 0) > 0
                        ).Select(o => new { o.ParentID, o.MaterialID, o.Price }).ToListAsync();

                        foreach (var Item in ListInvoiceDetailOutput)
                        {
                            if (Item.ParentID > 0 && Item.MaterialID > 0)
                            {
                                var Key = Item.ParentID!.Value + "_" + Item.MaterialID!.Value;
                                if (!PriceByInvoiceAndMaterial.ContainsKey(Key) || Item.Price!.Value > PriceByInvoiceAndMaterial[Key])
                                {
                                    PriceByInvoiceAndMaterial[Key] = Item.Price!.Value;
                                }
                            }
                        }
                    }
                }
            }

            Console.WriteLine($"⏱️ [Step 5 - Trace Output & Map Price]: {swStep.ElapsedMilliseconds} ms (Bypassed in quantity mode: {ReportMode == "quantity"})");

            // 5. Sinh danh sách các Bucket chu kỳ liên tục từ DateBegin đến DateEnd
            var Buckets = GeneratePeriodBuckets(PeriodType, DateBegin, DateEnd);

            // Gom nhóm Nhập kho theo từng Bucket
            foreach (var Item in RawInputList)
            {
                if (Item.DateScan == null) continue;
                var Bucket = FindBucketForDate(Buckets, Item.DateScan.Value);
                if (Bucket != null)
                {
                    decimal RealPrice = 0m;
                    if (Item.ParentID > 0 && InvoiceInputIDByWarehouseInputID.TryGetValue(Item.ParentID.Value, out var InvoiceInputID))
                    {
                        var Key = InvoiceInputID + "_" + Item.MaterialID;
                        if (PriceByInvoiceAndMaterial.TryGetValue(Key, out var InvoicePrice) && InvoicePrice > 0)
                        {
                            RealPrice = InvoicePrice;
                        }
                    }

                    var Qty = Item.Quantity ?? 0m;
                    Bucket.TotalInputBarcodes++;
                    Bucket.TotalInputQuantity += Qty;
                    Bucket.InputValue += Qty * RealPrice;
                }
            }

            // Gom nhóm Xuất kho theo từng Bucket
            foreach (var Item in RawOutputList)
            {
                if (Item.DateScan == null) continue;
                var Bucket = FindBucketForDate(Buckets, Item.DateScan.Value);
                if (Bucket != null)
                {
                    decimal RealPrice = 0m;

                    long EffectiveInvoiceInputID = 0;
                    if (Item.Barcode != null && OutputWarehouseInputIDByBarcode.TryGetValue(Item.Barcode, out var OriginWarehouseInputID))
                    {
                        if (InvoiceInputIDByWarehouseInputID.TryGetValue(OriginWarehouseInputID, out var OriginInvoiceInputID))
                        {
                            EffectiveInvoiceInputID = OriginInvoiceInputID;
                        }
                    }
                    if (EffectiveInvoiceInputID <= 0 && (Item.InvoiceInputID ?? 0) > 0)
                    {
                        EffectiveInvoiceInputID = Item.InvoiceInputID!.Value;
                    }

                    if (EffectiveInvoiceInputID > 0)
                    {
                        var Key = EffectiveInvoiceInputID + "_" + Item.MaterialID;
                        if (PriceByInvoiceAndMaterial.TryGetValue(Key, out var InvoicePrice) && InvoicePrice > 0)
                        {
                            RealPrice = InvoicePrice;
                        }
                    }

                    var Qty = Item.Quantity ?? 0m;
                    Bucket.TotalOutputBarcodes++;
                    Bucket.TotalOutputQuantity += Qty;
                    Bucket.OutputValue += Qty * RealPrice;
                }
            }

            // 6. TÍNH THUẬN TỪ MỐC 0 (FORWARD ACCUMULATION FROM 0)
            // Bước 6.1: Tính tồn lũy kế từ mốc hệ thống (2025-01-01) cho đến trước DateBegin (nếu DateBegin > SystemStartDate)
            swStep.Restart();
            decimal RunningStock = 0m;
            decimal RunningStockQuantity = 0m;
            if (DateBegin > SystemStartDate)
            {
                if (ReportMode == "quantity")
                {
                    // Tối ưu đột phá cho mode Quantity: MariaDB tính SUM trực tiếp trên DB, không nạp barcode về RAM
                    var PriorInputQuantitySum = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o =>
                        o.Active == true &&
                        // o.IsStock != true &&
                        o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID &&
                        (FilterMaterialIDs == null || (o.MaterialID != null && FilterMaterialIDs.Contains(o.MaterialID.Value))) &&
                        o.DateScan != null &&
                        o.DateScan >= SystemStartDate &&
                        o.DateScan < DateBegin
                    ).SumAsync(o => o.Quantity ?? 0m);

                    var PriorOutputQuantitySum = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o =>
                        o.Active == true &&
                        o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID &&
                        (FilterMaterialIDs == null || (o.MaterialID != null && FilterMaterialIDs.Contains(o.MaterialID.Value))) &&
                        o.DateScan != null &&
                        o.DateScan >= SystemStartDate &&
                        o.DateScan < DateBegin
                    ).SumAsync(o => o.Quantity ?? 0m);

                    RunningStockQuantity = PriorInputQuantitySum - PriorOutputQuantitySum;
                }
                else
                {
                    // Mode Value cũ: Giữ nguyên 100% logic nạp barcode và dò giá USD cho màn hình WarehouseStockByTime
                    var PriorInputList = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o =>
                        o.Active == true &&
                        // o.IsStock != true &&
                        o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID &&
                        (FilterMaterialIDs == null || (o.MaterialID != null && FilterMaterialIDs.Contains(o.MaterialID.Value))) &&
                        o.DateScan != null &&
                        o.DateScan >= SystemStartDate &&
                        o.DateScan < DateBegin
                    ).Select(o => new { o.ParentID, o.MaterialID, o.Quantity }).ToListAsync();

                    var PriorOutputList = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o =>
                        o.Active == true &&
                        o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID &&
                        (FilterMaterialIDs == null || (o.MaterialID != null && FilterMaterialIDs.Contains(o.MaterialID.Value))) &&
                        o.DateScan != null &&
                        o.DateScan >= SystemStartDate &&
                        o.DateScan < DateBegin
                    ).Select(o => new { o.Barcode, o.InvoiceInputID, o.MaterialID, o.Quantity }).ToListAsync();

                    // Thu thập ParentID và Barcode của khoảng trước DateBegin để map giá Invoice (nếu chưa có trong dict)
                    var PriorInputParentIDs = PriorInputList.Where(o => o.ParentID > 0 && !InvoiceInputIDByWarehouseInputID.ContainsKey(o.ParentID!.Value)).Select(o => o.ParentID!.Value).Distinct().ToList();
                    if (PriorInputParentIDs.Count > 0)
                    {
                        var ListInv = await _WarehouseInputRepository.GetByCondition(o => PriorInputParentIDs.Contains(o.ID)).Select(o => new { o.ID, o.InvoiceInputID }).ToListAsync();
                        foreach (var it in ListInv) if (it.InvoiceInputID > 0) InvoiceInputIDByWarehouseInputID[it.ID] = it.InvoiceInputID.Value;
                    }

                    var PriorOutputBarcodes = PriorOutputList.Where(o => !string.IsNullOrEmpty(o.Barcode)).Select(o => o.Barcode!).Distinct().ToList();
                    var PriorOutputBarcodeToInputID = new Dictionary<string, long>();
                    if (PriorOutputBarcodes.Count > 0)
                    {
                        var ListOutBarcodes = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && /* o.IsStock != true && */ o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && PriorOutputBarcodes.Contains(o.Barcode ?? "")).Select(o => new { o.Barcode, o.ParentID }).ToListAsync();
                        foreach (var it in ListOutBarcodes) if (!string.IsNullOrEmpty(it.Barcode) && it.ParentID > 0 && !PriorOutputBarcodeToInputID.ContainsKey(it.Barcode)) PriorOutputBarcodeToInputID[it.Barcode] = it.ParentID!.Value;
                    }

                    // Tính giá trị và số lượng Nhập trước DateBegin
                    decimal PriorInputValue = 0m;
                    decimal PriorInputQuantity = 0m;
                    foreach (var item in PriorInputList)
                    {
                        decimal price = 0m;
                        if (item.ParentID > 0 && InvoiceInputIDByWarehouseInputID.TryGetValue(item.ParentID.Value, out var invId))
                        {
                            var key = invId + "_" + item.MaterialID;
                            if (PriceByInvoiceAndMaterial.TryGetValue(key, out var pr) && pr > 0) price = pr;
                        }
                        var qty = item.Quantity ?? 0m;
                        PriorInputValue += qty * price;
                        PriorInputQuantity += qty;
                    }

                    // Tính giá trị và số lượng Xuất trước DateBegin
                    decimal PriorOutputValue = 0m;
                    decimal PriorOutputQuantity = 0m;
                    foreach (var item in PriorOutputList)
                    {
                        decimal price = 0m;
                        long effInvId = 0;
                        if (item.Barcode != null && PriorOutputBarcodeToInputID.TryGetValue(item.Barcode, out var origId) && InvoiceInputIDByWarehouseInputID.TryGetValue(origId, out var origInvId))
                        {
                            effInvId = origInvId;
                        }
                        if (effInvId <= 0 && (item.InvoiceInputID ?? 0) > 0) effInvId = item.InvoiceInputID!.Value;

                        if (effInvId > 0)
                        {
                            var key = effInvId + "_" + item.MaterialID;
                            if (PriceByInvoiceAndMaterial.TryGetValue(key, out var pr) && pr > 0) price = pr;
                        }
                        var qty = item.Quantity ?? 0m;
                        PriorOutputValue += qty * price;
                        PriorOutputQuantity += qty;
                    }

                    RunningStock = PriorInputValue - PriorOutputValue;
                    RunningStockQuantity = PriorInputQuantity - PriorOutputQuantity;
                }
            }
            Console.WriteLine($"⏱️ [Step 6 - Prior Accumulation from 2025]: {swStep.ElapsedMilliseconds} ms (Mode: {ReportMode})");

            // Bước 6.2: Duyệt thuận qua từng Bucket (từ quá khứ đến hiện tại) và cộng dồn tích lũy
            for (int i = 0; i < Buckets.Count; i++)
            {
                var Bucket = Buckets[i];
                // 1. Lũy kế Giá trị (USD)
                Bucket.BeginningStockValue = RunningStock;
                decimal ExactGap = Bucket.InputValue - Bucket.OutputValue;
                Bucket.GapValue = ExactGap;
                RunningStock += ExactGap;
                Bucket.EndingStockValue = RunningStock;

                // 2. Lũy kế Số lượng (Quantity) — cộng dồn mọi đơn vị tính
                Bucket.BeginningStockQuantity = RunningStockQuantity;
                decimal ExactGapQuantity = Bucket.TotalInputQuantity - Bucket.TotalOutputQuantity;
                Bucket.GapQuantity = ExactGapQuantity;
                RunningStockQuantity += ExactGapQuantity;
                Bucket.EndingStockQuantity = RunningStockQuantity;
            }

            // Đảo ngược danh sách: chu kỳ mới nhất lên đầu bảng (No = 1) để người dùng xem theo thói quen
            Buckets.Reverse();

            for (int i = 0; i < Buckets.Count; i++)
            {
                Buckets[i].No = i + 1;
            }

            result.List = Buckets;
            Console.WriteLine($"🏁 [TOTAL TIME WarehouseStockByTime]: {swTotal.ElapsedMilliseconds} ms (Buckets: {Buckets.Count})");
            return result;
        }

        private List<WarehouseStockByTime> GeneratePeriodBuckets(string periodType, DateTime dateBegin, DateTime dateEnd)
        {
            var list = new List<WarehouseStockByTime>();
            var cursor = dateBegin.Date;
            var endLimit = dateEnd.Date;

            switch (periodType)
            {
                case "day":
                    while (cursor <= endLimit)
                    {
                        var dayStart = cursor;
                        var dayEnd = cursor.AddDays(1).AddTicks(-1);
                        list.Add(new WarehouseStockByTime
                        {
                            PeriodKey = cursor.ToString("yyyy-MM-dd"),
                            PeriodName = cursor.ToString("dd/MM/yyyy"),
                            DateRange = cursor.ToString("dd/MM/yyyy"),
                            StartDate = dayStart,
                            EndDate = dayEnd
                        });
                        cursor = cursor.AddDays(1);
                    }
                    break;

                case "month":
                    var monthCursor = new DateTime(dateBegin.Year, dateBegin.Month, 1);
                    var monthEnd = new DateTime(dateEnd.Year, dateEnd.Month, 1);
                    while (monthCursor <= monthEnd)
                    {
                        var monthStart = monthCursor;
                        var monthLastDay = monthCursor.AddMonths(1).AddTicks(-1);
                        list.Add(new WarehouseStockByTime
                        {
                            PeriodKey = monthCursor.ToString("yyyy-MM"),
                            PeriodName = "Tháng " + monthCursor.ToString("MM/yyyy"),
                            DateRange = monthStart.ToString("dd/MM/yyyy") + " - " + monthLastDay.ToString("dd/MM/yyyy"),
                            StartDate = monthStart,
                            EndDate = monthLastDay
                        });
                        monthCursor = monthCursor.AddMonths(1);
                    }
                    break;

                case "quarter":
                    var quarterStartMonth = ((dateBegin.Month - 1) / 3) * 3 + 1;
                    var quarterCursor = new DateTime(dateBegin.Year, quarterStartMonth, 1);
                    var quarterEndMonth = ((dateEnd.Month - 1) / 3) * 3 + 1;
                    var quarterLimit = new DateTime(dateEnd.Year, quarterEndMonth, 1);
                    while (quarterCursor <= quarterLimit)
                    {
                        var qNum = ((quarterCursor.Month - 1) / 3) + 1;
                        var qStart = quarterCursor;
                        var qEnd = quarterCursor.AddMonths(3).AddTicks(-1);
                        list.Add(new WarehouseStockByTime
                        {
                            PeriodKey = quarterCursor.Year + "-Q" + qNum,
                            PeriodName = "Q" + qNum + "/" + quarterCursor.Year,
                            DateRange = qStart.ToString("dd/MM/yyyy") + " - " + qEnd.ToString("dd/MM/yyyy"),
                            StartDate = qStart,
                            EndDate = qEnd
                        });
                        quarterCursor = quarterCursor.AddMonths(3);
                    }
                    break;

                case "year":
                    for (int y = dateBegin.Year; y <= dateEnd.Year; y++)
                    {
                        var yStart = new DateTime(y, 1, 1, 0, 0, 0);
                        var yEnd = new DateTime(y, 12, 31, 23, 59, 59);
                        list.Add(new WarehouseStockByTime
                        {
                            PeriodKey = y.ToString(),
                            PeriodName = "Năm " + y,
                            DateRange = "01/01/" + y + " - 31/12/" + y,
                            StartDate = yStart,
                            EndDate = yEnd
                        });
                    }
                    break;

                case "week":
                default:
                    var current = dateBegin.Date;
                    int diff = (7 + (current.DayOfWeek - DayOfWeek.Monday)) % 7;
                    current = current.AddDays(-1 * diff); // Đưa về thứ 2 đầu tuần

                    while (current <= endLimit)
                    {
                        var weekStart = current;
                        var weekEnd = current.AddDays(6).AddHours(23).AddMinutes(59).AddSeconds(59);

                        // Chỉ thêm tuần nếu tuần đó có giao thoa với khoảng thời gian [dateBegin, endLimit]
                        // Loại bỏ trường hợp tuần nằm hoàn toàn trước dateBegin do lùi về Thứ Hai
                        if (weekEnd >= dateBegin)
                        {
                            var cal = System.Globalization.CultureInfo.InvariantCulture.Calendar;
                            int weekNumber = cal.GetWeekOfYear(weekStart.AddDays(3), System.Globalization.CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
                            int year = weekStart.AddDays(3).Year;

                            list.Add(new WarehouseStockByTime
                            {
                                PeriodKey = year + "-W" + weekNumber.ToString("00"),
                                PeriodName = "Week " + weekNumber.ToString("00"),
                                DateRange = weekStart.ToString("dd/MM/yyyy") + " - " + weekEnd.ToString("dd/MM/yyyy"),
                                StartDate = weekStart,
                                EndDate = weekEnd
                            });
                        }

                        current = current.AddDays(7);
                    }
                    break;
            }

            return list;
        }

        private WarehouseStockByTime? FindBucketForDate(List<WarehouseStockByTime> buckets, DateTime date)
        {
            foreach (var b in buckets)
            {
                if (b.StartDate != null && b.EndDate != null && date >= b.StartDate.Value && date <= b.EndDate.Value)
                {
                    return b;
                }
            }
            return null;
        }

        public virtual async Task<BaseResult<WarehouseStockByValue>> GetStockByTimeInputDetailToListAsync(BaseParameter<WarehouseStock> BaseParameter)
        {
            var result = new BaseResult<WarehouseStockByValue>();
            result.List = new List<WarehouseStockByValue>();

            if (BaseParameter.CategoryDepartmentID <= 0 || BaseParameter.DateBegin == null || BaseParameter.DateEnd == null)
            {
                return result;
            }

            var DateBegin = new DateTime(BaseParameter.DateBegin.Value.Year, BaseParameter.DateBegin.Value.Month, BaseParameter.DateBegin.Value.Day, 0, 0, 0);
            var DateEnd = new DateTime(BaseParameter.DateEnd.Value.Year, BaseParameter.DateEnd.Value.Month, BaseParameter.DateEnd.Value.Day, 23, 59, 59);

            var SearchMaterialCode = !string.IsNullOrEmpty(BaseParameter.SearchString) ? BaseParameter.SearchString.Trim() : null;
            List<long>? FilterMaterialIDs = null;
            if (!string.IsNullOrEmpty(SearchMaterialCode))
            {
                FilterMaterialIDs = await _MaterialRepository.GetByCondition(o => o.Active == true && (o.Code == SearchMaterialCode || (BaseParameter.CompanyID > 0 && o.CompanyID == BaseParameter.CompanyID && o.Code == SearchMaterialCode)))
                    .Select(o => o.ID).ToListAsync();

                if (FilterMaterialIDs.Count == 0)
                {
                    return result;
                }
            }

            // 1. Lấy danh sách barcode nhập kho trong khoảng thời gian [DateBegin, DateEnd]
            var QueryBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o =>
                o.Active == true &&
                o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID &&
                (FilterMaterialIDs == null || (o.MaterialID != null && FilterMaterialIDs.Contains(o.MaterialID.Value))) &&
                o.DateScan != null &&
                o.DateScan >= DateBegin &&
                o.DateScan <= DateEnd
            ).OrderByDescending(o => o.DateScan).ToListAsync();

            if (QueryBarcode.Count == 0)
            {
                return result;
            }

            // 2. Map ParentID (WarehouseInput) sang InvoiceInputID và Mã hóa đơn
            var ListParentID = QueryBarcode.Where(o => o.ParentID > 0).Select(o => o.ParentID!.Value).Distinct().ToList();
            var InvoiceInputIDByWarehouseInputID = new Dictionary<long, long>();

            if (ListParentID.Count > 0)
            {
                var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => ListParentID.Contains(o.ID))
                    .Select(o => new { o.ID, o.InvoiceInputID }).ToListAsync();

                foreach (var Item in ListWarehouseInput)
                {
                    if (Item.InvoiceInputID > 0)
                    {
                        InvoiceInputIDByWarehouseInputID[Item.ID] = Item.InvoiceInputID.Value;
                    }
                }
            }

            var ListInvoiceInputID = InvoiceInputIDByWarehouseInputID.Values.Distinct().ToList();
            var InvoiceCodeByID = new Dictionary<long, string>();
            var PriceByInvoiceAndMaterial = new Dictionary<string, decimal>();

            if (ListInvoiceInputID.Count > 0)
            {
                var ListInvoice = await _InvoiceInputRepository.GetByCondition(o => ListInvoiceInputID.Contains(o.ID))
                    .Select(o => new { o.ID, o.Code }).ToListAsync();

                foreach (var Inv in ListInvoice)
                {
                    if (!string.IsNullOrEmpty(Inv.Code))
                    {
                        InvoiceCodeByID[Inv.ID] = Inv.Code;
                    }
                }

                // 3. Lấy đơn giá chuẩn từ InvoiceInputDetail (khử trùng lặp bằng MAX Price)
                var ListInvoiceDetail = await _InvoiceInputDetailRepository.GetByCondition(o =>
                    o.Active == true &&
                    o.ParentID > 0 &&
                    ListInvoiceInputID.Contains(o.ParentID!.Value) &&
                    (o.Price ?? 0) > 0
                ).Select(o => new { o.ParentID, o.MaterialID, o.Price }).ToListAsync();

                foreach (var Item in ListInvoiceDetail)
                {
                    if (Item.ParentID > 0 && Item.MaterialID > 0)
                    {
                        var Key = Item.ParentID!.Value + "_" + Item.MaterialID!.Value;
                        if (!PriceByInvoiceAndMaterial.ContainsKey(Key) || Item.Price!.Value > PriceByInvoiceAndMaterial[Key])
                        {
                            PriceByInvoiceAndMaterial[Key] = Item.Price!.Value;
                        }
                    }
                }
            }

            // 4. Đổ dữ liệu chi tiết trả về
            foreach (var Barcode in QueryBarcode)
            {
                var Detail = new WarehouseStockByValue();
                Detail.BarcodeID = Barcode.ID;
                Detail.Barcode = Barcode.Barcode;
                Detail.MaterialID = Barcode.MaterialID;
                Detail.ProductID = Barcode.ProductID;
                Detail.MaterialName = Barcode.MaterialName;
                Detail.ProductionCode = Barcode.ProductionCode;
                Detail.DateScan = Barcode.DateScan;
                Detail.UpdateDate = Barcode.UpdateDate;
                Detail.Quantity = Barcode.Quantity;
                Detail.QuantitySNP = Barcode.QuantitySNP;
                Detail.QuantityOutput = Barcode.QuantityOutput;
                Detail.QuantityInventory = Barcode.QuantityInventory;
                Detail.CategoryUnitName = Barcode.CategoryUnitName;

                if (Barcode.ParentID > 0 && InvoiceInputIDByWarehouseInputID.TryGetValue(Barcode.ParentID.Value, out var InvoiceInputID))
                {
                    Detail.InvoiceInputID = InvoiceInputID;
                    if (InvoiceCodeByID.TryGetValue(InvoiceInputID, out var InvCode))
                    {
                        Detail.InvoiceInputCode = InvCode;
                    }

                    var Key = InvoiceInputID + "_" + Barcode.MaterialID;
                    if (PriceByInvoiceAndMaterial.TryGetValue(Key, out var RealPrice) && RealPrice > 0)
                    {
                        Detail.Price = RealPrice;
                    }
                    else
                    {
                        Detail.Price = Barcode.Price;
                    }
                }
                else
                {
                    Detail.Price = Barcode.Price;
                }

                var UnitPrice = Detail.Price ?? 0m;
                var Qty = Detail.Quantity ?? 0m;
                Detail.TotalPrice = Qty * UnitPrice;
                Detail.TotalFinal = Detail.TotalPrice;

                result.List.Add(Detail);
            }

            // Tính tổng giá trị chính thức trả về từ API (làm tròn 2 chữ số thập phân)
            result.Count01 = Math.Round(result.List.Sum(o => o.TotalFinal ?? 0m), 2);

            return result;
        }

        public virtual async Task<BaseResult<WarehouseStockByValue>> GetStockByTimeOutputDetailToListAsync(BaseParameter<WarehouseStock> BaseParameter)
        {
            var result = new BaseResult<WarehouseStockByValue>();
            result.List = new List<WarehouseStockByValue>();

            if (BaseParameter.CategoryDepartmentID <= 0 || BaseParameter.DateBegin == null || BaseParameter.DateEnd == null)
            {
                return result;
            }

            var DateBegin = new DateTime(BaseParameter.DateBegin.Value.Year, BaseParameter.DateBegin.Value.Month, BaseParameter.DateBegin.Value.Day, 0, 0, 0);
            var DateEnd = new DateTime(BaseParameter.DateEnd.Value.Year, BaseParameter.DateEnd.Value.Month, BaseParameter.DateEnd.Value.Day, 23, 59, 59);

            var SearchMaterialCode = !string.IsNullOrEmpty(BaseParameter.SearchString) ? BaseParameter.SearchString.Trim() : null;
            List<long>? FilterMaterialIDs = null;
            if (!string.IsNullOrEmpty(SearchMaterialCode))
            {
                FilterMaterialIDs = await _MaterialRepository.GetByCondition(o => o.Active == true && (o.Code == SearchMaterialCode || (BaseParameter.CompanyID > 0 && o.CompanyID == BaseParameter.CompanyID && o.Code == SearchMaterialCode)))
                    .Select(o => o.ID).ToListAsync();

                if (FilterMaterialIDs.Count == 0)
                {
                    return result;
                }
            }

            // 1. Lấy danh sách barcode xuất kho trong khoảng thời gian [DateBegin, DateEnd]
            var QueryBarcode = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o =>
                o.Active == true &&
                o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID &&
                (FilterMaterialIDs == null || (o.MaterialID != null && FilterMaterialIDs.Contains(o.MaterialID.Value))) &&
                o.DateScan != null &&
                o.DateScan >= DateBegin &&
                o.DateScan <= DateEnd
            ).OrderByDescending(o => o.DateScan).ToListAsync();

            if (QueryBarcode.Count == 0)
            {
                return result;
            }

            // 2. Trace ngược thông tin từ WarehouseInputDetailBarcode theo Barcode để lấy ProductionCode và Invoice gốc
            var ListBarcodeString = QueryBarcode.Where(o => !string.IsNullOrEmpty(o.Barcode)).Select(o => o.Barcode!).Distinct().ToList();
            var ProductionCodeByBarcode = new Dictionary<string, string>();
            var WarehouseInputIDByBarcode = new Dictionary<string, long>();

            if (ListBarcodeString.Count > 0)
            {
                var ListInputBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o =>
                    o.Active == true &&
                    o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID &&
                    ListBarcodeString.Contains(o.Barcode ?? "")
                ).Select(o => new { o.Barcode, o.ProductionCode, o.ParentID }).ToListAsync();

                foreach (var Item in ListInputBarcode)
                {
                    if (!string.IsNullOrEmpty(Item.Barcode))
                    {
                        if (!string.IsNullOrEmpty(Item.ProductionCode) && !ProductionCodeByBarcode.ContainsKey(Item.Barcode))
                        {
                            ProductionCodeByBarcode[Item.Barcode] = Item.ProductionCode;
                        }
                        if (Item.ParentID > 0 && !WarehouseInputIDByBarcode.ContainsKey(Item.Barcode))
                        {
                            WarehouseInputIDByBarcode[Item.Barcode] = Item.ParentID!.Value;
                        }
                    }
                }
            }

            // 3. Map WarehouseInput sang InvoiceInputID
            var ListWarehouseInputID = WarehouseInputIDByBarcode.Values.Distinct().ToList();
            var InvoiceInputIDByWarehouseInputID = new Dictionary<long, long>();

            if (ListWarehouseInputID.Count > 0)
            {
                var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => ListWarehouseInputID.Contains(o.ID))
                    .Select(o => new { o.ID, o.InvoiceInputID }).ToListAsync();

                foreach (var Item in ListWarehouseInput)
                {
                    if (Item.InvoiceInputID > 0)
                    {
                        InvoiceInputIDByWarehouseInputID[Item.ID] = Item.InvoiceInputID.Value;
                    }
                }
            }

            // 4. Lấy thông tin Hóa đơn (Mã và Đơn giá từ InvoiceInputDetail)
            var ListInvoiceInputID = QueryBarcode.Where(o => (o.InvoiceInputID ?? 0) > 0).Select(o => o.InvoiceInputID!.Value)
                .Union(InvoiceInputIDByWarehouseInputID.Values).Distinct().ToList();
            var InvoiceCodeByID = new Dictionary<long, string>();
            var PriceByInvoiceAndMaterial = new Dictionary<string, decimal>();

            if (ListInvoiceInputID.Count > 0)
            {
                var ListInvoice = await _InvoiceInputRepository.GetByCondition(o => ListInvoiceInputID.Contains(o.ID))
                    .Select(o => new { o.ID, o.Code }).ToListAsync();

                foreach (var Inv in ListInvoice)
                {
                    if (!string.IsNullOrEmpty(Inv.Code))
                    {
                        InvoiceCodeByID[Inv.ID] = Inv.Code;
                    }
                }

                // Khử trùng lặp bằng MAX Price
                var ListInvoiceDetail = await _InvoiceInputDetailRepository.GetByCondition(o =>
                    o.Active == true &&
                    o.ParentID > 0 &&
                    ListInvoiceInputID.Contains(o.ParentID!.Value) &&
                    (o.Price ?? 0) > 0
                ).Select(o => new { o.ParentID, o.MaterialID, o.Price }).ToListAsync();

                foreach (var Item in ListInvoiceDetail)
                {
                    if (Item.ParentID > 0 && Item.MaterialID > 0)
                    {
                        var Key = Item.ParentID!.Value + "_" + Item.MaterialID!.Value;
                        if (!PriceByInvoiceAndMaterial.ContainsKey(Key) || Item.Price!.Value > PriceByInvoiceAndMaterial[Key])
                        {
                            PriceByInvoiceAndMaterial[Key] = Item.Price!.Value;
                        }
                    }
                }
            }

            // 5. Đổ dữ liệu chi tiết xuất kho trả về
            foreach (var Barcode in QueryBarcode)
            {
                var Detail = new WarehouseStockByValue();
                Detail.BarcodeID = Barcode.ID;
                Detail.Barcode = Barcode.Barcode;
                Detail.MaterialID = Barcode.MaterialID;
                Detail.ProductID = Barcode.ProductID;
                Detail.MaterialName = Barcode.MaterialName;
                Detail.ProductionCode = !string.IsNullOrEmpty(Barcode.ProductionCode) ? Barcode.ProductionCode : (Barcode.Barcode != null && ProductionCodeByBarcode.TryGetValue(Barcode.Barcode, out var ProdCode) ? ProdCode : null);
                Detail.DateScan = Barcode.DateScan;
                Detail.UpdateDate = Barcode.UpdateDate;
                Detail.Quantity = Barcode.Quantity;
                Detail.CategoryUnitName = Barcode.CategoryUnitName;

                // Xác định InvoiceInputID: Luôn luôn lấy từ phiếu nhập gốc theo Barcode
                long EffectiveInvoiceInputID = 0;
                if (Barcode.Barcode != null && WarehouseInputIDByBarcode.TryGetValue(Barcode.Barcode, out var OriginWarehouseInputID))
                {
                    if (InvoiceInputIDByWarehouseInputID.TryGetValue(OriginWarehouseInputID, out var OriginInvoiceInputID))
                    {
                        EffectiveInvoiceInputID = OriginInvoiceInputID;
                    }
                }
                if (EffectiveInvoiceInputID <= 0 && (Barcode.InvoiceInputID ?? 0) > 0)
                {
                    EffectiveInvoiceInputID = Barcode.InvoiceInputID!.Value;
                }

                if (EffectiveInvoiceInputID > 0)
                {
                    Detail.InvoiceInputID = EffectiveInvoiceInputID;
                    if (InvoiceCodeByID.TryGetValue(EffectiveInvoiceInputID, out var InvCode))
                    {
                        Detail.InvoiceInputCode = InvCode;
                    }

                    var Key = EffectiveInvoiceInputID + "_" + Barcode.MaterialID;
                    if (PriceByInvoiceAndMaterial.TryGetValue(Key, out var RealPrice) && RealPrice > 0)
                    {
                        Detail.Price = RealPrice;
                    }
                    else
                    {
                        Detail.Price = Barcode.Price;
                    }
                }
                else
                {
                    Detail.InvoiceInputID = Barcode.InvoiceInputID;
                    Detail.Price = Barcode.Price;
                }

                var UnitPrice = Detail.Price ?? 0m;
                var Qty = Detail.Quantity ?? 0m;
                Detail.TotalPrice = Qty * UnitPrice;
                Detail.TotalFinal = Detail.TotalPrice;

                result.List.Add(Detail);
            }

            // Tính tổng giá trị chính thức trả về từ API (làm tròn 2 chữ số thập phân)
            result.Count01 = Math.Round(result.List.Sum(o => o.TotalFinal ?? 0m), 2);

            return result;
        }

        public virtual async Task<BaseResult<WarehouseStock>> SyncAsync(BaseParameter<WarehouseStock> BaseParameter)
        {
            var result = new BaseResult<WarehouseStock>();
            result.List = new List<WarehouseStock>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.Action > 0)
            {
                await MySQLHelper.ERPSyncAsync(GlobalHelper.ERP_MariaDBConectionString);
                int IsCheck = 0;
                if (BaseParameter.Year > 0)
                {
                    if (BaseParameter.Month > 0)
                    {
                        if (BaseParameter.Day > 0)
                        {
                            IsCheck = 10;
                        }
                        else
                        {
                            IsCheck = 20;
                        }
                    }
                    else
                    {
                        IsCheck = 30;
                    }
                }
                if (BaseParameter.Action == 1 && BaseParameter.CategoryDepartmentID > 0)
                {
                    string sql = @"DELETE FROM WarehouseStock WHERE CategoryDepartmentID=" + BaseParameter.CategoryDepartmentID + " AND Action=" + BaseParameter.Action + " AND Active=" + BaseParameter.Active;
                    await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);
                    await MySQLHelper.ERPSyncAsync02(GlobalHelper.ERP_MariaDBConectionString);

                    var ListWarehouseInputDetailBarcode = new List<WarehouseInputDetailBarcode>();
                    switch (IsCheck)
                    {
                        case 0:
                            ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID).OrderBy(o => o.DateScan).ToListAsync();
                            break;
                        case 10:
                            ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.DateScan != null && o.DateScan.Value.Year == BaseParameter.Year && o.DateScan.Value.Month == BaseParameter.Month && o.DateScan.Value.Day == BaseParameter.Day).OrderBy(o => o.DateScan).ToListAsync();
                            break;
                        case 20:
                            ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.DateScan != null && o.DateScan.Value.Year == BaseParameter.Year && o.DateScan.Value.Month == BaseParameter.Month).OrderBy(o => o.DateScan).ToListAsync();
                            break;
                        case 30:
                            ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.DateScan != null && o.DateScan.Value.Year == BaseParameter.Year).OrderBy(o => o.DateScan).ToListAsync();
                            break;
                    }
                    if (ListWarehouseInputDetailBarcode.Count > 0)
                    {
                        var ListWarehouseStock = new List<WarehouseStock>();
                        var ListWarehouseInputDetailBarcodeMaterialName = new List<string>();
                        if (BaseParameter.Active == true)
                        {
                            ListWarehouseInputDetailBarcodeMaterialName = ListWarehouseInputDetailBarcode.Select(o => o.MaterialName).Distinct().ToList();
                        }
                        else
                        {
                            ListWarehouseInputDetailBarcodeMaterialName = ListWarehouseInputDetailBarcode.Select(o => o.Name).Distinct().ToList();
                        }
                        if (BaseParameter.IsComplete == true)
                        {
                            if (BaseParameter.Active == true)
                            {
                                var ListWarehouseInputDetailBarcodeMaterialID = new List<long?>();
                                ListWarehouseInputDetailBarcodeMaterialID = ListWarehouseInputDetailBarcode.Where(o => o.MaterialID > 0).Select(o => o.MaterialID).Distinct().ToList();
                                var ListMaterialID = string.Join(",", ListWarehouseInputDetailBarcodeMaterialID);
                                sql = @"UPDATE WarehouseInputDetailBarcode JOIN Material ON WarehouseInputDetailBarcode.MaterialID=Material.ID SET WarehouseInputDetailBarcode.OriginalEquipmentManufacturer=Material.OriginalEquipmentManufacturer WHERE WarehouseInputDetailBarcode.Active=1 AND Material.OriginalEquipmentManufacturer IS NOT NULL AND Material.ID in (" + ListMaterialID + ") AND WarehouseInputDetailBarcode.CategoryDepartmentID=" + BaseParameter.CategoryDepartmentID;
                                await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);
                            }
                            else
                            {
                                var Count = 20;
                                for (var i = 0; i < ListWarehouseInputDetailBarcodeMaterialName.Count; i = i + Count)
                                {
                                    var ListWarehouseInputDetailBarcodeMaterialNameSub = ListWarehouseInputDetailBarcodeMaterialName.Skip(i).Take(Count).ToList();
                                    var ListMaterialName = string.Join(",", ListWarehouseInputDetailBarcodeMaterialNameSub.Select(x => $"'{x}'"));
                                    sql = @"UPDATE WarehouseInputDetailBarcode JOIN Material ON WarehouseInputDetailBarcode.Name=Material.Code SET WarehouseInputDetailBarcode.OriginalEquipmentManufacturer=Material.OriginalEquipmentManufacturer WHERE WarehouseInputDetailBarcode.Active=1 AND Material.OriginalEquipmentManufacturer IS NOT NULL AND Material.Code in (" + ListMaterialName + ") AND WarehouseInputDetailBarcode.CategoryDepartmentID=" + BaseParameter.CategoryDepartmentID;
                                    await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);
                                }
                            }

                            switch (IsCheck)
                            {
                                case 0:
                                    ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID).OrderBy(o => o.DateScan).ToListAsync();
                                    break;
                                case 10:
                                    ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.DateScan != null && o.DateScan.Value.Year == BaseParameter.Year && o.DateScan.Value.Month == BaseParameter.Month && o.DateScan.Value.Day == BaseParameter.Day).OrderBy(o => o.DateScan).ToListAsync();
                                    break;
                                case 20:
                                    ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.DateScan != null && o.DateScan.Value.Year == BaseParameter.Year && o.DateScan.Value.Month == BaseParameter.Month).OrderBy(o => o.DateScan).ToListAsync();
                                    break;
                                case 30:
                                    ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.DateScan != null && o.DateScan.Value.Year == BaseParameter.Year).OrderBy(o => o.DateScan).ToListAsync();
                                    break;
                            }
                        }


                        foreach (var MaterialName in ListWarehouseInputDetailBarcodeMaterialName)
                        {
                            if (!string.IsNullOrEmpty(MaterialName))
                            {
                                var WarehouseStock = new WarehouseStock();
                                WarehouseStock.CompanyID = BaseParameter.CompanyID;
                                WarehouseStock.CategoryDepartmentID = BaseParameter.CategoryDepartmentID;
                                WarehouseStock.Action = BaseParameter.Action;
                                WarehouseStock.Year = BaseParameter.Year;
                                WarehouseStock.Month = BaseParameter.Month;
                                WarehouseStock.Day = BaseParameter.Day;
                                WarehouseStock.UpdateDate = GlobalHelper.InitializationDateTime;
                                WarehouseStock.ProductionOrderID = 0;
                                WarehouseStock.Code = MaterialName;
                                WarehouseStock.Active = BaseParameter.Active;
                                if (BaseParameter.Active == true)
                                {
                                    WarehouseStock.QuantityInput00 = ListWarehouseInputDetailBarcode.Where(o => o.MaterialName == WarehouseStock.Code && o.IsStock != true).Sum(o => o.Quantity);
                                    WarehouseStock.QuantityOutput00 = ListWarehouseInputDetailBarcode.Where(o => o.MaterialName == WarehouseStock.Code && o.IsStock != true).Sum(o => o.QuantityOutput);
                                    WarehouseStock.FileName = string.Join(",", ListWarehouseInputDetailBarcode.Where(o => o.MaterialName == WarehouseStock.Code).Select(o => o.OriginalEquipmentManufacturer).Distinct().OrderBy(o => o).ToList());
                                    WarehouseStock.Description = string.Join(",", ListWarehouseInputDetailBarcode.Where(o => o.MaterialName == WarehouseStock.Code).Select(o => o.CategoryLocationName).Distinct().OrderBy(o => o).ToList());
                                }
                                else
                                {
                                    WarehouseStock.QuantityInput00 = ListWarehouseInputDetailBarcode.Where(o => o.Name == WarehouseStock.Code && o.IsStock != true).Sum(o => o.Quantity);
                                    WarehouseStock.QuantityOutput00 = ListWarehouseInputDetailBarcode.Where(o => o.Name == WarehouseStock.Code && o.IsStock != true).Sum(o => o.QuantityOutput);
                                    WarehouseStock.FileName = string.Join(",", ListWarehouseInputDetailBarcode.Where(o => o.Name == WarehouseStock.Code).Select(o => o.OriginalEquipmentManufacturer).Distinct().OrderBy(o => o).ToList());
                                    WarehouseStock.Description = string.Join(",", ListWarehouseInputDetailBarcode.Where(o => o.Name == WarehouseStock.Code).Select(o => o.CategoryLocationName).Distinct().OrderBy(o => o).ToList());
                                }

                                WarehouseStock.Quantity00 = WarehouseStock.QuantityInput00 - WarehouseStock.QuantityOutput00;
                                ListWarehouseStock.Add(WarehouseStock);
                            }
                        }
                        await _WarehouseStockRepository.AddRangeAsync(ListWarehouseStock);
                    }
                }
                if (BaseParameter.Action == 2)
                {
                    string sql = @"DELETE FROM WarehouseStock WHERE CompanyID=" + BaseParameter.CompanyID + " AND Action=" + BaseParameter.Action;
                    await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);
                    sql = @"UPDATE InvoiceInputDetail JOIN InvoiceInput ON InvoiceInputDetail.ParentID=InvoiceInput.ID SET InvoiceInputDetail.Code=InvoiceInput.Code";
                    await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);

                    var ListInvoiceInput = new List<InvoiceInput>();
                    switch (IsCheck)
                    {
                        case 0:
                            ListInvoiceInput = await _InvoiceInputRepository.GetByCondition(o => o.Active == true && o.IsComplete == true && o.CustomerID == BaseParameter.CompanyID).OrderBy(o => o.DateETA).ToListAsync();
                            break;
                        case 10:
                            ListInvoiceInput = await _InvoiceInputRepository.GetByCondition(o => o.Active == true && o.IsComplete == true && o.CustomerID == BaseParameter.CompanyID && o.DateETA != null && o.DateETA.Value.Year == BaseParameter.Year && o.DateETA.Value.Month == BaseParameter.Month && o.DateETA.Value.Day == BaseParameter.Day).OrderBy(o => o.DateETA).ToListAsync();
                            break;
                        case 20:
                            ListInvoiceInput = await _InvoiceInputRepository.GetByCondition(o => o.Active == true && o.IsComplete == true && o.CustomerID == BaseParameter.CompanyID && o.DateETA != null && o.DateETA.Value.Year == BaseParameter.Year && o.DateETA.Value.Month == BaseParameter.Month).OrderBy(o => o.DateETA).ToListAsync();
                            break;
                        case 30:
                            ListInvoiceInput = await _InvoiceInputRepository.GetByCondition(o => o.Active == true && o.IsComplete == true && o.CustomerID == BaseParameter.CompanyID && o.DateETA != null && o.DateETA.Value.Year == BaseParameter.Year).OrderBy(o => o.DateETA).ToListAsync();
                            break;
                    }

                    if (ListInvoiceInput.Count > 0)
                    {
                        var ListInvoiceInputID = ListInvoiceInput.Select(o => o.ID).Distinct().ToList();
                        var ListInvoiceInputDetail = await _InvoiceInputDetailRepository.GetByCondition(o => o.Active == true && o.ParentID > 0 && ListInvoiceInputID.Contains(o.ParentID ?? 0)).OrderBy(o => o.ParentID).ToListAsync();
                        var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.Active == true && o.InvoiceInputID > 0 && ListInvoiceInputID.Contains(o.InvoiceInputID ?? 0)).OrderBy(o => o.Date).ToListAsync();
                        var ListWarehouseInputID = ListWarehouseInput.Select(o => o.ID).Distinct().ToList();
                        var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.ParentID > 0 && ListWarehouseInputID.Contains(o.ParentID ?? 0)).OrderBy(o => o.DateScan).ToListAsync();
                        var ListWarehouseStock = new List<WarehouseStock>();
                        foreach (var InvoiceInput in ListInvoiceInput)
                        {
                            var ListInvoiceInputDetailSub = ListInvoiceInputDetail.Where(o => o.ParentID == InvoiceInput.ID).ToList();
                            var ListWarehouseInputSub = ListWarehouseInput.Where(o => o.InvoiceInputID == InvoiceInput.ID).ToList();
                            var ListWarehouseInputSubID = ListWarehouseInputSub.Select(o => o.ID).ToList();
                            var ListWarehouseInputDetailBarcodeSub = ListWarehouseInputDetailBarcode.Where(o => ListWarehouseInputSubID.Contains(o.ParentID ?? 0)).ToList();
                            var ListWarehouseInputDetailBarcodeSubMeterialName = ListWarehouseInputDetailBarcodeSub.Select(o => o.MaterialName).Distinct().ToList();
                            foreach (var MaterialName in ListWarehouseInputDetailBarcodeSubMeterialName)
                            {
                                if (!string.IsNullOrEmpty(MaterialName))
                                {
                                    var WarehouseStock = new WarehouseStock();
                                    WarehouseStock.Date = InvoiceInput.DateETA;
                                    WarehouseStock.Name = InvoiceInput.ID.ToString();
                                    WarehouseStock.Display = InvoiceInput.Code;
                                    WarehouseStock.CompanyID = BaseParameter.CompanyID;
                                    WarehouseStock.Action = BaseParameter.Action;
                                    WarehouseStock.Year = BaseParameter.Year;
                                    WarehouseStock.Month = BaseParameter.Month;
                                    WarehouseStock.Day = BaseParameter.Day;
                                    WarehouseStock.UpdateDate = GlobalHelper.InitializationDateTime;
                                    WarehouseStock.ProductionOrderID = 0;
                                    WarehouseStock.Code = MaterialName;
                                    WarehouseStock.QuantityStock = ListInvoiceInputDetailSub.Where(o => o.MaterialName == WarehouseStock.Code).Sum(o => o.Quantity ?? 0);
                                    if (WarehouseStock.QuantityStock == 0)
                                    {
                                        var Material = ListWarehouseInputDetailBarcodeSub.Where(o => o.MaterialName == WarehouseStock.Code).FirstOrDefault();
                                        if (Material != null && Material.ID > 0)
                                        {
                                            WarehouseStock.QuantityStock = ListInvoiceInputDetailSub.Where(o => o.MaterialID == Material.ID).Sum(o => o.Quantity ?? 0);
                                        }
                                    }
                                    if (WarehouseStock.QuantityStock == 0)
                                    {
                                        WarehouseStock.QuantityStock = ListInvoiceInputDetailSub.Where(o => o.MaterialName.Contains(WarehouseStock.Code)).Sum(o => o.Quantity ?? 0);
                                    }
                                    if (WarehouseStock.QuantityStock == 0)
                                    {
                                        WarehouseStock.QuantityStock = ListInvoiceInputDetailSub.Where(o => WarehouseStock.Code.Contains(o.MaterialName)).Sum(o => o.Quantity ?? 0);
                                    }
                                    WarehouseStock.QuantityInput00 = ListWarehouseInputDetailBarcodeSub.Where(o => o.MaterialName == WarehouseStock.Code && o.IsStock != true).Sum(o => o.Quantity ?? 0);
                                    WarehouseStock.QuantityOutput00 = ListWarehouseInputDetailBarcodeSub.Where(o => o.MaterialName == WarehouseStock.Code && o.IsStock != true).Sum(o => o.QuantityOutput ?? 0);
                                    WarehouseStock.Quantity00 = WarehouseStock.QuantityInput00 - WarehouseStock.QuantityOutput00;
                                    WarehouseStock.FileName = string.Join(",", ListWarehouseInputDetailBarcodeSub.Where(o => o.MaterialName == WarehouseStock.Code).Select(o => o.FileName).Distinct().OrderBy(o => o).ToList());
                                    WarehouseStock.Description = string.Join(",", ListWarehouseInputDetailBarcodeSub.Where(o => o.MaterialName == WarehouseStock.Code).Select(o => o.CategoryLocationName).Distinct().OrderBy(o => o).ToList());
                                    ListWarehouseStock.Add(WarehouseStock);
                                }
                            }
                        }
                        await _WarehouseStockRepository.AddRangeAsync(ListWarehouseStock);
                    }
                }
                if (BaseParameter.Action == 3 && BaseParameter.CategoryDepartmentID > 0)
                {
                    string sql = @"DELETE FROM WarehouseStock WHERE CategoryDepartmentID=" + BaseParameter.CategoryDepartmentID + " AND Action=" + BaseParameter.Action;
                    await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);

                    DateTime DateNow = GlobalHelper.InitializationDateTime;
                    DateTime Date06Month = DateNow.AddMonths(-6);
                    var ListWarehouseInputDetailBarcode = new List<WarehouseInputDetailBarcode>();
                    var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.Active == true && o.CustomerID == BaseParameter.CategoryDepartmentID).ToListAsync();
                    if (ListWarehouseInput.Count > 0)
                    {
                        var ListWarehouseInputID = ListWarehouseInput.Select(o => o.ID).ToList();
                        ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.ParentID > 0 && ListWarehouseInputID.Contains(o.ParentID ?? 0) && o.Active == true && o.DateScan != null).OrderBy(o => o.DateScan).ToListAsync();
                    }
                    var ListWarehouseOutputDetailBarcode = new List<WarehouseOutputDetailBarcode>();
                    var ListWarehouseOutput = await _WarehouseOutputRepository.GetByCondition(o => o.Active == true && o.SupplierID == BaseParameter.CategoryDepartmentID).ToListAsync();
                    if (ListWarehouseOutput.Count > 0)
                    {
                        var ListWarehouseOutputID = ListWarehouseOutput.Select(o => o.ID).ToList();
                        ListWarehouseOutputDetailBarcode = await _WarehouseOutputDetailBarcodeRepository.GetByCondition(o => o.ParentID > 0 && ListWarehouseOutputID.Contains(o.ParentID ?? 0) && o.Active == true && o.DateScan != null).OrderBy(o => o.DateScan).ToListAsync();
                    }

                    var ListWarehouseInputDetailBarcodeMaterialName = ListWarehouseInputDetailBarcode.Select(o => o.MaterialName).Distinct().ToList();
                    foreach (var MaterialName in ListWarehouseInputDetailBarcodeMaterialName)
                    {
                        if (!string.IsNullOrEmpty(MaterialName))
                        {
                            var WarehouseStock = new WarehouseStock();
                            WarehouseStock.Date = DateNow;
                            WarehouseStock.ProductionOrderID = 0;
                            WarehouseStock.Code = MaterialName;
                            WarehouseStock.CategoryDepartmentID = BaseParameter.CategoryDepartmentID;
                            WarehouseStock.Action = BaseParameter.Action;
                            WarehouseStock.Year = DateNow.Year;
                            WarehouseStock.Month = DateNow.Month;
                            WarehouseStock.Day = DateNow.Day;
                            var ListWarehouseInputDetailBarcodeSub = ListWarehouseInputDetailBarcode.Where(o => o.MaterialName == MaterialName && o.DateScan != null && o.DateScan >= Date06Month && o.IsStock != true).ToList();
                            if (ListWarehouseInputDetailBarcodeSub.Count > 0)
                            {
                                var ListWarehouseInputDetailBarcodeBarcode = ListWarehouseInputDetailBarcodeSub.Select(o => o.Barcode).Distinct().ToList();
                                var ListWarehouseOutputDetailBarcodeSub = ListWarehouseOutputDetailBarcode.Where(o => !string.IsNullOrEmpty(o.Barcode) && ListWarehouseInputDetailBarcodeBarcode.Contains(o.Barcode)).ToList();
                                var QuantityInput = ListWarehouseInputDetailBarcodeSub.Sum(o => o.Quantity ?? 0);
                                var QuantityOutput = ListWarehouseOutputDetailBarcodeSub.Sum(o => o.Quantity ?? 0);
                                var QuantityStock = QuantityInput - QuantityOutput;
                                WarehouseStock.Quantity01 = QuantityStock;
                            }
                            WarehouseStock.Description = WarehouseStock.Description + string.Join(";", ListWarehouseInputDetailBarcodeSub.Where(o => o.MaterialName == WarehouseStock.Code).ToList().Select(o => o.CategoryLocationName).Distinct());
                            ListWarehouseInputDetailBarcodeSub = ListWarehouseInputDetailBarcode.Where(o => o.MaterialName == MaterialName && o.DateScan != null && o.DateScan < Date06Month).ToList();
                            if (ListWarehouseInputDetailBarcodeSub.Count > 0)
                            {
                                var ListWarehouseInputDetailBarcodeBarcode = ListWarehouseInputDetailBarcodeSub.Select(o => o.Barcode).Distinct().ToList();
                                var ListWarehouseOutputDetailBarcodeSub = ListWarehouseOutputDetailBarcode.Where(o => !string.IsNullOrEmpty(o.Barcode) && ListWarehouseInputDetailBarcodeBarcode.Contains(o.Barcode)).ToList();
                                var QuantityInput = ListWarehouseInputDetailBarcodeSub.Sum(o => o.Quantity ?? 0);
                                var QuantityOutput = ListWarehouseOutputDetailBarcodeSub.Sum(o => o.Quantity ?? 0);
                                var QuantityStock = QuantityInput - QuantityOutput;
                                WarehouseStock.Quantity02 = QuantityStock;
                            }

                            WarehouseStock.Quantity00 = WarehouseStock.Quantity01 + WarehouseStock.Quantity02;
                            WarehouseStock.Description = WarehouseStock.Description + string.Join(";", ListWarehouseInputDetailBarcodeSub.Where(o => o.MaterialName == WarehouseStock.Code).ToList().Select(o => o.CategoryLocationName).Distinct());
                            var BaseParameterWarehouseStock = new BaseParameter<WarehouseStock>();
                            BaseParameterWarehouseStock.BaseModel = WarehouseStock;
                            await SaveAsync(BaseParameterWarehouseStock);
                        }
                    }
                }
                if (BaseParameter.Action == 4 && BaseParameter.CategoryDepartmentID > 0)
                {
                    var CategoryDepartment = await _CategoryDepartmentRepository.GetByIDAsync(BaseParameter.CategoryDepartmentID.Value);
                    if (CategoryDepartment.ID > 0 && CategoryDepartment.Code == "HOOKRACK")
                    {
                        var ListBOM = new List<BOM>();
                        if (!string.IsNullOrEmpty(BaseParameter.SearchString))
                        {
                            BaseParameter.SearchString = BaseParameter.SearchString.Trim();
                            ListBOM = await _BOMRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID && o.ParentID > 0 && !string.IsNullOrEmpty(o.MaterialCode) && o.ParentName == BaseParameter.SearchString).OrderByDescending(o => o.Date).ToListAsync();
                            if (ListBOM.Count == 0)
                            {
                                ListBOM = await _BOMRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID && o.ParentID > 0 && !string.IsNullOrEmpty(o.MaterialCode) && o.MaterialCode == BaseParameter.SearchString).OrderByDescending(o => o.Date).ToListAsync();
                            }
                            if (ListBOM.Count == 0)
                            {
                                ListBOM = await _BOMRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID && o.ParentID > 0 && !string.IsNullOrEmpty(o.MaterialCode) && o.Code == BaseParameter.SearchString).OrderByDescending(o => o.Date).ToListAsync();
                            }
                        }
                        else
                        {
                            ListBOM = await _BOMRepository.GetByCondition(o => o.Active == true && o.CompanyID == BaseParameter.CompanyID && o.ParentID > 0 && !string.IsNullOrEmpty(o.MaterialCode)).OrderByDescending(o => o.Date).ToListAsync();
                        }
                        if (ListBOM.Count > 0)
                        {
                            var ListBOMMaterialCode = ListBOM.Select(o => o.MaterialCode).Distinct().OrderBy(o => o).ToList();
                            var ListBOMParentName = ListBOM.Select(o => o.ParentName).Distinct().OrderBy(o => o).ToList();

                            List<WarehouseStockDetail> ListWarehouseStockDetail = new List<WarehouseStockDetail>();
                            var ListWarehouseInputDetailBarcode = new List<WarehouseInputDetailBarcode>();
                            var ListWarehouseInput = await _WarehouseInputRepository.GetByCondition(o => o.Active == true && o.CustomerID == BaseParameter.CategoryDepartmentID).ToListAsync();
                            if (ListWarehouseInput.Count > 0)
                            {
                                var ListWarehouseInputID = ListWarehouseInput.Select(o => o.ID).ToList();
                                ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.ParentID > 0 && ListWarehouseInputID.Contains(o.ParentID ?? 0) && o.Active == true && o.QuantityInventory > 0 && !string.IsNullOrEmpty(o.MaterialName) && ListBOMMaterialCode.Contains(o.MaterialName)).OrderBy(o => o.MaterialName).ToListAsync();
                            }


                            foreach (var MaterialCode in ListBOMMaterialCode)
                            {
                                var WarehouseStock = new WarehouseStock();
                                WarehouseStock.ProductionOrderID = 0;
                                WarehouseStock.Code = MaterialCode;
                                WarehouseStock.CategoryDepartmentID = BaseParameter.CategoryDepartmentID;
                                WarehouseStock.Action = BaseParameter.Action;
                                WarehouseStock.QuantityStock = ListWarehouseInputDetailBarcode.Where(o => o.MaterialName == MaterialCode).Sum(o => o.QuantityInventory) ?? 0;
                                StringBuilder HTMLContent = new StringBuilder();
                                HTMLContent.AppendLine(@"<div class='row'>");
                                var ListBOMParentNameSub = ListBOM.Where(o => o.MaterialCode == MaterialCode).Select(o => o.ParentName).Distinct().OrderBy(o => o).ToList();
                                foreach (var ParentName in ListBOMParentNameSub)
                                {
                                    var BOM = ListBOM.Where(o => o.Active == true && o.MaterialCode == MaterialCode && o.ParentName == ParentName).OrderByDescending(o => o.Date).FirstOrDefault();
                                    if (BOM == null)
                                    {
                                        BOM = new BOM();
                                    }
                                    WarehouseStock.Name = WarehouseStock.Name + ";" + BOM.Code;
                                    BOM.Quantity = BOM.Quantity ?? 0;

                                    string url = GlobalHelper.ERPSite + "/#/BOMInfo/" + BOM.ID;
                                    HTMLContent.AppendLine(@"<div style='width: 300px !important; border-right: 1px solid #000000; padding: 2px; display: inline-block;'>");
                                    HTMLContent.AppendLine(@"<div><b>" + ParentName + "</b> ECN: <a target='_blank' href='" + url + "' title='" + url + "' style='color: blue;'>" + BOM.Code + "</a></div>");
                                    HTMLContent.AppendLine(@"<div style='width: 100px !important; display: inline-block;'>Stock: <b>" + WarehouseStock.QuantityStock.Value.ToString("N0") + "</b></div>");
                                    HTMLContent.AppendLine(@"<div style='width: 80px !important; display: inline-block;'>BOM: <b style='color: blue;'>" + BOM.Quantity.Value.ToString("N0") + "</b></div>");
                                    string Ready = "[" + ParentName + "Ready]";
                                    HTMLContent.AppendLine(@"<div style='width: 80px !important; display: inline-block;'>Ready: <b style='color: green;'>" + Ready + "</b> |</div>");
                                    HTMLContent.AppendLine(@"</div>");

                                    WarehouseStockDetail WarehouseStockDetail = new WarehouseStockDetail();
                                    WarehouseStockDetail.Code = WarehouseStock.Code;
                                    WarehouseStockDetail.QuantityStock = WarehouseStock.QuantityStock;
                                    WarehouseStockDetail.Name = ParentName;
                                    WarehouseStockDetail.BOMID = BOM.ID;
                                    WarehouseStockDetail.BOMCode = BOM.Code;
                                    WarehouseStockDetail.BOMQuantity = BOM.Quantity;
                                    ListWarehouseStockDetail.Add(WarehouseStockDetail);
                                }
                                HTMLContent.AppendLine(@"</div>");
                                WarehouseStock.HTMLContent = HTMLContent.ToString();
                                result.List.Add(WarehouseStock);
                            }
                            var ListWarehouseStock = result.List;
                            if (ListWarehouseStock != null && ListWarehouseStock.Count > 0)
                            {
                                for (int i = 0; i < ListWarehouseStock.Count; i++)
                                {
                                    if (ListWarehouseStock[i] != null && !string.IsNullOrEmpty(ListWarehouseStock[i].HTMLContent))
                                    {
                                        var ListBOMParentNameSub = ListBOM.Where(o => o.MaterialCode == ListWarehouseStock[i].Code).Select(o => o.ParentName).Distinct().OrderBy(o => o).ToList();
                                        foreach (var ParentName in ListBOMParentNameSub)
                                        {
                                            decimal ReadyCount = 0;
                                            var ListBOMSub = ListBOM.Where(o => o.ParentID > 0 && o.Active == true && o.ParentName == ParentName && o.IsLeadNo == true).OrderBy(o => o.MaterialCode).ToList();
                                            if (ListBOMSub.Count > 0)
                                            {
                                                var ListBOMSubMaterialCode = ListBOMSub.Select(o => o.MaterialCode).Distinct().OrderBy(o => o).ToList();
                                                var ListWarehouseStockSub = ListWarehouseStock.Where(o => !string.IsNullOrEmpty(o.Code) && ListBOMSubMaterialCode.Contains(o.Code)).ToList();
                                                if (ListWarehouseStockSub.Count == ListBOMSubMaterialCode.Count)
                                                {
                                                    ReadyCount = ListWarehouseStockSub.Min(o => o.QuantityStock) ?? 0;
                                                }
                                            }
                                            string Ready = ParentName + "Ready";
                                            ListWarehouseStock[i].HTMLContent = ListWarehouseStock[i].HTMLContent.Replace("[" + Ready + "]", ReadyCount.ToString("N0"));

                                            for (int j = 0; j < ListWarehouseStockDetail.Count; j++)
                                            {
                                                if (ListWarehouseStockDetail[j].Code == ListWarehouseStock[i].Code && ListWarehouseStockDetail[j].Name == ParentName)
                                                {
                                                    ListWarehouseStockDetail[j].Quantity = ReadyCount;
                                                }
                                            }
                                        }
                                        var BaseParameterWarehouseStock = new BaseParameter<WarehouseStock>();
                                        BaseParameterWarehouseStock.BaseModel = ListWarehouseStock[i];
                                        await SaveAsync(BaseParameterWarehouseStock);
                                        if (BaseParameterWarehouseStock.BaseModel.ID > 0)
                                        {
                                            var ListWarehouseStockDetailSub = ListWarehouseStockDetail.Where(o => o.Code == BaseParameterWarehouseStock.BaseModel.Code).ToList();
                                            foreach (var WarehouseStockDetail in ListWarehouseStockDetailSub)
                                            {
                                                WarehouseStockDetail.ParentID = BaseParameterWarehouseStock.BaseModel.ID;
                                                var BaseParameterWarehouseStockDetail = new BaseParameter<WarehouseStockDetail>();
                                                BaseParameterWarehouseStockDetail.BaseModel = WarehouseStockDetail;
                                                await _WarehouseStockDetailService.SaveAsync(BaseParameterWarehouseStockDetail);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseStock>> Sync2026Async(BaseParameter<WarehouseStock> BaseParameter)
        {
            var result = new BaseResult<WarehouseStock>();
            result.List = new List<WarehouseStock>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.Action > 0 && !string.IsNullOrEmpty(BaseParameter.SearchString))
            {
                BaseParameter.SearchString = BaseParameter.SearchString;
                var ListSearchString = new List<string>();
                foreach (var SearchString in BaseParameter.SearchString.Split(',').ToList())
                {
                    if (!string.IsNullOrEmpty(SearchString))
                    {
                        ListSearchString.Add(SearchString.Trim());
                    }
                }
                await MySQLHelper.ERPSyncAsync(GlobalHelper.ERP_MariaDBConectionString);
                int IsCheck = 0;
                if (BaseParameter.Year > 0)
                {
                    if (BaseParameter.Month > 0)
                    {
                        if (BaseParameter.Day > 0)
                        {
                            IsCheck = 10;
                        }
                        else
                        {
                            IsCheck = 20;
                        }
                    }
                    else
                    {
                        IsCheck = 30;
                    }
                }
                if (BaseParameter.Action == 1 && BaseParameter.CategoryDepartmentID > 0)
                {
                    string sql = @"DELETE FROM WarehouseStock WHERE CategoryDepartmentID=" + BaseParameter.CategoryDepartmentID + " AND Action=" + BaseParameter.Action;
                    await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);
                    await MySQLHelper.ERPSyncAsync02(GlobalHelper.ERP_MariaDBConectionString);

                    var ListWarehouseInputDetailBarcode = new List<WarehouseInputDetailBarcode>();
                    switch (IsCheck)
                    {
                        case 0:
                            ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => !string.IsNullOrEmpty(o.MaterialName) && ListSearchString.Contains(o.MaterialName) && o.Active == true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID).OrderBy(o => o.DateScan).ToListAsync();
                            break;
                        case 10:
                            ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => !string.IsNullOrEmpty(o.MaterialName) && ListSearchString.Contains(o.MaterialName) && o.Active == true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.DateScan != null && o.DateScan.Value.Year == BaseParameter.Year && o.DateScan.Value.Month == BaseParameter.Month && o.DateScan.Value.Day == BaseParameter.Day).OrderBy(o => o.DateScan).ToListAsync();
                            break;
                        case 20:
                            ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => !string.IsNullOrEmpty(o.MaterialName) && ListSearchString.Contains(o.MaterialName) && o.Active == true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.DateScan != null && o.DateScan.Value.Year == BaseParameter.Year && o.DateScan.Value.Month == BaseParameter.Month).OrderBy(o => o.DateScan).ToListAsync();
                            break;
                        case 30:
                            ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => !string.IsNullOrEmpty(o.MaterialName) && ListSearchString.Contains(o.MaterialName) && o.Active == true && o.CategoryDepartmentID == BaseParameter.CategoryDepartmentID && o.DateScan != null && o.DateScan.Value.Year == BaseParameter.Year).OrderBy(o => o.DateScan).ToListAsync();
                            break;
                    }
                    if (ListWarehouseInputDetailBarcode.Count > 0)
                    {
                        var ListWarehouseStock = new List<WarehouseStock>();
                        var ListWarehouseInputDetailBarcodeMaterialName = ListWarehouseInputDetailBarcode.Select(o => o.MaterialName).Distinct().ToList();
                        foreach (var MaterialName in ListWarehouseInputDetailBarcodeMaterialName)
                        {
                            var WarehouseStock = new WarehouseStock();
                            WarehouseStock.CompanyID = BaseParameter.CompanyID;
                            WarehouseStock.CategoryDepartmentID = BaseParameter.CategoryDepartmentID;
                            WarehouseStock.Action = BaseParameter.Action;
                            WarehouseStock.Year = BaseParameter.Year;
                            WarehouseStock.Month = BaseParameter.Month;
                            WarehouseStock.Day = BaseParameter.Day;
                            WarehouseStock.UpdateDate = GlobalHelper.InitializationDateTime;
                            WarehouseStock.ProductionOrderID = 0;
                            WarehouseStock.Code = MaterialName;
                            WarehouseStock.QuantityInput00 = ListWarehouseInputDetailBarcode.Where(o => o.MaterialName == WarehouseStock.Code && o.IsStock != true).Sum(o => o.Quantity);
                            WarehouseStock.QuantityOutput00 = ListWarehouseInputDetailBarcode.Where(o => o.MaterialName == WarehouseStock.Code && o.IsStock != true).Sum(o => o.QuantityOutput);
                            WarehouseStock.Quantity00 = WarehouseStock.QuantityInput00 - WarehouseStock.QuantityOutput00;
                            WarehouseStock.FileName = string.Join(",", ListWarehouseInputDetailBarcode.Where(o => o.MaterialName == WarehouseStock.Code).Select(o => o.FileName).Distinct().OrderBy(o => o).ToList());
                            WarehouseStock.Description = string.Join(",", ListWarehouseInputDetailBarcode.Where(o => o.MaterialName == WarehouseStock.Code).Select(o => o.CategoryLocationName).Distinct().OrderBy(o => o).ToList());
                            ListWarehouseStock.Add(WarehouseStock);
                        }
                        await _WarehouseStockRepository.AddRangeAsync(ListWarehouseStock);
                    }
                }
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseStock>> GetByCompanyIDAndActionToListAsync(BaseParameter<WarehouseStock> BaseParameter)
        {
            var result = new BaseResult<WarehouseStock>();
            result.List = new List<WarehouseStock>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.Action == 0)
            {
                result.List = await GetByCondition(o => o.CompanyID == BaseParameter.CompanyID && o.Action == BaseParameter.Action).OrderByDescending(o => o.Quantity00).ThenBy(o => o.Code).ToListAsync();
            }
            return result;
        }
        public virtual async Task<BaseResult<WarehouseStock>> SyncStockLine2026Async(BaseParameter<WarehouseStock> BaseParameter)
        {
            var result = new BaseResult<WarehouseStock>();
            result.List = new List<WarehouseStock>();
            if (BaseParameter.CompanyID > 0 && BaseParameter.Action == 0)
            {
                string sql = @"DELETE FROM WarehouseStock WHERE CompanyID=" + BaseParameter.CompanyID + " AND Action=" + BaseParameter.Action;
                await MySQLHelper.ExecuteNonQueryAsync(GlobalHelper.ERP_MariaDBConectionString, sql);
                await MySQLHelper.ERPSyncAsync02(GlobalHelper.ERP_MariaDBConectionString);

                var DateBegin = new DateTime(2020, 1, 1);
                var DateEnd = GlobalHelper.InitializationDateTime;
                var ListWarehouseInputDetailBarcode = await _WarehouseInputDetailBarcodeRepository.GetByCondition(o => o.Active == true && o.DateScan != null && o.DateScan >= DateBegin && o.DateScan <= DateEnd && o.QuantityInventory > 0).OrderBy(o => o.DateScan).ToListAsync();

                var ListWarehouseInputDetailBarcodeMaterialName = ListWarehouseInputDetailBarcode.Select(o => o.MaterialName).Distinct().ToList();
                foreach (var MaterialName in ListWarehouseInputDetailBarcodeMaterialName)
                {
                    var WarehouseStock = new WarehouseStock();
                    WarehouseStock.CompanyID = BaseParameter.CompanyID;
                    WarehouseStock.Action = BaseParameter.Action;
                    WarehouseStock.Code = MaterialName;
                    WarehouseStock.Quantity01 = ListWarehouseInputDetailBarcode.Where(o => o.MaterialName == WarehouseStock.Code).Sum(o => o.QuantityInventory);
                    result.List.Add(WarehouseStock);
                }
                await _WarehouseStockRepository.AddRangeAsync(result.List);


            }
            return result;
        }
    }
}

