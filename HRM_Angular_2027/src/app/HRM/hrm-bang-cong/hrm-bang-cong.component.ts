import { AfterViewInit, Component, ElementRef, NgZone, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { formatDate, formatNumber } from '@angular/common';
import { MatDialog } from '@angular/material/dialog';
import { MatTable } from '@angular/material/table';
import { ActivatedRoute, Params, Router } from '@angular/router';
import { PageEvent } from '@angular/material/paginator';
import { Subscription, timer } from 'rxjs';
import { finalize, switchMap } from 'rxjs/operators';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { HRMChamCongTongHopService } from 'src/app/shared/ERP/HRMChamCongTongHop.service';
import { LanguageService } from 'src/app/shared/Language.service';
import { NotificationService } from 'src/app/shared/Notification.service';
import { BangCongLeaveDay, BangCongReportFilter } from 'src/app/shared/RD/HRMBangCong.model';
import { HRMBangCongService } from 'src/app/shared/RD/HRMBangCong.service';
import { ColumnFilterOption, ColumnFilterValue } from 'src/app/table-column-filter/column-filter-option.model';
import { TableColumnFilterComponent } from 'src/app/table-column-filter/table-column-filter.component';
import { environment } from 'src/environments/environment';
import { BangCongDetailData, HRMBangCongDetailModalComponent } from '../hrm-bang-cong-detail-modal/hrm-bang-cong-detail-modal.component';

interface BangCongColumn {
  Key: string;
  Label?: string;
  LabelKey?: string;
  Width: number;
  SummaryWidth?: number;
  Sticky?: boolean;
  StickyEnd?: boolean;
  NumericValue?: boolean;
  Day?: boolean;
  DayEnd?: boolean;
  Workday?: number;
  Saturday?: boolean;
  Sunday?: boolean;
}

interface BangCongDayGroup {
  Key: string;
  Label: string;
  Weekday: string;
  Sunday: boolean;
}

interface BangCongRow {
  MembershipID: number;
  Values: Record<string, string>;
  LeaveByDay: Record<number, BangCongLeaveDay[]>;
}

interface BangCongHolidayRange {
  DateBegin?: string | null;
  DateEnd?: string | null;
}

interface BangCongResizeObserver {
  observe(target: Element): void;
  disconnect(): void;
}

@Component({
  selector: 'app-hrm-bang-cong',
  templateUrl: './hrm-bang-cong.component.html',
  styleUrls: ['./hrm-bang-cong.component.css'],
  providers: [CompanyService],
})
export class HRMBangCongComponent implements OnInit, AfterViewInit, OnDestroy {
  @ViewChild(MatTable) private Table!: MatTable<BangCongRow>;
  @ViewChild(MatTable, { read: ElementRef }) private TableElement!: ElementRef<HTMLTableElement>;
  @ViewChild('tableViewport') private TableViewport!: ElementRef<HTMLDivElement>;
  @ViewChild('employeeColumnFilter') private EmployeeColumnFilter?: TableColumnFilterComponent;
  @ViewChild('departmentColumnFilter') private DepartmentColumnFilter?: TableColumnFilterComponent;

  private readonly Today = new Date();
  readonly FirstYear = this.Today.getFullYear() - 10;
  readonly LastYear = this.Today.getFullYear() + 10;
  readonly FullWorkdayMark = '✓';

  SelectedPeriod = '';
  SelectedMonth: number | null = null;
  SelectedCompanyID: number | null = null;
  SelectedIsOffice: boolean | null = null;
  SelectedIsForeign: boolean | null = false;
  SearchString = '';
  CompanyOptions: Company[] = [];
  CompanyLoading = true;
  CompanyLoadFailed = false;
  EmployeeOptions: ColumnFilterOption[] = [];
  SelectedEmployeeOptions: ColumnFilterOption[] = [];
  EmployeeOptionsSearch = '';
  EmployeeOptionsLoading = false;
  EmployeeOptionsHasMore = false;
  EmployeeOptionsError = '';
  EmployeeFilterError = '';
  DepartmentOptions: ColumnFilterOption[] = [];
  SelectedDepartmentOptions: ColumnFilterOption[] = [];
  DepartmentOptionsLoading = false;
  DepartmentOptionsLoadFailed = false;

  Rows: BangCongRow[] = [];
  SelectedRow: BangCongRow | null = null;
  PageIndex = 0;
  PageSize = 20;
  readonly PageSizeOptions = [10, 20, 50, 100];
  TotalCount = 0;
  RowsLoading = false;
  RowsLoadFailed = false;
  ExportingExcel = false;
  ExportExcelError = '';
  HolidayDays = new Set<number>();
  private HolidayDaysLoading = false;

  get TableLoading(): boolean {
    return this.CompanyLoading || this.RowsLoading || this.HolidayDaysLoading;
  }

  readonly InfoColumns: BangCongColumn[] = [
    { Key: 'Index', Label: 'STT', Width: 44, Sticky: true },
    { Key: 'Company', Label: 'CTY', Width: 56, Sticky: true },
    { Key: 'EmployeeCode', LabelKey: 'employeeCode', Width: 90, Sticky: true },
    { Key: 'EmployeeName', LabelKey: 'employeeName', Width: 240, SummaryWidth: 160, Sticky: true },
    { Key: 'Department', LabelKey: 'department', Width: 160, SummaryWidth: 230, Sticky: true },
    { Key: 'StartDate', LabelKey: 'startDate', Width: 90, Sticky: true },
    { Key: 'LeaveUsed', LabelKey: 'leaveUsed', Width: 76, Sticky: true, NumericValue: true },
    { Key: 'ManualAdjustment', LabelKey: 'manualAdjustment', Width: 76, Sticky: true, NumericValue: true },
    { Key: 'LeaveRemaining', LabelKey: 'leaveRemaining', Width: 68, Sticky: true, NumericValue: true },
  ];

  private readonly TotalColumns: BangCongColumn[] = [
    { Key: 'ActualWorkdays', LabelKey: 'actualWorkdays', Width: 64, StickyEnd: true, NumericValue: true },
    { Key: 'LateEarlyHours', LabelKey: 'lateEarlyHours', Width: 66, StickyEnd: true, NumericValue: true },
  ];

  ShowDetails = true;
  Columns: BangCongColumn[] = [];
  DayGroups: BangCongDayGroup[] = [];
  HeaderColumns: string[] = [];
  DayHeaderColumns: string[] = [];
  DisplayedColumns: string[] = [];
  private QueryParamsSubscription?: Subscription;
  private CompanySubscription?: Subscription;
  private RowsSubscription?: Subscription;
  private ExportExcelSubscription?: Subscription;
  private HolidayDaysSubscription?: Subscription;
  private EmployeeOptionsSubscription?: Subscription;
  private DepartmentOptionsSubscription?: Subscription;
  private EmployeeOptionsPage = 0;
  private EmployeeOptionsFailedLoadMore = false;
  private readonly EmployeeOptionsByCode = new Map<string, ColumnFilterOption>();
  private readonly MaximumEmployeeCodes = 500;
  private TableResizeObserver?: BangCongResizeObserver;

  constructor(
    private Route: ActivatedRoute,
    private Router: Router,
    private Zone: NgZone,
    private Dialog: MatDialog,
    private CompanyService: CompanyService,
    private BangCongService: HRMBangCongService,
    private ChamCongTongHopService: HRMChamCongTongHopService,
    private LanguageService: LanguageService,
    private NotificationService: NotificationService,
  ) {}

  ngOnInit(): void {
    this.QueryParamsSubscription = this.Route.queryParamMap.subscribe(params => {
      const periodChanged = this.ApplyPeriod(params.get('month'));
      const search = params.get('search') ?? '';
      const companyID = this.GetCompanyFromQuery(params.get('company'));
      const isOffice = this.ParseBooleanFilter(params.get('office'));
      const foreign = params.get('foreign');
      const isForeign = foreign === 'all' ? null : this.ParseBooleanFilter(foreign) ?? false;
      const pageIndex = this.GetPageIndexFromQuery(params.get('page'));
      if (!periodChanged && search === this.SearchString
        && companyID === this.SelectedCompanyID
        && isOffice === this.SelectedIsOffice && isForeign === this.SelectedIsForeign
        && pageIndex === this.PageIndex) {
        return;
      }
      this.SearchString = search;
      this.SelectedIsOffice = isOffice;
      this.SelectedIsForeign = isForeign;
      this.PageIndex = pageIndex;
      if (companyID !== this.SelectedCompanyID) {
        this.SelectCompany(companyID);
        return;
      }
      if (periodChanged) {
        this.LoadHolidayDays();
      }
      this.LoadRows();
    });
    this.CompanyService.BaseParameter.Active = true;
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanySubscription = this.CompanyService.GetByMembershipID_ActiveToListAsync().pipe(
      finalize(() => { this.CompanyLoading = false; }),
    ).subscribe(
      response => {
        this.CompanyOptions = ((response as BaseResult).List || []).slice()
          .sort((first, second) => (first.SortOrder ?? 0) - (second.SortOrder ?? 0));
        this.SelectCompany(this.GetCompanyFromQuery(this.Route.snapshot.queryParamMap.get('company')));
      },
      () => { this.CompanyLoadFailed = true; },
    );
  }

  ngAfterViewInit(): void {
    const table = this.TableElement.nativeElement;
    const header = table.tHead;
    const viewport = this.TableViewport.nativeElement;
    const updateLoadingPosition = () => {
      viewport.style.setProperty('--bang-cong-header-height', `${header?.getBoundingClientRect().height ?? 0}px`);
    };
    updateLoadingPosition();
    const view = table.ownerDocument.defaultView as (Window & {
      ResizeObserver?: new (callback: () => void) => BangCongResizeObserver;
    }) | null;
    const Observer = view?.ResizeObserver;
    if (!Observer) {
      return;
    }

    this.Zone.runOutsideAngular(() => {
      // MatTable có thể đo cột trước khi bảng có kích thước hiển thị thực tế.
      const observer = new Observer(() => {
        this.Table.updateStickyColumnStyles();
        updateLoadingPosition();
      });
      observer.observe(table);
      if (header) {
        observer.observe(header);
      }
      this.TableResizeObserver = observer;
    });
  }

  ngOnDestroy(): void {
    this.TableResizeObserver?.disconnect();
    this.QueryParamsSubscription?.unsubscribe();
    this.CompanySubscription?.unsubscribe();
    this.RowsSubscription?.unsubscribe();
    this.ExportExcelSubscription?.unsubscribe();
    this.HolidayDaysSubscription?.unsubscribe();
    this.EmployeeOptionsSubscription?.unsubscribe();
    this.DepartmentOptionsSubscription?.unsubscribe();
  }

  UpdatePeriod(picker: HTMLInputElement): void {
    if (!this.ParsePeriod(picker.value)) {
      picker.value = this.SelectedPeriod;
      return;
    }

    this.Router.navigate([], {
      relativeTo: this.Route,
      queryParams: { month: picker.value, page: null },
      queryParamsHandling: 'merge',
      replaceUrl: true,
    }).then(navigated => {
      if (!navigated) {
        picker.value = this.SelectedPeriod;
      }
    }).catch(() => {
      picker.value = this.SelectedPeriod;
    });
  }

  private ApplyPeriod(value: string | null): boolean {
    const period = this.ParsePeriod(value) ?? {
      year: this.Today.getFullYear(),
      month: this.Today.getMonth() + 1,
    };
    const selectedPeriod = `${period.year}-${String(period.month).padStart(2, '0')}`;
    if (selectedPeriod === this.SelectedPeriod) {
      return false;
    }

    this.SelectedPeriod = selectedPeriod;
    this.SelectedMonth = period.month;
    this.UpdateColumns(period);
    return true;
  }

  private ParsePeriod(value: string | null): { year: number; month: number } | null {
    const period = value?.match(/^(\d{4})-(0[1-9]|1[0-2])$/);
    if (!period) {
      return null;
    }

    const year = Number(period[1]);
    return year >= this.FirstYear && year <= this.LastYear ? { year, month: Number(period[2]) } : null;
  }

  ChangeShowDetails(checked: boolean): void {
    this.ShowDetails = checked;
    this.UpdateColumns(this.ParsePeriod(this.SelectedPeriod));
  }

  private UpdateColumns(period: { year: number; month: number } | null): void {
    const weekdays = ['CN', 'T2', 'T3', 'T4', 'T5', 'T6', 'T7'];
    const dayColumns: BangCongColumn[] = [];
    const dayGroups: BangCongDayGroup[] = [];
    if (period && this.ShowDetails) {
      const dayCount = new Date(period.year, period.month, 0).getDate();
      for (let day = 1; day <= dayCount; day++) {
        const weekday = new Date(period.year, period.month - 1, day).getDay();
        const saturday = weekday === 6;
        const sunday = weekday === 0;
        dayGroups.push({
          Key: 'Day' + day,
          Label: String(day).padStart(2, '0'),
          Weekday: weekdays[weekday],
          Sunday: sunday,
        });
        dayColumns.push(
          { Key: 'Workday' + day, Label: 'NC', Width: 36, Day: true, Workday: day, Saturday: saturday, Sunday: sunday },
          { Key: 'Overtime' + day, Label: 'TC', Width: 36, Day: true, DayEnd: true, Saturday: saturday, Sunday: sunday },
        );
      }
    }

    const infoColumns = this.ShowDetails ? this.InfoColumns : this.InfoColumns.map(column =>
      column.SummaryWidth === undefined ? column : { ...column, Width: column.SummaryWidth },
    );
    this.DayGroups = dayGroups;
    this.Columns = [...infoColumns, ...dayColumns, ...this.TotalColumns];
    this.HeaderColumns = [...this.InfoColumns, ...dayGroups, ...this.TotalColumns].map(column => column.Key);
    this.DayHeaderColumns = dayColumns.map(column => column.Key);
    this.DisplayedColumns = this.Columns.map(column => column.Key);
  }

  TrackColumn(index: number, column: BangCongColumn | BangCongDayGroup): string {
    return column.Key;
  }

  GetValueColorClass(value?: string): string {
    // Các cột phép được định dạng en-US, trong đó dấu phẩy phân nhóm hàng nghìn.
    const numericValue = Number(value?.replace(/,/g, ''));
    if (numericValue < 0) {
      return 'bang-cong-negative-value';
    }
    if (numericValue > 0) {
      return 'bang-cong-positive-value';
    }
    return '';
  }

  ToggleRow(row: BangCongRow): void {
    this.SelectedRow = this.SelectedRow === row ? null : row;
  }

  OpenEmployeeAttendanceDetail(row: BangCongRow): void {
    this.Dialog.open<HRMBangCongDetailModalComponent, BangCongDetailData>(HRMBangCongDetailModalComponent, {
      width: '1360px',
      maxWidth: '94vw',
      panelClass: 'bang-cong-detail-panel',
      ariaLabel: 'Chi tiết bảng công',
      data: { MembershipID: row.MembershipID, Period: this.SelectedPeriod },
    });
  }

  ResetFilters(): void {
    this.ApplyPeriod(null);
    this.SearchString = '';
    this.SelectedIsOffice = null;
    this.SelectedIsForeign = false;
    this.PageIndex = 0;
    this.SelectCompany(this.GetCompanyFromQuery(null));
    void this.Router.navigate([], {
      relativeTo: this.Route,
      queryParams: {},
      replaceUrl: true,
    });
  }

  ExportExcel(): void {
    const companyID = this.SelectedCompanyID;
    const period = this.SelectedPeriod;
    if (!companyID || !period || this.ExportingExcel) {
      return;
    }

    this.ExportingExcel = true;
    this.ExportExcelError = '';
    this.ExportExcelSubscription = this.BangCongService.ExportExcel(
      this.GetReportFilter(companyID, period), this.ShowDetails,
    ).pipe(
      finalize(() => { this.ExportingExcel = false; }),
    ).subscribe(
      file => {
        const downloadUrl = URL.createObjectURL(file);
        const link = document.createElement('a');
        link.href = downloadUrl;
        const timestamp = formatDate(new Date(), 'yyyyMMddHHmmss', 'en-US');
        link.download = `BangCong_${period}_${timestamp}.xlsx`;
        document.body.appendChild(link);
        link.click();
        link.remove();
        setTimeout(() => URL.revokeObjectURL(downloadUrl), 0);
      },
      () => { this.ExportExcelError = 'Không thể xuất Excel bảng công. Vui lòng thử lại.'; },
    );
  }

  private GetReportFilter(companyID: number, period: string): BangCongReportFilter {
    return {
      CompanyID: companyID,
      Period: period,
      SearchString: this.SearchString.trim(),
      EmployeeCodes: this.SelectedEmployeeOptions.map(option => String(option.value)),
      DepartmentIds: this.GetSelectedDepartmentIds(),
      Language: this.LanguageService.Language,
      IsOffice: this.SelectedIsOffice ?? undefined,
      IsForeign: this.SelectedIsForeign ?? undefined,
    };
  }

  ChangeCompany(companyID: number | null): void {
    this.PageIndex = 0;
    this.SelectCompany(companyID);
    this.UpdateFilterQuery({ company: companyID ?? 'none', page: null });
  }

  private GetCompanyFromQuery(value: string | null): number | null {
    if (value === 'none') {
      return null;
    }
    return this.CompanyOptions.find(company => String(company.ID) === value)?.ID
      ?? this.CompanyOptions[0]?.ID ?? null;
  }

  private SelectCompany(companyID: number | null): void {
    if (this.EmployeeColumnFilter?.IsOpen) {
      this.EmployeeColumnFilter.ClosePanel();
    }
    if (this.DepartmentColumnFilter?.IsOpen) {
      this.DepartmentColumnFilter.ClosePanel();
    }
    this.SelectedCompanyID = companyID;
    this.SelectedEmployeeOptions = [];
    this.SelectedDepartmentOptions = [];
    this.EmployeeOptionsByCode.clear();
    this.EmployeeFilterError = '';
    this.ChangeEmployeeOptionsSearch('');
    this.LoadDepartmentOptions();
    this.LoadHolidayDays();
    this.TotalCount = 0;
    this.LoadRows();
  }

  ChangeSearch(search: string): void {
    this.SearchString = search;
    this.PageIndex = 0;
    this.UpdateFilterQuery({ search: search || null, page: null });
    this.LoadRows(300);
  }

  private UpdateFilterQuery(queryParams: Params): void {
    void this.Router.navigate([], {
      relativeTo: this.Route,
      queryParams,
      queryParamsHandling: 'merge',
      replaceUrl: true,
    });
  }

  ChangeEmploymentFilters(isOffice: boolean | null, isForeign: boolean | null): void {
    this.SelectedIsOffice = isOffice;
    this.SelectedIsForeign = isForeign;
    this.PageIndex = 0;
    this.UpdateFilterQuery({ office: isOffice, foreign: isForeign ?? 'all', page: null });
    this.LoadRows();
  }

  private ParseBooleanFilter(value: string | null): boolean | null {
    if (value === 'true' || value === 'false') {
      return value === 'true';
    }
    return null;
  }

  private GetPageIndexFromQuery(value: string | null): number {
    if (!value || !/^\d+$/.test(value)) {
      return 0;
    }
    const page = Number(value);
    return page > 0 && page <= 2147483647 ? page - 1 : 0;
  }

  ChangePage(event: PageEvent): void {
    this.PageIndex = event.pageIndex;
    this.PageSize = event.pageSize;
    this.UpdateFilterQuery({ page: this.PageIndex > 0 ? this.PageIndex + 1 : null });
    this.LoadRows();
  }

  ChangeEmployeeOptionsSearch(search: string): void {
    this.EmployeeOptionsSearch = search;
    this.LoadEmployeeOptions(false, search ? 300 : 0);
  }

  LoadMoreEmployeeOptions(): void {
    if (this.EmployeeOptionsHasMore && !this.EmployeeOptionsLoading) {
      this.LoadEmployeeOptions(true);
    }
  }

  RetryEmployeeOptions(): void {
    this.LoadEmployeeOptions(this.EmployeeOptionsFailedLoadMore);
  }

  ApplyEmployeeFilter(values: ColumnFilterValue[]): void {
    if (values.length > this.MaximumEmployeeCodes) {
      this.EmployeeFilterError = `Chỉ có thể lọc tối đa ${this.MaximumEmployeeCodes} mã nhân viên.`;
      return;
    }

    this.EmployeeFilterError = '';
    this.SelectedEmployeeOptions = values.map(value =>
      this.EmployeeOptionsByCode.get(String(value)) ?? { value, label: String(value) });
    this.PageIndex = 0;
    this.UpdateFilterQuery({ page: null });
    this.LoadRows();
  }

  ApplyDepartmentFilter(values: ColumnFilterValue[]): void {
    const options = [...this.DepartmentOptions, ...this.SelectedDepartmentOptions];
    this.SelectedDepartmentOptions = values.map(value =>
      options.find(option => option.value === value) ?? { value, label: String(value) });
    this.PageIndex = 0;
    this.UpdateFilterQuery({ page: null });
    this.LoadEmployeeOptions(false);
    this.LoadRows();
  }

  LoadDepartmentOptions(): void {
    this.DepartmentOptionsSubscription?.unsubscribe();
    this.DepartmentOptions = [];
    this.DepartmentOptionsLoadFailed = false;
    const companyID = this.SelectedCompanyID;
    this.DepartmentOptionsLoading = !!companyID;
    if (!companyID) {
      return;
    }

    this.DepartmentOptionsSubscription = this.BangCongService.GetDepartmentOptions(
      companyID, this.LanguageService.Language,
    ).subscribe(
      departments => {
        this.DepartmentOptions = departments.map(department => ({
          value: department.Id,
          label: department.LocalizedName,
          keywords: department.Name ?? '',
        }));
        this.SelectedDepartmentOptions = this.SelectedDepartmentOptions.map(selected =>
          this.DepartmentOptions.find(option => option.value === selected.value) ?? selected);
        this.DepartmentOptionsLoading = false;
      },
      () => {
        this.DepartmentOptionsLoadFailed = true;
        this.DepartmentOptionsLoading = false;
      },
    );
  }

  private GetSelectedDepartmentIds(): number[] {
    return this.SelectedDepartmentOptions.map(option => Number(option.value));
  }

  private LoadEmployeeOptions(loadMore: boolean, delay = 0): void {
    this.EmployeeOptionsSubscription?.unsubscribe();
    const companyID = this.SelectedCompanyID;
    const search = this.EmployeeOptionsSearch.trim();
    const page = loadMore ? this.EmployeeOptionsPage + 1 : 1;
    this.EmployeeOptionsLoading = !!companyID;
    this.EmployeeOptionsError = '';
    this.EmployeeOptionsFailedLoadMore = loadMore;
    if (!loadMore) {
      this.EmployeeOptions = [];
      this.EmployeeOptionsHasMore = false;
      this.EmployeeOptionsPage = 0;
    }
    if (!companyID) {
      return;
    }

    this.EmployeeOptionsSubscription = timer(delay).pipe(
      switchMap(() => this.BangCongService.GetEmployeeOptions(companyID, search, page, this.GetSelectedDepartmentIds())),
    ).subscribe(
      result => {
        const options = result.Items.map(employee => ({
          value: employee.EmployeeCode,
          label: employee.EmployeeName ? `${employee.EmployeeCode} — ${employee.EmployeeName}` : employee.EmployeeCode,
        }));
        options.forEach(option => this.EmployeeOptionsByCode.set(option.value, option));
        this.EmployeeOptions = loadMore ? [...this.EmployeeOptions, ...options] : options;
        this.EmployeeOptionsPage = page;
        this.EmployeeOptionsHasMore = result.HasMore;
        this.EmployeeOptionsLoading = false;
      },
      () => {
        this.EmployeeOptionsError = 'Không thể tải danh sách mã nhân viên.';
        this.EmployeeOptionsLoading = false;
      },
    );
  }

  private LoadHolidayDays(): void {
    this.HolidayDaysSubscription?.unsubscribe();
    this.HolidayDays.clear();
    const companyID = this.SelectedCompanyID;
    const selectedPeriod = this.SelectedPeriod;
    const period = this.ParsePeriod(selectedPeriod);
    if (!companyID || !period) {
      return;
    }

    const dayCount = new Date(period.year, period.month, 0).getDate();
    this.HolidayDaysLoading = true;
    this.HolidayDaysSubscription = this.ChamCongTongHopService.GetHolidays(companyID, period.year).pipe(
      finalize(() => { this.HolidayDaysLoading = false; }),
    ).subscribe(
      response => {
        const holidays = (response as { List?: BangCongHolidayRange[] }).List ?? [];
        // Giữ ngày lịch do ERP trả, tránh đổi ngày theo múi giờ trình duyệt.
        const ranges = holidays.map(holiday => ({
          start: holiday.DateBegin?.slice(0, 10) ?? '',
          end: holiday.DateEnd?.slice(0, 10) ?? '',
        }));
        for (let day = 1; day <= dayCount; day++) {
          const date = `${selectedPeriod}-${String(day).padStart(2, '0')}`;
          if (ranges.some(range => range.start && range.start <= date && date <= range.end)) {
            this.HolidayDays.add(day);
          }
        }
      },
      () => this.NotificationService.warn('Không thể tải danh sách ngày nghỉ lễ.'),
    );
  }

  private LoadRows(delay = 0): void {
    this.RowsSubscription?.unsubscribe();
    this.Rows = [];
    this.SelectedRow = null;
    this.RowsLoadFailed = false;
    this.RowsLoading = false;
    const company = this.CompanyOptions.find(option => option.ID === this.SelectedCompanyID);
    if (!company?.ID || !this.SelectedPeriod) {
      this.TotalCount = 0;
      return;
    }

    const companyID = company.ID;
    const period = this.SelectedPeriod;
    this.RowsLoading = true;
    this.RowsSubscription = timer(delay).pipe(
      switchMap(() => this.BangCongService.GetPage(
        this.GetReportFilter(companyID, period), this.PageIndex + 1, this.PageSize)),
      finalize(() => { this.RowsLoading = false; }),
    ).subscribe(
      result => {
        this.TotalCount = result.TotalCount;
        const pageChanged = result.Page !== this.PageIndex + 1;
        this.PageIndex = result.Page - 1;
        this.PageSize = result.PageSize;
        if (pageChanged) {
          this.UpdateFilterQuery({ page: result.Page > 1 ? result.Page : null });
        }
        this.Rows = result.Items.map(employee => {
          const values: Record<string, string> = {
            Company: company.Code || company.Name || '',
            EmployeeCode: employee.EmployeeCode ?? '',
            EmployeeName: employee.EmployeeName ?? '',
            Department: employee.LocalizedDepartmentName ?? employee.Department ?? '',
            StartDate: employee.StartDate?.split('-').reverse().join('/') ?? '',
            LeaveUsed: employee.UsedLeaveDays == null ? '' : formatNumber(-employee.UsedLeaveDays, 'en-US', '1.0-2'),
            LeaveRemaining: employee.LeaveRemaining == null ? '' : formatNumber(employee.LeaveRemaining, 'en-US', '1.0-2'),
            ActualWorkdays: employee.ActualWorkdays == null ? '' : formatNumber(employee.ActualWorkdays, 'en-US', '1.0-1'),
            LateEarlyHours: employee.LateEarlyHours == null ? '' : formatNumber(employee.LateEarlyHours, 'en-US', '1.0-1'),
          };
          if (employee.MonthlyLeaveChangeDays != null) {
            const monthlyLeaveChange = formatNumber(employee.MonthlyLeaveChangeDays, 'en-US', '1.0-2');
            values['ManualAdjustment'] = employee.MonthlyLeaveChangeDays > 0 ? '+' + monthlyLeaveChange : monthlyLeaveChange;
          }
          for (const day of employee.WorkedDays ?? []) {
            values['Workday' + day] = this.FullWorkdayMark;
          }
          for (const day of employee.AttendanceDays ?? []) {
            values['Workday' + day.Day] = day.Mark === '-' ? this.FullWorkdayMark : day.Mark;
          }
          for (const day of employee.OvertimeDays ?? []) {
            values['Overtime' + day.Day] = String(day.Hours);
          }
          const leaveByDay: Record<number, BangCongLeaveDay[]> = {};
          for (const leave of employee.LeaveDays ?? []) {
            (leaveByDay[leave.Day] ??= []).push(leave);
          }
          return { MembershipID: employee.MembershipID, Values: values, LeaveByDay: leaveByDay };
        });
      },
      () => {
        this.TotalCount = 0;
        this.RowsLoadFailed = true;
      },
    );
  }
}
