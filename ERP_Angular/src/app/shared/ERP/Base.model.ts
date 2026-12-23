export class Base {
    ID?: number;
    ParentID?: number;
    ParentName?: string;
    CreateDate?: Date;
    CreateUserID?: number;
    CreateUserCode?: string;
    CreateUserName?: string;
    UpdateDate?: Date;
    UpdateUserID?: number;
    UpdateUserCode?: string;
    UpdateUserName?: string;
    RowVersion?: number;
    SortOrder?: number;
    Active?: boolean;
    Code?: string;
    Name?: string;
    Display?: string;
    Description?: string;
    Note?: string;
    FileName?: string;
    CompanyID?: number;
    CompanyName?: string;

     Source?: string;

    IsNew?: boolean;    
    IsOffice?: boolean;
    IsConfirm?: boolean;
    IsQC?: boolean;


    //CategoryMenu
    ListChild?: Base[] | undefined;
    CSS?: any;
    NameVietNam?: string;
    NameEnglish?: string;
    NameKorea?: string;

    //InventoryCheck
    Year?: number;
    Month?: number;
    Day?: number;
    Quarter?: number;
    DateCreated?: Date;
    TSPartID?: number;
    TSPartCode?: string;
    TSPartName?: string;
    Quantity?: number;
    QuantityGood?: number;
    QuantityGoodNot?: number;
    TotalBarcode?: number;
    TotalQC?: number;

    //InventoryCheckDetail
    CategoryDepartmentID?: number;
    CategoryDepartmentName?: string;
    CategoryUnitID?: number;
    CategoryUnitName?: string;
    CategoryLocationID?: number;
    CategoryLocationName?: string;
    Barcode?: string;
    PART_LOC?: string;
    PKG_QTY?: number;
    User01Date?: Date;
    User01ID?: number;
    User01Code?: string;
    User01Name?: string;
    User01QuantityGood?: number;
    User01QuantityGoodNot?: number;
    User02Date?: Date;
    User02ID?: number;
    User02Code?: string;
    User02Name?: string;
    User02QuantityGood?: number;
    User02QuantityGoodNot?: number;
    User03Date?: Date;
    User03ID?: number;
    User03Code?: string;
    User03Name?: string;
    User03QuantityGood?: number;
    User03QuantityGoodNot?: number;
    Longitude?: string;
    Latitude?: string;

    //tspart
    PART_IDX?: number;
    PART_NO?: string;
    PART_NM?: string;
    BOM_GRP?: string;
    PART_CAR?: string;
    PART_FML?: string;
    PART_SNP?: number;
    PART_SCN?: number;
    PART_USENY?: string;
    PART_RMK?: string;
    PART_SUPL?: string;
    CREATE_DTM?: Date;
    CREATE_USER?: string;
    UPDATE_DTM?: Date;
    UPDATE_USER?: string;

    //tsuser
    USER_IDX?: number;
    USER_ID?: string;
    USER_NM?: string;
    PW?: string;
    Dept?: string;
    DESC_YN?: string;

    //Membership

    UserName?: string;
    Password?: string;
    GUID?: string;
    Email?: string;
    Phone?: string;
    CategoryPositionID?: number;
    CategoryPositionName?: string;
    CCCD?: string;
    CCCDNgayCap?: Date;
    CCCDNgayHetHan?: Date;
    CCCDNoiCap?: string;
    CCCDiaChi?: string;
    CCCDNoiSinh?: string;
    NgaySinh?: Date;
    Tuoi?: number;
    NgayVaoLam?: Date;
    NgayNghiViec?: Date;
    LyDoNghiViec?: string;
    NganHang?: string;
    NganHangTaiKhoan?: string;
    MembershipMenuGroupID?: number;
    MembershipMenuGroupName?: string;
    CategoryHRMKhoiID?: number;
    CategoryHRMKhoiName?: string;
    CategoryHRMDanTocID?: number;
    CategoryHRMDanTocName?: string;
    CategoryHRMGioiTinhID?: number;
    CategoryHRMGioiTinhName?: string;
    CategoryHRMHonNhanID?: number;
    CategoryHRMHonNhanName?: string;
    CategoryHRMTrinhDoID?: number;
    CategoryHRMTrinhDoName?: string;
    CategoryHRMChuyenNganhID?: number;
    CategoryHRMChuyenNganhName?: string;
    CategoryHRMTinhThanhID?: number;
    CategoryHRMTinhThanhName?: string;
    CategoryHRMQuanHuyenID?: number;
    CategoryHRMQuanHuyenName?: string;
    CategoryHRMXaPhuongID?: number;
    CategoryHRMXaPhuongName?: string;
    DiaChi?: string;
    NguyenQuanID?: number;
    NguyenQuanName?: string;
    CategoryHRMChucDanhID?: number;
    CategoryHRMChucDanhName?: string;
    CategoryHRMTinhTrangLamViecID?: number;
    CategoryHRMTinhTrangLamViecName?: string;
    CategoryHRMPhongBanID?: number;
    CategoryHRMPhongBanName?: string;
    CategoryHRMQuocGiaID?: number;
    CategoryHRMQuocGiaName?: string;

    //Company

    Address?: string;
    Person?: string;

    //MembershipToken
    Token?: string;
    DateBegin?: Date;
    DateEnd?: Date;

    //MembershipHistoryURL
    URL?: string;
    Date?: Date;
    IPAddress?: string;
    IPAddressLocal?: string;
    Type?: string;
    Country?: string;
    Region?: string;
    City?: string;

    //MembershipMenu
    CategoryMenuID?: number;
    CategoryMenuName?: string;

    //Invoice
    DateETD?: Date;
    DateETA?: Date;
    SupplierID?: number;
    SupplierName?: string;
    ProductionOrderID?: number;
    ProductionOrderName?: string;
    CustomerID?: number;
    CustomerName?: string;
    Total?: number;
    Tax?: number;
    TotalTax?: number;
    Discount?: number;
    TotalDiscount?: number;
    TotalFinal?: number;
    TotalPrice?: number;
    TotalQuantity?: number;

    //InvoiceDetail
    MaterialID?: number;
    MaterialName?: string;
    Price?: number;

    //Material
    PartNumber?: string;
    IsSNP?: boolean;
    IsSpecial?: boolean;
    MESID?: number;
    FactoryID?: number;
    FactoryName?: string;
    QuantityInput?: number;
    QuantityOutput?: number;
    QuantitySNP?: number;
    QuantitySNP_TMMTIN_Last?: number;
    IsFactory01?: boolean;
    IsFactory02?: boolean;
    CategoryMaterialID?: number;
    CategoryMaterialName?: string;
    CategoryFamilyID?: number;
    CategoryFamilyName?: string;
    Family?: string;
    Vehicle?: string;
    MESCreateDate?: Date;
    MESCreateUserCode?: string;
    MESCreateUserName?: string;
    MESUpdateDate?: Date;
    MESUpdateUserCode?: string;
    MESUpdateUserName?: string;
    OriginalEquipmentManufacturer?: string;
    CarMaker?: string;
    Maker?: string;
    CarType?: string;
    VehicleCode?: string;
    SubModel?: string;
    Item?: string;
    DevelopmentStage?: string;
    Process?: string;

    BOMECNVersion?: string;
    CategoryLineID?: number;
    CategoryLineName?: string;
    CategoryLocationID01?: number;
    CategoryLocationName01?: string;

    //ProductConvert
    ProductID?: number;

    //CategoryInvoice
    Coefficient?: number;

    //WarehouseInput
    Root?: boolean;
    InvoiceInputID?: number;
    InvoiceInputName?: string;
    InvoiceInputIDList?: string;
    InvoiceInputCodeList?: string;
    IsSync?: boolean;
    IsStock?: boolean;
    IsFuture?: boolean;

    //WarehouseOutput
    WarehouseRequestID?: number;
    WarehouseRequestName?: string;
    IsComplete?: boolean;
    MembershipID?: number;
    MembershipName?: string;
    MembershipCode?: string;

    //WarehouseOutputDetail
    QuantityInvoice00?: number;
    QuantityInvoice?: number;
    QuantityInventory?: number;
    QuantityRequest?: number;
    QuantityStock?: number;
    QuantityStockInput?: number;
    QuantityStockOuput?: number;
    QuantityStockGAP?: number;
    IsFIFO?: boolean;
    DateInput?: number;
    Week?: number;

    //InvoiceInput
    PurchaseCode?: string;

    //InvoiceInputDetail
    PalletNo?: string;
    ShippedNo?: string;
    ProductionCode?: string;
    TotalInvoice?: number;

    //InvoiceOutput
    WarehouseOutputID?: string;
    WarehouseOutputName?: string;

    //WarehouseOutputDetail
    DateScan?: Date;


    //WarehouseRequest
    PurchaseOrderID?: number;
    PurchaseOrderName?: string;
    PurchaseOrderProductionPlanMaterialID?: number;
    IsDestroy?: boolean;
    IsManagerSupplier?: boolean;
    IsManagerCustomer?: boolean;
    IsDirection?: boolean;

    //WarehouseInventory
    Action?: number;
    QuantityCheck?: number;
    QuantityBegin?: number;
    QuantityEnd?: number;
    QuantityInput00?: number;
    QuantityOutput00?: number;
    Quantity00?: number;
    Input00?: string;
    Output00?: string;
    QuantityInput01?: number;
    QuantityOutput01?: number;
    Quantity01?: number;
    Input01?: string;
    Output01?: string;
    QuantityInput02?: number;
    QuantityOutput02?: number;
    Quantity02?: number;
    Input02?: string;
    Output02?: string;
    QuantityInput03?: number;
    QuantityOutput03?: number;
    Quantity03?: number;
    Input03?: string;
    Output03?: string;
    QuantityInput04?: number;
    QuantityOutput04?: number;
    Quantity04?: number;
    Input04?: string;
    Output04?: string;
    QuantityInput05?: number;
    QuantityOutput05?: number;
    Quantity05?: number;
    Input05?: string;
    Output05?: string;
    QuantityInput06?: number;
    QuantityOutput06?: number;
    Quantity06?: number;
    Input06?: string;
    Output06?: string;
    QuantityInput07?: number;
    QuantityOutput07?: number;
    Quantity07?: number;
    Input07?: string;
    Output07?: string;
    QuantityInput08?: number;
    QuantityOutput08?: number;
    Quantity08?: number;
    Input08?: string;
    Output08?: string;
    QuantityInput09?: number;
    QuantityOutput09?: number;
    Quantity09?: number;
    Input09?: string;
    Output09?: string;
    QuantityInput10?: number;
    QuantityOutput10?: number;
    Quantity10?: number;
    Input10?: string;
    Output10?: string;
    QuantityInput11?: number;
    QuantityOutput11?: number;
    Quantity11?: number;
    Input11?: string;
    Output11?: string;
    QuantityInput12?: number;
    QuantityOutput12?: number;
    Quantity12?: number;
    Input12?: string;
    Output12?: string;
    QuantityInput13?: number;
    QuantityOutput13?: number;
    Quantity13?: number;
    Input13?: string;
    Output13?: string;
    QuantityInput14?: number;
    QuantityOutput14?: number;
    Quantity14?: number;
    Input14?: string;
    Output14?: string;
    QuantityInput15?: number;
    QuantityOutput15?: number;
    Quantity15?: number;
    Input15?: string;
    Output15?: string;
    QuantityInput16?: number;
    QuantityOutput16?: number;
    Quantity16?: number;
    Input16?: string;
    Output16?: string;
    QuantityInput17?: number;
    QuantityOutput17?: number;
    Quantity17?: number;
    Input17?: string;
    Output17?: string;
    QuantityInput18?: number;
    QuantityOutput18?: number;
    Quantity18?: number;
    Input18?: string;
    Output18?: string;
    QuantityInput19?: number;
    QuantityOutput19?: number;
    Quantity19?: number;
    Input19?: string;
    Output19?: string;
    QuantityInput20?: number;
    QuantityOutput20?: number;
    Quantity20?: number;
    Input20?: string;
    Output20?: string;
    QuantityInput21?: number;
    QuantityOutput21?: number;
    Quantity21?: number;
    Input21?: string;
    Output21?: string;
    QuantityInput22?: number;
    QuantityOutput22?: number;
    Quantity22?: number;
    Input22?: string;
    Output22?: string;
    QuantityInput23?: number;
    QuantityOutput23?: number;
    Quantity23?: number;
    Input23?: string;
    Output23?: string;
    QuantityInput24?: number;
    QuantityOutput24?: number;
    Quantity24?: number;
    Input24?: string;
    Output24?: string;
    QuantityInput25?: number;
    QuantityOutput25?: number;
    Quantity25?: number;
    Input25?: string;
    Output25?: string;
    QuantityInput26?: number;
    QuantityOutput26?: number;
    Quantity26?: number;
    Input26?: string;
    Output26?: string;
    QuantityInput27?: number;
    QuantityOutput27?: number;
    Quantity27?: number;
    Input27?: string;
    Output27?: string;
    QuantityInput28?: number;
    QuantityOutput28?: number;
    Quantity28?: number;
    Input28?: string;
    Output28?: string;
    QuantityInput29?: number;
    QuantityOutput29?: number;
    Quantity29?: number;
    Input29?: string;
    Output29?: string;
    QuantityInput30?: number;
    QuantityOutput30?: number;
    Quantity30?: number;
    Input30?: string;
    Output30?: string;
    QuantityInput31?: number;
    QuantityOutput31?: number;
    Quantity31?: number;
    Input31?: string;
    Output31?: string;
    QuantityBegin01?: number;
    QuantityEnd01?: number;
    QuantityBegin02?: number;
    QuantityEnd02?: number;
    QuantityBegin03?: number;
    QuantityEnd03?: number;
    QuantityBegin04?: number;
    QuantityEnd04?: number;
    QuantityBegin05?: number;
    QuantityEnd05?: number;
    QuantityBegin06?: number;
    QuantityEnd06?: number;
    QuantityBegin07?: number;
    QuantityEnd07?: number;
    QuantityBegin08?: number;
    QuantityEnd08?: number;
    QuantityBegin09?: number;
    QuantityEnd09?: number;
    QuantityBegin10?: number;
    QuantityEnd10?: number;
    QuantityBegin11?: number;
    QuantityEnd11?: number;
    QuantityBegin12?: number;
    QuantityEnd12?: number;
    QuantityBegin13?: number;
    QuantityEnd13?: number;
    QuantityBegin14?: number;
    QuantityEnd14?: number;
    QuantityBegin15?: number;
    QuantityEnd15?: number;
    QuantityBegin16?: number;
    QuantityEnd16?: number;
    QuantityBegin17?: number;
    QuantityEnd17?: number;
    QuantityBegin18?: number;
    QuantityEnd18?: number;
    QuantityBegin19?: number;
    QuantityEnd19?: number;
    QuantityBegin20?: number;
    QuantityEnd20?: number;
    QuantityBegin21?: number;
    QuantityEnd21?: number;
    QuantityBegin22?: number;
    QuantityEnd22?: number;
    QuantityBegin23?: number;
    QuantityEnd23?: number;
    QuantityBegin24?: number;
    QuantityEnd24?: number;
    QuantityBegin25?: number;
    QuantityEnd25?: number;
    QuantityBegin26?: number;
    QuantityEnd26?: number;
    QuantityBegin27?: number;
    QuantityEnd28?: number;
    QuantityBegin29?: number;
    QuantityEnd29?: number;
    QuantityBegin30?: number;
    QuantityEnd30?: number;
    QuantityBegin31?: number;
    QuantityEnd31?: number;

    //BOM
    Version?: string;
    MaterialCode?: string;
    Project?: string;
    Group?: string;
    BundleSize?: number;
    ParentID02?: number;
    ParentName02?: string;
    ParentID03?: number;
    ParentName03?: string;
    ParentID04?: number;
    ParentName04?: string;
    Strip1?: number;
    Strip2?: number;
    Strip?: number;
    SQ?: number;
    DirT1?: string;
    DirT2?: string;
    NoT1?: string;
    NoT2?: string;
    AutoT1?: string;
    AutoT2?: string;
    WLink?: string;
    Combination?: string;
    Stage?: string;

    //BOMDetail   
    MaterialID01?: number;
    MaterialName01?: string;
    MaterialCode01?: string;
    CategoryUnitID01?: number;
    CategoryUnitName01?: string;
    CategoryMaterialID01?: number;
    CategoryMaterialName01?: string;
    MaterialID02?: number;
    MaterialName02?: string;
    MaterialCode02?: string;
    CategoryUnitID02?: number;
    CategoryUnitName02?: string;
    CategoryMaterialID02?: number;
    CategoryMaterialName02?: string;
    QuantityCompare?: number;
    Percent?: number;

    //PurchaseOrderMaterial   
    PurchaseOrderBOMID?: number;
    PurchaseOrderDetailID?: number;
    PurchaseOrderProductionPlanID?: number;
    BOMDetailID?: number;
    QuantityBOM?: number;
    QuantityPurchaseOrder?: number;

    //PurchaseOrderDetail
    QuantityBox?: number;
    QuantityActual?: number;
    QuantityActual00?: number;
    QuantityGAP00?: number;
    Date01?: Date;
    Date01Name?: string;
    CategoryVehicleID01?: number;
    CategoryVehicleName01?: string;

    QuantityActual01?: number;
    QuantityGAP01?: number;
    Date02?: Date;
    Date02Name?: string;
    CategoryVehicleID02?: number;
    CategoryVehicleName02?: string;

    QuantityActual02?: number;
    QuantityGAP02?: number;
    Date03?: Date;
    Date03Name?: string;
    CategoryVehicleID03?: number;
    CategoryVehicleName03?: string;

    QuantityActual03?: number;
    QuantityGAP03?: number;
    Date04?: Date;
    Date04Name?: string;
    CategoryVehicleID04?: number;
    CategoryVehicleName04?: string;

    QuantityActual04?: number;
    QuantityGAP04?: number;
    Date05?: Date;
    Date05Name?: string;
    CategoryVehicleID05?: number;
    CategoryVehicleName05?: string;

    QuantityActual05?: number;
    QuantityGAP05?: number;
    Date06?: Date;
    Date06Name?: string;
    CategoryVehicleID06?: number;
    CategoryVehicleName06?: string;

    QuantityActual06?: number;
    QuantityGAP06?: number;
    Date07?: Date;
    Date07Name?: string;
    CategoryVehicleID07?: number;
    CategoryVehicleName07?: string;

    QuantityActual07?: number;
    QuantityGAP07?: number;
    Date08?: Date;
    Date08Name?: string;
    CategoryVehicleID08?: number;
    CategoryVehicleName08?: string;

    QuantityActual08?: number;
    QuantityGAP08?: number;
    Date09?: Date;
    Date09Name?: string;
    CategoryVehicleID09?: number;
    CategoryVehicleName09?: string;

    QuantityActual09?: number;
    QuantityGAP09?: number;
    Date10?: Date;
    Date10Name?: string;
    CategoryVehicleID10?: number;
    CategoryVehicleName10?: string;

    QuantityActual10?: number;
    QuantityGAP10?: number;
    Date11?: Date;
    Date11Name?: string;
    CategoryVehicleID11?: number;
    CategoryVehicleName11?: string;

    QuantityActual11?: number;
    QuantityGAP11?: number;
    Date12?: Date;
    Date12Name?: string;
    CategoryVehicleID12?: number;
    CategoryVehicleName12?: string;

    QuantityActual12?: number;
    QuantityGAP12?: number;
    Date13?: Date;
    Date13Name?: string;
    CategoryVehicleID13?: number;
    CategoryVehicleName13?: string;

    QuantityActual13?: number;
    QuantityGAP13?: number;
    Date14?: Date;
    Date14Name?: string;
    CategoryVehicleID14?: number;
    CategoryVehicleName14?: string;

    QuantityActual14?: number;
    QuantityGAP14?: number;
    Date15?: Date;
    Date15Name?: string;
    CategoryVehicleID15?: number;
    CategoryVehicleName15?: string;

    QuantityActual15?: number;
    QuantityGAP15?: number;
    Date16?: Date;
    Date16Name?: string;
    CategoryVehicleID16?: number;
    CategoryVehicleName16?: string;

    QuantityActual16?: number;
    QuantityGAP16?: number;
    Date17?: Date;
    Date17Name?: string;
    CategoryVehicleID17?: number;
    CategoryVehicleName17?: string;

    QuantityActual17?: number;
    QuantityGAP17?: number;
    Date18?: Date;
    Date18Name?: string;
    CategoryVehicleID18?: number;
    CategoryVehicleName18?: string;

    QuantityActual18?: number;
    QuantityGAP18?: number;
    Date19?: Date;
    Date19Name?: string;
    CategoryVehicleID19?: number;
    CategoryVehicleName19?: string;

    QuantityActual19?: number;
    QuantityGAP19?: number;
    Date20?: Date;
    Date20Name?: string;
    CategoryVehicleID20?: number;
    CategoryVehicleName20?: string;

    QuantityActual20?: number;
    QuantityGAP20?: number;
    Date21?: Date;
    Date21Name?: string;
    CategoryVehicleID21?: number;
    CategoryVehicleName21?: string;

    QuantityActual21?: number;
    QuantityGAP21?: number;
    Date22?: Date;
    Date22Name?: string;
    CategoryVehicleID22?: number;
    CategoryVehicleName22?: string;

    QuantityActual22?: number;
    QuantityGAP22?: number;
    Date23?: Date;
    Date23Name?: string;
    CategoryVehicleID23?: number;
    CategoryVehicleName23?: string;

    QuantityActual23?: number;
    QuantityGAP23?: number;
    Date24?: Date;
    Date24Name?: string;
    CategoryVehicleID24?: number;
    CategoryVehicleName24?: string;

    QuantityActual24?: number;
    QuantityGAP24?: number;
    Date25?: Date;
    Date25Name?: string;
    CategoryVehicleID25?: number;
    CategoryVehicleName25?: string;

    QuantityActual25?: number;
    QuantityGAP25?: number;
    Date26?: Date;
    Date26Name?: string;
    CategoryVehicleID26?: number;
    CategoryVehicleName26?: string;

    QuantityActual26?: number;
    QuantityGAP26?: number;
    Date27?: Date;
    Date27Name?: string;
    CategoryVehicleID27?: number;
    CategoryVehicleName27?: string;

    QuantityActual27?: number;
    QuantityGAP27?: number;
    Date28?: Date;
    Date28Name?: string;
    CategoryVehicleID28?: number;
    CategoryVehicleName28?: string;

    QuantityActual28?: number;
    QuantityGAP28?: number;
    Date29?: Date;
    Date29Name?: string;
    CategoryVehicleID29?: number;
    CategoryVehicleName29?: string;

    QuantityActual29?: number;
    QuantityGAP29?: number;
    Date30?: Date;
    Date30Name?: string;
    CategoryVehicleID30?: number;
    CategoryVehicleName30?: string;

    QuantityActual30?: number;
    QuantityGAP30?: number;
    Date31?: Date;
    Date31Name?: string;
    CategoryVehicleID31?: number;
    CategoryVehicleName31?: string;

    QuantityActual31?: number;
    QuantityGAP31?: number;



    //ProductionOrderProductionPlanMaterial
    BOMECN?: string;
    BOMID?: string;
    QuantityWIP?: number;

    //ProductionOrderProductionPlan
    IsUpload?: boolean;
    Begin?: Date;
    End?: Date;
    Priority?: number;
    Active01?: boolean;
    Active02?: boolean;
    Active03?: boolean;
    Active04?: boolean;
    Active05?: boolean;
    Active06?: boolean;
    Active07?: boolean;
    Active08?: boolean;
    Active09?: boolean;
    Active10?: boolean;
    Active11?: boolean;
    Active12?: boolean;
    Active13?: boolean;
    Active14?: boolean;
    Active15?: boolean;
    IsComplete01?: boolean;
    IsComplete02?: boolean;
    IsComplete03?: boolean;
    IsComplete04?: boolean;
    IsComplete05?: boolean;
    IsComplete06?: boolean;
    IsComplete07?: boolean;
    QuantityStock00?: number;
    Worker01?: number;
    WorkHour01?: number;
    TaktTime01?: number;
    QuantityProductivity01?: number;
    Worker02?: number;
    WorkHour02?: number;
    TaktTime02?: number;
    QuantityProductivity02?: number;
    Worker03?: number;
    WorkHour03?: number;
    TaktTime03?: number;
    QuantityProductivity03?: number;
    Worker04?: number;
    WorkHour04?: number;
    TaktTime04?: number;
    QuantityProductivity04?: number;
    Worker05?: number;
    WorkHour05?: number;
    TaktTime05?: number;
    QuantityProductivity05?: number;
    Worker06?: number;
    WorkHour06?: number;
    TaktTime06?: number;
    QuantityProductivity06?: number;
    Worker07?: number;
    WorkHour07?: number;
    TaktTime07?: number;
    QuantityProductivity07?: number;
    Worker08?: number;
    WorkHour08?: number;
    TaktTime08?: number;
    QuantityProductivity08?: number;
    Worker09?: number;
    WorkHour09?: number;
    TaktTime09?: number;
    QuantityProductivity09?: number;
    Worker10?: number;
    WorkHour10?: number;
    TaktTime10?: number;
    QuantityProductivity10?: number;
    Worker11?: number;
    WorkHour11?: number;
    TaktTime11?: number;
    QuantityProductivity11?: number;
    Worker12?: number;
    WorkHour12?: number;
    TaktTime12?: number;
    QuantityProductivity12?: number;
    Worker13?: number;
    WorkHour13?: number;
    TaktTime13?: number;
    QuantityProductivity13?: number;
    Worker14?: number;
    WorkHour14?: number;
    TaktTime14?: number;
    QuantityProductivity14?: number;
    Worker15?: number;
    WorkHour15?: number;
    TaktTime15?: number;
    QuantityProductivity15?: number;
    Worker16?: number;
    WorkHour16?: number;
    TaktTime16?: number;
    QuantityProductivity16?: number;
    Worker17?: number;
    WorkHour17?: number;
    TaktTime17?: number;
    QuantityProductivity17?: number;
    Worker18?: number;
    WorkHour18?: number;
    TaktTime18?: number;
    QuantityProductivity18?: number;
    Worker19?: number;
    WorkHour19?: number;
    TaktTime19?: number;
    QuantityProductivity19?: number;
    Worker20?: number;
    WorkHour20?: number;
    TaktTime20?: number;
    QuantityProductivity20?: number;
    Worker21?: number;
    WorkHour21?: number;
    TaktTime21?: number;
    QuantityProductivity21?: number;
    Worker22?: number;
    WorkHour22?: number;
    TaktTime22?: number;
    QuantityProductivity22?: number;
    Worker23?: number;
    WorkHour23?: number;
    TaktTime23?: number;
    QuantityProductivity23?: number;
    Worker24?: number;
    WorkHour24?: number;
    TaktTime24?: number;
    QuantityProductivity24?: number;
    Worker25?: number;
    WorkHour25?: number;
    TaktTime25?: number;
    QuantityProductivity25?: number;
    Worker26?: number;
    WorkHour26?: number;
    TaktTime26?: number;
    QuantityProductivity26?: number;
    Worker27?: number;
    WorkHour27?: number;
    TaktTime27?: number;
    QuantityProductivity27?: number;
    Worker28?: number;
    WorkHour28?: number;
    TaktTime28?: number;
    QuantityProductivity28?: number;
    Worker29?: number;
    WorkHour29?: number;
    TaktTime29?: number;
    QuantityProductivity29?: number;
    Worker30?: number;
    WorkHour30?: number;
    TaktTime30?: number;
    QuantityProductivity30?: number;
    Worker31?: number;
    WorkHour31?: number;
    TaktTime31?: number;
    QuantityProductivity31?: number;

    //WarehouseInputDetailBarcode
    IsScan?: boolean;
    WarehouseInputDetailID?: number;
    //WarehouseOutputDetailBarcode
    WarehouseOutputDetailID?: number;
    Page?: number;
    PageSize?: number;
    QuantityInventoryMES?: number;
    QuantityOutputMES?: number;
    PKG_OUTQTY?: number;
    PKG_QTYActual?: number;
    BARCD_LOC?: number;
    PKG_GRP?: number;
    UpdateDate01?: Date;
    UpdateDate02?: Date;
    UpdateDate03?: Date;
    UpdateUserID01?: number;
    UpdateUserID02?: number;
    UpdateUserID03?: number;
    UpdateUserCode01?: string;
    UpdateUserCode02?: string;
    UpdateUserCode03?: string;
    UpdateUserName01?: string;
    UpdateUserName02?: string;
    UpdateUserName03?: string;

    QuantityMES?: number;
    IsFinishGoods?: boolean;
    IsFA?: boolean;
    BOMDate?: Date;
    WarehouseInputDetailBarcodeID?: number;
    MaterialIDRoot?: number;
    MaterialIDRootName?: string;

    //ProductionOrder    
    QuantityGAP00ProductionOrderDetail?: number;
    DaySpan?: number;
    ProductionOrderDetailID?: number;
    ProductionOrderProductionPlanID?: number;
    QuantityPO?: number;
    ProductionOrderBOMID?: number;
    MaterialPartNumber?: string;
    QuantityPO00?: number;
    QuantityBOM00?: number;
    DatePO01?: Date;
    QuantityPO01?: number;
    DatePO02?: Date;
    QuantityPO02?: number;
    DatePO03?: Date;
    QuantityPO03?: number;
    DatePO04?: Date;
    QuantityPO04?: number;
    DatePO05?: Date;
    QuantityPO05?: number;
    DatePO06?: Date;
    QuantityPO06?: number;
    DatePO07?: Date;
    QuantityPO07?: number;
    DatePO08?: Date;
    QuantityPO08?: number;
    DatePO09?: Date;
    QuantityPO09?: number;
    DatePO10?: Date;
    QuantityPO10?: number;
    DatePO11?: Date;
    QuantityPO11?: number;
    DatePO12?: Date;
    QuantityPO12?: number;
    DatePO13?: Date;
    QuantityPO13?: number;
    DatePO14?: Date;
    QuantityPO14?: number;
    DatePO15?: Date;
    QuantityPO15?: number;
    DatePO16?: Date;
    QuantityPO16?: number;
    Active16?: boolean;
    DatePO17?: Date;
    QuantityPO17?: number;
    Active17?: boolean;
    DatePO18?: Date;
    QuantityPO18?: number;
    Active18?: boolean;
    DatePO19?: Date;
    QuantityPO19?: number;
    Active19?: boolean;
    DatePO20?: Date;
    QuantityPO20?: number;
    Active20?: boolean;
    DatePO21?: Date;
    QuantityPO21?: number;
    Active21?: boolean;
    DatePO22?: Date;
    QuantityPO22?: number;
    Active22?: boolean;
    DatePO23?: Date;
    QuantityPO23?: number;
    Active23?: boolean;
    DatePO24?: Date;
    QuantityPO24?: number;
    Active24?: boolean;
    DatePO25?: Date;
    QuantityPO25?: number;
    Active25?: boolean;
    DatePO26?: Date;
    QuantityPO26?: number;
    Active26?: boolean;
    DatePO27?: Date;
    QuantityPO27?: number;
    Active27?: boolean;
    DatePO28?: Date;
    QuantityPO28?: number;
    Active28?: boolean;
    DatePO29?: Date;
    QuantityPO29?: number;
    Active29?: boolean;
    DatePO30?: Date;
    QuantityPO30?: number;
    Active30?: boolean;
    DatePO31?: Date;
    QuantityPO31?: number;
    Active31?: boolean;
   

  



    //Report
    Date00?: Date;
    Name00?: string;
    Name01?: string;
    Code01?: string;
    Name02?: string;
    Code02?: string;
    Name03?: string;
    Code03?: string;
    Name04?: string;
    Code04?: string;
    Name05?: string;
    Code05?: string;
    Name06?: string;
    Code06?: string;
    Name07?: string;
    Code07?: string;
    Name08?: string;
    Code08?: string;
    Name09?: string;
    Code09?: string;
    Name10?: string;
    Code10?: string;
    Name11?: string;
    Code11?: string;
    Name12?: string;
    Code12?: string;
    Name13?: string;
    Code13?: string;
    Name14?: string;
    Code14?: string;
    Name15?: string;
    Code15?: string;
    Name16?: string;
    Code16?: string;
    Name17?: string;
    Code17?: string;
    Name18?: string;
    Code18?: string;
    Name19?: string;
    Code19?: string;
    Name20?: string;
    Code20?: string;
    Name21?: string;
    Code21?: string;
    Name22?: string;
    Code22?: string;
    Name23?: string;
    Code23?: string;
    Name24?: string;
    Code24?: string;
    Name25?: string;
    Code25?: string;
    Name26?: string;
    Code26?: string;
    Name27?: string;
    Code27?: string;
    Name28?: string;
    Code28?: string;
    Name29?: string;
    Code29?: string;
    Name30?: string;
    Code30?: string;
    Name31?: string;
    Code31?: string;


    Name32?: string;
    Code32?: string;
    Name33?: string;
    Code33?: string;
    Name34?: string;
    Code34?: string;
    Name35?: string;
    Code35?: string;
    Name36?: string;
    Code36?: string;
    Name37?: string;
    Code37?: string;
    Name38?: string;
    Code38?: string;
    Name39?: string;
    Code39?: string;
    Name40?: string;
    Code40?: string;
    Name41?: string;
    Code41?: string;
    Name42?: string;
    Code42?: string;
    Name43?: string;
    Code43?: string;
    Name44?: string;
    Code44?: string;
    Name45?: string;
    Code45?: string;
    Name46?: string;
    Code46?: string;
    Name47?: string;
    Code47?: string;
    Name48?: string;
    Code48?: string;
    Name49?: string;
    Code49?: string;
    Name50?: string;
    Code50?: string;
    Name51?: string;
    Code51?: string;
    Name52?: string;
    Code52?: string;
    Name53?: string;
    Code53?: string;
    Name54?: string;
    Code54?: string;
    Name55?: string;
    Code55?: string;
    Name56?: string;
    Code56?: string;
    Name57?: string;
    Code57?: string;
    Name58?: string;
    Code58?: string;
    Name59?: string;
    Code59?: string;
    Name60?: string;
    Code60?: string;
    Name61?: string;
    Code61?: string;
    Name62?: string;
    Code62?: string;
    Name63?: string;
    Code63?: string;
    Name64?: string;
    Code64?: string;
    Name65?: string;
    Code65?: string;
    Name66?: string;
    Code66?: string;
    Name67?: string;
    Code67?: string;
    Name68?: string;
    Code68?: string;
    Name69?: string;
    Code69?: string;
    Name70?: string;
    Code70?: string;


    //BOM
    BOMParentID?: number;
    BOMComponentID?: number;
    ParentID01?: number;
    ParentName01?: string;

    //BOMCompare
    BOMID01?: number;
    BOMID02?: number;
    BOMID03?: number;
    BOMID04?: number;
    BOMID05?: number;
    BOMID06?: number;
    BOMID07?: number;
    BOMID08?: number;
    BOMID09?: number;
    ECN01?: string;
    ECN02?: string;
    ECN03?: string;
    ECN04?: string;
    ECN05?: string;
    ECN06?: string;
    ECN07?: string;
    ECN08?: string;
    ECN09?: string;


    //BOMDetail
    TechInfoID?: number;

    //CategoryLocation
    IsTemporary?: boolean;
    Height?: number;
    Width?: number;
    Length?: number;
    Weight?: number;
    Count?: number;
    CategoryLayerID?: number;
    CategoryLayerName?: string;

    //ZaloToken     
    OAAccessToken?: string;
    OARefreshToken?: string;
    AppID?: string;
    SecretKey?: string;

    //ProductionOrderCuttingOrder
    ProductionOrderProductionPlanSemiID?: number;
    QuantityTotal?: number;
    CurrentLeads?: string;
    CTLeads?: string;
    CTLeadsPr?: string;
    Print?: string;
    Machine?: string;
    HookRack?: string;
    Wire?: string;
    T1Dir?: string;
    Term1?: string;
    Seal1?: string;
    CCHW1?: string;
    ICHW1?: string;
    T2Dir?: string;
    Term2?: string;
    Seal2?: string;
    CCHW2?: string;
    ICHW2?: string;
    SPST?: string;
    Level?: number;
    RawMaterialCount?: number;
    BOMCount?: number;


    BOMECN01?: string;
    BOMECNVersion01?: string;
    BOMDate01?: Date;
    BOMQuantity01?: number;

    LeadNo?: string;
    IsLeadNo?: boolean;
    IsSPST?: boolean;
    IsReleased?: boolean;
    QuantityInvoiceGAP?: number;
    HTMLContent?: string;

    //trackmtim
    RACKDTM?: number;
    QTY?: number;
    QuantityGAP?: number;
    TRACK_IDX?: number;
    POCode?: string;
    ECN?: string;
    FinishGoodsCode?: string;

    //Project
    Hour?: number;
    HourBegin?: number;
    HourEnd?: number;
    DateBeginActual?: Date;
    DateEndActual?: Date;
    HourActual?: number;
    ModuleID?: number;
    ModuleName?: string;
    CategorySystemID?: number;
    CategorySystemName?: string;
    CategoryTypeID?: number;
    CategoryTypeName?: string;
    CategoryStatusID?: number;
    CategoryStatusName?: string;
    CategoryLevelID?: number;
    CategoryLevelName?: string;
    Requirement?: string;
    Development?: string;
    Testing?: string;
    Training?: string;
    Handover?: string;

    //WarehouseOutputDetailBarcode
    WarehouseInputID?: number;
    WarehouseInputName?: string;

    //CategoryConfig
    NumberView?: number;
    NumberTimer?: number;
    Font01?: string;
    FontSize01?: number;
    Color01?: string;
    Font02?: string;
    FontSize02?: number;
    Color02?: string;

    //BOMDetail
    QuantitySumActual?: number;
    QuantitySumCompare?: number;
    PercentSum?: number;

    //InvoiceInputHistory
    DateATA?: Date;
    DateFT?: Date;
    DateReal?: Date;

    //CategoryMenu
    IsBlank?: boolean;

    //HRMChamCongNhatKy
    CategoryDepartmentIDBegin?: number;
    CategoryDepartmentNameBegin?: string;
    CategoryDepartmentIDEnd?: number;
    CategoryDepartmentNameEnd?: string;
    LongitudeBegin?: string;
    LatitudeBegin?: string;
    LongitudeEnd?: string;
    LatitudeEnd?: string;
    CategoryHRMSuatAnID?: number;
    CategoryHRMSuatAnName?: string;
    FileNameBegin?: string;
    FileNameEnd?: string;
    MembershipFileName?: string;

    IsSyncBegin?: boolean;
    IsCompleteBegin?: boolean;
    IsSyncEnd?: boolean;
    IsCompleteEnd?: boolean;
    NoteBegin?: string;
    NoteEnd?: string;

    //MembershipHopDong   
    CategoryHRMTaiLieuID?: number;
    CategoryHRMTaiLieuName?: string;
    Salary?: number;
    SalaryTotal?: number;
    SalaryDay?: number;
    SalaryHour?: number;

    //HRMNhanSuKeHoachCaLamViecDetail
    CategoryChuyenLapRapID?: number;
    CategoryChuyenLapRapName?: string;
    CategoryProcessID?: number;
    CategoryProcessName?: string;
    CategoryHRMCaLamViecID?: number;
    CategoryHRMCaLamViecName?: string;
    CategoryMachineID?: number;
    CategoryMachineName?: string;
    CategorySUBID?: number;
    CategorySUBName?: string;
    HRMCauHoiID?: number;
    HRMCauHoiDapAnID?: number;

    //MembershipApplication
    ApplicationID?: number;
    ApplicationName?: string;
    ProductName?: string;

    IsAll?: boolean;    
    WorkOrder?: string;
}


