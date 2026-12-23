import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { Subscription } from 'rxjs';
import { MatTableDataSource } from '@angular/material/table';
import { Sort } from '@angular/material/sort';
import { PageEvent } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { AnnualLeaveRequestService } from 'src/app/shared/RD/AnnualLeaveRequest.service';
import { AnnualLeaveRequestFilter } from 'src/app/shared/RD/AnnualLeaveRequest.model';
import { ColumnFilterOption, ColumnFilterValue } from 'src/app/table-column-filter/column-filter-option.model';
import { TableColumnFilterComponent } from 'src/app/table-column-filter/table-column-filter.component';

import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { LanguageService } from 'src/app/shared/Language.service';

@Component({
  selector: 'app-annual-leave-request',
  templateUrl: './annual-leave-request.component.html',
  styleUrls: ['./annual-leave-request.component.css'],
})
export class AnnualLeaveRequestComponent implements OnInit, OnDestroy {

  @ViewChild('EmployeeTableColumnFilter') EmployeeFilterComponent?: TableColumnFilterComponent;
  @ViewChild('DepartmentTableColumnFilter') DepartmentFilterComponent?: TableColumnFilterComponent;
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
  private readonly EmployeeOptionsPageSize = 20;
  private readonly EmployeeSearchDebounceMs = 300;
  private readonly MaximumEmployeeFilterSelectionCount = 500;
  private readonly EmployeeOptionsByValue = new Map<ColumnFilterValue, ColumnFilterOption>();
  private EmployeeOptionsPageIndex = 0;
  private EmployeeOptionsFailedLoadMore = false;
  private EmployeeOptionsSubscription: Subscription | null = null;
  private EmployeeOptionsSearchTimer: ReturnType<typeof setTimeout> | null = null;
  private DepartmentOptionsRequestId = 0;
  private ListRequestId = 0;
  PageIndex = 0;
  PageSize = 10;
  TotalCount = 0;
  SortBy = '';
  SortDirection = '';

  constructor(
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,
    public AnnualLeaveRequestService: AnnualLeaveRequestService,
    public CompanyService: CompanyService,
    public LanguageService: LanguageService,
  ) {
    this.AnnualLeaveRequestService.BaseParameter.IsOffice = undefined;
    // BaseParameter mặc định DepartmentID = 23; đặt lại để màn hình không lọc bộ phận khi vào.
    this.AnnualLeaveRequestService.BaseParameter.CategoryDepartmentID = 0;
    this.SetDefaultDateRange();
    this.CompanySearch();
  }

  ngOnInit(): void {}
  ngOnDestroy(): void {
    this.ResetColumnFiltersForScopeChange();
    this.ListRequestId++;
  }
  ngAfterViewInit() {}
  private SetDefaultDateRange(): void {
    const currentDate = new Date();
    this.AnnualLeaveRequestService.BaseParameter.DateBegin = new Date(
      currentDate.getFullYear(), currentDate.getMonth(), 1,
    );
    this.AnnualLeaveRequestService.BaseParameter.DateEnd = currentDate;
  }
  ResetFilters(): void {
    this.ResetColumnFiltersForScopeChange();
    this.AnnualLeaveRequestService.BaseParameter.IsOffice = undefined;
    this.AnnualLeaveRequestService.BaseParameter.CategoryDepartmentID = 0;
    this.AnnualLeaveRequestService.BaseParameter.SearchString = '';
    this.SetDefaultDateRange();
    this.PageIndex = 0;
    this.CompanySearch();
  }
  DateBegin(value) {
    this.AnnualLeaveRequestService.BaseParameter.DateBegin = new Date(value);
    this.PageIndex = 0;
    this.LoadDepartmentOptions();
    this.LoadEmployeeOptions();
  }
  DateEnd(value) {
    this.AnnualLeaveRequestService.BaseParameter.DateEnd = new Date(value);
    this.PageIndex = 0;
    this.LoadDepartmentOptions();
    this.LoadEmployeeOptions();
  }
  OfficeFilterChange(selectedOffice: boolean | 'all') {
    this.ResetColumnFiltersForScopeChange();
    this.AnnualLeaveRequestService.BaseParameter.IsOffice =
      selectedOffice === 'all' ? undefined : selectedOffice;
    this.AnnualLeaveRequestService.BaseParameter.CategoryDepartmentID = 0;
    this.PageIndex = 0;
    this.AnnualLeaveRequestSearch();
  }
  CompanyChange() {
    this.ResetColumnFiltersForScopeChange();
    this.AnnualLeaveRequestService.BaseParameter.CategoryDepartmentID = 0;
    this.PageIndex = 0;
    this.LoadDepartmentOptions();
    this.LoadEmployeeOptions();
  }

  ApplyEmployeeFilter(values: ColumnFilterValue[]): void {
    if (values.length > this.MaximumEmployeeFilterSelectionCount) {
      this.EmployeeFilterError = this.LanguageService.TranslateService.instant(
        'hrm-nghi-phep.overview.messages.employeeFilterLimitExceeded',
        { maximum: this.MaximumEmployeeFilterSelectionCount },
      );
      return;
    }
    this.EmployeeFilterSelection = values.map(value =>
      this.EmployeeOptionsByValue.get(value)
      || this.EmployeeFilterSelection.find(option => option.value === value)
      || { value, label: String(value) });
    this.PageIndex = 0;
    this.AnnualLeaveRequestSearch(false);
  }

  ApplyDepartmentFilter(values: ColumnFilterValue[]): void {
    const options = [...this.DepartmentFilterOptions, ...this.DepartmentFilterSelection];
    this.DepartmentFilterSelection = values.map(value =>
      options.find(option => option.value === value) || { value, label: String(value) });
    this.LoadEmployeeOptions();
    this.PageIndex = 0;
    this.AnnualLeaveRequestSearch(false);
  }
  PageChange(pageEvent: PageEvent): void {
    this.PageIndex = pageEvent.pageIndex;
    this.PageSize = pageEvent.pageSize;
    this.AnnualLeaveRequestSearch(false);
  }
  SortChange(sort: Sort): void {
    this.SortBy = sort.direction ? sort.active : '';
    this.SortDirection = sort.direction || '';
    this.PageIndex = 0;
    this.AnnualLeaveRequestSearch(false);
  }
  LoadDepartmentOptions() {
    const requestId = ++this.DepartmentOptionsRequestId;
    this.DepartmentFilterOptions = [];
    this.DepartmentFilterError = '';
    this.DepartmentFilterLoading = false;
    if (!this.AnnualLeaveRequestService.BaseParameter.CompanyID) {
      return;
    }
    this.DepartmentFilterLoading = true;
    const filter = this.BuildFilter();
    filter.CategoryDepartmentID = 0;
    filter.DepartmentIds = undefined;
    filter.EmployeeCodes = undefined;
    this.AnnualLeaveRequestService.GetDepartmentOptionsAsync(filter).subscribe(
      options => {
        if (requestId !== this.DepartmentOptionsRequestId) {
          return;
        }
        this.DepartmentFilterOptions = (options || [])
          .filter(option => option.Id != null)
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
          'hrm-nghi-phep.overview.messages.loadDepartmentFailed',
        );
        this.DepartmentFilterLoading = false;
      },
    );
  }

  EmployeeFilterSearchChanged(searchText: string): void {
    this.EmployeeFilterSearch = searchText;
    this.EmployeeOptionsSubscription?.unsubscribe();
    if (this.EmployeeOptionsSearchTimer) {
      clearTimeout(this.EmployeeOptionsSearchTimer);
    }
    this.EmployeeFilterOptions = [];
    this.EmployeeFilterHasMore = false;
    this.EmployeeFilterError = '';
    this.EmployeeFilterLoading = true;
    this.EmployeeOptionsFailedLoadMore = false;
    this.EmployeeOptionsSearchTimer = setTimeout(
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
      clearTimeout(this.EmployeeOptionsSearchTimer);
      this.EmployeeOptionsSearchTimer = null;
    }
    this.EmployeeOptionsSubscription?.unsubscribe();
    const pageIndex = loadMore ? this.EmployeeOptionsPageIndex + 1 : 0;
    this.EmployeeFilterError = '';
    this.EmployeeFilterLoading = false;
    if (!loadMore) {
      this.EmployeeOptionsPageIndex = 0;
      this.EmployeeFilterOptions = [];
      this.EmployeeFilterHasMore = false;
    }
    const filter = this.BuildFilter();
    if (!filter.CompanyID) {
      return;
    }
    filter.EmployeeCodes = undefined;
    filter.EmployeeSearchString = this.EmployeeFilterSearch.trim() || undefined;
    filter.PageIndex = pageIndex;
    filter.PageSize = this.EmployeeOptionsPageSize;
    this.EmployeeFilterLoading = true;
    this.EmployeeOptionsFailedLoadMore = loadMore;
    this.EmployeeOptionsSubscription = this.AnnualLeaveRequestService.GetEmployeeOptionsAsync(filter).subscribe(
      response => {
        if (response.StatusCode && response.StatusCode >= 400) {
          this.SetEmployeeOptionsError();
          return;
        }
        const options = (response.List || []).map(option => ({
          value: option.EmployeeCode,
          label: option.EmployeeName
            ? `${option.EmployeeCode} — ${option.EmployeeName}` : option.EmployeeCode,
          keywords: option.EmployeeName || '',
        }));
        options.forEach(option => this.EmployeeOptionsByValue.set(option.value, option));
        this.EmployeeFilterOptions = loadMore ? [...this.EmployeeFilterOptions, ...options] : options;
        this.EmployeeOptionsPageIndex = pageIndex;
        this.EmployeeFilterHasMore = (pageIndex + 1) * this.EmployeeOptionsPageSize < (response.Count || 0);
        this.EmployeeOptionsFailedLoadMore = false;
      },
      () => this.SetEmployeeOptionsError(),
      () => this.EmployeeFilterLoading = false,
    );
  }

  private SetEmployeeOptionsError(): void {
    this.EmployeeFilterLoading = false;
    this.EmployeeFilterError = this.LanguageService.TranslateService.instant(
      'hrm-nghi-phep.overview.messages.loadEmployeeOptionsFailed',
    );
  }

  private ResetColumnFiltersForScopeChange(): void {
    if (this.EmployeeFilterComponent?.IsOpen) {
      this.EmployeeFilterComponent.ClosePanel();
    }
    if (this.DepartmentFilterComponent?.IsOpen) {
      this.DepartmentFilterComponent.ClosePanel();
    }
    if (this.EmployeeOptionsSearchTimer) {
      clearTimeout(this.EmployeeOptionsSearchTimer);
    }
    this.EmployeeOptionsSearchTimer = null;
    this.EmployeeOptionsSubscription?.unsubscribe();
    this.DepartmentOptionsRequestId++;
    this.EmployeeOptionsByValue.clear();
    this.EmployeeFilterSelection = [];
    this.DepartmentFilterSelection = [];
    this.EmployeeFilterSearch = '';
    this.EmployeeFilterOptions = [];
    this.DepartmentFilterOptions = [];
    this.EmployeeFilterHasMore = false;
    this.EmployeeFilterLoading = false;
    this.DepartmentFilterLoading = false;
    this.EmployeeFilterError = '';
    this.DepartmentFilterError = '';
    this.EmployeeOptionsPageIndex = 0;
    this.EmployeeOptionsFailedLoadMore = false;
  }
  CompanySearch() {
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      (res) => {
        this.CompanyService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        if (this.CompanyService.ListFilter && this.CompanyService.ListFilter.length > 0) {
          this.AnnualLeaveRequestService.BaseParameter.CompanyID = this.CompanyService.ListFilter[0].ID;
          this.AnnualLeaveRequestSearch();
        }
      },
      (err) => {},
      () => {},
    );
  }
  SearchWithOptions(): void {
    this.PageIndex = 0;
    this.AnnualLeaveRequestSearch();
  }

  AnnualLeaveRequestSearch(refreshOptions = true) {
    if (refreshOptions) {
      this.LoadDepartmentOptions();
      this.LoadEmployeeOptions();
    }
    this.AnnualLeaveRequestService.IsShowLoading = true;
    const requestId = ++this.ListRequestId;
    this.AnnualLeaveRequestService.GetPagedListAsync(this.BuildFilter()).subscribe(
      (res) => {
        if (requestId !== this.ListRequestId) {
          return;
        }
        const result = res as BaseResult;
        this.AnnualLeaveRequestService.List = result.List || [];
        this.AnnualLeaveRequestService.ListFilter = result.ListFilter || [];
        this.TotalCount = result.Count ?? 0;
        this.AnnualLeaveRequestService.DataSource = new MatTableDataSource(this.AnnualLeaveRequestService.List);
      },
      () => {
        if (requestId === this.ListRequestId) {
          this.AnnualLeaveRequestService.IsShowLoading = false;
        }
      },
      () => {
        if (requestId === this.ListRequestId) {
          this.AnnualLeaveRequestService.IsShowLoading = false;
        }
      },
    );
  }

  private BuildFilter(): AnnualLeaveRequestFilter {
    const baseParameter = this.AnnualLeaveRequestService.BaseParameter;
    const filter = new AnnualLeaveRequestFilter();
    filter.CompanyID = baseParameter.CompanyID ?? 0;
    filter.DateBegin = baseParameter.DateBegin;
    filter.DateEnd = baseParameter.DateEnd;
    filter.SearchString = baseParameter.SearchString;
    filter.IsOffice = baseParameter.IsOffice;
    filter.CategoryDepartmentID = baseParameter.CategoryDepartmentID;
    filter.EmployeeCodes = this.EmployeeFilterSelection.length
      ? this.EmployeeFilterSelection.map(option => String(option.value)) : undefined;
    filter.DepartmentIds = this.DepartmentFilterSelection.length
      ? this.DepartmentFilterSelection.map(option => Number(option.value)) : undefined;
    filter.PageIndex = this.PageIndex;
    filter.PageSize = this.PageSize;
    filter.SortBy = this.SortBy;
    filter.SortDirection = this.SortDirection;

    return filter;
  }

  GetRadAnnualLeaveUrl(annualLeaveRequestId: number, isWorker: boolean): string {
    return isWorker
      ? `${environment.RADWebURL}AnnualLeaveWorker/Detail/${annualLeaveRequestId}`
      : `${environment.RADWebURL}AnnualLeave/AnnualLeaveDetail/${annualLeaveRequestId}`;
  }

  AnnualLeaveRequestExcel() {
    this.AnnualLeaveRequestService.IsShowLoading = true;
    this.AnnualLeaveRequestService.GetByCompanyID_DateBegin_DateEnd_SearchStringToExcelAsync(this.BuildFilter()).subscribe(
      excelDownload => this.DownloadExcelFile(excelDownload.Blob, excelDownload.FileName),
      () => {
        this.NotificationService.warn(
          this.LanguageService.TranslateService.instant('hrm-nghi-phep.requests.messages.exportFailed'),
        );
        this.AnnualLeaveRequestService.IsShowLoading = false;
      },
      () => {
        this.AnnualLeaveRequestService.IsShowLoading = false;
      },
    );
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
}
