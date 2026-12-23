import { Component, OnDestroy, OnInit } from '@angular/core';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { Subscription } from 'rxjs';
import { finalize } from 'rxjs/operators';
import { HRMMembershipLuongVaPhuCapService } from 'src/app/shared/ERP/HRMMembershipLuongVaPhuCap.service';
import { Membership } from 'src/app/shared/ERP/Membership.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { BasePagination } from 'src/app/shared/ERP/BasePagination.model';
import { environment } from 'src/environments/environment';

@Component({
  selector: 'app-hrmmembership-salary-per-month',
  templateUrl: './hrmmembership-salary-per-month.component.html',
  styleUrls: ['./hrmmembership-salary-per-month.component.css']
})
export class HRMMembershipSalaryPerMonthComponent implements OnInit, OnDestroy {
  selectedMonth = new Date().getMonth() + 1;
  selectedYear = new Date().getFullYear();
  readonly months = Array.from({ length: 12 }, (_, index) => index + 1);
  readonly years = Array.from({ length: 11 }, (_, index) => new Date().getFullYear() - 5 + index);
  companyID?: number;
  companyName = '';
  companies: any[] = [];
  employees: Membership[] = [];
  filteredEmployees: Membership[] = [];
  readonly pagination = new BasePagination(0, 20, 0);
  searchText = '';
  employeeType: 'all' | 'office' | 'worker' = 'all';
  selectedEmployee?: Membership;
  safeHtml?: SafeHtml;
  loading = false;
  employeesLoading = false;
  slipLoading = false;
  errorMessage = '';
  slipErrorMessage = '';
  searched = false;
  private subscriptions = new Subscription();

  constructor(
    private salaryService: HRMMembershipLuongVaPhuCapService,
    private companyService: CompanyService,
    private sanitizer: DomSanitizer
  ) { }

  ngOnInit(): void {
    this.loading = true;
    this.subscriptions.add(this.salaryService.GetCurrentMembership().subscribe({
      next: (membership) => {
        const membershipID = Number(localStorage.getItem(environment.UserID)) || undefined;
        this.companyService.BaseParameter.MembershipID = membershipID;
        this.companyService.BaseParameter.Active = true;
        this.subscriptions.add(this.companyService.GetByMembershipID_ActiveToListAsync().subscribe({
          next: (res) => {
            this.companies = (res as BaseResult).List || [];
            const currentCompanyID = Number(membership?.companyID ?? membership?.CompanyID);
            const company = this.companies.find((item: any) => Number(item.ID) === currentCompanyID) || this.companies[0];
            this.companyID = Number(company?.ID) || undefined;
            this.companyName = company?.Name || membership?.companyName || membership?.CompanyName || '';
            if (!this.companyID) {
              this.errorMessage = 'Không tìm thấy công ty được phân quyền.';
              this.loading = false;
              return;
            }
            this.search();
          },
          error: () => {
            this.errorMessage = 'Không thể tải danh sách công ty được phân quyền.';
            this.loading = false;
          }
        }));
      },
      error: () => {
        this.errorMessage = 'Không thể tải thông tin tài khoản đăng nhập.';
        this.loading = false;
      }
    }));
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
  }

  search(): void {
    if (!this.companyID) return;
    this.errorMessage = '';
    this.slipErrorMessage = '';
    this.safeHtml = undefined;
    this.selectedEmployee = undefined;
    this.searched = true;
    const parameter = {
      CompanyID: this.companyID,
      IsOffice: this.employeeType === 'all' ? null : this.employeeType === 'office',
      SearchString: this.searchText.trim(),
      PageIndex: this.pagination.PageIndex,
      Page: this.pagination.PageIndex,
      PageSize: this.pagination.PageSize,
      Date: `${this.selectedYear}-${String(this.selectedMonth).padStart(2, '0')}-01T12:00:00.000Z`
    };
    this.employeesLoading = true;
    this.loading = true;
    this.subscriptions.add(this.salaryService.GetSalarySlipEmployees(parameter)
      .pipe(finalize(() => { this.employeesLoading = false; this.loading = false; }))
      .subscribe({
        next: (res) => {
          const result = res as BaseResult;
          this.employees = (result.List || []) as Membership[];
          this.pagination.TotalCount = Number(result.TotalCount ?? result.Count ?? this.employees.length);
          this.applyEmployeeFilter();
        },
        error: (error) => {
          this.employees = [];
          this.filteredEmployees = [];
          this.errorMessage = error?.status === 403
            ? 'Bạn không có quyền xem phiếu lương của công ty này.'
            : 'Không thể tải danh sách nhân viên. Vui lòng thử lại.';
        }
      }));
  }

  onCompanyChange(companyID: number): void {
    const company = this.companies.find(item => Number(item.ID) === Number(companyID));
    this.companyID = Number(company?.ID) || undefined;
    this.companyName = company?.Name || '';
    this.pagination.PageIndex = 0;
    this.selectedEmployee = undefined;
    this.safeHtml = undefined;
    this.search();
  }

  filterEmployees(): void {
    this.pagination.PageIndex = 0;
    this.search();
  }

  onEmployeeTypeChange(): void {
    this.pagination.PageIndex = 0;
    this.search();
  }

  onPageChange(pageIndex: number, pageSize: number): void {
    this.pagination.setPage(pageIndex, pageSize);
    this.search();
  }

  private applyEmployeeFilter(): void {
    this.filteredEmployees = [...this.employees];
  }

  viewSlip(employee: Membership): void {
    if (!this.companyID || !employee.UserName) return;
    this.selectedEmployee = employee;
    this.safeHtml = undefined;
    this.slipErrorMessage = '';
    this.slipLoading = true;
    const parameter = {
      CompanyID: this.companyID,
      SearchString: employee.UserName,
      Date: `${this.selectedYear}-${String(this.selectedMonth).padStart(2, '0')}-01T12:00:00.000Z`
    };
    this.subscriptions.add(this.salaryService.GetSalarySlipForEmployee(parameter)
      .pipe(finalize(() => this.slipLoading = false))
      .subscribe({
        next: (html) => {
          const safeDocument = html.replace(/<script\b[^>]*>[\s\S]*?<\/script\s*>/gi, '');
          this.safeHtml = this.sanitizer.bypassSecurityTrustHtml(safeDocument);
        },
        error: (error) => {
          this.slipErrorMessage = error?.status === 404
            ? 'Nhân viên chưa có dữ liệu phiếu lương trong tháng này.'
            : 'Không thể tải phiếu lương. Vui lòng thử lại.';
        }
      }));
  }
}
