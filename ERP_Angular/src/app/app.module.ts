import { NgModule } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';
import { AppRoutingModule } from './app-routing.module';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { CKEditorModule } from 'ngx-ckeditor';
import { ChartsModule } from 'ng2-charts';
import { CookieService } from 'ngx-cookie-service';
import { MAT_DATE_LOCALE } from '@angular/material/core';
import { MaterialModule } from './material/material.module';
import { GoogleMapsModule } from '@angular/google-maps';
import { NgSelectModule } from '@ng-select/ng-select';
import { NotificationService } from './shared/Notification.service';
import { MatMenuModule } from '@angular/material/menu';
import { AppComponent } from './app.component';
import { LoadingComponent } from './loading/loading.component';
import { HomepageComponent } from './homepage/homepage.component';

import { CategoryDepartmentComponent } from './Category/category-department/category-department.component';
import { CategoryLocationComponent } from './Category/category-location/category-location.component';
import { CategoryUnitComponent } from './Category/category-unit/category-unit.component';
import { LoginComponent } from './login/login.component';

import { MembershipComponent } from './Membership/membership/membership.component';
import { MembershipDetailComponent } from './Membership/membership-detail/membership-detail.component';
import { MembershipModalComponent } from './Membership/membership-modal/membership-modal.component';

import { MaterialComponent } from './PC/material/material.component';

import { CategoryMaterialComponent } from './Category/category-material/category-material.component';

import { FactoryComponent } from './PC/factory/factory.component';
import { CategoryInvoiceComponent } from './Category/category-invoice/category-invoice.component';

import { MaterialModalComponent } from './PC/material-modal/material-modal.component';
import { WarehouseInputComponent } from './Warehouse/warehouse-input/warehouse-input.component';
import { WarehouseInputModalComponent } from './Warehouse/warehouse-input-modal/warehouse-input-modal.component';
import { WarehouseOutputComponent } from './Warehouse/warehouse-output/warehouse-output.component';
import { WarehouseOutputModalComponent } from './Warehouse/warehouse-output-modal/warehouse-output-modal.component';
import { WarehouseModalComponent } from './Warehouse/warehouse-modal/warehouse-modal.component';
import { WarehouseStockByValueTotalPriceModalComponent } from './Warehouse/warehouse-stock-by-value-total-price-modal/warehouse-stock-by-value-total-price-modal.component';
import { WarehouseStockByValueStockModalComponent } from './Warehouse/warehouse-stock-by-value-stock-modal/warehouse-stock-by-value-stock-modal.component';
import { InvoiceInputComponent } from './Invoice/invoice-input/invoice-input.component';
import { InvoiceInputModalComponent } from './Invoice/invoice-input-modal/invoice-input-modal.component';
import { InvoiceOutputModalComponent } from './Invoice/invoice-output-modal/invoice-output-modal.component';
import { InvoiceOutputComponent } from './Invoice/invoice-output/invoice-output.component';
import { InvoiceInputFileModalComponent } from './Invoice/invoice-input-file-modal/invoice-input-file-modal.component';
import { WarehouseRequestComponent } from './Warehouse/warehouse-request/warehouse-request.component';
import { WarehouseRequestModalComponent } from './Warehouse/warehouse-request-modal/warehouse-request-modal.component';
import { InvoiceOutputInfoComponent } from './Invoice/invoice-output-info/invoice-output-info.component';
import { InvoiceInputInfoComponent } from './Invoice/invoice-input-info/invoice-input-info.component';
import { WarehouseOutputInfoComponent } from './Warehouse/warehouse-output-info/warehouse-output-info.component';
import { WarehouseInputInfoComponent } from './Warehouse/warehouse-input-info/warehouse-input-info.component';
import { WarehouseRequestInfoComponent } from './Warehouse/warehouse-request-info/warehouse-request-info.component';
import { WarehouseInventoryComponent } from './Warehouse/warehouse-inventory/warehouse-inventory.component';
import { CategoryCompanyComponent } from './Category/category-company/category-company.component';
import { CompanyComponent } from './PC/company/company.component';
import { CategoryPositionComponent } from './Category/category-position/category-position.component';
import { WarehouseInputDetailComponent } from './Warehouse/warehouse-input-detail/warehouse-input-detail.component';
import { WarehouseOutputDetailComponent } from './Warehouse/warehouse-output-detail/warehouse-output-detail.component';
import { WarehouseOutputDetailFindComponent } from './Warehouse/warehouse-output-detail-find/warehouse-output-detail-find.component';
import { WarehouseOutputDetailBarcodeFindComponent } from './Warehouse/warehouse-output-detail-barcode-find/warehouse-output-detail-barcode-find.component';
import { WarehouseOutputDetailScanComponent } from './Warehouse/warehouse-output-detail-scan/warehouse-output-detail-scan.component';
import { WarehouseInputDetailScanComponent } from './Warehouse/warehouse-input-detail-scan/warehouse-input-detail-scan.component';
import { CategoryDeliveryComponent } from './Category/category-delivery/category-delivery.component';
import { CategoryFamilyComponent } from './Category/category-family/category-family.component';
import { CategoryVehicleComponent } from './Category/category-vehicle/category-vehicle.component';

import { WarehouseInputDetailBarcodeComponent } from './Warehouse/warehouse-input-detail-barcode/warehouse-input-detail-barcode.component';
import { WarehouseOutputDetailBarcodeComponent } from './Warehouse/warehouse-output-detail-barcode/warehouse-output-detail-barcode.component';
import { WarehouseOutputDetailBarcodeModalComponent } from './Warehouse/warehouse-output-detail-barcode-modal/warehouse-output-detail-barcode-modal.component';
import { WarehouseInputDetailBarcodeModalComponent } from './Warehouse/warehouse-input-detail-barcode-modal/warehouse-input-detail-barcode-modal.component';
import { WarehouseOutputDetailBarcodeHistoryModalComponent } from './Warehouse/warehouse-output-detail-barcode-history-modal/warehouse-output-detail-barcode-history-modal.component';
import { CategoryMenuComponent } from './Category/category-menu/category-menu.component';

import { WarehouseRequestByPOComponent } from './Warehouse/warehouse-request-by-po/warehouse-request-by-po.component';
import { WarehouseInputByPOComponent } from './Warehouse/warehouse-input-by-po/warehouse-input-by-po.component';
import { WarehouseOutputByPOComponent } from './Warehouse/warehouse-output-by-po/warehouse-output-by-po.component';
import { BOMComponent } from './PC/bom/bom.component';
import { BOMInfoComponent } from './PC/bominfo/bominfo.component';
import { BOMDetailComponent } from './PC/bomdetail/bomdetail.component';
import { CategoryLocationModalComponent } from './Category/category-location-modal/category-location-modal.component';
import { CategoryLayerComponent } from './Category/category-layer/category-layer.component';
import { CategoryRackComponent } from './Category/category-rack/category-rack.component';
import { LocationRuleComponent } from './Warehouse/location-rule/location-rule.component';
import { LocationDiagramComponent } from './Warehouse/location-diagram/location-diagram.component';
import { WarehouseInputDetailBarcodeDiagramComponent } from './Warehouse/warehouse-input-detail-barcode-diagram/warehouse-input-detail-barcode-diagram.component';
import { WarehouseInputDetailBarcodeScanComponent } from './Warehouse/warehouse-input-detail-barcode-scan/warehouse-input-detail-barcode-scan.component';
import { WarehouseInputDetailBarcodeImportComponent } from './Warehouse/warehouse-input-detail-barcode-import/warehouse-input-detail-barcode-import.component';
import { MembershipInfoComponent } from './Membership/membership-info/membership-info.component';
import { Warehouse001Component } from './Dashboard/warehouse001/warehouse001.component';
import { InvoiceInputInventoryComponent } from './Invoice/invoice-input-inventory/invoice-input-inventory.component';
import { WarehouseOutputDetailScanCancelComponent } from './Warehouse/warehouse-output-detail-scan-cancel/warehouse-output-detail-scan-cancel.component';
import { WarehouseInventoryCompanyComponent } from './Warehouse/warehouse-inventory-company/warehouse-inventory-company.component';
import { BOMCompareComponent } from './PC/bomcompare/bomcompare.component';
import { WarehouseStockComponent } from './Warehouse/warehouse-stock/warehouse-stock.component';
import { WarehouseStockByMaterialComponent } from './Warehouse/warehouse-stock-by-material/warehouse-stock-by-material.component';
import { WarehouseStockByValueComponent } from './Warehouse/warehouse-stock-by-value/warehouse-stock-by-value.component';
import { WarehouseInvoiceQuantityVarianceComponent } from './Warehouse/warehouse-invoice-quantity-variance/warehouse-invoice-quantity-variance.component';
import { WarehouseStockByTimeComponent } from './Warehouse/warehouse-stock-by-time/warehouse-stock-by-time.component';
import { WarehouseStockByQuantityComponent } from './Warehouse/warehouse-stock-by-quantity/warehouse-stock-by-quantity.component';
import { WarehouseStockByTimeDetailModalComponent } from './Warehouse/warehouse-stock-by-time-detail-modal/warehouse-stock-by-time-detail-modal.component';
import { WarehouseStockByQuantityDetailModalComponent } from './Warehouse/warehouse-stock-by-quantity-detail-modal/warehouse-stock-by-quantity-detail-modal.component';
import { InvoiceInputAdminComponent } from './Invoice/invoice-input-admin/invoice-input-admin.component';
import { WarehouseInputAdminComponent } from './Warehouse/warehouse-input-admin/warehouse-input-admin.component';
import { WarehouseOutputAdminComponent } from './Warehouse/warehouse-output-admin/warehouse-output-admin.component';
import { WarehouseRequestAdminComponent } from './Warehouse/warehouse-request-admin/warehouse-request-admin.component';
import { MembershipHistoryURLComponent } from './Membership/membership-history-url/membership-history-url.component';
import { ZaloTokenComponent } from './Membership/zalo-token/zalo-token.component';
import { WarehouseInputDetailBarcodeMobileComponent } from './Warehouse/warehouse-input-detail-barcode-mobile/warehouse-input-detail-barcode-mobile.component';
import { WarehouseOutputReturnComponent } from './Warehouse/warehouse-output-return/warehouse-output-return.component';
import { BOMCompare02Component } from './PC/bomcompare02/bomcompare02.component';
import { BOMCompare01Component } from './PC/bomcompare01/bomcompare01.component';
import { WarehouseCheckComponent } from './Warehouse/warehouse-check/warehouse-check.component';
import { FinishGoodsCheckComponent } from './Warehouse/finish-goods-check/finish-goods-check.component';
import { WarehouseRequestByCategoryDepartmentComponent } from './Warehouse/warehouse-request-by-category-department/warehouse-request-by-category-department.component';
import { WarehouseRequestByCategoryDepartmentInfoComponent } from './Warehouse/warehouse-request-by-category-department-info/warehouse-request-by-category-department-info.component';
import { WarehouseInputDetailBarcodeCompareComponent } from './Warehouse/warehouse-input-detail-barcode-compare/warehouse-input-detail-barcode-compare.component';
import { WarehouseInputInfoAdminComponent } from './Warehouse/warehouse-input-info-admin/warehouse-input-info-admin.component';
import { WarehouseInputDetailBarcodeComparePartNoComponent } from './Warehouse/warehouse-input-detail-barcode-compare-part-no/warehouse-input-detail-barcode-compare-part-no.component';
import { FinishGoodsCheckDJMComponent } from './Warehouse/finish-goods-check-djm/finish-goods-check-djm.component';
import { WarehouseCheckDJMComponent } from './Warehouse/warehouse-check-djm/warehouse-check-djm.component';
import { CutCheckDJMComponent } from './Warehouse/cut-check-djm/cut-check-djm.component';
import { MaterialUnitCovertComponent } from './PC/material-unit-covert/material-unit-covert.component';
import { InvoiceInputInfoAdminComponent } from './Invoice/invoice-input-info-admin/invoice-input-info-admin.component';
import { WarehouseInputDetailBarcodeMaterialModalComponent } from './Warehouse/warehouse-input-detail-barcode-material-modal/warehouse-input-detail-barcode-material-modal.component';
import { WarehouseOutputInfoAdminComponent } from './Warehouse/warehouse-output-info-admin/warehouse-output-info-admin.component';
import { CategoryToleranceComponent } from './Category/category-tolerance/category-tolerance.component';
import { CategoryTermComponent } from './Category/category-term/category-term.component';
import { InventoryComponent } from './Inventory/inventory/inventory.component';
import { InventoryScanComponent } from './Inventory/inventory-scan/inventory-scan.component';
import { InventoryInfoComponent } from './Inventory/inventory-info/inventory-info.component';
import { WarehouseStockByInvoiceComponent } from './Warehouse/warehouse-stock-by-invoice/warehouse-stock-by-invoice.component';
import { CategoryParentheseComponent } from './Category/category-parenthese/category-parenthese.component';
import { InventoryScanMobileComponent } from './Inventory/inventory-scan-mobile/inventory-scan-mobile.component';
import { WarehouseStockLongTermComponent } from './Warehouse/warehouse-stock-long-term/warehouse-stock-long-term.component';
import { InventoryScanDesktopComponent } from './Inventory/inventory-scan-desktop/inventory-scan-desktop.component';
import { WarehouseInputInfoStockComponent } from './Warehouse/warehouse-input-info-stock/warehouse-input-info-stock.component';
import { WarehouseInventoryInvoiceComponent } from './Warehouse/warehouse-inventory-invoice/warehouse-inventory-invoice.component';
import { WarehouseInventoryValueComponent } from './Warehouse/warehouse-inventory-value/warehouse-inventory-value.component';
import { WarehouseOutputProductionComponent } from './Warehouse/warehouse-output-production/warehouse-output-production.component';
import { WarehouseInputProductionComponent } from './Warehouse/warehouse-input-production/warehouse-input-production.component';
import { WarehouseInputDetailQuantityGAPComponent } from './Warehouse/warehouse-input-detail-quantity-gap/warehouse-input-detail-quantity-gap.component';
import { WarehouseOutputDetailBarcodeFIFOComponent } from './Warehouse/warehouse-output-detail-barcode-fifo/warehouse-output-detail-barcode-fifo.component';
import { CategoryLevelComponent } from './Category/category-level/category-level.component';
import { CategoryStatusComponent } from './Category/category-status/category-status.component';
import { CategorySystemComponent } from './Category/category-system/category-system.component';
import { CategoryTypeComponent } from './Category/category-type/category-type.component';
import { CategoryConfigComponent } from './Category/category-config/category-config.component';
import { WarehouseOutputDetailBarcodeMaterialModalComponent } from './Warehouse/warehouse-output-detail-barcode-material-modal/warehouse-output-detail-barcode-material-modal.component';
import { ZaloComponent } from './Membership/zalo/zalo.component';
import { CategorySealKitComponent } from './Category/category-seal-kit/category-seal-kit.component';
import { InvoiceInputHistoryComponent } from './Invoice/invoice-input-history/invoice-input-history.component';
import { TraceabilityHistoryComponent } from './Traceability/traceability-history/traceability-history.component';
import { TraceabilityComponent } from './Traceability/traceability/traceability.component';
import { TraceabilityDetailComponent } from './Traceability/traceability-detail/traceability-detail.component';
import { CategoryHRMChucDanhComponent } from './Category/category-hrmchuc-danh/category-hrmchuc-danh.component';
import { CategoryHRMChuyenNganhComponent } from './Category/category-hrmchuyen-nganh/category-hrmchuyen-nganh.component';
import { CategoryHRMDanTocComponent } from './Category/category-hrmdan-toc/category-hrmdan-toc.component';
import { CategoryHRMGioiTinhComponent } from './Category/category-hrmgioi-tinh/category-hrmgioi-tinh.component';
import { CategoryHRMHonNhanComponent } from './Category/category-hrmhon-nhan/category-hrmhon-nhan.component';
import { CategoryHRMKhoiComponent } from './Category/category-hrmkhoi/category-hrmkhoi.component';
import { CategoryHRMQuanHuyenComponent } from './Category/category-hrmquan-huyen/category-hrmquan-huyen.component';
import { CategoryHRMQuocGiaComponent } from './Category/category-hrmquoc-gia/category-hrmquoc-gia.component';
import { CategoryHRMTinhThanhComponent } from './Category/category-hrmtinh-thanh/category-hrmtinh-thanh.component';
import { CategoryHRMTinhTrangLamViecComponent } from './Category/category-hrmtinh-trang-lam-viec/category-hrmtinh-trang-lam-viec.component';
import { CategoryHRMTrinhDoComponent } from './Category/category-hrmtrinh-do/category-hrmtrinh-do.component';
import { CategoryHRMXaPhuongComponent } from './Category/category-hrmxa-phuong/category-hrmxa-phuong.component';
import { CategoryHRMPhongBanComponent } from './Category/category-hrmphong-ban/category-hrmphong-ban.component';
import { CategoryHRMTaiLieuComponent } from './Category/category-hrmtai-lieu/category-hrmtai-lieu.component';
import { LogisticsTemComponent } from './Logistics/logistics-tem/logistics-tem.component';
import { CategoryHRMSuatAnComponent } from './Category/category-hrmsuat-an/category-hrmsuat-an.component';
import { BOMViewComponent } from './PC/bomview/bomview.component';
import { BOMViewInfoComponent } from './PC/bomview-info/bomview-info.component';
import { BOMConvertToMaterialComponent } from './PC/bomconvert-to-material/bomconvert-to-material.component';
import { BOMCuttingListConvertCompareComponent } from './BOMCuttingListConvert/bom-cutting-list-convert-compare/bom-cutting-list-convert-compare.component';
import { BOMCuttingListConvertComponent } from './BOMCuttingListConvert/bom-cutting-list-convert/bom-cutting-list-convert.component';
import { BOMCuttingListConvertConvertComponent } from './BOMCuttingListConvert/bom-cutting-list-convert-convert/bom-cutting-list-convert-convert.component';
import { BOMCuttingListConvertFileComponent } from './BOMCuttingListConvert/bom-cutting-list-convert-file/bom-cutting-list-convert-file.component';
import { BOMCuttingListConvertCarModelComponent } from './BOMCuttingListConvert/bom-cutting-list-convert-car-model/bom-cutting-list-convert-car-model.component';
import { BOMCuttingListConvertWireLengthChangeComponent } from './BOMCuttingListConvert/bom-cutting-list-convert-wire-length-change/bom-cutting-list-convert-wire-length-change.component';
import { BOMCuttingListConvertDirectionComponent } from './BOMCuttingListConvert/bom-cutting-list-convert-direction/bom-cutting-list-convert-direction.component';
import { BOMCuttingListConvertJointTerminalComponent } from './BOMCuttingListConvert/bom-cutting-list-convert-joint-terminal/bom-cutting-list-convert-joint-terminal.component';
import { BOMCuttingListConvertSuggestionModalComponent } from './BOMCuttingListConvert/bom-cutting-list-convert-suggestion-modal/bom-cutting-list-convert-suggestion-modal.component';
import { BOMCuttingListConvertAlternativeSolutionModalComponent } from './BOMCuttingListConvert/bom-cutting-list-convert-alternative-solution-modal/bom-cutting-list-convert-alternative-solution-modal.component';
import { BOMCuttingListConvertCompareSuffixModalComponent } from './BOMCuttingListConvert/bom-cutting-list-convert-compare-suffix-modal/bom-cutting-list-convert-compare-suffix-modal.component';
import { BOMCuttingListConvertDataSourceComponent } from './BOMCuttingListConvert/bom-cutting-list-convert-data-source/bom-cutting-list-convert-data-source.component';
import { CategoryProcessComponent } from './Category/category-process/category-process.component';
import { CategoryHRMKyNangComponent } from './Category/category-hrmky-nang/category-hrmky-nang.component';
import { CategoryMachineComponent } from './Category/category-machine/category-machine.component';
import { CategoryProcedureComponent } from './Category/category-procedure/category-procedure.component';
import { MachineComponent } from './Manufacture/machine/machine.component';
import { ProcessComponent } from './Manufacture/process/process.component';
import { MachineInfoComponent } from './Manufacture/machine-info/machine-info.component';
import { PerformanceComponent } from './Manufacture/performance/performance.component';
import { CategoryHRMCaLamViecComponent } from './Category/category-hrmca-lam-viec/category-hrmca-lam-viec.component';
import { HRMNhanSuKeHoachCaLamViecDetailModalComponent } from './Manufacture/hrmnhan-su-ke-hoach-ca-lam-viec-detail-modal/hrmnhan-su-ke-hoach-ca-lam-viec-detail-modal.component';
import { BOMTermComponent } from './PC/bomterm/bomterm.component';
import { CategoryDepartmentModalComponent } from './Category/category-department-modal/category-department-modal.component';
import { CategoryProcessModalComponent } from './Category/category-process-modal/category-process-modal.component';
import { CategorySUBModalComponent } from './Category/category-submodal/category-submodal.component';
import { CategoryChuyenLapRapModalComponent } from './Category/category-chuyen-lap-rap-modal/category-chuyen-lap-rap-modal.component';
import { PerformanceListTagComponent } from './Manufacture/performance-list-tag/performance-list-tag.component';
import { ApplicationComponent } from './Category/application/application.component';
import { WarehouseOutputFIFOComponent } from './Warehouse/warehouse-output-fifo/warehouse-output-fifo.component';
import { BOMDetailCompareComponent } from './PC/bomdetail-compare/bomdetail-compare.component';
import { BOMTaktTimeComponent } from './Manufacture/bomtakt-time/bomtakt-time.component';
import { BOMTaktTimeHistoryComponent } from './Manufacture/bomtakt-time-history/bomtakt-time-history.component';
import { BOMTaktTimeModalComponent } from './Manufacture/bomtakt-time-modal/bomtakt-time-modal.component';
import { MaterialConvertQuantityComponent } from './PC/material-convert-quantity/material-convert-quantity.component';
import { CategoryDepartmentViewComponent } from './Category/category-department-view/category-department-view.component';
import { MembershipMenuGroupComponent } from './Membership/membership-menu-group/membership-menu-group.component';
import { MembershipMenuGroupModalComponent } from './Membership/membership-menu-group-modal/membership-menu-group-modal.component';
import { IQCComponent } from './Warehouse/iqc/iqc.component';
import { WIPHistoryComponent } from './Warehouse/wiphistory/wiphistory.component';
import { BOMConvertToMaterialHistoryComponent } from './PC/bomconvert-to-material-history/bomconvert-to-material-history.component';
import { WarehouseOutputDetailScan2027Component } from './Warehouse/warehouse-output-detail-scan2027/warehouse-output-detail-scan2027.component';
import { WarehouseOutputDetailScan2026Component } from './Warehouse/warehouse-output-detail-scan2026/warehouse-output-detail-scan2026.component';
import { WarehouseOutputInfo2026Component } from './Warehouse/warehouse-output-info2026/warehouse-output-info2026.component';

@NgModule({
  declarations: [
    AppComponent,
    BOMCuttingListConvertCompareComponent,
    BOMCuttingListConvertConvertComponent,
    BOMCuttingListConvertFileComponent,
    BOMCuttingListConvertWireLengthChangeComponent,
    BOMCuttingListConvertCarModelComponent,
    BOMCuttingListConvertWireLengthChangeComponent,
    BOMCuttingListConvertDirectionComponent,
    BOMCuttingListConvertJointTerminalComponent,
    BOMCuttingListConvertDataSourceComponent,
    LoadingComponent,
    HomepageComponent,
    CategoryDepartmentComponent,
    CategoryLocationComponent,
    CategoryUnitComponent,
    LoginComponent,
    MembershipComponent,
    MembershipDetailComponent,
    MembershipModalComponent,

    MaterialComponent,
    CategoryMaterialComponent,
    FactoryComponent,
    CategoryInvoiceComponent,
    MaterialModalComponent,
    WarehouseInputComponent,
    WarehouseInputModalComponent,
    WarehouseOutputComponent,
    WarehouseOutputModalComponent,
    WarehouseModalComponent,
    WarehouseStockByValueTotalPriceModalComponent,
    WarehouseStockByValueStockModalComponent,
    InvoiceInputComponent,
    InvoiceInputModalComponent,
    InvoiceOutputModalComponent,
    InvoiceOutputComponent,
    InvoiceInputFileModalComponent,
    WarehouseRequestComponent,
    WarehouseRequestModalComponent,
    InvoiceOutputInfoComponent,
    InvoiceInputInfoComponent,
    WarehouseOutputInfoComponent,
    WarehouseInputInfoComponent,
    WarehouseRequestInfoComponent,
    WarehouseInventoryComponent,
    CategoryCompanyComponent,
    CompanyComponent,
    CategoryPositionComponent,
    WarehouseInputDetailComponent,
    WarehouseOutputDetailComponent,
    WarehouseOutputDetailFindComponent,
    WarehouseOutputDetailScanComponent,
    WarehouseInputDetailScanComponent,
    CategoryDeliveryComponent,
    CategoryFamilyComponent,
    CategoryVehicleComponent,

    WarehouseInputDetailBarcodeComponent,
    WarehouseOutputDetailBarcodeComponent,
    WarehouseOutputDetailBarcodeModalComponent,
    WarehouseInputDetailBarcodeModalComponent,
    WarehouseOutputDetailBarcodeHistoryModalComponent,
    CategoryMenuComponent,
    WarehouseRequestByPOComponent,
    WarehouseInputByPOComponent,
    WarehouseOutputByPOComponent,    
    BOMComponent,
    BOMInfoComponent,
    BOMDetailComponent,
    WarehouseOutputDetailBarcodeFindComponent,
    CategoryLocationModalComponent,
    CategoryLayerComponent,
    CategoryRackComponent,
    LocationRuleComponent,
    LocationDiagramComponent,
    WarehouseInputDetailBarcodeDiagramComponent,
    WarehouseInputDetailBarcodeScanComponent,
    WarehouseInputDetailBarcodeImportComponent,
    MembershipInfoComponent,
    Warehouse001Component,
    InvoiceInputInventoryComponent,
    WarehouseOutputDetailScanCancelComponent,    
    WarehouseInventoryCompanyComponent,
    BOMCompareComponent,
    WarehouseStockComponent,
    WarehouseStockByMaterialComponent,
    WarehouseStockByValueComponent,
    WarehouseInvoiceQuantityVarianceComponent,
    WarehouseStockByTimeComponent,
    WarehouseStockByQuantityComponent,
    WarehouseStockByTimeDetailModalComponent,
    WarehouseStockByQuantityDetailModalComponent,
    InvoiceInputAdminComponent,
    WarehouseInputAdminComponent,
    WarehouseOutputAdminComponent,
    WarehouseRequestAdminComponent,    
    MembershipHistoryURLComponent,
    ZaloTokenComponent,
    WarehouseInputDetailBarcodeMobileComponent,
    WarehouseOutputReturnComponent,
    BOMCompare02Component,
    BOMCompare01Component,
    WarehouseCheckComponent,
    FinishGoodsCheckComponent,
    WarehouseRequestByCategoryDepartmentComponent,
    WarehouseRequestByCategoryDepartmentInfoComponent,
    WarehouseInputDetailBarcodeCompareComponent,
    WarehouseInputInfoAdminComponent,
    WarehouseInputDetailBarcodeComparePartNoComponent,
    FinishGoodsCheckDJMComponent,
    WarehouseCheckDJMComponent,
    CutCheckDJMComponent,
    MaterialUnitCovertComponent,
    InvoiceInputInfoAdminComponent,
    WarehouseInputDetailBarcodeMaterialModalComponent,    
    WarehouseOutputInfoAdminComponent,
    CategoryToleranceComponent,
    CategoryTermComponent,
    InventoryComponent,
    InventoryScanComponent,
    InventoryInfoComponent,
    WarehouseStockByInvoiceComponent,
    CategoryParentheseComponent,
    InventoryScanMobileComponent,
    WarehouseStockLongTermComponent,
    InventoryScanDesktopComponent,
    WarehouseInputInfoStockComponent,
    WarehouseInventoryInvoiceComponent,    
    WarehouseInventoryValueComponent,    
    WarehouseOutputProductionComponent,
    WarehouseInputProductionComponent,
    WarehouseInputDetailQuantityGAPComponent,
    WarehouseOutputDetailBarcodeFIFOComponent,    
    CategoryLevelComponent,
    CategoryStatusComponent,
    CategorySystemComponent,
    CategoryTypeComponent,    
    CategoryConfigComponent,
    WarehouseOutputDetailBarcodeMaterialModalComponent,
    ZaloComponent,
    CategorySealKitComponent,    
    InvoiceInputHistoryComponent,    
    TraceabilityHistoryComponent,
    TraceabilityComponent,
    TraceabilityDetailComponent,    
    CategoryHRMChucDanhComponent,
    CategoryHRMChuyenNganhComponent,
    CategoryHRMDanTocComponent,
    CategoryHRMGioiTinhComponent,
    CategoryHRMHonNhanComponent,
    CategoryHRMKhoiComponent,
    CategoryHRMQuanHuyenComponent,
    CategoryHRMQuocGiaComponent,
    CategoryHRMTinhThanhComponent,
    CategoryHRMTinhTrangLamViecComponent,
    CategoryHRMTrinhDoComponent,
    CategoryHRMXaPhuongComponent,
    CategoryHRMPhongBanComponent,
    CategoryHRMTaiLieuComponent,    
    LogisticsTemComponent,
    CategoryHRMSuatAnComponent,    
    BOMViewComponent,
    BOMViewInfoComponent,
    BOMConvertToMaterialComponent,
    BOMCuttingListConvertComponent,
    CategoryProcessComponent,
    CategoryHRMKyNangComponent,
    CategoryMachineComponent,
    CategoryProcedureComponent,
    MachineComponent,
    ProcessComponent,
    MachineInfoComponent,
    PerformanceComponent,
    CategoryHRMCaLamViecComponent,
    HRMNhanSuKeHoachCaLamViecDetailModalComponent,
    BOMTermComponent,
    CategoryDepartmentModalComponent,
    CategoryProcessModalComponent,
    CategorySUBModalComponent,
    CategoryChuyenLapRapModalComponent,
    PerformanceListTagComponent,
    ApplicationComponent,
    WarehouseOutputFIFOComponent,
    BOMDetailCompareComponent,
    BOMTaktTimeComponent,
    BOMTaktTimeHistoryComponent,
    BOMTaktTimeModalComponent,        
    MaterialConvertQuantityComponent,
    CategoryDepartmentViewComponent,
    MembershipMenuGroupComponent,
    MembershipMenuGroupModalComponent,
    BOMCuttingListConvertSuggestionModalComponent,
    BOMCuttingListConvertAlternativeSolutionModalComponent,
    BOMCuttingListConvertCompareSuffixModalComponent,
    IQCComponent,
    WIPHistoryComponent,
    BOMConvertToMaterialHistoryComponent,
    WarehouseOutputDetailScan2027Component,
    WarehouseOutputDetailScan2026Component,
    WarehouseOutputInfo2026Component,
  ],
  imports: [
    BrowserModule.withServerTransition({ appId: 'serverApp' }),
    FormsModule,
    ReactiveFormsModule,
    HttpClientModule,
    AppRoutingModule,
    BrowserAnimationsModule,
    MaterialModule,
    GoogleMapsModule,
    ChartsModule,
    CKEditorModule,
    NgSelectModule,
    MatMenuModule,
  ],
  providers: [CookieService, NotificationService, { provide: MAT_DATE_LOCALE, useValue: 'en-GB' }],
  bootstrap: [AppComponent],
})
export class AppModule {}
