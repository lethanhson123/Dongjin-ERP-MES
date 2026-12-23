
namespace Context.Context
{
    public partial class Context : DbContext
    {
        public Context()
        {
        }
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }

        public virtual DbSet<CategoryQCError> CategoryQCError { get; set; }
        public virtual DbSet<WarehouseInputDetailBarcodeQCError> WarehouseInputDetailBarcodeQCError { get; set; }
        public virtual DbSet<WarehouseInputDetailBarcodeQCErrorFile> WarehouseInputDetailBarcodeQCErrorFile { get; set; }

        public virtual DbSet<Application> Application { get; set; }
        public virtual DbSet<CategoryConfig> CategoryConfig { get; set; }
        public virtual DbSet<CategoryLevel> CategoryLevel { get; set; }
        public virtual DbSet<CategoryStatus> CategoryStatus { get; set; }
        public virtual DbSet<CategorySystem> CategorySystem { get; set; }
        public virtual DbSet<CategoryType> CategoryType { get; set; }
        public virtual DbSet<Module> Module { get; set; }
        public virtual DbSet<Project> Project { get; set; }
        public virtual DbSet<ProjectFile> ProjectFile { get; set; }
        public virtual DbSet<ProjectTask> ProjectTask { get; set; }
        public virtual DbSet<ProjectTaskHistory> ProjectTaskHistory { get; set; }
        public virtual DbSet<ProjectTaskMembership> ProjectTaskMembership { get; set; }

        public virtual DbSet<Membership> Membership { get; set; }
        public virtual DbSet<MembershipHistoryURL> MembershipHistoryURL { get; set; }
        public virtual DbSet<MembershipMenu> MembershipMenu { get; set; }
        public virtual DbSet<MembershipMenuGroup> MembershipMenuGroup { get; set; }
        public virtual DbSet<MembershipMenuGroupDetail> MembershipMenuGroupDetail { get; set; }
        public virtual DbSet<AITool> AITool { get; set; }
        public virtual DbSet<AIToolMenuPermission> AIToolMenuPermission { get; set; }
        public virtual DbSet<MembershipApplication> MembershipApplication { get; set; }
        public virtual DbSet<MembershipCompany> MembershipCompany { get; set; }
        public virtual DbSet<MembershipDepartment> MembershipDepartment { get; set; }
        public virtual DbSet<MembershipToken> MembershipToken { get; set; }
        public virtual DbSet<MembershipFile> MembershipFile { get; set; }
        public virtual DbSet<MembershipHopDong> MembershipHopDong { get; set; }
        public virtual DbSet<MembershipContact> MembershipContact { get; set; }

        public virtual DbSet<CategoryPosition> CategoryPosition { get; set; }
        public virtual DbSet<CategoryDepartment> CategoryDepartment { get; set; }
        public virtual DbSet<CategoryRack> CategoryRack { get; set; }
        public virtual DbSet<CategoryLayer> CategoryLayer { get; set; }
        public virtual DbSet<CategoryLocation> CategoryLocation { get; set; }
        public virtual DbSet<CategoryLocationMaterial> CategoryLocationMaterial { get; set; }
        public virtual DbSet<CategoryMenu> CategoryMenu { get; set; }
        public virtual DbSet<CategoryUnit> CategoryUnit { get; set; }
        public virtual DbSet<CategoryDelivery> CategoryDelivery { get; set; }
        public virtual DbSet<CategoryFamily> CategoryFamily { get; set; }
        public virtual DbSet<CategoryVehicle> CategoryVehicle { get; set; }
        public virtual DbSet<CategoryMaterial> CategoryMaterial { get; set; }
        public virtual DbSet<CategoryTerm> CategoryTerm { get; set; }
        public virtual DbSet<CategoryTolerance> CategoryTolerance { get; set; }
        public virtual DbSet<CategoryParenthese> CategoryParenthese { get; set; }
        public virtual DbSet<CategorySealKit> CategorySealKit { get; set; }
        public virtual DbSet<CategoryProcess> CategoryProcess { get; set; }
        public virtual DbSet<CategoryWIREColor> CategoryWIREColor { get; set; }
        public virtual DbSet<CategoryWIRESeri> CategoryWIRESeri { get; set; }
        public virtual DbSet<CategoryWIREShape> CategoryWIREShape { get; set; }
        public virtual DbSet<CategoryWIRESQ> CategoryWIRESQ { get; set; }
        public virtual DbSet<CategoryMaterialColor> CategoryMaterialColor { get; set; }
        public virtual DbSet<CategoryMaterialSeries> CategoryMaterialSeries { get; set; }
        public virtual DbSet<CategoryMaterialTerminalSQ> CategoryMaterialTerminalSQ { get; set; }
        public virtual DbSet<CategoryMaterialTerminalShape> CategoryMaterialTerminalShape { get; set; }
        public virtual DbSet<CategoryMaterialPADType> CategoryMaterialPADType { get; set; }
        public virtual DbSet<CategoryMaterialPADLength> CategoryMaterialPADLength { get; set; }
        public virtual DbSet<CategoryMaterialLABELType> CategoryMaterialLABELType { get; set; }
        public virtual DbSet<CategoryMaterialLABELLength> CategoryMaterialLABELLength { get; set; }
        public virtual DbSet<CategoryMaterialGrommetType> CategoryMaterialGrommetType { get; set; }
        public virtual DbSet<CategoryMaterialGrommetMaterial> CategoryMaterialGrommetMaterial { get; set; }
        public virtual DbSet<CategoryMaterialGrommetPanelHoleShape> CategoryMaterialGrommetPanelHoleShape { get; set; }
        public virtual DbSet<CategoryMaterialGrommetBundleSize> CategoryMaterialGrommetBundleSize { get; set; }
        public virtual DbSet<CategoryMaterialGrommetPanelHoleSize> CategoryMaterialGrommetPanelHoleSize { get; set; }
        public virtual DbSet<CategoryMaterialProtectorMaterial> CategoryMaterialProtectorMaterial { get; set; }
        public virtual DbSet<CategoryMaterialProtectorSpecification> CategoryMaterialProtectorSpecification { get; set; }
        public virtual DbSet<CategoryMaterialProtectorShape> CategoryMaterialProtectorShape { get; set; }
        public virtual DbSet<CategoryMaterialWaterproof> CategoryMaterialWaterproof { get; set; }
        public virtual DbSet<CategoryMaterialHoleType> CategoryMaterialHoleType { get; set; }
        public virtual DbSet<CategoryMaterialClipUsage> CategoryMaterialClipUsage { get; set; }
        public virtual DbSet<CategoryMaterialBandUsage> CategoryMaterialBandUsage { get; set; }
        public virtual DbSet<CategoryMaterialSEALSQ> CategoryMaterialSEALSQ { get; set; }
        public virtual DbSet<CategoryMaterialSEALType> CategoryMaterialSEALType { get; set; }
        public virtual DbSet<CategoryMaterialRETAINERTapRec> CategoryMaterialRETAINERTapRec { get; set; }
        public virtual DbSet<CategoryMaterialRETAINERForm> CategoryMaterialRETAINERForm { get; set; }
        public virtual DbSet<CategoryMaterialHousingLockType> CategoryMaterialHousingLockType { get; set; }
        public virtual DbSet<CategoryMaterialCoverType> CategoryMaterialCoverType { get; set; }
        public virtual DbSet<CategoryMaterialTAPETapeType> CategoryMaterialTAPETapeType { get; set; }
        public virtual DbSet<CategoryMaterialTAPEWidth> CategoryMaterialTAPEWidth { get; set; }
        public virtual DbSet<CategoryMaterialTAPETapeLength> CategoryMaterialTAPETapeLength { get; set; }
        public virtual DbSet<CategoryMaterialTAPEAdhesion> CategoryMaterialTAPEAdhesion { get; set; }
        public virtual DbSet<CategoryMaterialTUBEType> CategoryMaterialTUBEType { get; set; }
        public virtual DbSet<CategoryMaterialTUBEForm> CategoryMaterialTUBEForm { get; set; }
        public virtual DbSet<CategoryMaterialTUBEDiameter> CategoryMaterialTUBEDiameter { get; set; }
        public virtual DbSet<CategoryMaterialTUBELength> CategoryMaterialTUBELength { get; set; }
        public virtual DbSet<CategoryMachine> CategoryMachine { get; set; }
        public virtual DbSet<CategoryProcedure> CategoryProcedure { get; set; }
        public virtual DbSet<CategorySUB> CategorySUB { get; set; }
        public virtual DbSet<CategoryChuyenLapRap> CategoryChuyenLapRap { get; set; }

        public virtual DbSet<CategoryHRMChucDanh> CategoryHRMChucDanh { get; set; }
        public virtual DbSet<CategoryHRMCapDoToChuc> CategoryHRMCapDoToChuc { get; set; }
        public virtual DbSet<CategoryHRMChuyenNganh> CategoryHRMChuyenNganh { get; set; }
        public virtual DbSet<CategoryHRMDanToc> CategoryHRMDanToc { get; set; }
        public virtual DbSet<CategoryHRMGioiTinh> CategoryHRMGioiTinh { get; set; }
        public virtual DbSet<CategoryHRMHonNhan> CategoryHRMHonNhan { get; set; }
        public virtual DbSet<CategoryHRMKhoi> CategoryHRMKhoi { get; set; }
        public virtual DbSet<CategoryHRMQuanHuyen> CategoryHRMQuanHuyen { get; set; }
        public virtual DbSet<CategoryHRMQuocGia> CategoryHRMQuocGia { get; set; }
        public virtual DbSet<CategoryHRMTinhThanh> CategoryHRMTinhThanh { get; set; }
        public virtual DbSet<CategoryHRMTinhTrangLamViec> CategoryHRMTinhTrangLamViec { get; set; }
        public virtual DbSet<CategoryHRMTrinhDo> CategoryHRMTrinhDo { get; set; }
        public virtual DbSet<CategoryHRMXaPhuong> CategoryHRMXaPhuong { get; set; }
        public virtual DbSet<CategoryHRMPhongBan> CategoryHRMPhongBan { get; set; }
        public virtual DbSet<CategoryHRMDieuKienHopDong> CategoryHRMDieuKienHopDong { get; set; }
        public virtual DbSet<CategoryHRMTaiLieu> CategoryHRMTaiLieu { get; set; }
        public virtual DbSet<CategoryHRMSuatAn> CategoryHRMSuatAn { get; set; }
        public virtual DbSet<CategoryHRMKyNang> CategoryHRMKyNang { get; set; }
        public virtual DbSet<CategoryHRMCaLamViec> CategoryHRMCaLamViec { get; set; }
        public virtual DbSet<CategoryHRMLuongvaPhucap> CategoryHRMLuongvaPhucap { get; set; }
        public virtual DbSet<HRMMembershipLuongVaPhuCap> HRMMembershipLuongVaPhuCap { get; set; }


        public virtual DbSet<Inventory> Inventory { get; set; }
        public virtual DbSet<InventoryDetail> InventoryDetail { get; set; }
        public virtual DbSet<InventoryDetailBarcode> InventoryDetailBarcode { get; set; }
        public virtual DbSet<InventoryFile> InventoryFile { get; set; }

        public virtual DbSet<Traceability> Traceability { get; set; }
        public virtual DbSet<TraceabilityDetail> TraceabilityDetail { get; set; }
        public virtual DbSet<TraceabilityHistory> TraceabilityHistory { get; set; }

        public virtual DbSet<Material> Material { get; set; }
        public virtual DbSet<MaterialConvert> MaterialConvert { get; set; }
        public virtual DbSet<MaterialReplace> MaterialReplace { get; set; }
        public virtual DbSet<MaterialUnitCovert> MaterialUnitCovert { get; set; }
        public virtual DbSet<MaterialConvertQuantity> MaterialConvertQuantity { get; set; }
        public virtual DbSet<MaterialConvertQuantityBarcode> MaterialConvertQuantityBarcode { get; set; }
        public virtual DbSet<Factory> Factory { get; set; }
        public virtual DbSet<CategoryCompany> CategoryCompany { get; set; }
        public virtual DbSet<CategoryInvoice> CategoryInvoice { get; set; }
        public virtual DbSet<Company> Company { get; set; }
        public virtual DbSet<InvoiceInput> InvoiceInput { get; set; }
        public virtual DbSet<InvoiceInputDetail> InvoiceInputDetail { get; set; }
        public virtual DbSet<InvoiceInputFile> InvoiceInputFile { get; set; }
        public virtual DbSet<InvoiceInputHistory> InvoiceInputHistory { get; set; }
        public virtual DbSet<InvoiceOutput> InvoiceOutput { get; set; }
        public virtual DbSet<InvoiceOutputDetail> InvoiceOutputDetail { get; set; }
        public virtual DbSet<InvoiceOutputFile> InvoiceOutputFile { get; set; }
        public virtual DbSet<InvoiceInputInventory> InvoiceInputInventory { get; set; }


        public virtual DbSet<BOM> BOM { get; set; }
        public virtual DbSet<BOMDetail> BOMDetail { get; set; }
        public virtual DbSet<BOMTerm> BOMTerm { get; set; }
        public virtual DbSet<BOMStage> BOMStage { get; set; }
        public virtual DbSet<BOMCompare> BOMCompare { get; set; }
        public virtual DbSet<BOMFile> BOMFile { get; set; }
        public virtual DbSet<BOMConvertToMaterial> BOMConvertToMaterial { get; set; }
        public virtual DbSet<BOMConvertToMaterialDetail> BOMConvertToMaterialDetail { get; set; }
        public virtual DbSet<BOMCuttingListConvertFile> BOMCuttingListConvertFile { get; set; }
        public virtual DbSet<BOMCuttingListConvertCarModel> BOMCuttingListConvertCarModel { get; set; }
        public virtual DbSet<BOMCuttingListConvertWireLengthChange> BOMCuttingListConvertWireLengthChange { get; set; }
        public virtual DbSet<BOMCuttingListConvertDirection> BOMCuttingListConvertDirection { get; set; }
        public virtual DbSet<BOMCuttingListConvertJointTerminal> BOMCuttingListConvertJointTerminal { get; set; }
        public virtual DbSet<BOMCuttingListConvertCutting> BOMCuttingListConvertCutting { get; set; }
        public virtual DbSet<BOMCuttingListConvertL1> BOMCuttingListConvertL1 { get; set; }
        public virtual DbSet<BOMCuttingListConvertCuttingL1Detail> BOMCuttingListConvertCuttingL1Detail { get; set; }
        public virtual DbSet<BOMTaktTime> BOMTaktTime { get; set; }
        public virtual DbSet<BOMTaktTimeHistory> BOMTaktTimeHistory { get; set; }

        public virtual DbSet<ProductionOrder> ProductionOrder { get; set; }
        public virtual DbSet<ProductionOrderBOM> ProductionOrderBOM { get; set; }
        public virtual DbSet<ProductionOrderBOMDetail> ProductionOrderBOMDetail { get; set; }
        public virtual DbSet<ProductionOrderDetail> ProductionOrderDetail { get; set; }
        public virtual DbSet<ProductionOrderProductionPlan> ProductionOrderProductionPlan { get; set; }
        public virtual DbSet<ProductionOrderProductionPlanCode> ProductionOrderProductionPlanCode { get; set; }
        public virtual DbSet<ProductionOrderProductionPlanBackup> ProductionOrderProductionPlanBackup { get; set; }
        public virtual DbSet<ProductionOrderProductionPlanSemi> ProductionOrderProductionPlanSemi { get; set; }
        public virtual DbSet<ProductionOrderCuttingOrder> ProductionOrderCuttingOrder { get; set; }
        public virtual DbSet<ProductionOrderSPSTOrder> ProductionOrderSPSTOrder { get; set; }
        public virtual DbSet<ProductionOrderProductionPlanMaterial> ProductionOrderProductionPlanMaterial { get; set; }
        public virtual DbSet<ProductionOrderMaterial> ProductionOrderMaterial { get; set; }
        public virtual DbSet<ProductionOrderOutputSchedule> ProductionOrderOutputSchedule { get; set; }
        public virtual DbSet<ProductionOrderFile> ProductionOrderFile { get; set; }


        public virtual DbSet<WarehouseInput> WarehouseInput { get; set; }
        public virtual DbSet<WarehouseInputDetail> WarehouseInputDetail { get; set; }
        public virtual DbSet<WarehouseInputDetailBarcode> WarehouseInputDetailBarcode { get; set; }
        public virtual DbSet<WarehouseInputDetailBarcodeMaterial> WarehouseInputDetailBarcodeMaterial { get; set; }
        public virtual DbSet<WarehouseInputMaterial> WarehouseInputMaterial { get; set; }
        public virtual DbSet<WarehouseInputDetailCount> WarehouseInputDetailCount { get; set; }
        public virtual DbSet<WarehouseInputFile> WarehouseInputFile { get; set; }
        public virtual DbSet<WarehouseOutput> WarehouseOutput { get; set; }
        public virtual DbSet<WarehouseOutputMaterial> WarehouseOutputMaterial { get; set; }
        public virtual DbSet<WarehouseOutputDetail> WarehouseOutputDetail { get; set; }
        public virtual DbSet<WarehouseOutputDetailBarcode> WarehouseOutputDetailBarcode { get; set; }
        public virtual DbSet<WarehouseOutputDetailBarcodeMaterial> WarehouseOutputDetailBarcodeMaterial { get; set; }
        public virtual DbSet<WarehouseOutputFile> WarehouseOutputFile { get; set; }
        public virtual DbSet<WarehouseInventory> WarehouseInventory { get; set; }
        public virtual DbSet<WarehouseStock> WarehouseStock { get; set; }
        public virtual DbSet<WarehouseStockDetail> WarehouseStockDetail { get; set; }
        public virtual DbSet<WarehouseRequest> WarehouseRequest { get; set; }
        public virtual DbSet<WarehouseRequestDetail> WarehouseRequestDetail { get; set; }
        public virtual DbSet<WarehouseRequestConfirm> WarehouseRequestConfirm { get; set; }
        public virtual DbSet<WarehouseRequestFile> WarehouseRequestFile { get; set; }

        public virtual DbSet<Report> Report { get; set; }
        public virtual DbSet<ReportDetail> ReportDetail { get; set; }

        public virtual DbSet<HRMCauHoi> HRMCauHoi { get; set; }
        public virtual DbSet<HRMCauHoiDapAn> HRMCauHoiDapAn { get; set; }
        public virtual DbSet<HRMKhaoSat> HRMKhaoSat { get; set; }
        public virtual DbSet<HRMKhaoSatCauHoi> HRMKhaoSatCauHoi { get; set; }
        public virtual DbSet<HRMKhaoSatPhanHoi> HRMKhaoSatPhanHoi { get; set; }
        public virtual DbSet<HRMKhaoSatThongKe> HRMKhaoSatThongKe { get; set; }
        public virtual DbSet<HRMPhanHoi> HRMPhanHoi { get; set; }
        public virtual DbSet<HRMChamCongBarcode> HRMChamCongBarcode { get; set; }
        public virtual DbSet<HRMChamCongLichSu> HRMChamCongLichSu { get; set; }
        public virtual DbSet<HRMMayChamCong> HRMMayChamCong { get; set; }
        public virtual DbSet<HRMMayChamCongTienTrinh> HRMMayChamCongTienTrinh { get; set; }
        public virtual DbSet<HRMChamCongNhaAn> HRMChamCongNhaAn { get; set; }
        public virtual DbSet<HRMNgayNghiLe> HRMNgayNghiLe { get; set; }
        public virtual DbSet<HRMChamCongNhatKy> HRMChamCongNhatKy { get; set; }
        public virtual DbSet<HRMChamCongNhatKyCount> HRMChamCongNhatKyCount { get; set; }
        public virtual DbSet<HRMKyNang> HRMKyNang { get; set; }
        public virtual DbSet<HRMNhanSuKeHoachCaLamViec> HRMNhanSuKeHoachCaLamViec { get; set; }
        public virtual DbSet<HRMNhanSuKeHoachCaLamViecDetail> HRMNhanSuKeHoachCaLamViecDetail { get; set; }
        public virtual DbSet<HRMSoDoToChuc> HRMSoDoToChuc { get; set; }
        public virtual DbSet<HRMQuanLyCongViecFile> HRMQuanLyCongViecFile { get; set; }
        public virtual DbSet<HRMQuanLyCongViec> HRMQuanLyCongViec { get; set; }
        public virtual DbSet<HRMThongKeKPI> HRMThongKeKPI { get; set; }
        public virtual DbSet<HRMThongKeKPIFile> HRMThongKeKPIFile { get; set; }
        public virtual DbSet<HRMDanhGiaHieuSuat> HRMDanhGiaHieuSuat { get; set; }
        public virtual DbSet<HRMDanhGiaHieuSuatKetQua> HRMDanhGiaHieuSuatKetQua { get; set; }
        public virtual DbSet<HRMCaLamViecKeHoach> HRMCaLamViecKeHoach { get; set; }
        public virtual DbSet<HRMNhaAnFile> HRMNhaAnFile { get; set; }
        public virtual DbSet<HRMNhaAnThucDon> HRMNhaAnThucDon { get; set; }

        public virtual DbSet<LogisticsTem> LogisticsTem { get; set; }

        public virtual DbSet<Machine> Machine { get; set; }
        public virtual DbSet<MachineFile> MachineFile { get; set; }
        public virtual DbSet<Process> Process { get; set; }

        public virtual DbSet<ZaloToken> ZaloToken { get; set; }
        public virtual DbSet<ZaloZNS> ZaloZNS { get; set; }
        public virtual DbSet<ZaloPhone> ZaloPhone { get; set; }

        // ========== EAM ==========
        public virtual DbSet<EAMAsset> EAMAsset { get; set; }
        public virtual DbSet<EAMAssetImage> EAMAssetImage { get; set; }
        public virtual DbSet<EAMTransaction> EAMTransaction { get; set; }
        public virtual DbSet<EAMSparePart> EAMSparePart { get; set; }
        public virtual DbSet<EAMAssetRepair> EAMAssetRepair { get; set; }
        public virtual DbSet<EAMAssetRepairTimeline> EAMAssetRepairTimeline { get; set; }
        public virtual DbSet<EAMAssetBom> EAMAssetBom { get; set; }
        public virtual DbSet<EAMStockMovement> EAMStockMovement { get; set; }
        public virtual DbSet<EAMRepairPart> EAMRepairPart { get; set; }
        public virtual DbSet<EAMLookupItem> EAMLookupItem { get; set; }
        public virtual DbSet<EAMLookupCategory> EAMLookupCategory { get; set; }
        public virtual DbSet<EAMLicenseDetail> EAMLicenseDetail { get; set; }
        public virtual DbSet<EAMAssetDescription> EAMAssetDescription { get; set; }
        public virtual DbSet<EAMAssetTransferRequest> EAMAssetTransferRequest { get; set; }
        public virtual DbSet<EAMAssetTransferDetail> EAMAssetTransferDetail { get; set; }
        public virtual DbSet<EAMAssetTransferApprover> EAMAssetTransferApprover { get; set; }
        public virtual DbSet<EAMAssetTransferSkip> EAMAssetTransferSkip { get; set; }
        public virtual DbSet<EAMTool> EAMTool { get; set; }
        public virtual DbSet<EAMToolSeq> EAMToolSeq { get; set; }
        public virtual DbSet<EAMToolName> EAMToolName { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {

            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var decimalProps = modelBuilder.Model.GetEntityTypes().SelectMany(t => t.GetProperties()).Where(p => (System.Nullable.GetUnderlyingType(p.ClrType) ?? p.ClrType) == typeof(decimal));
            foreach (var property in decimalProps)
            {
                property.SetPrecision(18);
                property.SetScale(2);
            }
            modelBuilder.Entity<CategoryMaterialLABELLength>()
                .Property(entity => entity.LABELLength)
                .HasPrecision(20, 6);
            modelBuilder.Entity<CategoryMaterialGrommetBundleSize>()
                .Property(entity => entity.GrommetBundleSize)
                .HasPrecision(20, 6);
            modelBuilder.Entity<CategoryMaterialGrommetPanelHoleSize>()
                .Property(entity => entity.GrommetPanelHoleSize)
                .HasPrecision(20, 6);
            modelBuilder.Entity<CategoryHRMLuongvaPhucap>()
                .Property(item => item.Price)
                .HasPrecision(18, 0);
            modelBuilder.Entity<HRMMembershipLuongVaPhuCap>()
                .Property(item => item.CategoryHRMLuongvaPhucapPrice)
                .HasPrecision(18, 0);
            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}

