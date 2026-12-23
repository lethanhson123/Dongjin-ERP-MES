namespace Service
{
    public static class ConfigureService
    {
        public static IServiceCollection AddJWT(this IServiceCollection services)
        {

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidAudience = GlobalHelper.Audience,
                    ValidIssuer = GlobalHelper.Issuer,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(GlobalHelper.Key))
                };
            });
            return services;
        }
        public static IServiceCollection AddContext(this IServiceCollection services)
        {
            services.AddDbContext<Context.Context.Context>(opts => opts.UseMySql(GlobalHelper.ERP_MariaDBConectionString, ServerVersion.AutoDetect(GlobalHelper.ERP_MariaDBConectionString), mySqlOptions =>
            {
                //mySqlOptions.EnableRetryOnFailure(
                //    maxRetryCount: 5,
                //    maxRetryDelay: TimeSpan.FromSeconds(10),
                //    errorNumbersToAdd: null
                //);
            }));

            return services;
        }
        public static IServiceCollection AddService(this IServiceCollection services)
        {
            services.AddTransient<ICategoryQCErrorService, CategoryQCErrorService>();
            services.AddTransient<IWarehouseInputDetailBarcodeQCErrorService, WarehouseInputDetailBarcodeQCErrorService>();
            services.AddTransient<IWarehouseInputDetailBarcodeQCErrorFileService, WarehouseInputDetailBarcodeQCErrorFileService>();

            services.AddTransient<IChatService, ChatService>();
            services.AddTransient<IChatHistoryService, ChatHistoryService>();

            services.AddTransient<IBOMService, BOMService>();
            services.AddTransient<IBOMCompareService, BOMCompareService>();
            services.AddTransient<IBOMDetailService, BOMDetailService>();
            services.AddTransient<IBOMFileService, BOMFileService>();
            services.AddTransient<IBOMStageService, BOMStageService>();
            services.AddTransient<IBOMTermService, BOMTermService>();
            services.AddTransient<IBOMConvertToMaterialService, BOMConvertToMaterialService>();
            services.AddTransient<IBOMConvertToMaterialDetailService, BOMConvertToMaterialDetailService>();
            services.AddTransient<IBOMCuttingListConvertFileService, BOMCuttingListConvertFileService>();
            services.AddTransient<IBOMCuttingListConvertCarModelService, BOMCuttingListConvertCarModelService>();
            services.AddTransient<IBOMCuttingListConvertWireLengthChangeService, BOMCuttingListConvertWireLengthChangeService>();
            services.AddTransient<IBOMCuttingListConvertDirectionService, BOMCuttingListConvertDirectionService>();
            services.AddTransient<IBOMCuttingListConvertJointTerminalService, BOMCuttingListConvertJointTerminalService>();
            services.AddTransient<IBOMCuttingListConvertCuttingService, BOMCuttingListConvertCuttingService>();
            services.AddTransient<IBOMCuttingListConvertL1Service, BOMCuttingListConvertL1Service>();
            services.AddTransient<IBOMCuttingListConvertCuttingL1DetailService, BOMCuttingListConvertCuttingL1DetailService>();
            services.AddTransient<IBOMTaktTimeService, BOMTaktTimeService>();
            services.AddTransient<IBOMTaktTimeHistoryService, BOMTaktTimeHistoryService>();

            services.AddTransient<IApplicationService, ApplicationService>();
            services.AddTransient<ICategoryCompanyService, CategoryCompanyService>();

            services.AddTransient<ICategoryConfigService, CategoryConfigService>();
            services.AddTransient<ICategoryDeliveryService, CategoryDeliveryService>();
            services.AddTransient<ICategoryDepartmentService, CategoryDepartmentService>();
            services.AddTransient<ICategoryFamilyService, CategoryFamilyService>();
            services.AddTransient<ICategoryWIREColorService, CategoryWIREColorService>();
            services.AddTransient<ICategoryWIRESeriService, CategoryWIRESeriService>();
            services.AddTransient<ICategoryWIREShapeService, CategoryWIREShapeService>();
            services.AddTransient<ICategoryWIRESQService, CategoryWIRESQService>();
            services.AddTransient<ICategoryMachineService, CategoryMachineService>();
            services.AddTransient<ICategoryProcedureService, CategoryProcedureService>();
            services.AddTransient<ICategoryChuyenLapRapService, CategoryChuyenLapRapService>();

            services.AddTransient<ICategoryHRMChucDanhService, CategoryHRMChucDanhService>();
            services.AddTransient<ICategoryHRMCapDoToChucService, CategoryHRMCapDoToChucService>();
            services.AddTransient<ICategoryHRMChuyenNganhService, CategoryHRMChuyenNganhService>();
            services.AddTransient<ICategoryHRMDanTocService, CategoryHRMDanTocService>();
            services.AddTransient<ICategoryHRMGioiTinhService, CategoryHRMGioiTinhService>();
            services.AddTransient<ICategoryHRMHonNhanService, CategoryHRMHonNhanService>();
            services.AddTransient<ICategoryHRMKhoiService, CategoryHRMKhoiService>();
            services.AddTransient<ICategoryHRMPhongBanService, CategoryHRMPhongBanService>();
            services.AddTransient<ICategoryHRMDieuKienHopDongService, CategoryHRMDieuKienHopDongService>();
            services.AddTransient<ICategoryHRMQuanHuyenService, CategoryHRMQuanHuyenService>();
            services.AddTransient<ICategoryHRMQuocGiaService, CategoryHRMQuocGiaService>();
            services.AddTransient<ICategoryHRMTaiLieuService, CategoryHRMTaiLieuService>();
            services.AddTransient<ICategoryHRMTinhThanhService, CategoryHRMTinhThanhService>();
            services.AddTransient<ICategoryHRMTinhTrangLamViecService, CategoryHRMTinhTrangLamViecService>();
            services.AddTransient<ICategoryHRMTrinhDoService, CategoryHRMTrinhDoService>();
            services.AddTransient<ICategoryHRMXaPhuongService, CategoryHRMXaPhuongService>();
            services.AddTransient<ICategoryHRMSuatAnService, CategoryHRMSuatAnService>();
            services.AddTransient<ICategoryHRMKyNangService, CategoryHRMKyNangService>();
            services.AddTransient<ICategoryHRMCaLamViecService, CategoryHRMCaLamViecService>();
            services.AddTransient<ICategoryHRMLuongvaPhucapService, CategoryHRMLuongvaPhucapService>();
            services.AddTransient<IHRMMembershipLuongVaPhuCapService, HRMMembershipLuongVaPhuCapService>();


            services.AddTransient<ICategoryInvoiceService, CategoryInvoiceService>();
            services.AddTransient<ICategoryLayerService, CategoryLayerService>();
            services.AddTransient<ICategoryLevelService, CategoryLevelService>();
            services.AddTransient<ICategoryLocationService, CategoryLocationService>();
            services.AddTransient<ICategoryLocationMaterialService, CategoryLocationMaterialService>();
            services.AddTransient<ICategoryMaterialService, CategoryMaterialService>();
            services.AddTransient<ICategoryMenuService, CategoryMenuService>();
            services.AddTransient<ICategoryParentheseService, CategoryParentheseService>();
            services.AddTransient<ICategoryPositionService, CategoryPositionService>();
            services.AddTransient<ICategoryRackService, CategoryRackService>();
            services.AddTransient<ICategorySealKitService, CategorySealKitService>();
            services.AddTransient<ICategoryStatusService, CategoryStatusService>();
            services.AddTransient<ICategorySystemService, CategorySystemService>();
            services.AddTransient<ICategoryTermService, CategoryTermService>();
            services.AddTransient<ICategoryToleranceService, CategoryToleranceService>();
            services.AddTransient<ICategoryTypeService, CategoryTypeService>();
            services.AddTransient<ICategoryUnitService, CategoryUnitService>();
            services.AddTransient<ICategoryVehicleService, CategoryVehicleService>();
            services.AddTransient<ICategoryProcessService, CategoryProcessService>();
            services.AddTransient<ICategorySUBService, CategorySUBService>();

            services.AddTransient<IMESMaintenanceHistoryService, MESMaintenanceHistoryService>();

            services.AddTransient<ICompanyService, CompanyService>();
            services.AddTransient<IFactoryService, FactoryService>();

            services.AddTransient<IHRMCauHoiService, HRMCauHoiService>();
            services.AddTransient<IHRMCauHoiDapAnService, HRMCauHoiDapAnService>();
            services.AddTransient<IHRMChamCongBarcodeService, HRMChamCongBarcodeService>();
            services.AddTransient<IHRMChamCongLichSuService, HRMChamCongLichSuService>();
            services.AddTransient<IHRMMayChamCongService, HRMMayChamCongService>();
            services.AddTransient<IHRMChamCongNhaAnService, HRMChamCongNhaAnService>();
            services.AddTransient<IHRMChamCongNhatKyService, HRMChamCongNhatKyService>();
            services.AddTransient<IHRMKhaoSatService, HRMKhaoSatService>();
            services.AddTransient<IHRMKhaoSatCauHoiService, HRMKhaoSatCauHoiService>();
            services.AddTransient<IHRMKhaoSatPhanHoiService, HRMKhaoSatPhanHoiService>();
            services.AddTransient<IHRMKhaoSatThongKeService, HRMKhaoSatThongKeService>();
            services.AddTransient<IHRMPhanHoiService, HRMPhanHoiService>();
            services.AddTransient<IHRMChamCongNhatKyCountService, HRMChamCongNhatKyCountService>();
            services.AddTransient<IHRMKyNangService, HRMKyNangService>();
            services.AddTransient<IHRMNhanSuKeHoachCaLamViecService, HRMNhanSuKeHoachCaLamViecService>();
            services.AddTransient<IHRMNhanSuKeHoachCaLamViecDetailService, HRMNhanSuKeHoachCaLamViecDetailService>();
            services.AddTransient<IHRMQuanLyCongViecService, HRMQuanLyCongViecService>();
            services.AddTransient<IHRMQuanLyCongViecFileService, HRMQuanLyCongViecFileService>();
            services.AddTransient<IHRMThongKeKPIService, HRMThongKeKPIService>();
            services.AddTransient<IHRMThongKeKPIFileService, HRMThongKeKPIFileService>();
            services.AddTransient<IHRMSoDoToChucService, HRMSoDoToChucService>();
            services.AddTransient<IHRMDanhGiaHieuSuatService, HRMDanhGiaHieuSuatService>();
            services.AddTransient<IHRMDanhGiaHieuSuatKetQuaService, HRMDanhGiaHieuSuatKetQuaService>();
            services.AddTransient<IHRMCaLamViecKeHoachService, HRMCaLamViecKeHoachService>();
            services.AddTransient<IHRMChamCongTongHopService, HRMChamCongTongHopService>();
            services.AddTransient<IHRMNgayNghiLeService, HRMNgayNghiLeService>();
            services.AddTransient<IHRMNhaAnFileService, HRMNhaAnFileService>();
            services.AddTransient<IHRMNhaAnThucDonService, HRMNhaAnThucDonService>();

            services.AddTransient<IInventoryService, InventoryService>();
            services.AddTransient<IInventoryDetailService, InventoryDetailService>();
            services.AddTransient<IInventoryDetailBarcodeService, InventoryDetailBarcodeService>();
            services.AddTransient<IInventoryFileService, InventoryFileService>();

            services.AddTransient<IInvoiceInputService, InvoiceInputService>();
            services.AddTransient<IInvoiceInputDetailService, InvoiceInputDetailService>();
            services.AddTransient<IInvoiceInputFileService, InvoiceInputFileService>();
            services.AddTransient<IInvoiceInputHistoryService, InvoiceInputHistoryService>();
            services.AddTransient<IInvoiceInputInventoryService, InvoiceInputInventoryService>();
            services.AddTransient<IInvoiceOutputService, InvoiceOutputService>();
            services.AddTransient<IInvoiceOutputDetailService, InvoiceOutputDetailService>();
            services.AddTransient<IInvoiceOutputFileService, InvoiceOutputFileService>();

            services.AddTransient<IMaterialService, MaterialService>();
            services.AddTransient<IMaterialConvertService, MaterialConvertService>();
            services.AddTransient<IMaterialReplaceService, MaterialReplaceService>();
            services.AddTransient<IMaterialUnitCovertService, MaterialUnitCovertService>();
            services.AddTransient<IMaterialConvertQuantityService, MaterialConvertQuantityService>();
            services.AddTransient<IMaterialConvertQuantityBarcodeService, MaterialConvertQuantityBarcodeService>();

            services.AddTransient<IMembershipService, MembershipService>();
            services.AddTransient<IMembershipCompanyService, MembershipCompanyService>();
            services.AddTransient<IMembershipDepartmentService, MembershipDepartmentService>();
            services.AddTransient<IMembershipFileService, MembershipFileService>();
            services.AddTransient<IMembershipHistoryURLService, MembershipHistoryURLService>();
            services.AddTransient<IMembershipHopDongService, MembershipHopDongService>();
            services.AddTransient<IMembershipMenuService, MembershipMenuService>();
            services.AddTransient<IMembershipMenuGroupService, MembershipMenuGroupService>();
            services.AddTransient<IMembershipMenuGroupDetailService, MembershipMenuGroupDetailService>();
            services.AddTransient<IMembershipApplicationService, MembershipApplicationService>();
            services.AddTransient<IMembershipTokenService, MembershipTokenService>();
            services.AddTransient<IMembershipContactService, MembershipContactService>();


            services.AddTransient<IModuleService, ModuleService>();

            services.AddTransient<IProductionOrderService, ProductionOrderService>();
            services.AddTransient<IProductionOrderBOMService, ProductionOrderBOMService>();
            services.AddTransient<IProductionOrderBOMDetailService, ProductionOrderBOMDetailService>();
            services.AddTransient<IProductionOrderCuttingOrderService, ProductionOrderCuttingOrderService>();
            services.AddTransient<IProductionOrderDetailService, ProductionOrderDetailService>();
            services.AddTransient<IProductionOrderFileService, ProductionOrderFileService>();
            services.AddTransient<IProductionOrderMaterialService, ProductionOrderMaterialService>();
            services.AddTransient<IProductionOrderOutputScheduleService, ProductionOrderOutputScheduleService>();
            services.AddTransient<IProductionOrderProductionPlanService, ProductionOrderProductionPlanService>();
            services.AddTransient<IProductionOrderProductionPlanCodeService, ProductionOrderProductionPlanCodeService>();
            services.AddTransient<IProductionOrderProductionPlanBackupService, ProductionOrderProductionPlanBackupService>();
            services.AddTransient<IProductionOrderProductionPlanMaterialService, ProductionOrderProductionPlanMaterialService>();
            services.AddTransient<IProductionOrderProductionPlanSemiService, ProductionOrderProductionPlanSemiService>();
            services.AddTransient<IProductionOrderSPSTOrderService, ProductionOrderSPSTOrderService>();

            services.AddTransient<IProjectService, ProjectService>();
            services.AddTransient<IProjectFileService, ProjectFileService>();
            services.AddTransient<IProjectTaskService, ProjectTaskService>();
            services.AddTransient<IProjectTaskHistoryService, ProjectTaskHistoryService>();
            services.AddTransient<IProjectTaskMembershipService, ProjectTaskMembershipService>();

            services.AddTransient<IReportService, ReportService>();
            services.AddTransient<IReportDetailService, ReportDetailService>();

            services.AddTransient<ITraceabilityService, TraceabilityService>();
            services.AddTransient<ITraceabilityDetailService, TraceabilityDetailService>();
            services.AddTransient<ITraceabilityHistoryService, TraceabilityHistoryService>();

            services.AddTransient<IWarehouseInputService, WarehouseInputService>();
            services.AddTransient<IWarehouseInputDetailService, WarehouseInputDetailService>();
            services.AddTransient<IWarehouseInputDetailBarcodeService, WarehouseInputDetailBarcodeService>();
            services.AddTransient<IWarehouseInputDetailBarcodeMaterialService, WarehouseInputDetailBarcodeMaterialService>();
            services.AddTransient<IWarehouseInputDetailCountService, WarehouseInputDetailCountService>();
            services.AddTransient<IWarehouseInputFileService, WarehouseInputFileService>();
            services.AddTransient<IWarehouseInputMaterialService, WarehouseInputMaterialService>();
            services.AddTransient<IWarehouseInventoryService, WarehouseInventoryService>();
            services.AddTransient<IWarehouseOutputService, WarehouseOutputService>();
            services.AddTransient<IWarehouseOutputDetailService, WarehouseOutputDetailService>();
            services.AddTransient<IWarehouseOutputDetailBarcodeService, WarehouseOutputDetailBarcodeService>();
            services.AddTransient<IWarehouseOutputDetailBarcodeMaterialService, WarehouseOutputDetailBarcodeMaterialService>();
            services.AddTransient<IWarehouseOutputFileService, WarehouseOutputFileService>();
            services.AddTransient<IWarehouseOutputMaterialService, WarehouseOutputMaterialService>();
            services.AddTransient<IWarehouseRequestService, WarehouseRequestService>();
            services.AddTransient<IWarehouseRequestConfirmService, WarehouseRequestConfirmService>();
            services.AddTransient<IWarehouseRequestDetailService, WarehouseRequestDetailService>();
            services.AddTransient<IWarehouseRequestFileService, WarehouseRequestFileService>();
            services.AddTransient<IWarehouseStockService, WarehouseStockService>();
            services.AddTransient<IWarehouseStockDetailService, WarehouseStockDetailService>();

            services.AddTransient<IZaloPhoneService, ZaloPhoneService>();
            services.AddTransient<IZaloTokenService, ZaloTokenService>();
            services.AddTransient<IZaloZNSService, ZaloZNSService>();

            services.AddTransient<ILogisticsTemService, LogisticsTemService>();
            services.AddTransient<IMachineService, MachineService>();
            services.AddTransient<IMachineFileService, MachineFileService>();
            services.AddTransient<IProcessService, ProcessService>();

            // ========== MES ==========
            services.AddTransient<INotificationService, NotificationService>();
            services.AddTransient<IPdcmpnyService, PdcmpnyService>();
            services.AddTransient<ItrackmtimService, trackmtimService>();
            services.AddTransient<IScrapCuttingService, ScrapCuttingService>();
            services.AddTransient<IIQC_NGService, IQC_NGService>();
            services.AddTransient<Itorder_barcodeService, torder_barcodeService>();
            services.AddTransient<Itorder_lead_bomService, torder_lead_bomService>();
            services.AddTransient<ItorderlistService, torderlistService>();

            // ========== EAM ==========
            services.AddTransient<IEAMAssetService, EAMAssetService>();
            services.AddTransient<IEAMAssetImageService, EAMAssetImageService>();
            services.AddTransient<IEAMTransactionService, EAMTransactionService>();
            services.AddTransient<IEAMSparePartService, EAMSparePartService>();
            services.AddTransient<IEAMAssetRepairService, EAMAssetRepairService>();
            services.AddTransient<IEAMAssetRepairTimelineService, EAMAssetRepairTimelineService>();
            services.AddTransient<IEAMAssetBomService, EAMAssetBomService>();
            services.AddTransient<IEAMStockMovementService, EAMStockMovementService>();
            services.AddTransient<IEAMRepairPartService, EAMRepairPartService>();
            services.AddTransient<IEAMLookupItemService, EAMLookupItemService>();
            services.AddTransient<IEAMLookupCategoryService, EAMLookupCategoryService>();
            services.AddTransient<IEAMLicenseDetailService, EAMLicenseDetailService>();
            services.AddTransient<IEAMAssetDescriptionService, EAMAssetDescriptionService>();
            services.AddTransient<IEAMToolService, EAMToolService>();
            services.AddTransient<IEAMToolSeqService, EAMToolSeqService>();
            services.AddTransient<IEAMToolNameService, EAMToolNameService>();
            services.AddTransient<IEAMAssetTransferService, EAMAssetTransferService>();

            services.AddSingleton(HtmlEncoder.Create(allowedRanges: new[] { UnicodeRanges.All }));
            return services;
        }
        public static IServiceCollection AddRepository(this IServiceCollection services)
        {
            services.AddTransient<ICategoryQCErrorRepository, CategoryQCErrorRepository>();
            services.AddTransient<IWarehouseInputDetailBarcodeQCErrorRepository, WarehouseInputDetailBarcodeQCErrorRepository>();
            services.AddTransient<IWarehouseInputDetailBarcodeQCErrorFileRepository, WarehouseInputDetailBarcodeQCErrorFileRepository>();

            services.AddTransient<IChatRepository, ChatRepository>();
            services.AddTransient<IChatHistoryRepository, ChatHistoryRepository>();

            services.AddTransient<IBOMRepository, BOMRepository>();
            services.AddTransient<IBOMCompareRepository, BOMCompareRepository>();
            services.AddTransient<IBOMDetailRepository, BOMDetailRepository>();
            services.AddTransient<IBOMFileRepository, BOMFileRepository>();
            services.AddTransient<IBOMStageRepository, BOMStageRepository>();
            services.AddTransient<IBOMTermRepository, BOMTermRepository>();
            services.AddTransient<IBOMConvertToMaterialRepository, BOMConvertToMaterialRepository>();
            services.AddTransient<IBOMConvertToMaterialDetailRepository, BOMConvertToMaterialDetailRepository>();
            services.AddTransient<IBOMCuttingListConvertFileRepository, BOMCuttingListConvertFileRepository>();
            services.AddTransient<IBOMCuttingListConvertCarModelRepository, BOMCuttingListConvertCarModelRepository>();
            services.AddTransient<IBOMCuttingListConvertWireLengthChangeRepository, BOMCuttingListConvertWireLengthChangeRepository>();
            services.AddTransient<IBOMCuttingListConvertDirectionRepository, BOMCuttingListConvertDirectionRepository>();
            services.AddTransient<IBOMCuttingListConvertJointTerminalRepository, BOMCuttingListConvertJointTerminalRepository>();
            services.AddTransient<IBOMCuttingListConvertCuttingRepository, BOMCuttingListConvertCuttingRepository>();
            services.AddTransient<IBOMCuttingListConvertL1Repository, BOMCuttingListConvertL1Repository>();
            services.AddTransient<IBOMCuttingListConvertCuttingL1DetailRepository, BOMCuttingListConvertCuttingL1DetailRepository>();
            services.AddTransient<IBOMTaktTimeRepository, BOMTaktTimeRepository>();
            services.AddTransient<IBOMTaktTimeHistoryRepository, BOMTaktTimeHistoryRepository>();

            services.AddTransient<IApplicationRepository, ApplicationRepository>();
            services.AddTransient<ICategoryCompanyRepository, CategoryCompanyRepository>();
            services.AddTransient<ICategoryConfigRepository, CategoryConfigRepository>();
            services.AddTransient<ICategoryDeliveryRepository, CategoryDeliveryRepository>();
            services.AddTransient<ICategoryDepartmentRepository, CategoryDepartmentRepository>();
            services.AddTransient<ICategoryFamilyRepository, CategoryFamilyRepository>();
            services.AddTransient<ICategoryFamilyRepository, CategoryFamilyRepository>();
            services.AddTransient<ICategoryFamilyRepository, CategoryFamilyRepository>();
            services.AddTransient<ICategoryWIREColorRepository, CategoryWIREColorRepository>();
            services.AddTransient<ICategoryWIRESeriRepository, CategoryWIRESeriRepository>();
            services.AddTransient<ICategoryWIREShapeRepository, CategoryWIREShapeRepository>();
            services.AddTransient<ICategoryWIRESQRepository, CategoryWIRESQRepository>();
            services.AddTransient<ICategoryMachineRepository, CategoryMachineRepository>();
            services.AddTransient<ICategoryProcedureRepository, CategoryProcedureRepository>();
            services.AddTransient<ICategoryChuyenLapRapRepository, CategoryChuyenLapRapRepository>();

            services.AddTransient<ICategoryHRMChucDanhRepository, CategoryHRMChucDanhRepository>();
            services.AddTransient<ICategoryHRMCapDoToChucRepository, CategoryHRMCapDoToChucRepository>();
            services.AddTransient<ICategoryHRMChuyenNganhRepository, CategoryHRMChuyenNganhRepository>();
            services.AddTransient<ICategoryHRMDanTocRepository, CategoryHRMDanTocRepository>();
            services.AddTransient<ICategoryHRMGioiTinhRepository, CategoryHRMGioiTinhRepository>();
            services.AddTransient<IHRMNgayNghiLeRepository, HRMNgayNghiLeRepository>();
            services.AddTransient<ICategoryHRMHonNhanRepository, CategoryHRMHonNhanRepository>();
            services.AddTransient<ICategoryHRMKhoiRepository, CategoryHRMKhoiRepository>();
            services.AddTransient<ICategoryHRMPhongBanRepository, CategoryHRMPhongBanRepository>();
            services.AddTransient<ICategoryHRMDieuKienHopDongRepository, CategoryHRMDieuKienHopDongRepository>();
            services.AddTransient<ICategoryHRMQuanHuyenRepository, CategoryHRMQuanHuyenRepository>();
            services.AddTransient<ICategoryHRMQuocGiaRepository, CategoryHRMQuocGiaRepository>();
            services.AddTransient<ICategoryHRMTaiLieuRepository, CategoryHRMTaiLieuRepository>();
            services.AddTransient<ICategoryHRMTinhThanhRepository, CategoryHRMTinhThanhRepository>();
            services.AddTransient<ICategoryHRMTinhTrangLamViecRepository, CategoryHRMTinhTrangLamViecRepository>();
            services.AddTransient<ICategoryHRMTrinhDoRepository, CategoryHRMTrinhDoRepository>();
            services.AddTransient<ICategoryHRMXaPhuongRepository, CategoryHRMXaPhuongRepository>();
            services.AddTransient<ICategoryHRMSuatAnRepository, CategoryHRMSuatAnRepository>();
            services.AddTransient<ICategoryHRMKyNangRepository, CategoryHRMKyNangRepository>();
            services.AddTransient<ICategoryHRMCaLamViecRepository, CategoryHRMCaLamViecRepository>();
            services.AddTransient<ICategoryHRMLuongvaPhucapRepository, CategoryHRMLuongvaPhucapRepository>();
            services.AddTransient<IHRMMembershipLuongVaPhuCapRepository, HRMMembershipLuongVaPhuCapRepository>();
            services.AddTransient<ICategoryInvoiceRepository, CategoryInvoiceRepository>();
            services.AddTransient<ICategoryLayerRepository, CategoryLayerRepository>();
            services.AddTransient<ICategoryLevelRepository, CategoryLevelRepository>();
            services.AddTransient<ICategoryLocationRepository, CategoryLocationRepository>();
            services.AddTransient<ICategoryLocationMaterialRepository, CategoryLocationMaterialRepository>();
            services.AddTransient<ICategoryMaterialRepository, CategoryMaterialRepository>();
            services.AddTransient<ICategoryMenuRepository, CategoryMenuRepository>();
            services.AddTransient<ICategoryParentheseRepository, CategoryParentheseRepository>();
            services.AddTransient<ICategoryPositionRepository, CategoryPositionRepository>();
            services.AddTransient<ICategoryRackRepository, CategoryRackRepository>();
            services.AddTransient<ICategorySealKitRepository, CategorySealKitRepository>();
            services.AddTransient<ICategoryStatusRepository, CategoryStatusRepository>();
            services.AddTransient<ICategorySystemRepository, CategorySystemRepository>();
            services.AddTransient<ICategoryTermRepository, CategoryTermRepository>();
            services.AddTransient<ICategoryToleranceRepository, CategoryToleranceRepository>();
            services.AddTransient<ICategoryTypeRepository, CategoryTypeRepository>();
            services.AddTransient<ICategoryUnitRepository, CategoryUnitRepository>();
            services.AddTransient<ICategoryVehicleRepository, CategoryVehicleRepository>();
            services.AddTransient<ICategoryProcessRepository, CategoryProcessRepository>();
            services.AddTransient<ICategorySUBRepository, CategorySUBRepository>();

            services.AddTransient<ICompanyRepository, CompanyRepository>();
            services.AddTransient<IFactoryRepository, FactoryRepository>();

            services.AddTransient<IHRMCauHoiRepository, HRMCauHoiRepository>();
            services.AddTransient<IHRMCauHoiDapAnRepository, HRMCauHoiDapAnRepository>();
            services.AddTransient<IHRMChamCongBarcodeRepository, HRMChamCongBarcodeRepository>();
            services.AddTransient<IHRMChamCongLichSuRepository, HRMChamCongLichSuRepository>();
            services.AddTransient<IHRMMayChamCongRepository, HRMMayChamCongRepository>();
            services.AddTransient<IHRMMayChamCongTienTrinhRepository, HRMMayChamCongTienTrinhRepository>();
            services.AddTransient<IHRMChamCongNhaAnRepository, HRMChamCongNhaAnRepository>();
            services.AddTransient<IHRMChamCongNhatKyRepository, HRMChamCongNhatKyRepository>();
            services.AddTransient<IHRMKhaoSatRepository, HRMKhaoSatRepository>();
            services.AddTransient<IHRMKhaoSatCauHoiRepository, HRMKhaoSatCauHoiRepository>();
            services.AddTransient<IHRMKhaoSatPhanHoiRepository, HRMKhaoSatPhanHoiRepository>();
            services.AddTransient<IHRMKhaoSatThongKeRepository, HRMKhaoSatThongKeRepository>();
            services.AddTransient<IHRMPhanHoiRepository, HRMPhanHoiRepository>();
            services.AddTransient<IHRMChamCongNhatKyCountRepository, HRMChamCongNhatKyCountRepository>();
            services.AddTransient<IHRMKyNangRepository, HRMKyNangRepository>();
            services.AddTransient<IHRMNhanSuKeHoachCaLamViecRepository, HRMNhanSuKeHoachCaLamViecRepository>();
            services.AddTransient<IHRMNhanSuKeHoachCaLamViecDetailRepository, HRMNhanSuKeHoachCaLamViecDetailRepository>();
            services.AddTransient<IHRMQuanLyCongViecRepository, HRMQuanLyCongViecRepository>();
            services.AddTransient<IHRMQuanLyCongViecFileRepository, HRMQuanLyCongViecFileRepository>();
            services.AddTransient<IHRMThongKeKPIRepository, HRMThongKeKPIRepository>();
            services.AddTransient<IHRMThongKeKPIFileRepository, HRMThongKeKPIFileRepository>();
            services.AddTransient<IHRMSoDoToChucRepository, HRMSoDoToChucRepository>();
            services.AddTransient<IHRMDanhGiaHieuSuatRepository, HRMDanhGiaHieuSuatRepository>();
            services.AddTransient<IHRMDanhGiaHieuSuatKetQuaRepository, HRMDanhGiaHieuSuatKetQuaRepository>();
            services.AddTransient<IHRMCaLamViecKeHoachRepository, HRMCaLamViecKeHoachRepository>();
            services.AddTransient<IHRMNhaAnFileRepository, HRMNhaAnFileRepository>();
            services.AddTransient<IHRMNhaAnThucDonRepository, HRMNhaAnThucDonRepository>();

            services.AddTransient<IInventoryRepository, InventoryRepository>();
            services.AddTransient<IInventoryDetailRepository, InventoryDetailRepository>();
            services.AddTransient<IInventoryDetailBarcodeRepository, InventoryDetailBarcodeRepository>();
            services.AddTransient<IInventoryFileRepository, InventoryFileRepository>();

            services.AddTransient<IInvoiceInputRepository, InvoiceInputRepository>();
            services.AddTransient<IInvoiceInputDetailRepository, InvoiceInputDetailRepository>();
            services.AddTransient<IInvoiceInputFileRepository, InvoiceInputFileRepository>();
            services.AddTransient<IInvoiceInputHistoryRepository, InvoiceInputHistoryRepository>();
            services.AddTransient<IInvoiceInputInventoryRepository, InvoiceInputInventoryRepository>();
            services.AddTransient<IInvoiceOutputRepository, InvoiceOutputRepository>();
            services.AddTransient<IInvoiceOutputDetailRepository, InvoiceOutputDetailRepository>();
            services.AddTransient<IInvoiceOutputFileRepository, InvoiceOutputFileRepository>();

            services.AddTransient<IMaterialRepository, MaterialRepository>();
            services.AddTransient<IMaterialConvertRepository, MaterialConvertRepository>();
            services.AddTransient<IMaterialReplaceRepository, MaterialReplaceRepository>();
            services.AddTransient<IMaterialUnitCovertRepository, MaterialUnitCovertRepository>();
            services.AddTransient<IMaterialConvertQuantityRepository, MaterialConvertQuantityRepository>();
            services.AddTransient<IMaterialConvertQuantityBarcodeRepository, MaterialConvertQuantityBarcodeRepository>();

            services.AddTransient<IMembershipRepository, MembershipRepository>();
            services.AddTransient<IMembershipCompanyRepository, MembershipCompanyRepository>();
            services.AddTransient<IMembershipDepartmentRepository, MembershipDepartmentRepository>();
            services.AddTransient<IMembershipFileRepository, MembershipFileRepository>();
            services.AddTransient<IMembershipHistoryURLRepository, MembershipHistoryURLRepository>();
            services.AddTransient<IMembershipHopDongRepository, MembershipHopDongRepository>();
            services.AddTransient<IMembershipMenuRepository, MembershipMenuRepository>();
            services.AddTransient<IMembershipMenuGroupRepository, MembershipMenuGroupRepository>();
            services.AddTransient<IMembershipMenuGroupDetailRepository, MembershipMenuGroupDetailRepository>();
            services.AddTransient<IMembershipApplicationRepository, MembershipApplicationRepository>();
            services.AddTransient<IMembershipTokenRepository, MembershipTokenRepository>();
            services.AddTransient<IMembershipContactRepository, MembershipContactRepository>();

            services.AddTransient<IModuleRepository, ModuleRepository>();

            services.AddTransient<IProductionOrderRepository, ProductionOrderRepository>();
            services.AddTransient<IProductionOrderBOMRepository, ProductionOrderBOMRepository>();
            services.AddTransient<IProductionOrderBOMDetailRepository, ProductionOrderBOMDetailRepository>();
            services.AddTransient<IProductionOrderCuttingOrderRepository, ProductionOrderCuttingOrderRepository>();
            services.AddTransient<IProductionOrderDetailRepository, ProductionOrderDetailRepository>();
            services.AddTransient<IProductionOrderFileRepository, ProductionOrderFileRepository>();
            services.AddTransient<IProductionOrderMaterialRepository, ProductionOrderMaterialRepository>();
            services.AddTransient<IProductionOrderOutputScheduleRepository, ProductionOrderOutputScheduleRepository>();
            services.AddTransient<IProductionOrderProductionPlanRepository, ProductionOrderProductionPlanRepository>();
            services.AddTransient<IProductionOrderProductionPlanCodeRepository, ProductionOrderProductionPlanCodeRepository>();
            services.AddTransient<IProductionOrderProductionPlanBackupRepository, ProductionOrderProductionPlanBackupRepository>();
            services.AddTransient<IProductionOrderProductionPlanMaterialRepository, ProductionOrderProductionPlanMaterialRepository>();
            services.AddTransient<IProductionOrderProductionPlanSemiRepository, ProductionOrderProductionPlanSemiRepository>();
            services.AddTransient<IProductionOrderSPSTOrderRepository, ProductionOrderSPSTOrderRepository>();

            services.AddTransient<IProjectRepository, ProjectRepository>();
            services.AddTransient<IProjectFileRepository, ProjectFileRepository>();
            services.AddTransient<IProjectTaskRepository, ProjectTaskRepository>();
            services.AddTransient<IProjectTaskHistoryRepository, ProjectTaskHistoryRepository>();
            services.AddTransient<IProjectTaskMembershipRepository, ProjectTaskMembershipRepository>();

            services.AddTransient<IReportRepository, ReportRepository>();
            services.AddTransient<IReportDetailRepository, ReportDetailRepository>();

            services.AddTransient<ITraceabilityRepository, TraceabilityRepository>();
            services.AddTransient<ITraceabilityDetailRepository, TraceabilityDetailRepository>();
            services.AddTransient<ITraceabilityHistoryRepository, TraceabilityHistoryRepository>();

            services.AddTransient<IWarehouseInputRepository, WarehouseInputRepository>();
            services.AddTransient<IWarehouseInputDetailRepository, WarehouseInputDetailRepository>();
            services.AddTransient<IWarehouseInputDetailBarcodeRepository, WarehouseInputDetailBarcodeRepository>();
            services.AddTransient<IWarehouseInputDetailBarcodeMaterialRepository, WarehouseInputDetailBarcodeMaterialRepository>();
            services.AddTransient<IWarehouseInputDetailCountRepository, WarehouseInputDetailCountRepository>();
            services.AddTransient<IWarehouseInputFileRepository, WarehouseInputFileRepository>();
            services.AddTransient<IWarehouseInputMaterialRepository, WarehouseInputMaterialRepository>();
            services.AddTransient<IWarehouseInventoryRepository, WarehouseInventoryRepository>();
            services.AddTransient<IWarehouseOutputRepository, WarehouseOutputRepository>();
            services.AddTransient<IWarehouseOutputDetailRepository, WarehouseOutputDetailRepository>();
            services.AddTransient<IWarehouseOutputDetailBarcodeRepository, WarehouseOutputDetailBarcodeRepository>();
            services.AddTransient<IWarehouseOutputDetailBarcodeMaterialRepository, WarehouseOutputDetailBarcodeMaterialRepository>();
            services.AddTransient<IWarehouseOutputFileRepository, WarehouseOutputFileRepository>();
            services.AddTransient<IWarehouseOutputMaterialRepository, WarehouseOutputMaterialRepository>();
            services.AddTransient<IWarehouseRequestRepository, WarehouseRequestRepository>();
            services.AddTransient<IWarehouseRequestConfirmRepository, WarehouseRequestConfirmRepository>();
            services.AddTransient<IWarehouseRequestDetailRepository, WarehouseRequestDetailRepository>();
            services.AddTransient<IWarehouseRequestFileRepository, WarehouseRequestFileRepository>();
            services.AddTransient<IWarehouseStockRepository, WarehouseStockRepository>();
            services.AddTransient<IWarehouseStockDetailRepository, WarehouseStockDetailRepository>();

            services.AddTransient<IZaloPhoneRepository, ZaloPhoneRepository>();
            services.AddTransient<IZaloTokenRepository, ZaloTokenRepository>();
            services.AddTransient<IZaloZNSRepository, ZaloZNSRepository>();

            services.AddTransient<ILogisticsTemRepository, LogisticsTemRepository>();
            services.AddTransient<IMachineRepository, MachineRepository>();
            services.AddTransient<IMachineFileRepository, MachineFileRepository>();
            services.AddTransient<IProcessRepository, ProcessRepository>();

            // ========== EAM ==========
            services.AddTransient<IEAMAssetRepository, EAMAssetRepository>();
            services.AddTransient<IEAMAssetImageRepository, EAMAssetImageRepository>();
            services.AddTransient<IEAMTransactionRepository, EAMTransactionRepository>();
            services.AddTransient<IEAMSparePartRepository, EAMSparePartRepository>();
            services.AddTransient<IEAMAssetRepairRepository, EAMAssetRepairRepository>();
            services.AddTransient<IEAMAssetRepairTimelineRepository, EAMAssetRepairTimelineRepository>();
            services.AddTransient<IEAMAssetBomRepository, EAMAssetBomRepository>();
            services.AddTransient<IEAMStockMovementRepository, EAMStockMovementRepository>();
            services.AddTransient<IEAMRepairPartRepository, EAMRepairPartRepository>();
            services.AddTransient<IEAMLookupItemRepository, EAMLookupItemRepository>();
            services.AddTransient<IEAMLookupCategoryRepository, EAMLookupCategoryRepository>();
            services.AddTransient<IEAMLicenseDetailRepository, EAMLicenseDetailRepository>();
            services.AddTransient<IEAMAssetDescriptionRepository, EAMAssetDescriptionRepository>();
            services.AddTransient<IEAMToolRepository, EAMToolRepository>();
            services.AddTransient<IEAMToolSeqRepository, EAMToolSeqRepository>();
            services.AddTransient<IEAMToolNameRepository, EAMToolNameRepository>();
            services.AddTransient<IEAMAssetTransferRequestRepository, EAMAssetTransferRequestRepository>();

            return services;
        }
    }
}

