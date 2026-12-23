import { AfterViewInit, Component, OnDestroy, ViewChild } from '@angular/core';
import { Subscription } from 'rxjs';
import { MAT_DATE_FORMATS } from '@angular/material/core';
import { MatDatepicker } from '@angular/material/datepicker';
import { MatDialog } from '@angular/material/dialog';
import { PageEvent } from '@angular/material/paginator';
import { Sort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { NotificationService } from 'src/app/shared/Notification.service';
import { LanguageService } from 'src/app/shared/Language.service';
import {
  AnnualLeaveBalance,
  AnnualLeaveBalanceEditModalData,
  AnnualLeaveBalanceFilter,
  AnnualLeaveBalanceImportModalData,
  AnnualLeaveBalanceEmployeeOptionsFilter,
} from 'src/app/shared/RD/AnnualLeaveBalance.model';
import { AnnualLeaveBalanceService } from 'src/app/shared/RD/AnnualLeaveBalance.service';
import { ColumnFilterOption, ColumnFilterValue } from 'src/app/table-column-filter/column-filter-option.model';
import { TableColumnFilterComponent } from 'src/app/table-column-filter/table-column-filter.component';
import { AnnualLeaveBalanceEditModalComponent } from '../annual-leave-balance-edit-modal/annual-leave-balance-edit-modal.component';
import { AnnualLeaveBalanceImportModalComponent } from '../annual-leave-balance-import-modal/annual-leave-balance-import-modal.component';

const ANNUAL_LEAVE_BALANCE_DATE_FORMATS = {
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
  selector: 'app-annual-leave-balance',
  templateUrl: './annual-leave-balance.component.html',
  styleUrls: ['./annual-leave-balance.component.css'],
  providers: [{ provide: MAT_DATE_FORMATS, useValue: ANNUAL_LEAVE_BALANCE_DATE_FORMATS }],
})
export class AnnualLeaveBalanceComponent implements AfterViewInit, OnDestroy {
  @ViewChild('EmployeeTableColumnFilter') EmployeeFilterComponent?: TableColumnFilterComponent;
  @ViewChild('DepartmentTableColumnFilter') DepartmentFilterComponent?: TableColumnFilterComponent;
  DisplayColumns: string[] = [
    'No',
    'EmployeeCode',
    'EmployeeName',
    'DepartmentName',
    'OpeningDate',
    'OpeningBalance',
    'CurrentBalance',
    'UpdatedDate',
    'UpdatedBy',
    'Action',
  ];

  CurrentYear = new Date().getFullYear();
  SelectedYear = this.CurrentYear;
  SelectedYearDate = new Date(this.CurrentYear, 0, 1);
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
  FilterError = '';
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
  IsLoading = true;
  NoDataKey = 'hrm-nghi-phep.overview.messages.noData';
  PageIndex = 0;
  PageSize = 10;
  TotalCount = 0;
  SortBy = 'CurrentBalance';
  SortDirection: 'asc' | 'desc' = 'desc';
  DataSource = new MatTableDataSource<AnnualLeaveBalance>([]);

  constructor(
    public AnnualLeaveBalanceService: AnnualLeaveBalanceService,
    public CompanyService: CompanyService,
    public NotificationService: NotificationService,
    public LanguageService: LanguageService,
    public Dialog: MatDialog,
  ) {}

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

    this.DepartmentFilterLoading = true;
    const filter = this.BuildFilter();
    filter.DepartmentID = undefined;
    filter.DepartmentIds = undefined;
    filter.EmployeeCodes = undefined;
    this.AnnualLeaveBalanceService.GetDepartmentOptionsAsync(filter).subscribe(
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
    this.FilterError = '';
    if (values.length > this.MaximumEmployeeFilterSelectionCount) {
      this.FilterError = this.LanguageService.TranslateService.instant(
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
    const filter: AnnualLeaveBalanceEmployeeOptionsFilter = {
      ...this.BuildFilter(),
      EmployeeCodes: undefined,
      EmployeeSearchString: this.EmployeeFilterSearch.trim() || undefined,
      PageIndex: pageIndex,
      PageSize: this.EmployeeOptionsPageSize,
    };
    this.EmployeeFilterLoading = true;
    this.EmployeeOptionsFailedLoadMore = loadMore;
    this.EmployeeOptionsSubscription = this.AnnualLeaveBalanceService.GetEmployeeOptionsAsync(filter).subscribe(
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
      window.clearTimeout(this.EmployeeOptionsSearchTimer);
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
    this.FilterError = '';
    this.EmployeeOptionsPageIndex = 0;
    this.EmployeeOptionsFailedLoadMore = false;
  }

  Search(resetPage: boolean = true): void {
    const requestId = ++this.ListRequestId;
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
    const filter = this.BuildFilter();

    this.AnnualLeaveBalanceService.GetPagedListAsync(filter).subscribe(
      result => {
        if (requestId !== this.ListRequestId) {
          return;
        }
        if (result.StatusCode && result.StatusCode >= 400) {
          this.DataSource.data = [];
          this.TotalCount = 0;
          this.NoDataKey = 'hrm-nghi-phep.overview.messages.loadOverviewFailed';
          this.NotificationService.warn(
            this.LanguageService.TranslateService.instant('hrm-nghi-phep.overview.messages.loadOverviewFailed'),
          );
          return;
        }

        this.DataSource.data = result.List || [];
        this.TotalCount = result.Count || 0;
        this.NoDataKey = 'hrm-nghi-phep.overview.messages.noData';
      },
      () => {
        if (requestId !== this.ListRequestId) {
          return;
        }
        this.DataSource.data = [];
        this.TotalCount = 0;
        this.NoDataKey = 'hrm-nghi-phep.overview.messages.loadOverviewFailed';
        this.NotificationService.warn(
          this.LanguageService.TranslateService.instant('hrm-nghi-phep.overview.messages.loadOverviewFailed'),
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
      this.SortBy = 'CurrentBalance';
      this.SortDirection = 'desc';
    } else {
      this.SortBy = sort.active;
      this.SortDirection = sort.direction;
    }
    this.Search();
  }

  YearSelected(selectedDate: Date, datepicker: MatDatepicker<Date>): void {
    this.ResetColumnFiltersForScopeChange();
    this.SelectedYear = selectedDate.getFullYear();
    this.SelectedYearDate = new Date(this.SelectedYear, 0, 1);
    datepicker.close();
    this.LoadDepartmentOptions();
    this.LoadEmployeeOptions();
    this.Search();
  }

  ResetFilters(): void {
    this.ResetColumnFiltersForScopeChange();
    this.SelectedYear = this.CurrentYear;
    this.SelectedYearDate = new Date(this.CurrentYear, 0, 1);
    this.PageSize = 10;
    this.SelectedIsOffice = null;
    this.SelectedIsOfficeOption = 'all';
    this.SearchString = '';
    this.SortBy = 'CurrentBalance';
    this.SortDirection = 'desc';

    if (this.CompanyService.ListFilter && this.CompanyService.ListFilter.length > 0) {
      this.SelectedCompanyID = this.CompanyService.ListFilter[0].ID;
      this.LoadDepartmentOptions();
      this.LoadEmployeeOptions();
    }
    this.Search();
  }

  OnExportExcel(): void {
    this.IsLoading = true;
    this.AnnualLeaveBalanceService.ExportExcelAsync(this.BuildFilter()).subscribe(
      file => this.DownloadFile(file.Blob, file.FileName),
      () => this.NotifyExcelFailure(),
      () => this.IsLoading = false,
    );
  }

  OnOpenEditDialog(row: AnnualLeaveBalance): void {
    const dialogData: AnnualLeaveBalanceEditModalData = {
      CompanyID: this.SelectedCompanyID,
      EmployeeCode: row.EmployeeCode,
      EmployeeName: row.EmployeeName,
      DepartmentName: row.DepartmentName,
      OpeningBalance: row.OpeningBalance,
      OpeningDate: row.OpeningDate,
      CurrentBalance: row.CurrentBalance,
      Year: this.SelectedYear,
    };
    this.Dialog.open(AnnualLeaveBalanceEditModalComponent, {
      width: '760px',
      maxWidth: '95vw',
      panelClass: 'annualLeaveBalanceEditModal-pane',
      data: dialogData,
    }).afterClosed().subscribe(isUpdated => {
      if (isUpdated) {
        this.Search(false);
      }
    });
  }

  OnOpenImportDialog(): void {
    const dialogData: AnnualLeaveBalanceImportModalData = {
      Year: this.SelectedYear,
      Filter: this.BuildFilter(),
    };
    this.Dialog.open(AnnualLeaveBalanceImportModalComponent, {
      width: '640px',
      maxWidth: '95vw',
      panelClass: 'annualLeaveBalanceImportModal-pane',
      data: dialogData,
    }).afterClosed().subscribe(isUpdated => {
      if (isUpdated) {
        this.Search(false);
      }
    });
  }

  private BuildFilter(): AnnualLeaveBalanceFilter {
    return {
      CompanyID: this.SelectedCompanyID,
      Year: this.SelectedYear,
      DepartmentIds: this.DepartmentFilterSelection.length
        ? this.DepartmentFilterSelection.map(option => Number(option.value)) : undefined,
      EmployeeCodes: this.EmployeeFilterSelection.length
        ? this.EmployeeFilterSelection.map(option => String(option.value)) : undefined,
      IsOffice: this.SelectedIsOffice === null ? undefined : this.SelectedIsOffice,
      SearchString: this.SearchString.trim(),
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

  private NotifyExcelFailure(): void {
    this.NotificationService.warn(
      this.LanguageService.TranslateService.instant('hrm-nghi-phep.requests.messages.exportFailed'),
    );
    this.IsLoading = false;
  }
}
