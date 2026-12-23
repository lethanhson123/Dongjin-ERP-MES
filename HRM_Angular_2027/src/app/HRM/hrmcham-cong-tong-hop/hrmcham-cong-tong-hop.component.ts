import { Component, OnInit, ViewChild } from '@angular/core';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { NotificationService } from 'src/app/shared/Notification.service';
import { environment } from 'src/environments/environment';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { CategoryHRMPhongBanService } from 'src/app/shared/ERP/CategoryHRMPhongBan.service';
import { HRMChamCongTongHopService } from 'src/app/shared/ERP/HRMChamCongTongHop.service';
import { LanguageService } from 'src/app/shared/Language.service';

@Component({
  selector: 'app-hrmcham-cong-tong-hop',
  templateUrl: './hrmcham-cong-tong-hop.component.html',
  styleUrls: ['./hrmcham-cong-tong-hop.component.css']
})
export class HRMChamCongTongHopComponent implements OnInit {
  @ViewChild('TongHopSort') TongHopSort: MatSort;
  @ViewChild('TongHopPaginator') TongHopPaginator: MatPaginator;


  constructor(
    public HRMChamCongTongHopService: HRMChamCongTongHopService,
    public CompanyService: CompanyService,
    public CategoryHRMPhongBanService: CategoryHRMPhongBanService,
    public NotificationService: NotificationService,
    public LanguageService: LanguageService,
  ) {
    this.LanguageService.OnLanguageChange.subscribe(() => this.UpdateDepartmentNames());
    this.HRMChamCongTongHopService.BaseParameter.CompanyID = 16;
    this.HRMChamCongTongHopService.BaseParameter.CategoryHRMPhongBanID = 0;
    const today = new Date();
    const todayKey = this.HRMChamCongTongHopService.FormatDate(today);
    this.SelectedDateBegin = todayKey;
    this.SelectedDateEnd = todayKey;
    this.HRMChamCongTongHopService.BaseParameter.Date = today;
    this.HRMChamCongTongHopService.BaseParameter.DateBegin = today;
    this.HRMChamCongTongHopService.BaseParameter.DateEnd = today;
    this.HRMChamCongTongHopService.BaseParameter.BaseModel = { IsOffice: this.IsOffice, IsAll: false };

  }

  SelectedDateBegin = '';
  SelectedDateEnd = '';

  DateChange(): void {
    const dateBegin = this.SelectedDateBegin ? new Date(`${this.SelectedDateBegin}`) : null;
    const dateEnd = this.SelectedDateEnd ? new Date(`${this.SelectedDateEnd}`) : null;
    this.HRMChamCongTongHopService.BaseParameter.DateBegin = dateBegin;
    this.HRMChamCongTongHopService.BaseParameter.DateEnd = dateEnd;
    this.HRMChamCongTongHopService.BaseParameter.Date = dateBegin;
  }

  ngOnInit(): void {
    this.CompanyService.ComponentGetByActiveToListAsync(this.HRMChamCongTongHopService);
    this.CategoryHRMPhongBanSearch();
  }

  ngAfterViewInit(): void {
    this.Search();
  }

  CompanyChange() {
    this.HRMChamCongTongHopService.BaseParameter.CategoryHRMPhongBanID = 0;
    this.CategoryHRMPhongBanSearch();
    this.Search();
  }

  CategoryHRMPhongBanSearch() {
    this.CategoryHRMPhongBanService.BaseParameter.CompanyID = this.HRMChamCongTongHopService.BaseParameter.CompanyID;
    this.CategoryHRMPhongBanService.BaseParameter.Active = true;
    this.CategoryHRMPhongBanService.ComponentGetByCompanyIDAndActiveToList(
      this.HRMChamCongTongHopService,
      this.ShowAll ? true : this.IsOffice
    );
    this.HRMChamCongTongHopService.BaseParameter.BaseModel = {
      ...(this.HRMChamCongTongHopService.BaseParameter.BaseModel || {}),
      IsOffice: this.IsOffice,
      IsAll: this.ShowAll,
    };
  }

  SetOffice(isOffice: boolean) {
    this.ShowAll = false;
    this.IsOffice = isOffice;
    this.HRMChamCongTongHopService.BaseParameter.CategoryHRMPhongBanID = 0;
    this.CategoryHRMPhongBanSearch();
    this.Search();
  }

  ShowAll = false;

  ShowAllChange(): void {
    this.HRMChamCongTongHopService.BaseParameter.CategoryHRMPhongBanID = 0;
    this.CategoryHRMPhongBanSearch();
    this.Search();
  }

  ExportExcel() {
    this.DateChange();
    if (!this.SelectedDateBegin || !this.SelectedDateEnd || this.SelectedDateEnd < this.SelectedDateBegin) {
      this.NotificationService.warn('Vui lòng chọn khoảng ngày hợp lệ.');
      return;
    }
    this.HRMChamCongTongHopService.BaseParameter.BaseModel = {
      ...(this.HRMChamCongTongHopService.BaseParameter.BaseModel || {}),
      IsOffice: this.IsOffice,
      IsAll: this.ShowAll,
    };
    this.HRMChamCongTongHopService.IsShowLoading = true;
    this.HRMChamCongTongHopService.GetByCompanyID_CategoryHRMPhongBanID_DateAsyncToExcel().subscribe(
      (res) => {
        const url = (res as BaseResult).Message;
        if (url) {
          window.open(url, '_blank');
        } else {
          this.NotificationService.warn(environment.SaveNotSuccess);
        }
      },
      () => this.NotificationService.warn(environment.SaveNotSuccess),
      () => { this.HRMChamCongTongHopService.IsShowLoading = false; },
    );
  }

  Holidays: any[] = [];

  private LoadHolidays(): void {
    const begin = this.HRMChamCongTongHopService.BaseParameter.DateBegin || new Date();
    const end = this.HRMChamCongTongHopService.BaseParameter.DateEnd || begin;
    const companyID = Number(this.HRMChamCongTongHopService.BaseParameter.CompanyID);
    const years = Array.from(new Set([new Date(begin).getFullYear(), new Date(end).getFullYear()]));
    this.Holidays = [];
    years.forEach(year => this.HRMChamCongTongHopService.GetHolidays(companyID, year).subscribe(
      (res: any) => this.Holidays = [...this.Holidays, ...(res?.List || [])],
      () => {},
    ));
  }

  GetHolidayName(value: string | Date): string {
    const dateKey = typeof value === 'string' ? value.substring(0, 10) : this.HRMChamCongTongHopService.FormatDate(value);
    const holiday = this.Holidays.find(item => {
      const begin = String(item.DateBegin || '').substring(0, 10);
      const end = String(item.DateEnd || '').substring(0, 10);
      return begin <= dateKey && dateKey <= end;
    });
    return holiday?.Name || holiday?.Description || holiday?.Code || '';
  }

  ActiveSummaryFilter: 'all' | 'lateEarly' | 'overtime' | 'needCheck' = 'all';
  ActiveColumnFilter = '';
  ColumnFilterValue = '';
  ColumnSearch: { [key: string]: string } = {};
  ColumnFilterPosition = { top: '0px', left: '0px' };

  OpenColumnFilter(column: string, event?: MouseEvent): void {
    event?.stopPropagation();
    if (this.ActiveColumnFilter === column) {
      this.ActiveColumnFilter = '';
      return;
    }
    this.ActiveColumnFilter = column;
    this.ColumnFilterValue = this.ColumnSearch[column] || '';
    if (event) {
      const rect = (event.currentTarget as HTMLElement).getBoundingClientRect();
      const width = 240;
      this.ColumnFilterPosition = {
        top: `${rect.bottom + 4}px`,
        left: `${Math.max(8, Math.min(rect.left, window.innerWidth - width - 8))}px`,
      };
    }
  }

  CloseColumnFilter(): void {
    this.ActiveColumnFilter = '';
  }

  ApplyColumnFilter(): void {
    this.ColumnSearch['CategoryHRMCaLamViecName'] = this.ColumnFilterValue.trim();
    this.ApplyAttendanceFilters();
    this.ActiveColumnFilter = '';
  }

  ClearColumnFilter(): void {
    this.ColumnFilterValue = '';
    this.ColumnSearch['CategoryHRMCaLamViecName'] = '';
    this.ApplyAttendanceFilters();
    this.ActiveColumnFilter = '';
  }

  FilterSummary(filter: 'all' | 'lateEarly' | 'overtime' | 'needCheck'): void {
    this.ActiveSummaryFilter = filter;
    this.ApplyAttendanceFilters();
    this.TongHopPaginator?.firstPage();
  }

  private ApplyAttendanceFilters(): void {
    const rows: any[] = this.HRMChamCongTongHopService.List || [];
    let filteredRows = rows;
    if (this.ActiveSummaryFilter === 'lateEarly') {
      filteredRows = filteredRows.filter(row => Number(row.LateMinutes) > 0 || Number(row.EarlyLeaveMinutes) > 0);
    } else if (this.ActiveSummaryFilter !== 'all') {
      const matchesSummary = (row: any) => this.ActiveSummaryFilter === 'overtime'
        ? Number(row.OvertimeHour) > 0
        : row.Status === 'Thiếu chấm công' || row.Status === 'Không có ca kế hoạch';
      const codes = new Set(filteredRows.filter(matchesSummary)
        .map(row => String(row.MembershipCode || '').trim().toLocaleLowerCase()));
      filteredRows = filteredRows.filter(row => codes.has(String(row.MembershipCode || '').trim().toLocaleLowerCase()));
    }
    const shiftSearch = (this.ColumnSearch['CategoryHRMCaLamViecName'] || '').trim().toLocaleLowerCase();
    if (shiftSearch) {
      filteredRows = filteredRows.filter(row => String(row.CategoryHRMCaLamViecName || '').toLocaleLowerCase().includes(shiftSearch));
    }
    this.HRMChamCongTongHopService.DataSource.data = filteredRows;
  }

  Search() {
    this.ActiveSummaryFilter = 'all';
    this.DateChange();
    if (!this.SelectedDateBegin || !this.SelectedDateEnd || this.SelectedDateEnd < this.SelectedDateBegin) {
      this.NotificationService.warn('Vui lòng chọn khoảng ngày hợp lệ.');
      return;
    }
    this.LoadHolidays();
    this.HRMChamCongTongHopService.BaseParameter.BaseModel = {
      ...(this.HRMChamCongTongHopService.BaseParameter.BaseModel || {}),
      IsOffice: this.IsOffice,
      IsAll: this.ShowAll,
    } as any;
    this.HRMChamCongTongHopService.Search(this.TongHopSort, this.TongHopPaginator);
  }

  GetDepartmentName(row: any): string {
    const department = this.CategoryHRMPhongBanService.List?.find(item =>
      Number(item.ID) === Number(row.CategoryHRMPhongBanID));
    if (!department) return row.CategoryHRMPhongBanName || '';
    if (this.LanguageService.Language === 'vi') {
      return department.Description || department.Name || department.Display || '';
    }
    if (this.LanguageService.Language === 'kr') {
      return department.Display || department.Name || department.Description || '';
    }
    return department.Name || department.Display || department.Description || '';
  }

  private UpdateDepartmentNames(): void {
    const rows = this.HRMChamCongTongHopService.List || [];
    rows.forEach(row => row.CategoryHRMPhongBanName = this.GetDepartmentName(row));
    this.HRMChamCongTongHopService.DataSource?.data &&
      (this.HRMChamCongTongHopService.DataSource.data = rows);
  }

  GetStatusName(status: string): string {
    const statusKeys: { [key: string]: string } = {
      'Đã đi làm': 'statusWorked',
      'Đã chấm công': 'statusCheckedIn',
      'Nghỉ làm': 'statusAbsent',
      'Không có ca kế hoạch': 'statusNoPlannedShift',
      'Chưa chấm công giờ vào': 'statusMissingCheckIn',
      'Chưa chấm công giờ ra': 'statusMissingCheckOut',
      'Thiếu chấm công': 'statusMissingAttendance',
    };
    const key = statusKeys[status];
    return key ? this.LanguageService.TranslateService.instant(`hrm-cham-cong-tong-hop.${key}`) : (status || '');
  }

  getStatusBadgeStyle(status: string): { [key: string]: string } {
    switch (status) {
      case 'Đã đi làm':
      case 'Đã chấm công':
        return { 'background-color': '#e6f4ea', 'color': '#137333' };
      case 'Nghỉ làm':
      case 'Không có ca kế hoạch':
        return { 'background-color': '#fce8e6', 'color': '#c5221f' };
      case 'Chưa chấm công giờ vào':
      case 'Chưa chấm công giờ ra':
      case 'Thiếu chấm công':
        return { 'background-color': '#fef7e0', 'color': '#b06000' };
      default:
        return { 'background-color': '#f1f3f4', 'color': '#5f6368' };
    }
  }

  getDayOfWeek(value: string | Date): string {
    const day = new Date(value).getDay();
    return ['Chủ nhật', 'Thứ 2', 'Thứ 3', 'Thứ 4', 'Thứ 5', 'Thứ 6', 'Thứ 7'][day];
  }

  isSunday(value: string | Date): boolean {
    return new Date(value).getDay() === 0;
  }

  get IsOffice() { return this.HRMChamCongTongHopService.IsOffice; }
  set IsOffice(value: boolean) { this.HRMChamCongTongHopService.IsOffice = value; }
  get SelectedDate() { return this.HRMChamCongTongHopService.SelectedDate; }
  set SelectedDate(value: string) { this.HRMChamCongTongHopService.SelectedDate = value; }
  get DisplayColumns() { return this.HRMChamCongTongHopService.DisplayColumns; }
  get Summary() { return this.HRMChamCongTongHopService.Summary; }

}
