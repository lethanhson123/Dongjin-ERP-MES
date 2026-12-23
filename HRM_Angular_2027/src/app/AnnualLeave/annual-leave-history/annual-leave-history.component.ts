import { AfterViewInit, Component, OnDestroy, ViewChild } from '@angular/core';
import { Subscription } from 'rxjs';
import { PageEvent } from '@angular/material/paginator';
import { Sort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { NotificationService } from 'src/app/shared/Notification.service';
import { LanguageService } from 'src/app/shared/Language.service';
import {
  AnnualLeaveBalanceHistory,
  AnnualLeaveBalanceHistoryFilter,
  AnnualLeaveBalanceHistoryEmployeeOptionsFilter,
} from 'src/app/shared/RD/AnnualLeaveBalanceHistory.model';
import { AnnualLeaveBalanceHistoryService } from 'src/app/shared/RD/AnnualLeaveBalanceHistory.service';
import { ColumnFilterOption, ColumnFilterValue } from 'src/app/table-column-filter/column-filter-option.model';
import { TableColumnFilterComponent } from 'src/app/table-column-filter/table-column-filter.component';

@Component({
  selector: 'app-annual-leave-history',
  templateUrl: './annual-leave-history.component.html',
  styleUrls: ['./annual-leave-history.component.css'],
})
export class AnnualLeaveHistoryComponent implements AfterViewInit, OnDestroy {
  @ViewChild('EmployeeTableColumnFilter') EmployeeFilterComponent?: TableColumnFilterComponent;
  @ViewChild('DepartmentTableColumnFilter') DepartmentFilterComponent?: TableColumnFilterComponent;
  @ViewChild('ChangeTypeTableColumnFilter') ChangeTypeFilterComponent?: TableColumnFilterComponent;
  DisplayColumns: string[] = [
    'No',
    'EmployeeCode',
    'EmployeeName',
    'DepartmentName',
    'ChangeType',
    'OldBalance',
    'ChangeAmount',
    'NewBalance',
    'Reason',
    'CreatedDate',
    'CreatedBy',
  ];

  FromDate = '';
  ToDate = '';
  SelectedCompanyID = 0;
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
  readonly ChangeTypeFilterOptions: ColumnFilterOption[] = [
    'MONTHLY_ACCRUAL',
    'SENIORITY_ACCRUAL',
    'MANUAL_ADJUST',
    'INITIAL_IMPORT',
    'OPENING_BALANCE',
  ].map(changeType => ({ value: changeType, label: changeType }));
  ChangeTypeFilterSelection: ColumnFilterOption[] = [];
  private readonly EmployeeOptionsPageSize = 20;
  private readonly EmployeeSearchDebounceMs = 300;
  private readonly MaximumEmployeeFilterSelectionCount = 500;
  private readonly EmployeeOptionsByValue = new Map<ColumnFilterValue, ColumnFilterOption>();
  private EmployeeOptionsPageIndex = 0;
  private EmployeeOptionsFailedLoadMore = false;
  private EmployeeOptionsSubscription: Subscription | null = null;
  private EmployeeOptionsSearchTimer: number | null = null;
  private DepartmentOptionsRequestId = 0;
  private ListRequestId = 0;
  private InitializationTimer: number | null = null;
  private CompanySubscription: Subscription | null = null;
  SelectedIsOffice: boolean | null = null;
  SelectedIsOfficeOption: boolean | 'all' = 'all';
  SearchString = '';
  SortBy = 'CreatedDate';
  SortDirection: 'asc' | 'desc' = 'desc';
  IsLoading = true;
  NoDataKey = 'hrm-nghi-phep.balance.historyColumns.noData';
  ErrorMessage = '';
  PageIndex = 0;
  PageSize = 10;
  TotalCount = 0;
  DataSource = new MatTableDataSource<AnnualLeaveBalanceHistory>([]);

  constructor(
    public AnnualLeaveBalanceHistoryService: AnnualLeaveBalanceHistoryService,
    public CompanyService: CompanyService,
    public NotificationService: NotificationService,
    public LanguageService: LanguageService,
  ) {
    this.SetDefaultDateRange();
  }

  ngAfterViewInit(): void {
    this.InitializationTimer = window.setTimeout(() => this.CompanySearch());
  }

  ngOnDestroy(): void {
    if (this.InitializationTimer) {
      window.clearTimeout(this.InitializationTimer);
    }
    this.ResetColumnFiltersForScopeChange();
    this.CompanySubscription?.unsubscribe();
    this.ListRequestId++;
  }

  CompanySearch(): void {
    this.CompanySubscription?.unsubscribe();
    this.CompanyService.ListFilter = [];
    this.IsLoading = true;
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanySubscription = this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      response => {
        const result = response as BaseResult;
        if (result.StatusCode && result.StatusCode >= 400) {
          this.HandleCompanyLoadFailure();
          return;
        }

        this.CompanyService.ListFilter = (result.List || []).sort((firstCompany, secondCompany) =>
          firstCompany.SortOrder > secondCompany.SortOrder ? 1 : -1);
        if (this.CompanyService.ListFilter.length === 0) {
          this.DataSource.data = [];
          this.TotalCount = 0;
          this.NoDataKey = 'hrm-nghi-phep.overview.messages.noCompany';
          this.IsLoading = false;
          return;
        }

        this.SelectedCompanyID = this.CompanyService.ListFilter[0].ID;
        this.LoadDepartmentOptions();
        this.LoadEmployeeOptions();
        this.Search();
      },
      () => this.HandleCompanyLoadFailure(),
    );
  }

  private HandleCompanyLoadFailure(): void {
    this.CompanyService.ListFilter = [];
    this.DataSource.data = [];
    this.TotalCount = 0;
    this.NoDataKey = 'hrm-nghi-phep.overview.messages.loadCompanyFailed';
    this.IsLoading = false;
    this.NotificationService.warn(
      this.LanguageService.TranslateService.instant('hrm-nghi-phep.overview.messages.loadCompanyFailed'),
    );
  }

  CompanyChange(): void {
    this.ResetColumnFiltersForScopeChange();
    this.PageIndex = 0;
    this.LoadDepartmentOptions();
    this.LoadEmployeeOptions();
    this.Search();
  }

  OfficeFilterChange(selectedOffice: boolean | 'all'): void {
    this.ResetColumnFiltersForScopeChange();
    this.SelectedIsOfficeOption = selectedOffice;
    this.SelectedIsOffice = selectedOffice === 'all' ? null : selectedOffice;
    this.SearchWithOptions();
  }

  DateRangeChange(): void {
    this.ResetColumnFiltersForScopeChange();
    this.SearchWithOptions();
  }

  SearchWithOptions(): void {
    this.LoadDepartmentOptions();
    this.LoadEmployeeOptions();
    this.Search();
  }

  LoadDepartmentOptions(): void {
    const requestId = ++this.DepartmentOptionsRequestId;
    this.DepartmentFilterOptions = [];
    this.DepartmentFilterError = '';
    this.DepartmentFilterLoading = false;
    if (this.SelectedCompanyID <= 0) {
      return;
    }

    const filter = this.BuildHistoryFilter();
    filter.DepartmentID = undefined;
    filter.DepartmentIds = undefined;
    filter.EmployeeCodes = undefined;
    this.DepartmentFilterLoading = true;
    this.AnnualLeaveBalanceHistoryService.GetDepartmentOptionsAsync(filter).subscribe(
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

  ApplyEmployeeFilter(values: ColumnFilterValue[]): void {
    this.ErrorMessage = '';
    if (values.length > this.MaximumEmployeeFilterSelectionCount) {
      this.ErrorMessage = this.LanguageService.TranslateService.instant(
        'hrm-nghi-phep.overview.messages.employeeFilterLimitExceeded',
        { maximum: this.MaximumEmployeeFilterSelectionCount },
      );
      return;
    }
    this.EmployeeFilterSelection = values.map(value =>
      this.EmployeeOptionsByValue.get(value)
      || this.EmployeeFilterSelection.find(option => option.value === value)
      || { value, label: String(value) });
    this.Search();
  }

  ApplyDepartmentFilter(values: ColumnFilterValue[]): void {
    const options = [...this.DepartmentFilterOptions, ...this.DepartmentFilterSelection];
    this.DepartmentFilterSelection = values.map(value =>
      options.find(option => option.value === value) || { value, label: String(value) });
    this.LoadEmployeeOptions();
    this.Search();
  }

  ApplyChangeTypeFilter(values: ColumnFilterValue[]): void {
    this.ChangeTypeFilterSelection = this.ChangeTypeFilterOptions.filter(option => values.includes(option.value));
    this.Search();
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
    const pageIndex = loadMore ? this.EmployeeOptionsPageIndex + 1 : 0;
    this.EmployeeFilterError = '';
    this.EmployeeFilterLoading = false;
    if (!loadMore) {
      this.EmployeeOptionsPageIndex = 0;
      this.EmployeeFilterOptions = [];
      this.EmployeeFilterHasMore = false;
    }
    if (this.SelectedCompanyID <= 0) {
      return;
    }
    const filter: AnnualLeaveBalanceHistoryEmployeeOptionsFilter = {
      ...this.BuildHistoryFilter(),
      EmployeeCodes: undefined,
      EmployeeSearchString: this.EmployeeFilterSearch.trim() || undefined,
      PageIndex: pageIndex,
      PageSize: this.EmployeeOptionsPageSize,
    };
    this.EmployeeFilterLoading = true;
    this.EmployeeOptionsFailedLoadMore = loadMore;
    this.EmployeeOptionsSubscription = this.AnnualLeaveBalanceHistoryService.GetEmployeeOptionsAsync(filter).subscribe(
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
    if (this.ChangeTypeFilterComponent?.IsOpen) {
      this.ChangeTypeFilterComponent.ClosePanel();
    }
    if (this.EmployeeOptionsSearchTimer) {
      window.clearTimeout(this.EmployeeOptionsSearchTimer);
    }
    this.EmployeeOptionsSearchTimer = null;
    this.EmployeeOptionsSubscription?.unsubscribe();
    this.DepartmentOptionsRequestId++;
    this.EmployeeOptionsByValue.clear();
    this.EmployeeFilterSelection = [];
    this.DepartmentFilterSelection = [];
    this.ChangeTypeFilterSelection = [];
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

  Search(resetPage: boolean = true): void {
    const requestId = ++this.ListRequestId;
    this.ErrorMessage = '';
    if (resetPage) {
      this.PageIndex = 0;
    }
    if (this.SelectedCompanyID <= 0) {
      this.DataSource.data = [];
      this.TotalCount = 0;
      this.NoDataKey = 'hrm-nghi-phep.overview.messages.noCompany';
      this.IsLoading = false;
      return;
    }

    this.IsLoading = true;
    this.AnnualLeaveBalanceHistoryService.GetPagedListAsync(this.BuildHistoryFilter()).subscribe(
      result => {
        if (requestId !== this.ListRequestId) {
          return;
        }
        if (result.StatusCode && result.StatusCode >= 400) {
          this.DataSource.data = [];
          this.TotalCount = 0;
          this.NoDataKey = 'hrm-nghi-phep.balance.messages.loadHistoryFailed';
          this.ErrorMessage = result.Message || this.LanguageService.TranslateService.instant(
            'hrm-nghi-phep.balance.messages.loadHistoryFailed',
          );
          return;
        }

        this.DataSource.data = result.List || [];
        this.TotalCount = result.Count || 0;
        this.NoDataKey = 'hrm-nghi-phep.balance.historyColumns.noData';
      },
      () => {
        if (requestId !== this.ListRequestId) {
          return;
        }
        this.DataSource.data = [];
        this.TotalCount = 0;
        this.NoDataKey = 'hrm-nghi-phep.balance.messages.loadHistoryFailed';
        this.ErrorMessage = this.LanguageService.TranslateService.instant(
          'hrm-nghi-phep.balance.messages.loadHistoryFailed',
        );
        this.IsLoading = false;
      },
      () => {
        if (requestId === this.ListRequestId) {
          this.IsLoading = false;
        }
      },
    );
  }

  PageChange(pageEvent: PageEvent): void {
    this.PageIndex = pageEvent.pageIndex;
    this.PageSize = pageEvent.pageSize;
    this.Search(false);
  }

  SortChange(sort: Sort): void {
    if (!sort.direction) {
      this.SortBy = 'CreatedDate';
      this.SortDirection = 'desc';
    } else {
      this.SortBy = sort.active;
      this.SortDirection = sort.direction;
    }
    this.Search();
  }

  ExportExcel(): void {
    if (this.SelectedCompanyID <= 0 || this.IsLoading) {
      return;
    }

    this.IsLoading = true;
    this.AnnualLeaveBalanceHistoryService.ExportExcelAsync(this.BuildHistoryFilter()).subscribe(
      file => this.DownloadFile(file.Blob, file.FileName),
      () => this.NotificationService.warn(
        this.LanguageService.TranslateService.instant('hrm-nghi-phep.requests.messages.exportFailed'),
      ),
      () => this.IsLoading = false,
    );
  }

  ResetFilters(): void {
    this.ResetColumnFiltersForScopeChange();
    this.SetDefaultDateRange();
    this.PageSize = 10;
    this.SelectedIsOffice = null;
    this.SelectedIsOfficeOption = 'all';
    this.SearchString = '';
    this.SortBy = 'CreatedDate';
    this.SortDirection = 'desc';

    if (this.CompanyService.ListFilter && this.CompanyService.ListFilter.length > 0) {
      this.SelectedCompanyID = this.CompanyService.ListFilter[0].ID;
      this.LoadDepartmentOptions();
      this.LoadEmployeeOptions();
    }
    this.Search();
  }

  private FormatDate(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  }

  private SetDefaultDateRange(): void {
    const today = new Date();
    this.FromDate = this.FormatDate(new Date(today.getFullYear(), today.getMonth(), 1));
    this.ToDate = this.FormatDate(today);
  }

  private BuildHistoryFilter(): AnnualLeaveBalanceHistoryFilter {
    return {
      CompanyID: this.SelectedCompanyID,
      FromDate: this.FromDate || undefined,
      ToDate: this.ToDate || undefined,
      DepartmentIds: this.DepartmentFilterSelection.length
        ? this.DepartmentFilterSelection.map(option => Number(option.value)) : undefined,
      EmployeeCodes: this.EmployeeFilterSelection.length
        ? this.EmployeeFilterSelection.map(option => String(option.value)) : undefined,
      ChangeTypes: this.ChangeTypeFilterSelection.length
        ? this.ChangeTypeFilterSelection.map(option => String(option.value)) : undefined,
      IsOffice: this.SelectedIsOffice === null ? undefined : this.SelectedIsOffice,
      SearchString: this.SearchString.trim(),
      SortBy: this.SortBy,
      SortDirection: this.SortDirection,
      PageIndex: this.PageIndex,
      PageSize: this.PageSize,
    };
  }

  private DownloadFile(fileBlob: Blob, fileName: string): void {
    const downloadUrl = window.URL.createObjectURL(fileBlob);
    const downloadLink = document.createElement('a');
    downloadLink.href = downloadUrl;
    downloadLink.download = fileName;
    downloadLink.click();
    setTimeout(() => window.URL.revokeObjectURL(downloadUrl), 100);
  }
}
