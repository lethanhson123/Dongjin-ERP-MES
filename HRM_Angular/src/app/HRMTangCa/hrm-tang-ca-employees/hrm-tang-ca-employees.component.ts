import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { Subscription } from 'rxjs';
import { MatTableDataSource } from '@angular/material/table';
import { PageEvent } from '@angular/material/paginator';
import { Sort } from '@angular/material/sort';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { Company } from 'src/app/shared/ERP/Company.model';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { NotificationService } from 'src/app/shared/Notification.service';
import { environment } from 'src/environments/environment';
import { LanguageService } from 'src/app/shared/Language.service';
import { ApprovalOvertimeEmployeeService } from 'src/app/shared/RD/ApprovalOvertimeEmployee.service';
import {
  HRMTangCaEmployee,
  HRMTangCaEmployeeFilter,
  HRMTangCaEmployeeOptionsFilter,
} from 'src/app/shared/RD/HRMTangCaOrder.model';
import { ColumnFilterOption, ColumnFilterValue } from 'src/app/table-column-filter/column-filter-option.model';
import { TableColumnFilterComponent } from 'src/app/table-column-filter/table-column-filter.component';

@Component({
  selector: 'app-hrm-tang-ca-employees',
  templateUrl: './hrm-tang-ca-employees.component.html',
  styleUrls: ['./hrm-tang-ca-employees.component.css'],
})
export class HRMTangCaEmployeesComponent implements OnInit, OnDestroy {
  @ViewChild('EmployeeTableColumnFilter') EmployeeFilterComponent?: TableColumnFilterComponent;
  @ViewChild('DepartmentTableColumnFilter') DepartmentFilterComponent?: TableColumnFilterComponent;
  @ViewChild('RequestDepartmentTableColumnFilter') RequestDepartmentFilterComponent?: TableColumnFilterComponent;
  FromDate: string = '';
  ToDate: string = '';
  CompanyID: number = 0;
  EmployeeFilterOptions: ColumnFilterOption[] = [];
  EmployeeFilterSelection: ColumnFilterOption[] = [];
  EmployeeFilterSearch = '';
  EmployeeFilterLoading = false;
  EmployeeFilterError = '';
  EmployeeFilterHasMore = false;
  DepartmentFilterOptions: ColumnFilterOption[] = [];
  DepartmentFilterSelection: ColumnFilterOption[] = [];
  DepartmentFilterLoading = false;
  DepartmentFilterError = '';
  RequestDepartmentFilterOptions: ColumnFilterOption[] = [];
  RequestDepartmentFilterSelection: ColumnFilterOption[] = [];
  RequestDepartmentFilterLoading = false;
  RequestDepartmentFilterError = '';
  ErrorMessage = '';
  private readonly EmployeeOptionsPageSize = 20;
  private readonly EmployeeSearchDebounceMs = 300;
  private readonly MaximumEmployeeFilterSelectionCount = 500;
  private readonly EmployeeOptionsByValue = new Map<ColumnFilterValue, ColumnFilterOption>();
  private EmployeeOptionsPage = 1;
  private EmployeeOptionsFailedLoadMore = false;
  private EmployeeOptionsSubscription: Subscription | null = null;
  private EmployeeOptionsSearchTimer: number | null = null;
  private CompanySubscription: Subscription | null = null;
  private DepartmentOptionsRequestId = 0;
  private RequestOptionsRequestId = 0;
  private EmployeeListRequestId = 0;
  EmployeeSearchString: string = '';
  EmployeeIsOffice: boolean | 'all' = 'all';
  EmployeePageIndex: number = 0;
  EmployeePageSize: number = 10;
  EmployeeTotalCount: number = 0;
  EmployeeSortBy: string = 'EmployeeCode';
  EmployeeSortDirection: 'asc' | 'desc' = 'asc';
  IsEmployeeExporting: boolean = false;
  EmployeeColumns: string[] = ['No', 'EmployeeCode', 'EmployeeName', 'Department', 'Division', 'RequestCode', 'RequestDepartment', 'OvertimeDate', 'StartTime', 'EndTime', 'TotalHours', 'CompletedDate', 'Note'];
  EmployeeDataSource: MatTableDataSource<HRMTangCaEmployee> = new MatTableDataSource<HRMTangCaEmployee>([]);

  constructor(
    public CompanyService: CompanyService,
    public LanguageService: LanguageService,
    public NotificationService: NotificationService,
    public ApprovalOvertimeEmployeeService: ApprovalOvertimeEmployeeService,
  ) {}

  ngOnInit(): void {
    const currentDate = new Date();
    const firstDayOfCurrentMonth = new Date(currentDate.getFullYear(), currentDate.getMonth(), 1);
    this.FromDate = this.FormatDate(firstDayOfCurrentMonth);
    this.ToDate = this.FormatDate(currentDate);
    this.CompanySearch();
  }

  ngOnDestroy(): void {
    this.ResetColumnFiltersForScopeChange();
    this.CompanySubscription?.unsubscribe();
    this.EmployeeListRequestId++;
  }

  CompanySearch() {
    this.CompanyService.BaseParameter.Active = true;
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanySubscription?.unsubscribe();
    this.CompanySubscription = this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      res => {
        const companyList = ((res as BaseResult).List || []) as Company[];
        this.CompanyService.ListFilter = companyList.sort((firstCompany, secondCompany) =>
          firstCompany.SortOrder > secondCompany.SortOrder ? 1 : -1
        );

        this.CompanyID = this.CompanyService.ListFilter.length > 0
          ? this.CompanyService.ListFilter[0].ID
          : 0;
        this.EmployeeScopeChange();
        if (this.CompanyID > 0) {
          this.SearchEmployees();
        }
      }
    );
  }

  EmployeeCompanyChange() {
    this.EmployeeScopeChange();
    this.SearchEmployees();
  }

  EmployeeOfficeChange(selectedOffice: boolean | 'all') {
    this.EmployeeIsOffice = selectedOffice;
    this.EmployeeScopeChange();
    this.SearchEmployees();
  }

  LoadRequestDepartmentOptions(): void {
    const requestId = ++this.RequestOptionsRequestId;
    this.RequestDepartmentFilterOptions = [];
    this.RequestDepartmentFilterError = '';
    this.RequestDepartmentFilterLoading = false;
    if (this.CompanyID <= 0 || this.IsInvalidDateRange()) {
      return;
    }
    const filter = this.BuildEmployeeFilter();
    filter.RequestDepartmentId = undefined;
    filter.RequestDepartmentIds = undefined;
    this.RequestDepartmentFilterLoading = true;
    this.ApprovalOvertimeEmployeeService.GetEmployeeRequestDepartmentOptionsAsync(filter).subscribe(
      options => {
        if (requestId !== this.RequestOptionsRequestId) {
          return;
        }
        this.RequestDepartmentFilterOptions = (options || []).filter(option => option.Id != null)
          .map(option => ({
            value: option.Id,
            label: option.LocalizedName || option.Name,
            keywords: option.Name,
          }));
        this.RequestDepartmentFilterLoading = false;
      },
      () => {
        if (requestId !== this.RequestOptionsRequestId) {
          return;
        }
        this.RequestDepartmentFilterError = this.LanguageService.TranslateService.instant(
          'hrm-tang-ca.loadRequestDepartmentsFailed',
        );
        this.RequestDepartmentFilterLoading = false;
      }
    );
  }

  EmployeeScopeChange(): void {
    this.ResetColumnFiltersForScopeChange();
    this.LoadDepartmentOptions();
    this.LoadRequestDepartmentOptions();
    this.LoadEmployeeOptions();
  }

  SearchWithOptions(): void {
    if (this.IsInvalidDateRange()) {
      this.ShowInvalidDateRangeWarning();
      return;
    }
    this.LoadDepartmentOptions();
    this.LoadRequestDepartmentOptions();
    this.LoadEmployeeOptions();
    this.SearchEmployees();
  }

  LoadDepartmentOptions(): void {
    const requestId = ++this.DepartmentOptionsRequestId;
    this.DepartmentFilterOptions = [];
    this.DepartmentFilterLoading = false;
    this.DepartmentFilterError = '';
    if (this.CompanyID <= 0 || this.IsInvalidDateRange()) {
      return;
    }
    const filter = this.BuildEmployeeFilter();
    filter.DepartmentIds = undefined;
    filter.EmployeeCodes = undefined;
    this.DepartmentFilterLoading = true;
    this.ApprovalOvertimeEmployeeService.GetEmployeeDepartmentOptionsAsync(filter).subscribe(
      options => {
        if (requestId !== this.DepartmentOptionsRequestId) {
          return;
        }
        this.DepartmentFilterOptions = (options || []).filter(option => option.Id != null)
          .map(option => ({
            value: option.Id,
            label: option.LocalizedName || option.Name,
            keywords: option.Name,
          }));
        this.DepartmentFilterLoading = false;
      },
      () => {
        if (requestId !== this.DepartmentOptionsRequestId) {
          return;
        }
        this.DepartmentFilterError = this.LanguageService.TranslateService.instant(
          'hrm-tang-ca.loadEmployeeDepartmentsFailed',
        );
        this.DepartmentFilterLoading = false;
      },
    );
  }

  ApplyEmployeeFilter(values: ColumnFilterValue[]): void {
    this.ErrorMessage = '';
    if (values.length > this.MaximumEmployeeFilterSelectionCount) {
      this.ErrorMessage = this.LanguageService.TranslateService.instant(
        'hrm-tang-ca.employeeFilterLimitExceeded', { maximum: this.MaximumEmployeeFilterSelectionCount },
      );
      return;
    }
    this.EmployeeFilterSelection = values.map(value =>
      this.EmployeeOptionsByValue.get(value)
      || this.EmployeeFilterSelection.find(option => option.value === value)
      || { value, label: String(value) });
    this.LoadRequestDepartmentOptions();
    this.SearchEmployees();
  }

  ApplyDepartmentFilter(values: ColumnFilterValue[]): void {
    const options = [...this.DepartmentFilterOptions, ...this.DepartmentFilterSelection];
    this.DepartmentFilterSelection = values.map(value =>
      options.find(option => option.value === value) || { value, label: String(value) });
    this.LoadEmployeeOptions();
    this.LoadRequestDepartmentOptions();
    this.SearchEmployees();
  }

  ApplyRequestDepartmentFilter(values: ColumnFilterValue[]): void {
    const options = [...this.RequestDepartmentFilterOptions, ...this.RequestDepartmentFilterSelection];
    this.RequestDepartmentFilterSelection = values.map(value =>
      options.find(option => option.value === value) || { value, label: String(value) });
    this.LoadDepartmentOptions();
    this.LoadEmployeeOptions();
    this.SearchEmployees();
  }

  EmployeeFilterSearchChanged(searchText: string): void {
    this.EmployeeFilterSearch = searchText;
    this.EmployeeOptionsSubscription?.unsubscribe();
    if (this.EmployeeOptionsSearchTimer) {
      window.clearTimeout(this.EmployeeOptionsSearchTimer);
    }
    this.EmployeeFilterOptions = [];
    this.EmployeeFilterHasMore = false;
    this.EmployeeFilterError = '';
    this.EmployeeFilterLoading = true;
    this.EmployeeOptionsFailedLoadMore = false;
    this.EmployeeOptionsSearchTimer = window.setTimeout(
      () => this.LoadEmployeeOptions(), this.EmployeeSearchDebounceMs,
    );
  }

  LoadMoreEmployeeOptions(): void {
    if (!this.EmployeeFilterLoading && this.EmployeeFilterHasMore) {
      this.LoadEmployeeOptions(true);
    }
  }

  RetryEmployeeOptions(): void {
    this.LoadEmployeeOptions(this.EmployeeOptionsFailedLoadMore);
  }

  private LoadEmployeeOptions(loadMore = false): void {
    if (this.EmployeeOptionsSearchTimer) {
      window.clearTimeout(this.EmployeeOptionsSearchTimer);
      this.EmployeeOptionsSearchTimer = null;
    }
    this.EmployeeOptionsSubscription?.unsubscribe();
    const page = loadMore ? this.EmployeeOptionsPage + 1 : 1;
    this.EmployeeFilterLoading = false;
    this.EmployeeFilterError = '';
    if (!loadMore) {
      this.EmployeeOptionsPage = 1;
      this.EmployeeFilterOptions = [];
      this.EmployeeFilterHasMore = false;
    }
    if (this.CompanyID <= 0 || this.IsInvalidDateRange()) {
      return;
    }
    const filter: HRMTangCaEmployeeOptionsFilter = {
      ...this.BuildEmployeeFilter(),
      EmployeeCodes: undefined,
      EmployeeSearchString: this.EmployeeFilterSearch.trim() || undefined,
      Page: page,
      PageSize: this.EmployeeOptionsPageSize,
    };
    this.EmployeeFilterLoading = true;
    this.EmployeeOptionsFailedLoadMore = loadMore;
    this.EmployeeOptionsSubscription = this.ApprovalOvertimeEmployeeService.GetEmployeeOptionsAsync(filter).subscribe(
      response => {
        const options = (response.Items || []).map(option => ({
          value: option.EmployeeCode,
          label: option.EmployeeName
            ? `${option.EmployeeCode} — ${option.EmployeeName}` : option.EmployeeCode,
          keywords: option.EmployeeName || '',
        }));
        options.forEach(option => this.EmployeeOptionsByValue.set(option.value, option));
        this.EmployeeFilterOptions = loadMore ? [...this.EmployeeFilterOptions, ...options] : options;
        this.EmployeeOptionsPage = page;
        this.EmployeeFilterHasMore = page * this.EmployeeOptionsPageSize < (response.TotalCount || 0);
        this.EmployeeOptionsFailedLoadMore = false;
      },
      () => {
        this.EmployeeFilterError = this.LanguageService.TranslateService.instant('hrm-tang-ca.loadEmployeeOptionsFailed');
        this.EmployeeFilterLoading = false;
      },
      () => this.EmployeeFilterLoading = false,
    );
  }

  private ResetColumnFiltersForScopeChange(): void {
    if (this.EmployeeFilterComponent?.IsOpen) {
      this.EmployeeFilterComponent.ClosePanel();
    }
    if (this.DepartmentFilterComponent?.IsOpen) {
      this.DepartmentFilterComponent.ClosePanel();
    }
    if (this.RequestDepartmentFilterComponent?.IsOpen) {
      this.RequestDepartmentFilterComponent.ClosePanel();
    }
    if (this.EmployeeOptionsSearchTimer) {
      window.clearTimeout(this.EmployeeOptionsSearchTimer);
    }
    this.EmployeeOptionsSearchTimer = null;
    this.EmployeeOptionsSubscription?.unsubscribe();
    this.DepartmentOptionsRequestId++;
    this.RequestOptionsRequestId++;
    this.EmployeeOptionsByValue.clear();
    this.EmployeeFilterSelection = [];
    this.DepartmentFilterSelection = [];
    this.RequestDepartmentFilterSelection = [];
    this.EmployeeFilterSearch = '';
    this.EmployeeFilterOptions = [];
    this.DepartmentFilterOptions = [];
    this.RequestDepartmentFilterOptions = [];
    this.EmployeeFilterHasMore = false;
    this.EmployeeFilterLoading = false;
    this.DepartmentFilterLoading = false;
    this.RequestDepartmentFilterLoading = false;
    this.EmployeeFilterError = '';
    this.DepartmentFilterError = '';
    this.RequestDepartmentFilterError = '';
    this.ErrorMessage = '';
    this.EmployeeOptionsPage = 1;
    this.EmployeeOptionsFailedLoadMore = false;
  }

  FormatHoursToTime(decimalHours: number | null | undefined): string {
    if (decimalHours == null || !Number.isFinite(decimalHours) || decimalHours <= 0) {
      return '00:00';
    }

    const totalMinutes = Math.round(decimalHours * 60);
    const hours = Math.floor(totalMinutes / 60);
    const minutes = totalMinutes % 60;
    return `${hours}:${String(minutes).padStart(2, '0')}`;
  }

  SearchEmployees(resetPage: boolean = true) {
    const requestId = ++this.EmployeeListRequestId;
    this.ErrorMessage = '';
    if (this.IsInvalidDateRange()) {
      this.ApprovalOvertimeEmployeeService.IsShowLoading = false;
      this.ShowInvalidDateRangeWarning();
      return;
    }

    if (resetPage) {
      this.EmployeePageIndex = 0;
    }

    if (this.CompanyID <= 0) {
      this.EmployeeDataSource.data = [];
      this.EmployeeTotalCount = 0;
      this.ApprovalOvertimeEmployeeService.IsShowLoading = false;
      return;
    }

    const filter = this.BuildEmployeeFilter();

    this.ApprovalOvertimeEmployeeService.IsShowLoading = true;
    this.ApprovalOvertimeEmployeeService.GetApprovedEmployeesToListAsync(filter).subscribe(
      result => {
        if (requestId !== this.EmployeeListRequestId) {
          return;
        }
        this.EmployeeDataSource.data = result.Items || [];
        this.EmployeeTotalCount = result.TotalCount || 0;
      },
      error => {
        if (requestId !== this.EmployeeListRequestId) {
          return;
        }
        console.error('Không thể tải danh sách tăng ca theo nhân viên.', error);
        this.EmployeeDataSource.data = [];
        this.EmployeeTotalCount = 0;
        this.ErrorMessage = error.status === 400 && error.error?.Message
          ? error.error.Message
          : this.LanguageService.TranslateService.instant('hrm-tang-ca.loadEmployeesFailed');
        this.ApprovalOvertimeEmployeeService.IsShowLoading = false;
      },
      () => {
        if (requestId === this.EmployeeListRequestId) {
          this.ApprovalOvertimeEmployeeService.IsShowLoading = false;
        }
      }
    );
  }

  ExportEmployees() {
    if (this.IsInvalidDateRange()) {
      this.ShowInvalidDateRangeWarning();
      return;
    }

    if (this.CompanyID <= 0 || this.IsEmployeeExporting) {
      return;
    }

    const companyCode = this.GetSelectedCompanyCode();
    this.IsEmployeeExporting = true;
    this.ApprovalOvertimeEmployeeService.ExportApprovedEmployeesAsync(this.BuildEmployeeFilter(), companyCode).subscribe(
      excelDownload => this.DownloadExcelFile(excelDownload.Blob, excelDownload.FileName),
      error => {
        console.error('Không thể xuất chi tiết tăng ca ra Excel.', error);
        this.ShowExportError(error.status);
        this.IsEmployeeExporting = false;
      },
      () => {
        this.IsEmployeeExporting = false;
      }
    );
  }

  EmployeePageChange(pageEvent: PageEvent) {
    this.EmployeePageIndex = pageEvent.pageIndex;
    this.EmployeePageSize = pageEvent.pageSize;
    this.SearchEmployees(false);
  }

  EmployeeSortChange(sort: Sort) {
    this.EmployeeSortBy = sort.active || 'EmployeeCode';
    this.EmployeeSortDirection = sort.direction === 'desc' ? 'desc' : 'asc';
    this.SearchEmployees();
  }

  ResetEmployeeFilters() {
    const currentDate = new Date();
    const firstDayOfCurrentMonth = new Date(currentDate.getFullYear(), currentDate.getMonth(), 1);
    this.FromDate = this.FormatDate(firstDayOfCurrentMonth);
    this.ToDate = this.FormatDate(currentDate);
    this.EmployeeIsOffice = 'all';
    this.EmployeeSearchString = '';
    this.EmployeeSortBy = 'EmployeeCode';
    this.EmployeeSortDirection = 'asc';
    this.EmployeeScopeChange();
    this.SearchEmployees();
  }

  GetRadApprovalUrl(approvalRequestId: number): string {
    return `${environment.RADWebURL}ApprovalOvertime/Detail/${approvalRequestId}`;
  }

  private BuildEmployeeFilter(): HRMTangCaEmployeeFilter {
    const filter = new HRMTangCaEmployeeFilter();
    filter.CompanyId = this.CompanyID;
    filter.FromDate = this.FromDate || undefined;
    filter.ToDate = this.ToDate || undefined;
    filter.DepartmentIds = this.DepartmentFilterSelection.length
      ? this.DepartmentFilterSelection.map(option => Number(option.value)) : undefined;
    filter.EmployeeCodes = this.EmployeeFilterSelection.length
      ? this.EmployeeFilterSelection.map(option => String(option.value)) : undefined;
    filter.RequestDepartmentIds = this.RequestDepartmentFilterSelection.length
      ? this.RequestDepartmentFilterSelection.map(option => Number(option.value)) : undefined;
    filter.IsOffice = this.EmployeeIsOffice === 'all' ? undefined : this.EmployeeIsOffice;
    filter.Keyword = this.EmployeeSearchString.trim() || undefined;
    filter.SortBy = this.EmployeeSortBy;
    filter.SortDirection = this.EmployeeSortDirection;
    filter.Page = this.EmployeePageIndex + 1;
    filter.PageSize = this.EmployeePageSize;
    return filter;
  }

  private IsInvalidDateRange(): boolean {
    return !!this.FromDate && !!this.ToDate && this.FromDate > this.ToDate;
  }

  private ShowInvalidDateRangeWarning() {
    this.NotificationService.warn(
      this.LanguageService.TranslateService.instant('hrm-tang-ca.invalidDateRange')
    );
  }

  private GetSelectedCompanyCode(): string {
    const selectedCompany = (this.CompanyService.ListFilter || [])
      .find(company => company.ID === this.CompanyID);
    return selectedCompany?.Code || '';
  }

  private DownloadExcelFile(fileBlob: Blob, fileName: string) {
    const downloadUrl = URL.createObjectURL(fileBlob);
    const downloadLink = document.createElement('a');
    downloadLink.href = downloadUrl;
    downloadLink.download = fileName;
    document.body.appendChild(downloadLink);
    downloadLink.click();
    document.body.removeChild(downloadLink);
    window.setTimeout(() => URL.revokeObjectURL(downloadUrl), 0);
  }

  private ShowExportError(statusCode: number) {
    const messageKey = statusCode === 404
      ? 'hrm-tang-ca.exportNoData'
      : 'hrm-tang-ca.exportFailed';
    this.NotificationService.warn(this.LanguageService.TranslateService.instant(messageKey));
  }

  private FormatDate(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  }
}
