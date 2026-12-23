import { AfterViewInit, Component, OnDestroy, ViewChild } from '@angular/core';
import { MAT_DATE_FORMATS } from '@angular/material/core';
import { MatDatepicker } from '@angular/material/datepicker';
import { PageEvent } from '@angular/material/paginator';
import { Sort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { Subscription } from 'rxjs';
import { environment } from 'src/environments/environment';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { NotificationService } from 'src/app/shared/Notification.service';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { LanguageService } from 'src/app/shared/Language.service';
import { AnnualLeaveBalanceService } from 'src/app/shared/RD/AnnualLeaveBalance.service';
import {
  AnnualLeaveBalanceSyncApiResult,
  AnnualLeaveBalanceSyncFilter,
} from 'src/app/shared/RD/AnnualLeaveBalance.model';
import {
  AnnualLeaveOverview,
  AnnualLeaveOverviewEmployeeOptionsFilter,
  AnnualLeaveOverviewFilter,
} from 'src/app/shared/RD/AnnualLeaveOverview.model';
import { AnnualLeaveOverviewService } from 'src/app/shared/RD/AnnualLeaveOverview.service';
import { AnnualLeaveDepartmentOption } from 'src/app/shared/RD/AnnualLeaveDepartmentOption.model';
import { ColumnFilterOption, ColumnFilterValue } from 'src/app/table-column-filter/column-filter-option.model';
import { TableColumnFilterComponent } from 'src/app/table-column-filter/table-column-filter.component';

const ANNUAL_LEAVE_OVERVIEW_DATE_FORMATS = {
  parse: {
    dateInput: null,
  },
  display: {
    dateInput: { year: 'numeric' },
    monthYearLabel: { year: 'numeric' },
    dateA11yLabel: { year: 'numeric', month: 'long', day: 'numeric' },
    monthYearA11yLabel: { year: 'numeric', month: 'long' },
  },
};

@Component({
  selector: 'app-annual-leave-overview',
  templateUrl: './annual-leave-overview.component.html',
  styleUrls: ['./annual-leave-overview.component.css'],
  providers: [{ provide: MAT_DATE_FORMATS, useValue: ANNUAL_LEAVE_OVERVIEW_DATE_FORMATS }],
})
export class AnnualLeaveOverviewComponent implements AfterViewInit, OnDestroy {
  @ViewChild('EmployeeTableColumnFilter')
  EmployeeFilterComponent?: TableColumnFilterComponent;
  @ViewChild('DepartmentTableColumnFilter')
  DepartmentFilterComponent?: TableColumnFilterComponent;

  DisplayColumns: string[] = [
    'No',
    'EmployeeCode',
    'EmployeeName',
    'DepartmentName',
    'OpeningDate',
    'OpeningBalance',
    'MonthlyAccruedDays',
    'SeniorityLeaveDays',
    'UsedDays',
    'ManualAdjustmentDays',
    'CurrentBalance',
  ];

  CurrentYear = new Date().getFullYear();
  SelectedYear = this.CurrentYear;
  SelectedYearDate = new Date(this.CurrentYear, 0, 1);
  SelectedCompanyID = 0;
  DepartmentOptions: AnnualLeaveDepartmentOption[] = [];
  SelectedIsOffice: boolean | null = null;
  SelectedIsOfficeOption: boolean | 'all' = 'all';
  SearchString = '';
  IsLoading = true;
  IsSyncing = false;
  IsExporting = false;
  NoDataKey = 'hrm-nghi-phep.overview.messages.noData';
  PageIndex = 0;
  PageSize = 10;
  TotalCount = 0;
  SortBy = 'UsedDays';
  SortDirection: 'asc' | 'desc' = 'desc';
  DataSource = new MatTableDataSource<AnnualLeaveOverview>([]);
  EmployeeFilterOptions: ColumnFilterOption[] = [];
  EmployeeFilterSelection: ColumnFilterOption[] = [];
  DepartmentFilterOptions: ColumnFilterOption[] = [];
  DepartmentFilterSelection: ColumnFilterOption[] = [];
  DepartmentFilterLoading = false;
  DepartmentFilterError = '';
  EmployeeFilterSearch = '';
  EmployeeFilterLoading = false;
  EmployeeFilterError = '';
  EmployeeFilterHasMore = false;
  private readonly MaximumEmployeeFilterSelectionCount = 500;
  private readonly EmployeeFilterOptionsByValue = new Map<string, ColumnFilterOption>();
  private EmployeeOptionsRequestId = 0;
  private EmployeeOptionsPageIndex = 0;
  private readonly EmployeeOptionsPageSize = 20;
  private readonly EmployeeOptionsSearchDebounceMs = 300;
  private EmployeeOptionsSearchTimer: ReturnType<typeof setTimeout> | null = null;
  private EmployeeOptionsSubscription: Subscription | null = null;
  private EmployeeOptionsFailedLoadMore = false;
  private DepartmentOptionsRequestId = 0;

  constructor(
    public AnnualLeaveOverviewService: AnnualLeaveOverviewService,
    public AnnualLeaveBalanceService: AnnualLeaveBalanceService,
    public CompanyService: CompanyService,
    public LanguageService: LanguageService,
    public NotificationService: NotificationService,
  ) {}

  EmployeeFilterSearchChanged(searchText: string): void {
    this.EmployeeFilterSearch = searchText;
    this.CancelEmployeeOptionsRequest();
    this.EmployeeOptionsPageIndex = 0;
    this.EmployeeOptionsFailedLoadMore = false;
    this.EmployeeFilterOptions = [];
    this.EmployeeFilterHasMore = false;
    this.EmployeeFilterError = '';
    this.EmployeeFilterLoading = true;

    if (this.EmployeeOptionsSearchTimer) {
      clearTimeout(this.EmployeeOptionsSearchTimer);
    }
    this.EmployeeOptionsSearchTimer = setTimeout(
      () => this.LoadEmployeeOptions(false),
      this.EmployeeOptionsSearchDebounceMs,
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

  ApplyEmployeeFilter(values: ColumnFilterValue[]): void {
    if (values.length > this.MaximumEmployeeFilterSelectionCount) {
      this.NotificationService.warn(this.LanguageService.TranslateService.instant(
        'hrm-nghi-phep.overview.messages.employeeFilterLimitExceeded',
        { maximum: this.MaximumEmployeeFilterSelectionCount },
      ));
      return;
    }

    const availableOptions = [
      ...this.EmployeeFilterSelection,
      ...this.EmployeeFilterOptions,
      ...Array.from(this.EmployeeFilterOptionsByValue.values()),
    ];
    const optionsByValue = new Map<string, ColumnFilterOption>();
    availableOptions.forEach(option => {
      optionsByValue.set(`${typeof option.value}:${String(option.value)}`, option);
    });
    this.EmployeeFilterSelection = values
      .map(value => optionsByValue.get(`${typeof value}:${String(value)}`)
        || { value, label: String(value) });
    this.PageIndex = 0;
    this.Search(false);
  }

  ApplyDepartmentFilter(values: ColumnFilterValue[]): void {
    const optionsByValue = new Map<string, ColumnFilterOption>();
    this.DepartmentFilterOptions.forEach(option => {
      optionsByValue.set(`${typeof option.value}:${String(option.value)}`, option);
    });
    this.DepartmentFilterSelection = values.map(value =>
      optionsByValue.get(`${typeof value}:${String(value)}`)
      || { value, label: String(value) });
    this.LoadEmployeeOptions(false);
    this.PageIndex = 0;
    this.Search(false);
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
      this.EmployeeOptionsSearchTimer = null;
    }
    this.CancelEmployeeOptionsRequest();
    this.EmployeeFilterSelection = [];
    this.DepartmentFilterSelection = [];
    this.EmployeeFilterSearch = '';
    this.EmployeeFilterOptions = [];
    this.EmployeeFilterOptionsByValue.clear();
    this.EmployeeOptionsPageIndex = 0;
    this.EmployeeOptionsFailedLoadMore = false;
    this.EmployeeFilterHasMore = false;
    this.EmployeeFilterError = '';
    this.EmployeeFilterLoading = false;
    this.DepartmentOptionsRequestId++;
    this.DepartmentOptions = [];
    this.DepartmentFilterOptions = [];
    this.DepartmentFilterLoading = false;
    this.DepartmentFilterError = '';
  }

  private LoadEmployeeOptions(loadMore: boolean): void {
    if (this.EmployeeOptionsSearchTimer) {
      clearTimeout(this.EmployeeOptionsSearchTimer);
      this.EmployeeOptionsSearchTimer = null;
    }

    if (this.SelectedCompanyID <= 0) {
      this.CancelEmployeeOptionsRequest();
      this.EmployeeFilterOptions = [];
      this.EmployeeFilterHasMore = false;
      this.EmployeeFilterError = '';
      this.EmployeeFilterLoading = false;
      return;
    }

    this.CancelEmployeeOptionsRequest();
    const requestId = this.EmployeeOptionsRequestId;
    const pageIndex = loadMore ? this.EmployeeOptionsPageIndex + 1 : 0;
    if (!loadMore) {
      this.EmployeeOptionsPageIndex = 0;
      this.EmployeeFilterOptions = [];
      this.EmployeeFilterHasMore = false;
    }

    this.EmployeeFilterLoading = true;
    this.EmployeeFilterError = '';
    this.EmployeeOptionsFailedLoadMore = loadMore;
    const overviewFilter = this.BuildFilter();
    const filter: AnnualLeaveOverviewEmployeeOptionsFilter = {
      CompanyID: overviewFilter.CompanyID,
      DepartmentID: overviewFilter.DepartmentID,
      DepartmentIds: overviewFilter.DepartmentIds,
      IsOffice: overviewFilter.IsOffice,
      SearchString: overviewFilter.SearchString,
      EmployeeSearchString: this.EmployeeFilterSearch.trim() || undefined,
      PageIndex: pageIndex,
      PageSize: this.EmployeeOptionsPageSize,
    };

    this.EmployeeOptionsSubscription = this.AnnualLeaveOverviewService.GetEmployeeOptionsAsync(filter).subscribe(
      response => {
        if (requestId !== this.EmployeeOptionsRequestId) {
          return;
        }

        if (response.StatusCode && response.StatusCode >= 400) {
          this.EmployeeFilterError = response.StatusCode < 500 && response.Message
            ? response.Message
            : this.LanguageService.TranslateService.instant(
              'hrm-nghi-phep.overview.messages.loadEmployeeOptionsFailed',
            );
          return;
        }

        const pageOptions = (response.List || []).map(option => ({
          value: option.EmployeeCode,
          label: option.EmployeeName
            ? `${option.EmployeeCode} — ${option.EmployeeName}`
            : option.EmployeeCode,
          keywords: option.EmployeeName || '',
        }));
        pageOptions.forEach(option => {
          this.EmployeeFilterOptionsByValue.set(
            `${typeof option.value}:${String(option.value)}`,
            option,
          );
        });
        this.EmployeeFilterOptions = loadMore
          ? [...this.EmployeeFilterOptions, ...pageOptions]
          : pageOptions;
        this.EmployeeOptionsPageIndex = pageIndex;
        this.EmployeeFilterHasMore = (pageIndex + 1) * this.EmployeeOptionsPageSize < (response.Count || 0);
        this.EmployeeOptionsFailedLoadMore = false;
      },
      () => {
        if (requestId !== this.EmployeeOptionsRequestId) {
          return;
        }

        this.EmployeeFilterError = this.LanguageService.TranslateService.instant(
          'hrm-nghi-phep.overview.messages.loadEmployeeOptionsFailed',
        );
        this.EmployeeFilterLoading = false;
      },
      () => {
        if (requestId === this.EmployeeOptionsRequestId) {
          this.EmployeeFilterLoading = false;
        }
      },
    );
  }

  private CancelEmployeeOptionsRequest(): void {
    this.EmployeeOptionsRequestId++;
    this.EmployeeOptionsSubscription?.unsubscribe();
    this.EmployeeOptionsSubscription = null;
  }

  ngAfterViewInit(): void {
    setTimeout(() => {
      this.CompanySearch();
    });
  }

  ngOnDestroy(): void {
    if (this.EmployeeOptionsSearchTimer) {
      clearTimeout(this.EmployeeOptionsSearchTimer);
    }
    this.CancelEmployeeOptionsRequest();
  }

  CompanySearch(): void {
    this.CompanyService.ListFilter = [];
    this.IsLoading = true;
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      response => {
        const result = response as BaseResult;
        if (result.StatusCode && result.StatusCode >= 400) {
          this.HandleCompanyLoadFailure();
          return;
        }

        this.CompanyService.ListFilter = (result.List || []).sort((firstCompany, secondCompany) =>
          firstCompany.SortOrder > secondCompany.SortOrder ? 1 : -1);

        if (this.CompanyService.ListFilter.length > 0) {
          this.SelectedCompanyID = this.CompanyService.ListFilter[0].ID;
          this.LoadDepartmentOptions();
          this.LoadEmployeeOptions(false);
          this.Search();
        } else {
          this.DataSource.data = [];
          this.TotalCount = 0;
          this.NoDataKey = 'hrm-nghi-phep.overview.messages.noCompany';
          this.IsLoading = false;
        }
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
    this.LoadEmployeeOptions(false);
    this.Search(false);
  }

  OfficeFilterChange(selectedOffice: boolean | 'all'): void {
    this.SelectedIsOfficeOption = selectedOffice;
    this.SelectedIsOffice = selectedOffice === 'all' ? null : selectedOffice;
    this.ResetColumnFiltersForScopeChange();
    this.LoadDepartmentOptions();
    this.LoadEmployeeOptions(false);
    this.Search();
  }

  SearchWithOptions(): void {
    this.LoadDepartmentOptions();
    this.LoadEmployeeOptions(false);
    this.Search();
  }

  LoadDepartmentOptions(): void {
    this.DepartmentOptions = [];
    this.DepartmentFilterOptions = [];
    const requestId = ++this.DepartmentOptionsRequestId;
    this.DepartmentFilterError = '';
    if (this.SelectedCompanyID <= 0) {
      this.DepartmentFilterLoading = false;
      return;
    }

    this.DepartmentFilterLoading = true;
    const filter = this.BuildFilter();
    filter.DepartmentID = undefined;
    filter.DepartmentIds = undefined;
    filter.EmployeeCodes = undefined;
    this.AnnualLeaveOverviewService.GetDepartmentOptionsAsync(filter).subscribe(
      options => {
        if (requestId !== this.DepartmentOptionsRequestId) {
          return;
        }
        this.DepartmentOptions = options || [];
        this.DepartmentFilterOptions = this.DepartmentOptions
          .filter(option => option.Id != null)
          .map(option => ({
            value: option.Id!,
            label: option.LocalizedName || option.Name,
            keywords: option.Name,
          }));
        this.DepartmentFilterLoading = false;
      },
      () => {
        if (requestId === this.DepartmentOptionsRequestId) {
          this.DepartmentOptions = [];
          this.DepartmentFilterOptions = [];
          this.DepartmentFilterError = this.LanguageService.TranslateService.instant(
            'hrm-nghi-phep.overview.messages.loadDepartmentFailed',
          );
          this.DepartmentFilterLoading = false;
        }
      },
    );
  }

  Search(resetPage: boolean = true): void {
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

    this.DataSource.data = [];
    this.TotalCount = 0;
    this.IsLoading = true;
    const filter = this.BuildFilter();

    this.AnnualLeaveOverviewService.GetPagedListAsync(filter).subscribe(
      response => {
        const result = response as BaseResult;
        if (result.StatusCode && result.StatusCode >= 400) {
          this.NoDataKey = 'hrm-nghi-phep.overview.messages.loadOverviewFailed';
          this.NotificationService.warn(
            this.LanguageService.TranslateService.instant('hrm-nghi-phep.overview.messages.loadOverviewFailed'),
          );
          return;
        }

        this.DataSource.data = (result.List || []) as AnnualLeaveOverview[];
        this.TotalCount = result.Count || 0;
        this.NoDataKey = 'hrm-nghi-phep.overview.messages.noData';
      },
      () => {
        this.DataSource.data = [];
        this.TotalCount = 0;
        this.NoDataKey = 'hrm-nghi-phep.overview.messages.loadOverviewFailed';
        this.NotificationService.warn(
          this.LanguageService.TranslateService.instant('hrm-nghi-phep.overview.messages.loadOverviewFailed'),
        );
        this.IsLoading = false;
      },
      () => this.IsLoading = false,
    );
  }

  PageChange(pageEvent: PageEvent): void {
    this.PageIndex = pageEvent.pageIndex;
    this.PageSize = pageEvent.pageSize;
    this.Search(false);
  }

  SortChange(sort: Sort): void {
    if (!sort.direction) {
      this.SortBy = 'UsedDays';
      this.SortDirection = 'desc';
    } else {
      this.SortBy = sort.active;
      this.SortDirection = sort.direction;
    }
    this.Search();
  }

  ExportExcel(): void {
    if (this.SelectedCompanyID <= 0 || this.IsExporting) {
      return;
    }

    this.IsExporting = true;
    this.AnnualLeaveOverviewService.ExportExcelAsync(this.BuildFilter()).subscribe(
      file => this.DownloadFile(file.Blob, file.FileName),
      () => {
        this.IsExporting = false;
        this.NotificationService.warn(
          this.LanguageService.TranslateService.instant('hrm-nghi-phep.requests.messages.exportFailed'),
        );
      },
      () => this.IsExporting = false,
    );
  }

  private BuildFilter(): AnnualLeaveOverviewFilter {
    return {
      CompanyID: this.SelectedCompanyID,
      Year: this.SelectedYear,
      DepartmentIds: this.DepartmentFilterSelection.length > 0
        ? this.DepartmentFilterSelection.map(option => Number(option.value))
        : undefined,
      IsOffice: this.SelectedIsOffice === null ? undefined : this.SelectedIsOffice,
      SearchString: this.SearchString.trim() || undefined,
      EmployeeCodes: this.EmployeeFilterSelection.length > 0
        ? this.EmployeeFilterSelection.map(option => String(option.value))
        : undefined,
      PageIndex: this.PageIndex,
      PageSize: this.PageSize,
      SortBy: this.SortBy,
      SortDirection: this.SortDirection,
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

  YearSelected(selectedDate: Date, datepicker: MatDatepicker<Date>): void {
    this.SelectedYear = selectedDate.getFullYear();
    this.SelectedYearDate = new Date(this.SelectedYear, 0, 1);
    datepicker.close();
    if (this.DepartmentFilterComponent?.IsOpen) {
      this.DepartmentFilterComponent.ClosePanel();
    }
    this.DepartmentFilterSelection = [];
    this.LoadDepartmentOptions();
    this.LoadEmployeeOptions(false);
    this.Search();
  }

  ResetFilters(): void {
    this.ResetColumnFiltersForScopeChange();

    this.SelectedYear = this.CurrentYear;
    this.SelectedYearDate = new Date(this.CurrentYear, 0, 1);
    this.PageSize = 10;
    this.SelectedIsOffice = null;
    this.SelectedIsOfficeOption = 'all';
    this.DepartmentFilterSelection = [];
    this.SearchString = '';
    this.SortBy = 'UsedDays';
    this.SortDirection = 'desc';

    if (this.CompanyService.ListFilter && this.CompanyService.ListFilter.length > 0) {
      this.SelectedCompanyID = this.CompanyService.ListFilter[0].ID;
      this.LoadDepartmentOptions();
    }

    this.LoadEmployeeOptions(false);
    this.Search();
  }

  SyncBalance(): void {
    if (this.SelectedCompanyID <= 0 || this.IsSyncing) {
      return;
    }

    const confirmed = window.confirm(this.LanguageService.TranslateService.instant(
      'hrm-nghi-phep.overview.messages.syncConfirm',
    ));
    if (!confirmed) {
      return;
    }

    this.IsSyncing = true;
    const filter: AnnualLeaveBalanceSyncFilter = {
      Year: this.SelectedYear,
      CompanyID: this.SelectedCompanyID,
    };

    this.AnnualLeaveBalanceService.SyncBalanceAsync(filter).subscribe(
      response => {
        const result = response as AnnualLeaveBalanceSyncApiResult;
        if (result.StatusCode && result.StatusCode >= 400) {
          this.NotificationService.warn(
            result.Message || this.LanguageService.TranslateService.instant(
              'hrm-nghi-phep.overview.messages.syncFailed',
            ),
          );
          return;
        }

        const syncResult = result.BaseModel;
        this.NotificationService.success(this.LanguageService.TranslateService.instant(
          'hrm-nghi-phep.overview.messages.syncSuccess',
          {
            total: syncResult?.TotalEmployeesSynced || 0,
            monthly: syncResult?.MonthlyAccrualsAdded || 0,
            seniority: syncResult?.SeniorityAccrualsAdded || 0,
          },
        ));
        this.Search(false);
      },
      error => {
        this.NotificationService.warn(
          error?.error?.Message || this.LanguageService.TranslateService.instant(
            'hrm-nghi-phep.overview.messages.syncFailed',
          ),
        );
        this.IsSyncing = false;
      },
      () => this.IsSyncing = false,
    );
  }
}
