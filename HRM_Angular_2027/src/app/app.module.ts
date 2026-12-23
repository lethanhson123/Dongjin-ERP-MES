import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule, HttpClient } from '@angular/common/http';
import { TranslateModule, TranslateLoader } from '@ngx-translate/core';
import { HttpLoaderFactory } from './app.translate-loader';
import { AppRoutingModule } from './app-routing.module';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { CKEditorModule } from 'ngx-ckeditor';
import { ChartsModule } from 'ng2-charts';
import { CookieService } from 'ngx-cookie-service';
import { MAT_DATE_LOCALE } from '@angular/material/core';
import { MaterialModule } from './material/material.module';
import { GoogleMapsModule } from '@angular/google-maps';
import { NotificationService } from './shared/Notification.service';
import { LanguageService } from './shared/Language.service';
import { MatMenuModule } from '@angular/material/menu';

import { AppComponent } from './app.component';
import { LoadingComponent } from './loading/loading.component';
import { SingleSelectSearchComponent } from './single-select-search/single-select-search.component';
import { MultiSelectSearchComponent } from './table-column-filter/multi-select-search/multi-select-search.component';
import { TableColumnFilterComponent } from './table-column-filter/table-column-filter.component';
import { HomepageComponent } from './homepage/homepage.component';
import { HRMChonMonAnComponent } from './HRM/hrm-chon-mon-an/hrm-chon-mon-an.component';
import { HrmChonMonAnHistoryComponent } from './HRM/hrm-chon-mon-an-history/hrm-chon-mon-an-history.component';
import { HrmChonMonAnPageComponent } from './HRM/hrm-chon-mon-an-page/hrm-chon-mon-an-page.component';
import { MembershipComponent } from './HRM/membership/membership.component';
import { CategoryHRMGioiTinhComponent } from './HRM/category-hrmgioi-tinh/category-hrmgioi-tinh.component';

import { CategoryHRMChucDanhComponent } from './HRM/category-hrmchuc-danh/category-hrmchuc-danh.component';
import { CategoryHRMTrinhDoComponent } from './HRM/category-hrmtrinh-do/category-hrmtrinh-do.component';
import { CategoryHRMChuyenNganhComponent } from './HRM/category-hrmchuyen-nganh/category-hrmchuyen-nganh.component';
import { CategoryHRMDanTocComponent } from './HRM/category-hrmdan-toc/category-hrmdan-toc.component';
import { CategoryHRMQuocTichComponent } from './HRM/category-hrmquoc-tich/category-hrmquoc-tich.component';

import { CategoryHRMTinhThanhComponent } from './HRM/category-hrmtinh-thanh/category-hrmtinh-thanh.component';
import { CategoryHRMXaPhuongComponent } from './HRM/category-hrmxa-phuong/category-hrmxa-phuong.component';
import { CategoryHRMCaLamViecComponent } from './HRM/category-hrmca-lam-viec/category-hrmca-lam-viec.component';
import { CategoryLuongVaPhuCapComponent } from './HRM/category-luong-va-phu-cap/category-luong-va-phu-cap.component';

import { HRMChamCongLichSuModalComponent } from './HRM/hrmcham-cong-lich-su-modal/hrmcham-cong-lich-su-modal.component';
import { CategoryHRMSuatAnComponent } from './HRM/category-hrmsuat-an/category-hrmsuat-an.component';
import { HRMChamCongLichSuComponent } from './HRM/hrmcham-cong-lich-su/hrmcham-cong-lich-su.component';
import { HRMChamCongNhaAnComponent } from './HRM/hrmcham-cong-nha-an/hrmcham-cong-nha-an.component';
import { HrmChamCongLichSu001Component } from './HRM/hrm-cham-cong-lich-su001/hrm-cham-cong-lich-su001.component';
import { AnnualLeaveRequestComponent } from './AnnualLeave/annual-leave-request/annual-leave-request.component';
import { AnnualLeaveRequest001Component } from './AnnualLeave/annual-leave-request001/annual-leave-request001.component';
import { AnnualLeaveManagementComponent } from './AnnualLeave/annual-leave-management/annual-leave-management.component';
import { AnnualLeaveBalanceComponent } from './AnnualLeave/annual-leave-balance/annual-leave-balance.component';
import { AnnualLeaveBalanceEditModalComponent } from './AnnualLeave/annual-leave-balance-edit-modal/annual-leave-balance-edit-modal.component';
import { AnnualLeaveBalanceImportModalComponent } from './AnnualLeave/annual-leave-balance-import-modal/annual-leave-balance-import-modal.component';
import { AnnualLeaveHistoryComponent } from './AnnualLeave/annual-leave-history/annual-leave-history.component';
import { AnnualLeaveTypeComponent } from './AnnualLeave/annual-leave-type/annual-leave-type.component';
import { AnnualLeaveOverviewComponent } from './AnnualLeave/annual-leave-overview/annual-leave-overview.component';
import { AnnualLeaveActualWorkdaysComponent } from './AnnualLeave/annual-leave-actual-workdays/annual-leave-actual-workdays.component';
import { AnnualLeaveWorkerComponent } from './AnnualLeaveWorker/annual-leave-worker-list/annual-leave-worker.component';
import { AnnualLeaveWorkerFormComponent } from './AnnualLeaveWorker/annual-leave-worker-form/annual-leave-worker-form.component';
import { AnnualLeaveWorkerPrintComponent } from './AnnualLeaveWorker/annual-leave-worker-print/annual-leave-worker-print.component';
import { AnnualLeaveWorkerUserSelectComponent } from './AnnualLeaveWorker/annual-leave-worker-user-select/annual-leave-worker-user-select.component';
import { AnnualLeaveWorkerImportComponent } from './AnnualLeaveWorker/annual-leave-worker-import/annual-leave-worker-import.component';
import { HrmQuanLyCongViecComponent } from './HRM/hrm-quan-ly-cong-viec/hrm-quan-ly-cong-viec.component';
import { HrmQuanLyCongViecModalComponent } from './HRM/hrm-quan-ly-cong-viec-modal/hrm-quan-ly-cong-viec-modal.component';
import { CategoryStatusComponent } from './HRM/category-status/category-status.component';
import { HrmQuanLyCongViec001Component } from './HRM/hrm-quan-ly-cong-viec001/hrm-quan-ly-cong-viec001.component';
import { HrmThongKeKPIComponent } from './HRM/hrm-thong-ke-kpi/hrm-thong-ke-kpi.component';
import { HrmThongKeKpiModalComponent } from './HRM/hrm-thong-ke-kpi-modal/hrm-thong-ke-kpi-modal.component';

import { CategoryDepartmentComponent } from './Category/category-department/category-department.component';
import { CategoryPositionComponent } from './Category/category-position/category-position.component';

import { HRMSoDoToChucComponent } from './HRMSoDoToChuc/hrmso-do-to-chuc/hrmso-do-to-chuc.component';
import { OrganizationHierarchyComponent } from './HRMSoDoToChuc/organization-hierarchy/organization-hierarchy.component';
import { OrganizationChartComponent } from './HRMSoDoToChuc/organization-chart/organization-chart.component';
import { OrganizationChartEditComponent } from './HRMSoDoToChuc/organization-chart-edit/organization-chart-edit.component';
import { HRMSoDoToChuc001Component } from './HRMSoDoToChuc/hrmso-do-to-chuc001/hrmso-do-to-chuc001.component';
import { HRMSoDoToChucModalComponent } from './HRMSoDoToChuc/hrmso-do-to-chuc-modal/hrmso-do-to-chuc-modal.component';


import { MembershipListComponent } from './HRM/membership-list/membership-list.component';
import { HRMChamCongLichSu002Component } from './HRM/hrmcham-cong-lich-su002/hrmcham-cong-lich-su002.component';

import { HrmDanhGiaTongTheHieuSuatComponent } from './HRM/hrm-danh-gia-tong-the-hieu-suat/hrm-danh-gia-tong-the-hieu-suat.component';
import { MemberShipListModalComponent } from './HRM/member-ship-list-modal/member-ship-list-modal.component';

import { HRMCaLamViecKeHoachComponent } from './HRM/hrm-ca-lam-viec-ke-hoach/hrm-ca-lam-viec-ke-hoach.component';
import { HrmCaLamViecKeHoachModalComponent } from './HRM/hrm-ca-lam-viec-ke-hoach-modal/hrm-ca-lam-viec-ke-hoach-modal.component';

import { MemberShipListModal01Component } from './HRM/member-ship-list-modal01/member-ship-list-modal01.component';
import { MemberShipListModal02Component } from './HRM/member-ship-list-modal02/member-ship-list-modal02.component';
import { HrmCaLamViecKeHoachModal01Component } from './HRM/hrm-ca-lam-viec-ke-hoach-modal01/hrm-ca-lam-viec-ke-hoach-modal01.component';
import { HrmCaLamViecKeHoachModal02Component } from './HRM/hrm-ca-lam-viec-ke-hoach-modal02/hrm-ca-lam-viec-ke-hoach-modal02.component';
import { MemberShipModal03Component } from './HRM/member-ship-modal03/member-ship-modal03.component';
import { AnnualLeaveRequestModal001Component } from './AnnualLeave/annual-leave-request-modal001/annual-leave-request-modal001.component';
import { CategoryHRMPhongBanComponent } from './HRM/category-hrmphong-ban/category-hrmphong-ban.component';
import { CategoryHRMCapDoToChucComponent } from './HRM/category-hrmcap-do-to-chuc/category-hrmcap-do-to-chuc.component';
import { CategoryHRMDieuKienHopDongComponent } from './HRM/category-hrm-dieu-kien-hop-dong/category-hrm-dieu-kien-hop-dong.component';
import { CategoryHRMMayChamCongLichSuComponent } from './HRM/category-hrmmay-cham-cong-lich-su/category-hrmmay-cham-cong-lich-su.component';
import { HRMTangCaManagementComponent } from './HRMTangCa/hrm-tang-ca-management/hrm-tang-ca-management.component';
import { HRMTangCaOrdersComponent } from './HRMTangCa/hrm-tang-ca-orders/hrm-tang-ca-orders.component';
import { HRMTangCaEmployeesComponent } from './HRMTangCa/hrm-tang-ca-employees/hrm-tang-ca-employees.component';
import { HRMTangCaReportsComponent } from './HRMTangCa/hrm-tang-ca-reports/hrm-tang-ca-reports.component';
import { HRMChamCongTongHopComponent } from './HRM/hrmcham-cong-tong-hop/hrmcham-cong-tong-hop.component';
import { HrmChamCongTongHop001Component } from './HRM/hrm-cham-cong-tong-hop001/hrm-cham-cong-tong-hop001.component';
import { HRMNhaAnFileComponent } from './HRM/hrmnha-an-file/hrmnha-an-file.component';
import { HRMNhaAnThucDonComponent } from './HRM/hrmnha-an-thuc-don/hrmnha-an-thuc-don.component';
import { HRMChamCongNhaAn001Component } from './HRM/hrmcham-cong-nha-an001/hrmcham-cong-nha-an001.component';
import { HRMChamCongTheoLichComponent } from './HRM/hrmcham-cong-theo-lich/hrmcham-cong-theo-lich.component';
import { HRMBangCongComponent } from './HRM/hrm-bang-cong/hrm-bang-cong.component';
import { HRMBangCongDetailModalComponent } from './HRM/hrm-bang-cong-detail-modal/hrm-bang-cong-detail-modal.component';
import { HRMNgayNghiLeComponent } from './HRM/hrmngay-nghi-le/hrmngay-nghi-le.component';
import { HRMQuanLyVanPhongComponent } from './HRM/hrmquan-ly-van-phong/hrmquan-ly-van-phong.component';
import { HRMQuanLyCongNhanComponent } from './HRM/hrmquan-ly-cong-nhan/hrmquan-ly-cong-nhan.component';
import { HRMMyProfileComponent } from './HRM/hrmmy-profile/hrmmy-profile.component';
import { MembershipLuongVaPhuCapComponent } from './HRM/membership-luong-va-phu-cap/membership-luong-va-phu-cap.component';
import { MembershipLuongVaPhuCapModalComponent } from './HRM/membership-luong-va-phu-cap-modal/membership-luong-va-phu-cap-modal.component';
import { HRMMembershipPhieuLuongComponent } from './HRM/hrmmembership-phieu-luong/hrmmembership-phieu-luong.component';
import { HRMMembershipSalaryPerMonth001Component } from './HRM/hrmmembership-salary-per-month001/hrmmembership-salary-per-month001.component';
import { HRMMembershipSalaryPerMonthComponent } from './HRM/hrmmembership-salary-per-month/hrmmembership-salary-per-month.component';
import { HRMMembershipFinalziePayrollPerMonthComponent } from './HRM/hrmmembership-finalzie-payroll-per-month/hrmmembership-finalzie-payroll-per-month.component';
import { HRMMembershipFinalziePayrollPerMonth001Component } from './HRM/hrmmembership-finalzie-payroll-per-month001/hrmmembership-finalzie-payroll-per-month001.component';
import { FacilitiesVehiclesComponent } from './Facilities/facilities-vehicles/facilities-vehicles.component';
import { FacilitiesVehiclesOverviewComponent } from './Facilities/facilities-vehicles-overview/facilities-vehicles-overview.component';
import { FacilitiesVehiclesBookingComponent } from './Facilities/facilities-vehicles-booking/facilities-vehicles-booking.component';
import { FacilitiesVehiclesManagementComponent } from './Facilities/facilities-vehicles-management/facilities-vehicles-management.component';





@NgModule({
  declarations: [
    AppComponent,
    FacilitiesVehiclesComponent,
    FacilitiesVehiclesOverviewComponent,
    FacilitiesVehiclesBookingComponent,
    FacilitiesVehiclesManagementComponent,
    LoadingComponent,
    SingleSelectSearchComponent,
    MultiSelectSearchComponent,
    TableColumnFilterComponent,
    AnnualLeaveWorkerComponent,
    AnnualLeaveWorkerFormComponent,
    AnnualLeaveWorkerPrintComponent,
    AnnualLeaveWorkerUserSelectComponent,
    AnnualLeaveWorkerImportComponent,
    HomepageComponent,
    HRMChonMonAnComponent,
    HrmChonMonAnHistoryComponent,
    HrmChonMonAnPageComponent,
    MembershipComponent,
    CategoryHRMGioiTinhComponent,
    CategoryHRMChucDanhComponent,
    CategoryHRMTrinhDoComponent,
    CategoryHRMChuyenNganhComponent,
    CategoryHRMDanTocComponent,
    CategoryHRMQuocTichComponent,
    CategoryHRMTinhThanhComponent,
    CategoryHRMXaPhuongComponent,
    CategoryHRMCaLamViecComponent,
    CategoryLuongVaPhuCapComponent,
    HRMChamCongLichSuComponent,
    HRMChamCongLichSuModalComponent,
    CategoryHRMSuatAnComponent,
    HRMChamCongNhaAnComponent,
    HrmChamCongLichSu001Component,
    AnnualLeaveRequestComponent,
    AnnualLeaveRequest001Component,
    AnnualLeaveManagementComponent,
    AnnualLeaveBalanceComponent,
    AnnualLeaveBalanceEditModalComponent,
    AnnualLeaveBalanceImportModalComponent,
    AnnualLeaveHistoryComponent,
    AnnualLeaveTypeComponent,
    AnnualLeaveOverviewComponent,
    AnnualLeaveActualWorkdaysComponent,
    HrmQuanLyCongViecComponent,
    HrmQuanLyCongViecModalComponent,
    CategoryStatusComponent,
    HrmQuanLyCongViec001Component,
    HrmThongKeKPIComponent,
    HrmDanhGiaTongTheHieuSuatComponent,
    CategoryDepartmentComponent,
    CategoryPositionComponent,
    HRMSoDoToChucComponent,
    HRMSoDoToChucModalComponent,
    HRMSoDoToChuc001Component,
    OrganizationHierarchyComponent,
    OrganizationChartComponent,
    OrganizationChartEditComponent,
    MembershipListComponent,
    HrmThongKeKpiModalComponent,
    HRMChamCongLichSu002Component,
    MemberShipListModalComponent,
    HRMCaLamViecKeHoachComponent,
    HrmCaLamViecKeHoachModalComponent,
    MemberShipListModalComponent,
    MemberShipListModal01Component,
    MemberShipListModal02Component,
    HrmCaLamViecKeHoachModal01Component,
    HrmCaLamViecKeHoachModal02Component,
    MemberShipModal03Component,
    AnnualLeaveRequestModal001Component,
    CategoryHRMPhongBanComponent,
    CategoryHRMCapDoToChucComponent,
    CategoryHRMDieuKienHopDongComponent,
    CategoryHRMMayChamCongLichSuComponent,
    HRMTangCaManagementComponent,
    HRMTangCaOrdersComponent,
    HRMTangCaEmployeesComponent,
    HRMTangCaReportsComponent,
    HRMChamCongTongHopComponent,
    HrmChamCongTongHop001Component,
    HRMNhaAnFileComponent,
    HRMNhaAnThucDonComponent,
    HRMChamCongNhaAn001Component,
    HRMChamCongTheoLichComponent,
    HRMBangCongComponent,
    HRMBangCongDetailModalComponent,
    HRMNgayNghiLeComponent,
    HRMQuanLyVanPhongComponent,
    HRMQuanLyCongNhanComponent,
    HRMMyProfileComponent,
    MembershipLuongVaPhuCapComponent,
    MembershipLuongVaPhuCapModalComponent,
    HRMMembershipPhieuLuongComponent,
    HRMMembershipSalaryPerMonth001Component,
    HRMMembershipSalaryPerMonthComponent,
    HRMMembershipFinalziePayrollPerMonthComponent,
    HRMMembershipFinalziePayrollPerMonth001Component,
],
  imports: [
    BrowserModule.withServerTransition({ appId: 'serverApp' }),
    FormsModule,
    HttpClientModule,
    AppRoutingModule,
    BrowserAnimationsModule,
    MaterialModule,
    GoogleMapsModule,
    ChartsModule,
    CKEditorModule,
    TranslateModule.forRoot({
      loader: {
        provide: TranslateLoader,
        useFactory: HttpLoaderFactory,
        deps: [HttpClient],
      },
    }),
    TranslateModule,
    MatMenuModule,
  ],
  providers: [
    CookieService,
    NotificationService,
    LanguageService,
    { provide: MAT_DATE_LOCALE, useValue: 'vi-VN' }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }

