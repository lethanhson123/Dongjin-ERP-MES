import { Base } from "../ERP/Base.model";
import { AnnualLeaveDetails } from "./AnnualLeaveDetails.model";

export class AnnualLeaveRequestFilter {
    CompanyID: number = 0;
    DateBegin?: Date;
    DateEnd?: Date;
    SearchString?: string;
    IsOffice?: boolean;
    CategoryDepartmentID?: number;
    EmployeeCodes?: string[];
    DepartmentIds?: number[];
    EmployeeSearchString?: string;
    PageIndex: number = 0;
    PageSize: number = 10;
    SortBy?: string;
    SortDirection?: string;
}

export class AnnualLeaveRequestEmployeeOptionsResult {
    StatusCode?: number;
    Message?: string;
    List: { EmployeeCode: string; EmployeeName?: string }[] = [];
    Count: number = 0;
}

export class AnnualLeaveRequest extends Base {
    Id?: number;
    Details?: AnnualLeaveDetails[];
    RequestCode?: string;
    EmployeeCode?: string;
    EmployeeName?: string;
    DepartmentName?: string;
    DepartmentId?: number;
    SupervisorName?: string;
    CreatedBy?: number;
    Status?: string;
    Year?: number;
    FromDate?: Date;
    FromTime?: string;
    ToDate?: Date;
    ToTime?: string;
    LeaveType?: string;
    LeaveReason?: string;
    LeaveDays?: number;
    Notes?: string;
    TotalLeaveDays?: number;
    UsedLeaveDays?: number;
    RemainingLeaveDays?: number;
    CreatedDate?: Date;
    UpdatedDate?: Date;
    SubmitDate?: Date;
    CompletedDate?: Date;
    IsDeleted?: number;
    IsWorker?: boolean;
    
}

export class AnnualLeaveRequestExcelDownload {
    Blob: Blob;
    FileName: string;
}


