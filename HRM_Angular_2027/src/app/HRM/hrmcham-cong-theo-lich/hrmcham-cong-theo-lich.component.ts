import { AfterViewInit, Component } from '@angular/core';
import { PageEvent } from '@angular/material/paginator';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { CategoryHRMPhongBanService } from 'src/app/shared/ERP/CategoryHRMPhongBan.service';
import { HRMChamCongTongHopService } from 'src/app/shared/ERP/HRMChamCongTongHop.service';
import { Membership } from 'src/app/shared/ERP/Membership.model';
import { MembershipService } from 'src/app/shared/ERP/Membership.service';
import { environment } from 'src/environments/environment';

interface AttendanceCalendarCell {
  Date: Date | null;
  Row?: any;
  Holidays?: any[];
}

@Component({
  selector: 'app-hrmcham-cong-theo-lich',
  templateUrl: './hrmcham-cong-theo-lich.component.html',
  styleUrls: ['./hrmcham-cong-theo-lich.component.css']
})
export class HRMChamCongTheoLichComponent implements AfterViewInit {
  Employees: Membership[] = [];
  FilteredEmployees: Membership[] = [];
  SelectedEmployee?: Membership;
  SearchString = '';
  EmployeePageIndex = 0;
  EmployeePageSize = 10;
  EmployeeTotalCount = 0;
  SelectedMonth = new Date(new Date().getFullYear(), new Date().getMonth(), 1);
  MonthOptions = Array.from({ length: 12 }, (_, index) => index + 1);
  YearOptions: number[];
  CalendarCells: AttendanceCalendarCell[] = [];
  Holidays: any[] = [];
  IsLoadingEmployees = false;
  IsLoadingCalendar = false;

  constructor(
    public HRMChamCongTongHopService: HRMChamCongTongHopService,
    public MembershipService: MembershipService,
    public CompanyService: CompanyService,
    public CategoryHRMPhongBanService: CategoryHRMPhongBanService,
  ) {
    const today = new Date();
    this.YearOptions = Array.from({ length: 11 }, (_, index) => today.getFullYear() - 5 + index);
    this.HRMChamCongTongHopService.BaseParameter.CompanyID = Number(localStorage.getItem(environment.CompanyID));
    this.HRMChamCongTongHopService.BaseParameter.CategoryHRMPhongBanID = 0;
    this.SetMonthParameter();
  }

  ngAfterViewInit(): void {
    this.LoadEmployees();
  }

  get CurrentMonthNumber(): number { return this.SelectedMonth.getMonth() + 1; }
  get CurrentYear(): number { return this.SelectedMonth.getFullYear(); }
  get CurrentMonthLabel(): string {
    return new Intl.DateTimeFormat('vi-VN', { month: 'long', year: 'numeric' }).format(this.SelectedMonth);
  }

  LoadEmployees(): void {
    this.IsLoadingEmployees = true;
    this.MembershipService.BaseParameter.CompanyID = this.HRMChamCongTongHopService.BaseParameter.CompanyID;
    this.MembershipService.BaseParameter.SearchString = '';
    this.MembershipService.GetByCompanyID_SearchStringToListAsync().subscribe(
      (response: any) => {
        this.Employees = response?.List || [];
        this.EmployeeTotalCount = Number(response?.Count ?? this.Employees.length);
        this.FilterEmployees();
        if (this.FilteredEmployees.length) this.SelectEmployee(this.FilteredEmployees[0]);
      },
      () => { this.Employees = []; this.FilteredEmployees = []; this.EmployeeTotalCount = 0; },
      () => this.IsLoadingEmployees = false,
    );
  }

  FilterEmployees(resetPage: boolean = true): void {
    if (resetPage) this.EmployeePageIndex = 0;
    const value = this.SearchString.trim().toLowerCase();
    const filteredEmployees = this.Employees.filter(employee => !value
      || (employee.UserName || '').toLowerCase().includes(value)
      || (employee.Name || '').toLowerCase().includes(value)
      || (employee.Code || '').toLowerCase().includes(value));
    this.EmployeeTotalCount = filteredEmployees.length;
    const startIndex = this.EmployeePageIndex * this.EmployeePageSize;
    this.FilteredEmployees = filteredEmployees.slice(startIndex, startIndex + this.EmployeePageSize);
    if (this.SelectedEmployee && !this.FilteredEmployees.some(employee => employee.ID === this.SelectedEmployee?.ID)
      && filteredEmployees.length) {
      this.SelectedEmployee = undefined;
    }
  }

  EmployeePageChange(event: PageEvent): void {
    this.EmployeePageIndex = event.pageIndex;
    this.EmployeePageSize = event.pageSize;
    this.FilterEmployees(false);
  }

  SelectEmployee(employee: Membership): void {
    this.SelectedEmployee = employee;
    this.LoadCalendar();
  }

  MonthChange(value: number | string): void {
    this.SelectedMonth = new Date(this.CurrentYear, Number(value) - 1, 1);
    this.SetMonthParameter();
    this.LoadCalendar();
  }

  YearChange(value: number | string): void {
    this.SelectedMonth = new Date(Number(value), this.CurrentMonthNumber - 1, 1);
    this.SetMonthParameter();
    this.LoadCalendar();
  }

  PreviousMonth(): void {
    this.SelectedMonth = new Date(this.CurrentYear, this.CurrentMonthNumber - 2, 1);
    this.SetMonthParameter();
    this.LoadCalendar();
  }

  NextMonth(): void {
    this.SelectedMonth = new Date(this.CurrentYear, this.CurrentMonthNumber, 1);
    this.SetMonthParameter();
    this.LoadCalendar();
  }

  LoadCalendar(): void {
    if (!this.SelectedEmployee?.UserName) return;
    this.IsLoadingCalendar = true;
    const companyID = Number(this.HRMChamCongTongHopService.BaseParameter.CompanyID);
    this.HRMChamCongTongHopService.GetHolidays(companyID, this.CurrentYear).subscribe(
      (response: any) => {
        this.Holidays = response?.List || [];
        this.LoadAttendanceRows();
      },
      () => {
        this.Holidays = [];
        this.LoadAttendanceRows();
      },
    );
  }

  private LoadAttendanceRows(): void {
    this.HRMChamCongTongHopService.BaseParameter.SearchString = this.SelectedEmployee.UserName;
    this.HRMChamCongTongHopService.GetByCompanyID_CategoryHRMPhongBanID_MonthAsyncToList().subscribe(
      (response: any) => this.CalendarCells = this.BuildCalendarCells(response?.List || []),
      () => this.CalendarCells = this.BuildCalendarCells([]),
      () => this.IsLoadingCalendar = false,
    );
  }

  GetHolidayName(holiday: any): string {
    return holiday?.Name || holiday?.Description || holiday?.Code || '';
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
    return key
      ? `hrm-cham-cong-tong-hop.${key}`
      : (status || 'hrm-cham-cong-theo-lich.notUpdated');
  }

  GetStatusBadgeStyle(status: string): { [key: string]: string } {
    if (status === 'Đã đi làm' || status === 'Đã chấm công') return { 'background-color': '#e6f4ea', 'color': '#137333' };
    if (status === 'Nghỉ làm' || status === 'Không có ca kế hoạch') return { 'background-color': '#fce8e6', 'color': '#c5221f' };
    if (status === 'Chưa chấm công giờ vào' || status === 'Chưa chấm công giờ ra' || status === 'Thiếu chấm công') return { 'background-color': '#fef7e0', 'color': '#b06000' };
    return { 'background-color': '#f1f3f4', 'color': '#5f6368' };
  }

  IsSunday(date: Date | null): boolean { return date != null && date.getDay() === 0; }

  private SetMonthParameter(): void {
    this.HRMChamCongTongHopService.BaseParameter.Year = this.CurrentYear;
    this.HRMChamCongTongHopService.BaseParameter.Month = this.CurrentMonthNumber;
  }

  private BuildCalendarCells(rows: any[]): AttendanceCalendarCell[] {
    const cells: AttendanceCalendarCell[] = [];
    const byDate = new Map<string, any>();
    rows.forEach(row => byDate.set(this.GetDateKey(row.Date), row));
    const firstDay = new Date(this.CurrentYear, this.CurrentMonthNumber - 1, 1);
    for (let index = 0; index < (firstDay.getDay() + 6) % 7; index++) cells.push({ Date: null });
    const daysInMonth = new Date(this.CurrentYear, this.CurrentMonthNumber, 0).getDate();
    for (let day = 1; day <= daysInMonth; day++) {
      const date = new Date(this.CurrentYear, this.CurrentMonthNumber - 1, day);
      const dateKey = this.GetDateKey(date);
      const holidays = this.Holidays.filter(holiday => {
        const begin = String(holiday.DateBegin || '').substring(0, 10);
        const end = String(holiday.DateEnd || holiday.DateBegin || '').substring(0, 10);
        return begin && end && begin <= dateKey && dateKey <= end;
      });
      cells.push({ Date: date, Row: byDate.get(dateKey), Holidays: holidays });
    }
    while (cells.length < 35 || cells.length % 7 !== 0) cells.push({ Date: null });
    return cells;
  }

  private GetDateKey(value: string | Date): string {
    if (value instanceof Date) return `${value.getFullYear()}-${String(value.getMonth() + 1).padStart(2, '0')}-${String(value.getDate()).padStart(2, '0')}`;
    return String(value || '').substring(0, 10);
  }
}
