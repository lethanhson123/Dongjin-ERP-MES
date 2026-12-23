import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { HomepageComponent } from './homepage/homepage.component';
import { CategoryDepartmentComponent } from './Category/category-department/category-department.component';
import { CategoryLocationComponent } from './Category/category-location/category-location.component';
import { CategoryUnitComponent } from './Category/category-unit/category-unit.component';
import { LoginComponent } from './login/login.component';
import { MembershipComponent } from './Membership/membership/membership.component';
import { MembershipMenuGroupComponent } from './Membership/membership-menu-group/membership-menu-group.component';

import { MaterialComponent } from './PC/material/material.component';
import { FactoryComponent } from './PC/factory/factory.component';
import { CategoryMaterialComponent } from './Category/category-material/category-material.component';
import { CategoryInvoiceComponent } from './Category/category-invoice/category-invoice.component';
import { WarehouseOutputComponent } from './Warehouse/warehouse-output/warehouse-output.component';
import { WarehouseInputComponent } from './Warehouse/warehouse-input/warehouse-input.component';
import { InvoiceInputComponent } from './Invoice/invoice-input/invoice-input.component';
import { InvoiceOutputComponent } from './Invoice/invoice-output/invoice-output.component';
import { WarehouseRequestComponent } from './Warehouse/warehouse-request/warehouse-request.component';
import { InvoiceInputInfoComponent } from './Invoice/invoice-input-info/invoice-input-info.component';
import { InvoiceOutputInfoComponent } from './Invoice/invoice-output-info/invoice-output-info.component';
import { WarehouseInputInfoComponent } from './Warehouse/warehouse-input-info/warehouse-input-info.component';
import { WarehouseOutputInfoComponent } from './Warehouse/warehouse-output-info/warehouse-output-info.component';
import { WarehouseRequestInfoComponent } from './Warehouse/warehouse-request-info/warehouse-request-info.component';
import { WarehouseInventoryComponent } from './Warehouse/warehouse-inventory/warehouse-inventory.component';
import { CategoryCompanyComponent } from './Category/category-company/category-company.component';
import { CompanyComponent } from './PC/company/company.component';
import { CategoryPositionComponent } from './Category/category-position/category-position.component';
import { WarehouseOutputDetailComponent } from './Warehouse/warehouse-output-detail/warehouse-output-detail.component';
import { WarehouseInputDetailComponent } from './Warehouse/warehouse-input-detail/warehouse-input-detail.component';
import { WarehouseOutputDetailFindComponent } from './Warehouse/warehouse-output-detail-find/warehouse-output-detail-find.component';
import { WarehouseOutputDetailScanComponent } from './Warehouse/warehouse-output-detail-scan/warehouse-output-detail-scan.component';
import { WarehouseInputDetailScanComponent } from './Warehouse/warehouse-input-detail-scan/warehouse-input-detail-scan.component';
import { CategoryDeliveryComponent } from './Category/category-delivery/category-delivery.component';
import { CategoryFamilyComponent } from './Category/category-family/category-family.component';
import { CategoryVehicleComponent } from './Category/category-vehicle/category-vehicle.component';
import { WarehouseInputDetailBarcodeComponent } from './Warehouse/warehouse-input-detail-barcode/warehouse-input-detail-barcode.component';
import { WarehouseOutputDetailBarcodeComponent } from './Warehouse/warehouse-output-detail-barcode/warehouse-output-detail-barcode.component';
import { CategoryMenuComponent } from './Category/category-menu/category-menu.component';
import { WarehouseOutputByPOComponent } from './Warehouse/warehouse-output-by-po/warehouse-output-by-po.component';
import { WarehouseInputByPOComponent } from './Warehouse/warehouse-input-by-po/warehouse-input-by-po.component';
import { WarehouseRequestByPOComponent } from './Warehouse/warehouse-request-by-po/warehouse-request-by-po.component';
import { BOMComponent } from './PC/bom/bom.component';
import { BOMInfoComponent } from './PC/bominfo/bominfo.component';
import { BOMDetailComponent } from './PC/bomdetail/bomdetail.component';
import { WarehouseOutputDetailBarcodeFindComponent } from './Warehouse/warehouse-output-detail-barcode-find/warehouse-output-detail-barcode-find.component';
import { CategoryLayerComponent } from './Category/category-layer/category-layer.component';
import { CategoryRackComponent } from './Category/category-rack/category-rack.component';
import { LocationRuleComponent } from './Warehouse/location-rule/location-rule.component';
import { LocationDiagramComponent } from './Warehouse/location-diagram/location-diagram.component';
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
import { InvoiceInputAdminComponent } from './Invoice/invoice-input-admin/invoice-input-admin.component';
import { WarehouseInputAdminComponent } from './Warehouse/warehouse-input-admin/warehouse-input-admin.component';
import { WarehouseOutputAdminComponent } from './Warehouse/warehouse-output-admin/warehouse-output-admin.component';
import { WarehouseRequestAdminComponent } from './Warehouse/warehouse-request-admin/warehouse-request-admin.component';
import { MembershipHistoryURLComponent } from './Membership/membership-history-url/membership-history-url.component';
import { ZaloTokenComponent } from './Membership/zalo-token/zalo-token.component';
import { WarehouseInputDetailBarcodeMobileComponent } from './Warehouse/warehouse-input-detail-barcode-mobile/warehouse-input-detail-barcode-mobile.component';
import { WarehouseOutputReturnComponent } from './Warehouse/warehouse-output-return/warehouse-output-return.component';
import { BOMCompare01Component } from './PC/bomcompare01/bomcompare01.component';
import { BOMCompare02Component } from './PC/bomcompare02/bomcompare02.component';
import { WarehouseCheckComponent } from './Warehouse/warehouse-check/warehouse-check.component';
import { FinishGoodsCheckComponent } from './Warehouse/finish-goods-check/finish-goods-check.component';
import { WarehouseRequestByCategoryDepartmentComponent } from './Warehouse/warehouse-request-by-category-department/warehouse-request-by-category-department.component';
import { WarehouseRequestByCategoryDepartmentInfoComponent } from './Warehouse/warehouse-request-by-category-department-info/warehouse-request-by-category-department-info.component';
import { WarehouseInputDetailBarcodeCompareComponent } from './Warehouse/warehouse-input-detail-barcode-compare/warehouse-input-detail-barcode-compare.component';
import { WarehouseInputInfoAdminComponent } from './Warehouse/warehouse-input-info-admin/warehouse-input-info-admin.component';
import { WarehouseInputDetailBarcodeComparePartNoComponent } from './Warehouse/warehouse-input-detail-barcode-compare-part-no/warehouse-input-detail-barcode-compare-part-no.component';
import { WarehouseCheckDJMComponent } from './Warehouse/warehouse-check-djm/warehouse-check-djm.component';
import { FinishGoodsCheckDJMComponent } from './Warehouse/finish-goods-check-djm/finish-goods-check-djm.component';
import { CutCheckDJMComponent } from './Warehouse/cut-check-djm/cut-check-djm.component';
import { MaterialUnitCovertComponent } from './PC/material-unit-covert/material-unit-covert.component';
import { InvoiceInputInfoAdminComponent } from './Invoice/invoice-input-info-admin/invoice-input-info-admin.component';
import { WarehouseOutputInfoAdminComponent } from './Warehouse/warehouse-output-info-admin/warehouse-output-info-admin.component';
import { CategoryTermComponent } from './Category/category-term/category-term.component';
import { CategoryToleranceComponent } from './Category/category-tolerance/category-tolerance.component';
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
import { CategoryTypeComponent } from './Category/category-type/category-type.component';
import { CategorySystemComponent } from './Category/category-system/category-system.component';
import { CategoryConfigComponent } from './Category/category-config/category-config.component';
import { ZaloComponent } from './Membership/zalo/zalo.component';
import { CategorySealKitComponent } from './Category/category-seal-kit/category-seal-kit.component';
import { InvoiceInputHistoryComponent } from './Invoice/invoice-input-history/invoice-input-history.component';
import { TraceabilityComponent } from './Traceability/traceability/traceability.component';
import { TraceabilityHistoryComponent } from './Traceability/traceability-history/traceability-history.component';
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
import { BOMCuttingListConvertComponent } from './BOMCuttingListConvert/bom-cutting-list-convert/bom-cutting-list-convert.component';
import { BOMCuttingListConvertFileComponent } from './BOMCuttingListConvert/bom-cutting-list-convert-file/bom-cutting-list-convert-file.component';
import { BOMCuttingListConvertCarModelComponent } from './BOMCuttingListConvert/bom-cutting-list-convert-car-model/bom-cutting-list-convert-car-model.component';
import { BOMCuttingListConvertWireLengthChangeComponent } from './BOMCuttingListConvert/bom-cutting-list-convert-wire-length-change/bom-cutting-list-convert-wire-length-change.component';
import { BOMCuttingListConvertJointTerminalComponent } from './BOMCuttingListConvert/bom-cutting-list-convert-joint-terminal/bom-cutting-list-convert-joint-terminal.component';
import { BOMCuttingListConvertDirectionComponent } from './BOMCuttingListConvert/bom-cutting-list-convert-direction/bom-cutting-list-convert-direction.component';
import { CategoryProcessComponent } from './Category/category-process/category-process.component';
import { CategoryMachineComponent } from './Category/category-machine/category-machine.component';
import { CategoryProcedureComponent } from './Category/category-procedure/category-procedure.component';
import { CategoryHRMKyNangComponent } from './Category/category-hrmky-nang/category-hrmky-nang.component';
import { ProcessComponent } from './Manufacture/process/process.component';
import { MachineInfoComponent } from './Manufacture/machine-info/machine-info.component';
import { MachineComponent } from './Manufacture/machine/machine.component';
import { PerformanceComponent } from './Manufacture/performance/performance.component';
import { CategoryHRMCaLamViecComponent } from './Category/category-hrmca-lam-viec/category-hrmca-lam-viec.component';
import { BOMTermComponent } from './PC/bomterm/bomterm.component';
import { ApplicationComponent } from './Category/application/application.component';
import { BOMDetailCompareComponent } from './PC/bomdetail-compare/bomdetail-compare.component';
import { BOMTaktTimeComponent } from './Manufacture/bomtakt-time/bomtakt-time.component';
import { BOMTaktTimeHistoryComponent } from './Manufacture/bomtakt-time-history/bomtakt-time-history.component';
import { MaterialConvertQuantityComponent } from './PC/material-convert-quantity/material-convert-quantity.component';
import { CategoryDepartmentViewComponent } from './Category/category-department-view/category-department-view.component';
import { IQCComponent } from './Warehouse/iqc/iqc.component';
import { WIPHistoryComponent } from './Warehouse/wiphistory/wiphistory.component';
import { BOMConvertToMaterialHistoryComponent } from './PC/bomconvert-to-material-history/bomconvert-to-material-history.component';
import { WarehouseOutputDetailScan2026Component } from './Warehouse/warehouse-output-detail-scan2026/warehouse-output-detail-scan2026.component';
import { WarehouseOutputInfo2026Component } from './Warehouse/warehouse-output-info2026/warehouse-output-info2026.component';



const routes: Routes = [
  { path: '', redirectTo: '/Homepage', pathMatch: 'full' },
  {
    path: 'Homepage', component: HomepageComponent, data: { title: 'Homepage' }
  },
  {
    path: 'Homepage/:Token', component: HomepageComponent, data: { title: 'Homepage' }
  },
  {
    path: 'Login', component: LoginComponent, data: { title: 'Login' }
  },
  {
    path: 'Login/:ID', component: LoginComponent, data: { title: 'Login' }
  },

  {
    path: 'Membership', component: MembershipComponent, data: { title: 'Membership' }
  },
  {
    path: 'MembershipInfo', component: MembershipInfoComponent, data: { title: 'Membership Info' }
  },
  {
    path: 'MembershipHistoryURL', component: MembershipHistoryURLComponent, data: { title: 'Membership History' }
  },

   {
    path: 'MembershipMenuGroup', component: MembershipMenuGroupComponent, data: { title: 'MembershipMenu Group' }
  },

  {
    path: 'Application', component: ApplicationComponent, data: { title: 'Application' }
  },
  {
    path: 'CategoryPosition', component: CategoryPositionComponent, data: { title: 'Category Position' }
  },
  {
    path: 'CategoryDepartment', component: CategoryDepartmentComponent, data: { title: 'Category Department' }
  },
  {
    path: 'CategoryDepartmentView', component: CategoryDepartmentViewComponent, data: { title: 'Category Department' }
  },
  {
    path: 'CategoryLocation', component: CategoryLocationComponent, data: { title: 'Category Location' }
  },
  {
    path: 'CategoryUnit', component: CategoryUnitComponent, data: { title: 'Category Unit' }
  },
  {
    path: 'CategoryMaterial', component: CategoryMaterialComponent, data: { title: 'Category Material' }
  },
  {
    path: 'CategoryInvoice', component: CategoryInvoiceComponent, data: { title: 'Category Invoice' }
  },
  {
    path: 'CategoryCompany', component: CategoryCompanyComponent, data: { title: 'Category Company' }
  },
  {
    path: 'CategoryDelivery', component: CategoryDeliveryComponent, data: { title: 'Category Delivery' }
  },
  {
    path: 'CategoryFamily', component: CategoryFamilyComponent, data: { title: 'Category Family' }
  },
  {
    path: 'CategoryVehicle', component: CategoryVehicleComponent, data: { title: 'Category Vehicle' }
  },
  {
    path: 'CategoryMenu', component: CategoryMenuComponent, data: { title: 'Category Menu' }
  },
  {
    path: 'CategoryLayer', component: CategoryLayerComponent, data: { title: 'Category Layer' }
  },
  {
    path: 'CategoryRack', component: CategoryRackComponent, data: { title: 'Category Rack' }
  },
  {
    path: 'CategoryTerm', component: CategoryTermComponent, data: { title: 'GOP - Thông số' }
  },
  {
    path: 'CategoryTolerance', component: CategoryToleranceComponent, data: { title: 'Category Tolerance' }
  },
  {
    path: 'CategoryParenthese', component: CategoryParentheseComponent, data: { title: 'Category Parenthese' }
  },
  {
    path: 'CategoryLevel', component: CategoryLevelComponent, data: { title: 'Category Level' }
  },
  {
    path: 'CategoryStatus', component: CategoryStatusComponent, data: { title: 'Category Status' }
  },
  {
    path: 'CategoryType', component: CategoryTypeComponent, data: { title: 'Category Type' }
  },
  {
    path: 'CategorySystem', component: CategorySystemComponent, data: { title: 'Category System' }
  },
  {
    path: 'CategoryConfig', component: CategoryConfigComponent, data: { title: 'Category Config' }
  },
  {
    path: 'CategorySealKit', component: CategorySealKitComponent, data: { title: 'Category Seal Kit' }
  },
  {
    path: 'CategoryProcess', component: CategoryProcessComponent, data: { title: 'Category Process' }
  },
  {
    path: 'CategoryMachine', component: CategoryMachineComponent, data: { title: 'Category Machine' }
  },
  {
    path: 'CategoryProcedure', component: CategoryProcedureComponent, data: { title: 'Category Procedure' }
  },
  
  {
    path: 'Company', component: CompanyComponent, data: { title: 'Company' }
  },
  {
    path: 'Factory', component: FactoryComponent, data: { title: 'Factory' }
  },



  {
    path: 'Material', component: MaterialComponent, data: { title: 'Material' }
  },
  {
    path: 'MaterialUnitCovert', component: MaterialUnitCovertComponent, data: { title: 'Material Unit Covert' }
  },


  {
    path: 'BOM', component: BOMComponent, data: { title: 'BOM' }
  },
  {
    path: 'BOMInfo/:ID', component: BOMInfoComponent, data: { title: 'BOM Info' }
  },
  {
    path: 'BOMView', component: BOMViewComponent, data: { title: 'BOM View' }
  },
  {
    path: 'BOMViewInfo/:ID', component: BOMViewInfoComponent, data: { title: 'BOM Info' }
  },
  {
    path: 'BOMDetail', component: BOMDetailComponent, data: { title: 'BOM Detail' }
  },
  {
    path: 'BOMCompare', component: BOMCompareComponent, data: { title: 'BOM Compare' }
  },
  {
    path: 'BOMCompare01', component: BOMCompare01Component, data: { title: 'BOM Compare by ECN' }
  },
  {
    path: 'BOMCompare02', component: BOMCompare02Component, data: { title: 'BOM Compare by ECN' }
  },
  {
    path: 'BOMTerm', component: BOMTermComponent, data: { title: 'BOM Terminal' }
  },
  {
    path: 'BOMDetailCompare', component: BOMDetailCompareComponent, data: { title: 'Raw Material Compare' }
  },
  {
    path: 'BOMTaktTime', component: BOMTaktTimeComponent, data: { title: 'TaktTime' }
  },
  {
    path: 'BOMTaktTimeHistory', component: BOMTaktTimeHistoryComponent, data: { title: 'TaktTime History' }
  },



  {
    path: 'WarehouseInput', component: WarehouseInputComponent, data: { title: 'Input (B01)' }
  },
  {
    path: 'WarehouseInputProduction', component: WarehouseInputProductionComponent, data: { title: 'Input Production' }
  },
  {
    path: 'WarehouseOutput', component: WarehouseOutputComponent, data: { title: 'Output Release Order' }
  },
  {
    path: 'WarehouseOutputProduction', component: WarehouseOutputProductionComponent, data: { title: 'Output Production' }
  },
  {
    path: 'WarehouseRequest', component: WarehouseRequestComponent, data: { title: 'Material Request' }
  },
  {
    path: 'WarehouseRequestByCategoryDepartment', component: WarehouseRequestByCategoryDepartmentComponent, data: { title: 'Request By Department' }
  },
  {
    path: 'WarehouseInputDetailQuantityGAP', component: WarehouseInputDetailQuantityGAPComponent, data: { title: 'Input GAP' }
  },
  {
    path: 'WarehouseOutputDetailBarcodeFIFO', component: WarehouseOutputDetailBarcodeFIFOComponent, data: { title: 'Output FIFO' }
  },


  {
    path: 'WarehouseInputAdmin', component: WarehouseInputAdminComponent, data: { title: 'Admin: Warehouse Input' }
  },
  {
    path: 'WarehouseOutputAdmin', component: WarehouseOutputAdminComponent, data: { title: 'Admin: Warehouse Output' }
  },
  {
    path: 'WarehouseRequestAdmin', component: WarehouseRequestAdminComponent, data: { title: 'Admin: Warehouse Request' }
  },


  {
    path: 'WarehouseInputDetail', component: WarehouseInputDetailComponent, data: { title: 'Input History' }
  },
  {
    path: 'WarehouseOutputDetail', component: WarehouseOutputDetailComponent, data: { title: 'Output History' }
  },
  {
    path: 'WarehouseInputDetailBarcode', component: WarehouseInputDetailBarcodeComponent, data: { title: 'Input Barcode (B11)' }
  },
  {
    path: 'WarehouseInputDetailBarcode/:SearchString', component: WarehouseInputDetailBarcodeComponent, data: { title: 'Input Barcode (B11)' }
  },
  {
    path: 'WarehouseInputDetailBarcodeMobile', component: WarehouseInputDetailBarcodeMobileComponent, data: { title: 'Input Barcode (B11) Mobile' }
  },
  {
    path: 'WarehouseOutputDetailBarcode', component: WarehouseOutputDetailBarcodeComponent, data: { title: 'Output Barcode' }
  },
  {
    path: 'WarehouseOutputDetailScan', component: WarehouseOutputDetailScanComponent, data: { title: 'Scan out (B10)' }
  },
  {
    path: 'WarehouseOutputDetailScan202612', component: WarehouseOutputDetailScan2026Component, data: { title: 'Scan out (B10)' }
  },
  {
    path: 'WarehouseOutputDetailScanCancel', component: WarehouseOutputDetailScanCancelComponent, data: { title: 'Scan out (Cancel)' }
  },
  {
    path: 'WarehouseInputDetailScan', component: WarehouseInputDetailScanComponent, data: { title: 'Scan in (Line)' }
  },
  {
    path: 'WarehouseInputDetailBarcodeImport', component: WarehouseInputDetailBarcodeImportComponent, data: { title: 'Scan in + Print (B03)' }
  },
  {
    path: 'WarehouseInputDetailBarcodeCompare', component: WarehouseInputDetailBarcodeCompareComponent, data: { title: 'Barcode Compare MES and ERP' }
  },
  {
    path: 'WarehouseInputDetailBarcodeComparePartNo', component: WarehouseInputDetailBarcodeComparePartNoComponent, data: { title: 'PART NO Compare MES and ERP' }
  },
  {
    path: 'WarehouseInputInfo/:ID', component: WarehouseInputInfoComponent, data: { title: 'Warehouse Input Info' }
  },
  {
    path: 'WarehouseInputInfoAdmin/:ID', component: WarehouseInputInfoAdminComponent, data: { title: 'Admin: Warehouse Input Info' }
  },
  {
    path: 'WarehouseInputInfoStock/:ID', component: WarehouseInputInfoStockComponent, data: { title: 'Stock: Warehouse Input Info' }
  },
  {
    path: 'WarehouseOutputInfo/:ID', component: WarehouseOutputInfoComponent, data: { title: 'Warehouse Output Info' }
  },
   {
    path: 'WarehouseOutputInfo202612/:ID', component: WarehouseOutputInfo2026Component, data: { title: 'Warehouse Output Info' }
  },
  {
    path: 'WarehouseOutputInfoAdmin/:ID', component: WarehouseOutputInfoAdminComponent, data: { title: 'Admin Warehouse Output Info' }
  },
  {
    path: 'WarehouseRequestInfo/:ID', component: WarehouseRequestInfoComponent, data: { title: 'Warehouse Request Info' }
  },
  {
    path: 'WarehouseRequestByCategoryDepartmentInfo/:ID', component: WarehouseRequestByCategoryDepartmentInfoComponent, data: { title: 'Warehouse Request By Department Info' }
  },
  {
    path: 'WarehouseOutputDetailBarcodeFind/:ID', component: WarehouseOutputDetailBarcodeFindComponent, data: { title: 'Warehouse Output Find' }
  },
  {
    path: 'Find/:ID', component: WarehouseOutputDetailBarcodeFindComponent, data: { title: 'Warehouse Output Find' }
  },
  {
    path: 'Scan', component: WarehouseInputDetailBarcodeScanComponent, data: { title: 'Scan Location' }
  },
  {
    path: 'WarehouseOutputReturn', component: WarehouseOutputReturnComponent, data: { title: 'Warehouse Return' }
  },
  {
    path: 'WHFind', component: WarehouseCheckComponent, data: { title: 'DJG - Warehouse: Kiểm kê' }
  },
  {
    path: 'FGFind', component: FinishGoodsCheckComponent, data: { title: 'DJG - Finish Goods: Kiểm kê' }
  },
  {
    path: 'WHFind2', component: WarehouseCheckDJMComponent, data: { title: 'DJM - Warehouse: Kiểm kê' }
  },
  {
    path: 'FGFind2', component: FinishGoodsCheckDJMComponent, data: { title: 'DJM - Finish Goods: Kiểm kê' }
  },
  {
    path: 'CUTFind2', component: CutCheckDJMComponent, data: { title: 'DJM - CUT: Kiểm kê' }
  },

  {
    path: 'WarehouseRequestByPO', component: WarehouseRequestByPOComponent, data: { title: 'Request by PO' }
  },
  {
    path: 'WarehouseInputByPO', component: WarehouseInputByPOComponent, data: { title: 'Input by PO' }
  },
  {
    path: 'WarehouseOutputByPO', component: WarehouseOutputByPOComponent, data: { title: 'Output by PO' }
  },
  {
    path: 'LocationRule', component: LocationRuleComponent, data: { title: 'Location Rule' }
  },
  {
    path: 'LocationDiagram', component: LocationDiagramComponent, data: { title: 'Diagram' }
  },

  {
    path: 'InvoiceInput', component: InvoiceInputComponent, data: { title: 'Invoice Input' }
  },
  {
    path: 'InvoiceInputAdmin', component: InvoiceInputAdminComponent, data: { title: 'Admin: Invoice Input' }
  },
  {
    path: 'InvoiceOutput', component: InvoiceOutputComponent, data: { title: 'Invoice Output' }
  },
  {
    path: 'InvoiceInputInfo/:ID', component: InvoiceInputInfoComponent, data: { title: 'Invoice Input Info' }
  },
  {
    path: 'InvoiceInputInfoAdmin/:ID', component: InvoiceInputInfoAdminComponent, data: { title: 'Admin: Invoice Input Info' }
  },
  {
    path: 'InvoiceOutputInfo/:ID', component: InvoiceOutputInfoComponent, data: { title: 'Invoice Output Info' }
  },
  {
    path: 'InvoiceInputInventory', component: InvoiceInputInventoryComponent, data: { title: 'Invoice Input Inventory' }
  },
  {
    path: 'InvoiceInputHistory', component: InvoiceInputHistoryComponent, data: { title: 'Invoice Input History' }
  },





  



  {
    path: 'Warehouse001', component: Warehouse001Component, data: { title: 'Dashbroad: Warehouse 001' }
  },
  {
    path: 'WarehouseInventory', component: WarehouseInventoryComponent, data: { title: 'Dashbroad: Stock By Date scan' }
  },
  {
    path: 'WarehouseInventoryInvoice', component: WarehouseInventoryInvoiceComponent, data: { title: 'Dashbroad: Stock By Invoice ETA' }
  },
  {
    path: 'WarehouseInventoryCompany', component: WarehouseInventoryCompanyComponent, data: { title: 'Dashbroad: Inventory By Company' }
  },
  {
    path: 'WarehouseInventoryValue', component: WarehouseInventoryValueComponent, data: { title: 'Dashbroad: Stock By Value' }
  },
  {
    path: 'WarehouseStock', component: WarehouseStockComponent, data: { title: 'Stock by time' }
  },
  {
    path: 'WarehouseStockByMaterial', component: WarehouseStockByMaterialComponent, data: { title: 'Stock By Material' }
  },
  {
    path: 'WarehouseStockByValue', component: WarehouseStockByValueComponent, data: { title: 'Stock By Value' }
  },
  {
    path: 'WarehouseInvoiceQuantityVariance', component: WarehouseInvoiceQuantityVarianceComponent, data: { title: 'Invoice Quantity Variance' }
  },
  {
    path: 'WarehouseStockByTime', component: WarehouseStockByTimeComponent, data: { title: 'Stock By Time' }
  },
  {
    path: 'WarehouseStockByQuantity', component: WarehouseStockByQuantityComponent, data: { title: 'Stock By Quantity' }
  },
  {
    path: 'WarehouseStockByInvoice', component: WarehouseStockByInvoiceComponent, data: { title: 'Stock by Invoice' }
  },
  {
    path: 'WarehouseStockLongTerm', component: WarehouseStockLongTermComponent, data: { title: 'Stock long-term' }
  },  
  {
    path: 'ZaloSetting', component: ZaloTokenComponent, data: { title: 'Zalo Setting' }
  },
  {
    path: 'Zalo', component: ZaloComponent, data: { title: 'Zalo' }
  },

  {
    path: 'Inventory', component: InventoryComponent, data: { title: 'Inventory' }
  },
  {
    path: 'InventoryInfo/:ID', component: InventoryInfoComponent, data: { title: 'Inventory Info' }
  },
  {
    path: 'KiemKe', component: InventoryScanComponent, data: { title: 'Kiểm kê' }
  },
  {
    path: 'KiemKeMobile', component: InventoryScanMobileComponent, data: { title: 'Kiểm kê mobile' }
  },
  {
    path: 'KiemKeDesktop', component: InventoryScanDesktopComponent, data: { title: 'Kiểm kê desktop' }
  },
  

  {
    path: 'Traceability', component: TraceabilityComponent, data: { title: 'Traceability' }
  },

  {
    path: 'Traceability', component: TraceabilityComponent, data: { title: 'Traceability' }
  },  


  {
    path: 'CategoryHRMChucDanh', component: CategoryHRMChucDanhComponent, data: { title: 'HRM Chức danh' }
  },
  {
    path: 'CategoryHRMSuatAn', component: CategoryHRMSuatAnComponent, data: { title: 'HRM Suất ăn' }
  },
  {
    path: 'CategoryHRMChuyenNganh', component: CategoryHRMChuyenNganhComponent, data: { title: 'HRM Chuyên ngành' }
  },
  {
    path: 'CategoryHRMDanToc', component: CategoryHRMDanTocComponent, data: { title: 'HRM Dân tộc' }
  },
  {
    path: 'CategoryHRMGioiTinh', component: CategoryHRMGioiTinhComponent, data: { title: 'HRM Giới tính' }
  },
  {
    path: 'CategoryHRMHonNhan', component: CategoryHRMHonNhanComponent, data: { title: 'HRM Hôn nhân' }
  },
  {
    path: 'CategoryHRMKhoi', component: CategoryHRMKhoiComponent, data: { title: 'HRM Khối' }
  },
  {
    path: 'CategoryHRMQuanHuyen', component: CategoryHRMQuanHuyenComponent, data: { title: 'HRM Quận huyện' }
  },
  {
    path: 'CategoryHRMQuocGia', component: CategoryHRMQuocGiaComponent, data: { title: 'HRM Quốc gia' }
  },
  {
    path: 'CategoryHRMTinhThanh', component: CategoryHRMTinhThanhComponent, data: { title: 'HRM Tỉnh thành' }
  },
  {
    path: 'CategoryHRMTinhTrangLamViec', component: CategoryHRMTinhTrangLamViecComponent, data: { title: 'HRM Tình trạng làm việc' }
  },
  {
    path: 'CategoryHRMTrinhDo', component: CategoryHRMTrinhDoComponent, data: { title: 'HRM Trình độ' }
  },
  {
    path: 'CategoryHRMXaPhuong', component: CategoryHRMXaPhuongComponent, data: { title: 'HRM Xã phường' }
  },
  {
    path: 'CategoryHRMPhongBan', component: CategoryHRMPhongBanComponent, data: { title: 'HRM Phòng ban' }
  },
  {
    path: 'CategoryHRMTaiLieu', component: CategoryHRMTaiLieuComponent, data: { title: 'HRM Tài liệu' }
  },
  {
    path: 'CategoryHRMKyNang', component: CategoryHRMKyNangComponent, data: { title: 'HRM Kỹ năng' }
  },
  {
    path: 'CategoryHRMCaLamViec', component: CategoryHRMCaLamViecComponent, data: { title: 'HRM Ca làm việc' }
  },
  
  {
    path: 'LogisticsTem', component: LogisticsTemComponent, data: { title: 'Logistics - In tem' }
  },

  {
    path: 'BOMConvertToMaterial', component: BOMConvertToMaterialComponent, data: { title: 'BOM Convert To Material' }
  },
  {
    path: 'BOMConvertToMaterialHistory', component: BOMConvertToMaterialHistoryComponent, data: { title: 'BOM Convert To Material History' }
  },

  {
    path: 'BOMCuttingListConvert', component: BOMCuttingListConvertComponent, data: { title: 'BOM Cutting List Convert' },
    children: [
      { path: '', redirectTo: 'Compare', pathMatch: 'full' },
      { path: 'Convert', children: [], data: { title: 'BOM Cutting List Convert' } },
      { path: 'Compare', children: [], data: { title: 'BOM Cutting List Convert - Compare' } },
      { path: 'DataSource', children: [], data: { title: 'BOM Cutting List Convert - Data Source' } },
      { path: 'JointTerminal', component: BOMCuttingListConvertJointTerminalComponent, data: { title: 'BOM Cutting List Convert - Joint Terminal' } },
      { path: 'Direction', component: BOMCuttingListConvertDirectionComponent, data: { title: 'BOM Cutting List Convert - Direction' } },
      { path: 'CarModel', component: BOMCuttingListConvertCarModelComponent, data: { title: 'BOM Cutting List Convert' } },
      { path: 'WireLengthChange', component: BOMCuttingListConvertWireLengthChangeComponent, data: { title: 'BOM Cutting List Convert - Wire Length Change' } },
      { path: 'File', component: BOMCuttingListConvertFileComponent, data: { title: 'BOM Cutting List Convert' } },
    ]
  },

  {
    path: 'Machine', component: MachineComponent, data: { title: 'Machine' }
  },
  {
    path: 'MachineInfo/:ID', component: MachineInfoComponent, data: { title: 'Machine Info' }
  },
  {
    path: 'Process', component: ProcessComponent, data: { title: 'Process' }
  },
  {
    path: 'Performance', component: PerformanceComponent, data: { title: 'Performance' }
  },
  {
    path: 'MaterialConvertQuantity', component: MaterialConvertQuantityComponent, data: { title: 'Material Convert Quantity' }
  },
  {
    path: 'IQC', component: IQCComponent, data: { title: 'IQC' }
  },
   {
    path: 'WIPHistory', component: WIPHistoryComponent, data: { title: 'WIP History' }
  },
];

@NgModule({
  imports: [RouterModule.forRoot(routes, { useHash: true, initialNavigation: 'enabled' })],
  exports: [RouterModule]
})
export class AppRoutingModule { }









































































