export type AnnualLeaveWorkerRequestSortField =
  'ApprovalRequestId' | 'RequestCode' | 'CreatedByName' | 'CreatedByDepartment' | 'EmployeeCount' | 'Status' | 'CreatedDate';

export interface AnnualLeaveWorkerRequestListFilter {
  Page: number;
  PageSize: number;
  FromDate: string | null;
  ToDate: string | null;
  DateFilterMode: 'created' | 'period';
  Search: string;
  SortBy: AnnualLeaveWorkerRequestSortField;
  SortDirection: 'asc' | 'desc';
}

export interface AnnualLeaveWorkerRequestListItem {
  WorkerRequestId: number;
  ApprovalRequestId: number;
  RequestCode: string;
  CreatedByName: string;
  CreatedByDepartment: string;
  WorkerDepartments: string[];
  EmployeeCount: number;
  Status: string;
  CreatedDate: string;
}

export interface AnnualLeaveWorkerCreateDraftResult {
  StatusCode: number;
  ErrorCode: string;
  Message: string;
  ApprovalRequestId: number;
  WorkerRequestId: number;
  RequestCode: string;
  CompanyId: number;
  CreatedByDepartmentId: number | null;
  CreatedByDepartmentName: string | null;
  EmployeeCode: string | null;
  CreatorName: string | null;
}

export interface AnnualLeaveWorkerCompanyOption {
  Id: number;
  Code: string;
  Name: string;
}

export interface AnnualLeaveWorkerWorkerOption {
  Id: number;
  EmployeeCode: string;
  Name: string;
  DepartmentId: number | null;
  DepartmentName: string;
}

export interface AnnualLeaveWorkerWorkerLookupResult {
  StatusCode: number;
  ErrorCode: string;
  Message: string;
  Companies: AnnualLeaveWorkerCompanyOption[];
  Workers: AnnualLeaveWorkerWorkerOption[];
}

export interface AnnualLeaveWorkerDraftDetail {
  Exists: boolean;
  IsActive: boolean | null;
  CurrentCompanyId: number | null;
  IsWorker: boolean | null;
  Id: number;
  MembershipId: number;
  EmployeeCode: string;
  EmployeeName: string;
  DepartmentId: number | null;
  DepartmentName: string | null;
  FromDate: string | null;
  FromTime: string | null;
  ToDate: string | null;
  ToTime: string | null;
  LeaveDays: number | null;
  LeaveType: string | null;
  LeaveReason: string | null;
  SortOrder: number;
}

export interface AnnualLeaveWorkerDraftApprover {
  Exists: boolean;
  IsActive: boolean | null;
  ApproverId: number;
  ApproverName: string;
  ApproverPicture: string;
  Position: string;
  EmployeeCode: string;
  DepartmentId: number | null;
  DepartmentName: string;
  ApproverRole: string | null;
  Sequence: number;
  Status: string;
}

export interface AnnualLeaveWorkerPrintResult {
  ApprovalRequestId: number;
  RequestCode: string;
  Title: string;
  Status: string;
  CompanyName: string | null;
  StoragePeriod: number | null;
  CreatedByName: string | null;
  CreatedByEmployeeCode: string | null;
  CreatedByDepartmentName: string | null;
  CreatedBySignature: string | null;
  CreatedDate: string;
  Details: AnnualLeaveWorkerPrintDetail[];
  Approvers: AnnualLeaveWorkerPrintApprover[];
}

export interface AnnualLeaveWorkerPrintDetail {
  EmployeeCode: string;
  EmployeeName: string;
  DepartmentName: string | null;
  FromDate: string | null;
  FromTime: string | null;
  ToDate: string | null;
  ToTime: string | null;
  LeaveDays: number | null;
  LeaveType: string | null;
  LeaveReason: string | null;
}

export interface AnnualLeaveWorkerPrintApprover {
  ApproverId: number;
  ApproverName: string | null;
  DepartmentName: string | null;
  Position: string | null;
  Responsibilities: string | null;
  ApproverRole: string | null;
  Sequence: number;
  Status: string;
  ApprovedDate: string | null;
  SignatureImage: string | null;
}

export interface AnnualLeaveWorkerDraftResult {
  Attachments?: { Id: number; Name: string; Size: number }[];
  ApprovalRequestId: number;
  WorkerRequestId: number;
  RequestCode: string;
  Title: string;
  CompanyId: number;
  CompanyName: string;
  Status: string;
  CreatedByName: string;
  CreatedByAvatarUrl: string;
  CreatedByPicture: string;
  CreatedByEmployeeCode: string;
  CreatedByDepartmentName: string;
  CreatedDate: string;
  CanEdit: boolean;
  CanCopy: boolean;
  CanSubmit: boolean;
  CanRecall: boolean;
  Details: AnnualLeaveWorkerDraftDetail[];
  Approvers: AnnualLeaveWorkerDraftApprover[];
  Viewers: AnnualLeaveWorkerDraftViewer[];
  Histories: AnnualLeaveWorkerHistoryItem[];
}

export interface AnnualLeaveWorkerHistoryItem {
  Id: number;
  Action: string;
  Description: string | null;
  PerformedByName: string | null;
  ActionDate: string;
}

export interface AnnualLeaveWorkerDraftViewer {
  ViewerId: number;
  ViewerName: string;
  EmployeeCode: string;
  Picture: string;
  DepartmentId: number | null;
  DepartmentName: string;
  Permission: string;
  Exists: boolean;
  IsActive: boolean | null;
}

export interface AnnualLeaveWorkerSaveModel {
  AttachmentsToRemove?: number[];
  ApprovalRequestId: number;
  Title: string;
  CompanyId: number;
  Details: {
    MembershipId: number | null;
    FromDate: string | null;
    FromTime: string | null;
    ToDate: string | null;
    ToTime: string | null;
    LeaveType: string | null;
    LeaveReason: string | null;
    SortOrder: number;
  }[];
  Approvers: { UserId: number; Role: string; Order: number; DepartmentId: number | null }[];
  Viewers: { UserId: number; DepartmentId: number | null }[];
}

export interface AnnualLeaveWorkerSaveResult {
  StatusCode: number;
  ApprovalRequestId: number;
  ApprovalSaved: boolean;
  BusinessDataSaved: boolean;
  OutcomeUncertain: boolean;
  EmailWarning?: string;
  Message: string;
}

export interface AnnualLeaveWorkerCopyResult {
  ApprovalRequestId: number;
  RequestCode: string;
  Status: string;
}

export interface AnnualLeaveWorkerDepartmentTreeNode {
  Id: number;
  Name: string;
  NameVn: string;
  NameEn: string;
  NameKr: string;
  UserCount: number;
  People: AnnualLeaveWorkerSelectionPerson[];
  Children: AnnualLeaveWorkerDepartmentTreeNode[];
}

export interface AnnualLeaveWorkerSelectionPerson {
  Id: number;
  EmployeeCode: string;
  FullName: string;
  DepartmentName: string;
  Position: string;
  Picture: string;
}

export interface AnnualLeaveWorkerRequestListResult {
  Items: AnnualLeaveWorkerRequestListItem[];
  TotalCount: number;
  Page: number;
  PageSize: number;
}

export interface AnnualLeaveWorkerExcelValidationResult {
  IsValid: boolean;
  TotalRows: number;
  Errors: string[];
  Rows: AnnualLeaveWorkerExcelRow[];
}

export interface AnnualLeaveWorkerExcelRow {
  RowIndex: number;
  MembershipId: number | null;
  EmployeeCode: string;
  EmployeeName: string;
  DepartmentId: number | null;
  DepartmentName: string;
  FromDate: string;
  FromTime: string;
  ToDate: string;
  ToTime: string;
  LeaveType: string;
  LeaveReason: string;
  Errors: string[];
}
