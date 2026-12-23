import { Component, OnInit, ViewChild } from '@angular/core';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { HRMChamCongTongHopService } from 'src/app/shared/ERP/HRMChamCongTongHop.service';
import { LanguageService } from 'src/app/shared/Language.service';

interface AttendanceCalendarCell {
  Date: Date | null;
  Row?: any;
  Holidays?: any[];
}

@Component({
  selector: 'app-hrm-cham-cong-tong-hop001',
  templateUrl: './hrm-cham-cong-tong-hop001.component.html',
  styleUrls: ['./hrm-cham-cong-tong-hop001.component.css']
})
export class HrmChamCongTongHop001Component implements OnInit {
  @ViewChild('TongHopSort') TongHopSort: MatSort;
  @ViewChild('TongHopPaginator') TongHopPaginator: MatPaginator;

  ActiveTab: 'table' | 'calendar' = 'calendar';
  UserName = localStorage.getItem(environment.UserName) || '';
  SelectedMonthNumber: number;
  SelectedYear: number;
  MonthOptions = Array.from({ length: 12 }, (_, index) => index + 1);
  YearOptions: number[];
  CalendarCells: AttendanceCalendarCell[] = [];
  Holidays: any[] = [];
  MonthlySummary = {
    WorkedDays: 0,
    LeaveDays: 0,
    LateDays: 0,
    EarlyLeaveDays: 0,
    ApprovedOvertime: 0,
    ActualOvertime: 0,
  };

  constructor(
    public HRMChamCongTongHopService: HRMChamCongTongHopService,
    public LanguageService: LanguageService,
  ) {
    const today = new Date();
    this.HRMChamCongTongHopService.BaseParameter.CompanyID = Number(localStorage.getItem(environment.CompanyID));
    this.HRMChamCongTongHopService.BaseParameter.CategoryHRMPhongBanID = 0;
    this.HRMChamCongTongHopService.BaseParameter.SearchString = this.UserName;
    this.HRMChamCongTongHopService.BaseParameter.BaseModel = {
      ...(this.HRMChamCongTongHopService.BaseParameter.BaseModel || {}),
      IsOffice: true,
    };
    this.SelectedMonthNumber = today.getMonth() + 1;
    this.SelectedYear = today.getFullYear();
    this.YearOptions = Array.from({ length: 11 }, (_, index) => today.getFullYear() - 5 + index);
    this.SetMonthParameter();
  }

  ngOnInit(): void { }

  ngAfterViewInit(): void {
    this.Search();
  }

  MonthChange(value: number | string): void {
    this.SelectedMonthNumber = Number(value);
    this.SetMonthParameter();
    this.Search();
  }

  YearChange(value: number | string): void {
    this.SelectedYear = Number(value);
    this.SetMonthParameter();
    this.Search();
  }

  private SetMonthParameter(): void {
    this.HRMChamCongTongHopService.BaseParameter.Year = this.SelectedYear;
    this.HRMChamCongTongHopService.BaseParameter.Month = this.SelectedMonthNumber;
  }

  Search(): void {
    // Luôn lấy username từ localStorage, không cho người dùng đổi đối tượng tra cứu.
    this.HRMChamCongTongHopService.BaseParameter.SearchString = this.UserName;
    const companyID = Number(this.HRMChamCongTongHopService.BaseParameter.CompanyID);
    this.HRMChamCongTongHopService.GetHolidays(companyID, this.SelectedYear).subscribe(
      (res: any) => {
        this.Holidays = res?.List || [];
        this.CalendarCells = this.BuildCalendarCells(this.HRMChamCongTongHopService.List || []);
      },
      () => { this.Holidays = []; },
    );
    this.HRMChamCongTongHopService.SearchMonth(
      this.TongHopSort,
      this.TongHopPaginator,
      (list, response) => {
        this.CalendarCells = this.BuildCalendarCells(list);
        this.UpdateMonthlySummary(list, response);
      },
    );
  }

  private UpdateMonthlySummary(list: any[], response: any): void {
    this.MonthlySummary = {
      WorkedDays: new Set(list.filter(row => {
        const status = String(row.Status || '').trim();
        const dateKey = this.GetDateKey(row.Date);
        const [year, month] = dateKey.split('-').map(Number);
        const isInSelectedMonth = year === this.SelectedYear && month === this.SelectedMonthNumber;
        return isInSelectedMonth
          && ((status !== ''
            && status !== 'Nghỉ làm'
            && status !== 'Chưa cập nhật')
            || !!row.LeaveStatus);
      }).map(row => this.GetDateKey(row.Date))).size,
      LeaveDays: Number(response?.Count03 ?? list.filter(row => row.Status === 'Nghỉ làm').length),
      LateDays: Number(response?.Count04 ?? list.filter(row => Number(row.LateMinutes) > 0).length),
      EarlyLeaveDays: list.filter(row => Number(row.EarlyLeaveMinutes) > 0).length,
      ApprovedOvertime: Number(response?.Count05 ?? list.reduce((sum, row) => sum + Number(row.OvertimeHour || 0), 0)),
      ActualOvertime: Number(response?.Count06 ?? list.reduce((sum, row) => sum + Number(row.OvertimeHourThucTe || 0), 0)),
    };
  }

  SetTab(tab: 'table' | 'calendar'): void {
    this.ActiveTab = tab;
    if (tab === 'calendar') {
      this.CalendarCells = this.BuildCalendarCells(this.HRMChamCongTongHopService.List || []);
    }
  }

  get CurrentMonthLabel(): string {
    return new Intl.DateTimeFormat('vi-VN', { month: 'long', year: 'numeric' })
      .format(new Date(this.SelectedYear, this.SelectedMonthNumber - 1, 1));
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
      'Nghỉ phép đã duyệt': 'statusApprovedLeave',
      'Nghỉ phép đã duyệt + Có chấm công': 'statusApprovedLeaveWithAttendance',
    };
    const key = statusKeys[String(status || '').trim()];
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
      case 'Nghỉ phép đã duyệt':
      case 'Nghỉ phép đã duyệt + Có chấm công':
        return { 'background-color': '#e8eaf6', 'color': '#3949ab' };
      case 'Chưa chấm công giờ vào':
      case 'Chưa chấm công giờ ra':
      case 'Thiếu chấm công':
        return { 'background-color': '#fef7e0', 'color': '#b06000' };
      default:
        return { 'background-color': '#f1f3f4', 'color': '#5f6368' };
    }
  }

  private BuildCalendarCells(rows: any[]): AttendanceCalendarCell[] {
    const cells: AttendanceCalendarCell[] = [];
    const rowsByDate = new Map<string, any>();
    rows.forEach(row => rowsByDate.set(this.GetDateKey(row.Date), row));

    const firstDay = new Date(this.SelectedYear, this.SelectedMonthNumber - 1, 1);
    const leadingCells = (firstDay.getDay() + 6) % 7;
    for (let index = 0; index < leadingCells; index++) cells.push({ Date: null });

    const daysInMonth = new Date(this.SelectedYear, this.SelectedMonthNumber, 0).getDate();
    for (let day = 1; day <= daysInMonth; day++) {
      const date = new Date(this.SelectedYear, this.SelectedMonthNumber - 1, day);
      const dateKey = this.GetDateKey(date);
      const holidays = this.Holidays.filter(holiday => {
        const begin = this.GetDateKey(holiday.DateBegin);
        const end = this.GetDateKey(holiday.DateEnd);
        return begin <= dateKey && dateKey <= end;
      });
      cells.push({ Date: date, Row: rowsByDate.get(dateKey), Holidays: holidays });
    }

    while (cells.length < 35 || cells.length % 7 !== 0) cells.push({ Date: null });
    return cells;
  }

  private GetDateKey(value: string | Date): string {
    if (value instanceof Date) {
      return `${value.getFullYear()}-${String(value.getMonth() + 1).padStart(2, '0')}-${String(value.getDate()).padStart(2, '0')}`;
    }
    return String(value || '').substring(0, 10);
  }

  getDayOfWeek(value: string | Date): string {
    const day = new Date(value).getDay();
    const keys = [
      'hrm-cham-cong-tong-hop.weekdays.sun',
      'hrm-cham-cong-tong-hop.weekdays.mon',
      'hrm-cham-cong-tong-hop.weekdays.tue',
      'hrm-cham-cong-tong-hop.weekdays.wed',
      'hrm-cham-cong-tong-hop.weekdays.thu',
      'hrm-cham-cong-tong-hop.weekdays.fri',
      'hrm-cham-cong-tong-hop.weekdays.sat',
    ];
    return this.LanguageService.TranslateService.instant(keys[day]);
  }

  isSunday(value: string | Date): boolean {
    return new Date(value).getDay() === 0;
  }

  get DisplayColumns(): string[] { return this.HRMChamCongTongHopService.DisplayColumns; }
}
