import { Component, Inject, Optional } from '@angular/core';
import { formatNumber } from '@angular/common';
import { MAT_DIALOG_DATA } from '@angular/material/dialog';
import { ActivatedRoute, Router } from '@angular/router';
import { BehaviorSubject, Observable, of } from 'rxjs';
import { catchError, distinctUntilChanged, map, startWith, switchMap } from 'rxjs/operators';
import { LanguageService } from 'src/app/shared/Language.service';
import { BangCongDetail, BangCongDetailDay, BangCongLeaveDay } from 'src/app/shared/RD/HRMBangCong.model';
import { HRMBangCongService } from 'src/app/shared/RD/HRMBangCong.service';
import { environment } from 'src/environments/environment';

export interface BangCongDetailData {
  MembershipID: number;
  Period: string;
}

interface BangCongDetailCalendar {
  Period: string;
  Year: number;
  Month: number;
  Days: (number | null)[];
}

interface BangCongDetailView {
  Calendar: BangCongDetailCalendar | null;
  Employee?: BangCongDetail;
  DaysByNumber?: Record<number, BangCongDetailDay>;
  DayStatuses?: Record<number, BangCongDayStatus>;
  Loading?: boolean;
  LoadFailed?: boolean;
}

interface BangCongDayStatus {
  LabelKey: string;
  Tone?: 'leave' | 'holiday' | 'future' | 'warning';
  MissingPunch?: boolean;
  DayOff?: boolean;
  FullWorkday?: boolean;
  NonDeductibleLeave?: boolean;
  Leaves?: BangCongLeaveDay[];
  HolidayNames?: string[];
}

@Component({
  selector: 'app-hrm-bang-cong-detail-modal',
  templateUrl: './hrm-bang-cong-detail-modal.component.html',
  styleUrls: ['./hrm-bang-cong-detail-modal.component.css'],
})
export class HRMBangCongDetailModalComponent {
  readonly WeekdayKeys = ['T2', 'T3', 'T4', 'T5', 'T6', 'T7', 'CN'];
  readonly Metrics = [
    { Key: 'UsedLeaveDays', LabelKey: 'detail.summary.usedLeave', Icon: 'event_available', Unit: 'day', Tone: '', Digits: '1.0-2' },
    { Key: 'MonthlyLeaveChangeDays', LabelKey: 'detail.summary.leaveAdjustment', Icon: 'tune', Unit: 'day', Tone: '', Digits: '1.0-2' },
    { Key: 'LeaveRemaining', LabelKey: 'detail.summary.leaveRemaining', Icon: 'account_balance_wallet', Unit: 'day', Tone: 'leave', Digits: '1.0-2' },
    { Key: 'ActualWorkdays', LabelKey: 'columns.actualWorkdays', Icon: 'work', Unit: 'day', Tone: '', Digits: '1.0-1' },
    { Key: 'LateEarlyHours', LabelKey: 'detail.summary.lateEarly', Icon: 'schedule', Unit: 'hour', Tone: 'warning', Digits: '1.0-1' },
  ] as const;
  readonly CurrentPeriod = this.FormatPeriod(new Date());
  readonly Detail: Observable<BangCongDetailView>;
  private readonly DialogPeriod: BehaviorSubject<string>;

  constructor(
    private Route: ActivatedRoute,
    private Router: Router,
    private BangCongService: HRMBangCongService,
    private LanguageService: LanguageService,
    @Optional() @Inject(MAT_DIALOG_DATA) public readonly DialogData: BangCongDetailData | null,
  ) {
    this.DialogPeriod = new BehaviorSubject(DialogData?.Period ?? this.CurrentPeriod);
    const periodChanges = DialogData ? this.DialogPeriod : this.Route.queryParamMap.pipe(
      map(params => params.get('period') ?? this.CurrentPeriod),
    );
    this.Detail = periodChanges.pipe(
      distinctUntilChanged(),
      switchMap((period): Observable<BangCongDetailView> => {
        const Calendar = this.BuildCalendar(period);
        if (!Calendar) {
          return of({ Calendar });
        }

        return this.BangCongService.GetDetail(
          period, this.LanguageService.Language, DialogData?.MembershipID,
          this.Route.snapshot.queryParamMap.get(environment.Token),
        ).pipe(
          map(Employee => {
            const DaysByNumber: Record<number, BangCongDetailDay> = {};
            for (const day of Employee.Days ?? []) {
              DaysByNumber[day.Day] = day;
            }
            const DayStatuses = this.BuildDayStatuses(Calendar, Employee, DaysByNumber);
            return { Calendar, Employee, DaysByNumber, DayStatuses };
          }),
          startWith({ Calendar, Loading: true }),
          catchError(() => of({ Calendar, LoadFailed: true })),
        );
      }),
    );
  }

  FormatMetric(employee: BangCongDetail | undefined, metric: HRMBangCongDetailModalComponent['Metrics'][number]): string {
    const value = employee?.[metric.Key];
    if (value == null) {
      return '—';
    }

    if (metric.Key === 'MonthlyLeaveChangeDays') {
      return this.FormatLeaveChange(value);
    }
    const displayValue = metric.Key === 'UsedLeaveDays' ? -value : value;
    return formatNumber(displayValue, 'en-US', metric.Digits);
  }

  FormatLeaveChange(value: number): string {
    const formatted = formatNumber(value, 'en-US', '1.0-2');
    return value > 0 ? '+' + formatted : formatted;
  }

  FormatPunch(punch: string | null | undefined, period: string, day: number): string {
    if (!punch) {
      return '—';
    }

    // Hiển thị giờ chấm theo ngày lịch API trả về, không đổi múi giờ.
    const workDate = `${period}-${String(day).padStart(2, '0')}`;
    const punchDate = punch.slice(0, 10);
    const time = punch.slice(11, 16);
    if (punchDate === workDate) {
      return time;
    }
    return `${time} (${punchDate.slice(8, 10)}/${punchDate.slice(5, 7)})`;
  }

  private BuildDayStatuses(calendar: BangCongDetailCalendar, employee: BangCongDetail,
    daysByNumber: Record<number, BangCongDetailDay>): Record<number, BangCongDayStatus> {
    const leavesByDay: Record<number, BangCongLeaveDay[]> = {};
    for (const leave of employee.LeaveDays ?? []) {
      (leavesByDay[leave.Day] ??= []).push(leave);
    }
    const holidayDays = new Set(employee.HolidayDays ?? []);
    const holidayNamesByDay = new Map((employee.Holidays ?? []).map(holiday => [holiday.Day, holiday.Names] as const));
    const today = new Date();
    const todayPeriod = this.FormatPeriod(today);
    const statuses: Record<number, BangCongDayStatus> = {};
    for (const day of calendar.Days) {
      if (day === null) {
        continue;
      }
      const isFuture = calendar.Period > todayPeriod || (calendar.Period === todayPeriod && day > today.getDate());
      const isHoliday = holidayDays.has(day) || holidayNamesByDay.has(day);
      const status = this.GetDayStatus(daysByNumber[day], isFuture, leavesByDay[day], isHoliday);
      status.HolidayNames = holidayNamesByDay.get(day);
      statuses[day] = status;
    }
    return statuses;
  }

  private GetDayStatus(attendance: BangCongDetailDay | undefined, isFuture: boolean,
    leaves: BangCongLeaveDay[] | undefined, isHoliday: boolean): BangCongDayStatus {
    if (leaves) {
      const isHalfDay = leaves.length === 1 && leaves[0].DurationDays === 0.5;
      return {
        LabelKey: isHalfDay ? 'detail.dayStatus.halfDayLeave' : 'detail.dayStatus.leave',
        Tone: 'leave',
        NonDeductibleLeave: !leaves.some(leave => leave.IsDeduct),
        Leaves: leaves,
      };
    }
    if (isHoliday) {
      return { LabelKey: 'detail.dayStatus.holiday', Tone: 'holiday' };
    }
    if (isFuture) {
      return { LabelKey: 'detail.dayStatus.future', Tone: 'future' };
    }
    if (attendance?.CheckIn && attendance.CheckOut) {
      return (attendance.LateEarlyHours ?? 0) < 0
        ? { LabelKey: 'detail.dayStatus.lateEarly', Tone: 'warning' }
        : { LabelKey: 'detail.dayStatus.worked', FullWorkday: true };
    }
    if (attendance?.CheckIn || attendance?.CheckOut) {
      return { LabelKey: 'detail.dayStatus.missingPunch', Tone: 'warning', MissingPunch: true };
    }
    if ((attendance?.OvertimeHours ?? 0) > 0) {
      return { LabelKey: 'legend.overtime' };
    }
    return { LabelKey: 'detail.dayStatus.dayOff', DayOff: true };
  }

  StepMonth(calendar: BangCongDetailCalendar, step: number): void {
    const date = new Date();
    date.setFullYear(calendar.Year, calendar.Month - 1 + step, 1);
    this.ChangePeriod(this.FormatPeriod(date));
  }

  ChangePeriod(period: string): void {
    if (!this.IsValidPeriod(period)) {
      return;
    }

    if (this.DialogData) {
      this.DialogPeriod.next(period);
      return;
    }

    void this.Router.navigate([], { relativeTo: this.Route, queryParams: { period } });
  }

  private BuildCalendar(period: string): BangCongDetailCalendar | null {
    if (!this.IsValidPeriod(period)) {
      return null;
    }

    const [year, month] = period.split('-').map(Number);
    const first = new Date();
    first.setFullYear(year, month - 1, 1);
    const offset = (first.getDay() + 6) % 7;

    const last = new Date();
    last.setFullYear(year, month, 0);
    const dayCount = last.getDate();
    const cellCount = Math.ceil((offset + dayCount) / 7) * 7;
    const days = Array.from({ length: cellCount }, (_, index) => {
      const day = index - offset + 1;
      return day >= 1 && day <= dayCount ? day : null;
    });

    return { Period: period, Year: year, Month: month, Days: days };
  }

  private IsValidPeriod(period: string): boolean {
    return /^(?!0000)\d{4}-(0[1-9]|1[0-2])$/.test(period);
  }

  private FormatPeriod(date: Date): string {
    const year = String(date.getFullYear()).padStart(4, '0');
    const month = String(date.getMonth() + 1).padStart(2, '0');
    return `${year}-${month}`;
  }
}
