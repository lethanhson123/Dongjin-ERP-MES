export interface BangCongLeaveDay {
  Day: number;
  Code: string;
  IsDeduct: boolean;
  LeaveTypeName?: string;
  DurationDays?: number;
  TimeRange?: string;
}

export interface BangCongReportFilter {
  CompanyID: number;
  Period: string;
  SearchString: string;
  EmployeeCodes: string[];
  DepartmentIds: number[];
  Language: string;
  IsOffice?: boolean;
  IsForeign?: boolean;
}

export interface BangCongReportPage {
  Items: {
    MembershipID: number;
    EmployeeCode: string | null;
    EmployeeName: string | null;
    Department: string | null;
    LocalizedDepartmentName?: string | null;
    StartDate: string | null;
    UsedLeaveDays?: number;
    LeaveRemaining: number | null;
    MonthlyLeaveChangeDays?: number;
    ActualWorkdays?: number;
    LateEarlyHours?: number;
    WorkedDays?: number[];
    AttendanceDays?: { Day: number; Mark: string }[];
    OvertimeDays?: { Day: number; Hours: number }[];
    LeaveDays?: BangCongLeaveDay[];
  }[];
  TotalCount: number;
  Page: number;
  PageSize: number;
}

export interface BangCongEmployeeOptionsPage {
  Items: { EmployeeCode: string; EmployeeName: string | null }[];
  HasMore: boolean;
}

export interface BangCongDetail {
  EmployeeCode: string | null;
  EmployeeName: string | null;
  Department: string;
  StartDate: string | null;
  UsedLeaveDays: number | null;
  MonthlyLeaveChangeDays: number | null;
  LeaveChangeBreakdown?: {
    MonthlyAccrualDays: number;
    SeniorityAccrualDays: number;
    OtherAdjustmentDays: number;
  } | null;
  LeaveRemaining: number | null;
  ActualWorkdays: number | null;
  LateEarlyHours: number | null;
  Days?: BangCongDetailDay[];
  LeaveDays?: BangCongLeaveDay[];
  HolidayDays?: number[];
  Holidays?: { Day: number; Names: string[] }[];
}

export interface BangCongDetailDay {
  Day: number;
  Shift: string | null;
  CheckIn: string | null;
  CheckOut: string | null;
  AdditionalPunches?: string[];
  LateEarlyHours: number | null;
  OvertimeHours: number | null;
}

export interface BangCongDepartmentOption {
  Id: number;
  Name: string | null;
  LocalizedName: string;
}
