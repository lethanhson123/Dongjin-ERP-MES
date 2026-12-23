export class HRMTangCaOrder {
  Id: number;
  ApprovalRequestId: number;
  RequestCode: string;
  OvertimeDate: string;
  CompanyId?: number;
  CompanyName?: string;
  IsOffice: boolean;
  RequestDepartmentId?: number;
  RequestDepartmentName: string;
  LocalizedRequestDepartmentName: string;
  DepartmentNames: string;
  LocalizedDepartmentNames: string[];
  EmployeeCount: number;
  TotalHours: number;
  Status: string;
  CreatorName: string;
  CreatedDate: string;
  CompletedDate?: string;
}

export class HRMTangCaFilter {
  CompanyId?: number;
  FromDate?: string;
  ToDate?: string;
  DepartmentId?: number;
  RequestDepartmentId?: number;
  IsOffice?: boolean;
  Keyword?: string;
  Page: number = 1;
  PageSize: number = 10;
  SortBy: string = 'OvertimeDate';
  SortDirection: string = 'desc';
  Language?: string;
}

export class HRMTangCaOrderPagedResult {
  Items: HRMTangCaOrder[] = [];
  TotalCount: number = 0;
  Page: number = 1;
  PageSize: number = 10;
}

export class HRMTangCaEmployee {
  Id: number;
  ApprovalOvertimeId: number;
  ApprovalRequestId: number;
  RequestCode: string;
  EmployeeId: number;
  EmployeeCode: string;
  EmployeeName: string;
  DepartmentId?: number;
  DepartmentName: string;
  LocalizedDepartmentName: string;
  IsOffice: boolean;
  RequestDepartmentId?: number;
  RequestDepartmentName: string;
  LocalizedRequestDepartmentName: string;
  OvertimeDate: string;
  StartTime: string;
  EndTime: string;
  TotalMinutes: number;
  TotalHours: number;
  CompletedDate?: string;
  SignatureOrNote?: string;
}

export class HRMTangCaEmployeeFilter {
  CompanyId?: number;
  FromDate?: string;
  ToDate?: string;
  DepartmentId?: number;
  DepartmentIds?: number[];
  EmployeeCodes?: string[];
  RequestDepartmentId?: number;
  RequestDepartmentIds?: number[];
  IsOffice?: boolean;
  Keyword?: string;
  Page: number = 1;
  PageSize: number = 10;
  SortBy: string = 'EmployeeCode';
  SortDirection: string = 'asc';
  Language?: string;
}

export class HRMTangCaEmployeePagedResult {
  Items: HRMTangCaEmployee[] = [];
  TotalCount: number = 0;
  Page: number = 1;
  PageSize: number = 10;
}

export class HRMTangCaEmployeeOptionsFilter extends HRMTangCaEmployeeFilter {
  EmployeeSearchString?: string;
}

export class HRMTangCaEmployeeOptionsResult {
  Items: { EmployeeCode: string; EmployeeName?: string }[] = [];
  TotalCount: number = 0;
  Page: number = 1;
  PageSize: number = 20;
}

export class HRMTangCaReportFilter {
  CompanyId?: number;
  FromDate?: string;
  ToDate?: string;
  Language?: string;
}

export class HRMTangCaDepartmentOption {
  Id?: number;
  Name: string = '';
  LocalizedName: string = '';
  HrmName?: string;
  HrmDisplay?: string;
  HrmDescription?: string;
}

export class HRMTangCaRequestDepartmentOption {
  Id?: number;
  Name: string = '';
  LocalizedName: string = '';
  HrmName?: string;
  HrmDisplay?: string;
  HrmDescription?: string;
}

export class HRMTangCaFilterOptions {
  Departments: HRMTangCaDepartmentOption[] = [];
  RequestDepartments: HRMTangCaRequestDepartmentOption[] = [];
}

export class HRMTangCaDepartmentChart {
  DepartmentId?: number;
  DepartmentName: string;
  TotalHours: number;
}

export class HRMTangCaRequestDepartmentChart {
  RequestDepartmentId?: number;
  RequestDepartmentName: string;
  TotalHours: number;
}

export class HRMTangCaDivisionChart {
  IsOffice: boolean;
  TotalHours: number;
  Percentage: number;
}

export class HRMTangCaTrendChart {
  Date: string;
  TotalHours: number;
}

export class HRMTangCaReport {
  TotalHours: number;
  EmployeeCount: number;
  AverageHoursPerEmployee: number;
  TopDepartment: string;
  TopDepartmentHours: number;
  DepartmentHours: HRMTangCaDepartmentChart[];
  RequestDepartmentHours: HRMTangCaRequestDepartmentChart[];
  DivisionHours: HRMTangCaDivisionChart[];
  DailyTrends: HRMTangCaTrendChart[];
}

export class HRMTangCaExcelDownload {
  Blob: Blob;
  FileName: string;
}
