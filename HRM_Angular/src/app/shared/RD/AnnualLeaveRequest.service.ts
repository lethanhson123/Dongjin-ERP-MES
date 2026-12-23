import { Injectable } from '@angular/core';
import { HttpClient, HttpParams, HttpResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { LanguageService } from 'src/app/shared/Language.service';
import { AnnualLeaveDepartmentOption } from './AnnualLeaveDepartmentOption.model';
import {
  AnnualLeaveRequest,
  AnnualLeaveRequestExcelDownload,
  AnnualLeaveRequestFilter,
  AnnualLeaveRequestEmployeeOptionsResult,
} from './AnnualLeaveRequest.model';
import { BaseService } from '../ERP/Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})

export class AnnualLeaveRequestService extends BaseService {
  DisplayColumns001: string[] = ['No', 'Id', 'Status', 'RequestCode', 'EmployeeCode', 'EmployeeName', 'LeaveDays', 'SubmitDate', 'CompletedDate', 'Detail'];
  DisplayColumns002: string[] = ['EmployeeCode', 'EmployeeName', 'LeaveDays'];
  DisplayColumns004: string[] = ['No', 'Id', 'RequestCode', 'EmployeeCode', 'EmployeeName', 'DepartmentName', 'Source', 'LeaveType', 'LeaveDays', 'FromDate', 'ToDate', 'LeaveReason', 'Status', 'CreatedDate'];

  List: AnnualLeaveRequest[] | undefined;
  ListFilter: AnnualLeaveRequest[] | undefined;
  ListSummary: AnnualLeaveRequest[] | undefined;
  DataSourceSummary: any;
  FormData!: AnnualLeaveRequest;
  APIURL: string = environment.APIRDURL;
  APIRootURL: string = environment.APIRDRootURL;
  constructor(public httpClient: HttpClient, public LanguageService: LanguageService) {
    super(httpClient);
    this.Controller = 'AnnualLeaveRequest';
  }

  GetAnnualLeaveTypesAsync() {
    const url = this.APIURL + 'AnnualLeaveType/GetByLeaveTypeAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }

  GetDepartmentOptionsAsync(filter?: AnnualLeaveRequestFilter): Observable<AnnualLeaveDepartmentOption[]> {
    const url = this.APIURL + this.Controller + '/GetDepartmentOptionsAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify({
      ...(filter || this.BaseParameter),
      Language: this.LanguageService.Language,
    }));
    return this.httpClient.post<AnnualLeaveDepartmentOption[]>(url, formUpload, { headers: this.Headers });
  }

  GetEmployeeOptionsAsync(filter: AnnualLeaveRequestFilter): Observable<AnnualLeaveRequestEmployeeOptionsResult> {
    const url = this.APIURL + this.Controller + '/GetEmployeeOptionsAsync';
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(filter));
    return this.httpClient.post<AnnualLeaveRequestEmployeeOptionsResult>(
      url, formUpload, { headers: this.Headers },
    );
  }

  SaveFullAsync(model: any) {
    const url = this.APIURL + this.Controller + '/SaveFullAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(model));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }

  GetByCompanyID_DateBegin_DateEnd_SearchStringToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByCompanyID_DateBegin_DateEnd_SearchStringToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }

  GetPagedListAsync(filter: AnnualLeaveRequestFilter) {
    const url = this.APIURL + this.Controller + '/GetPagedListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(filter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }

  GetByCompanyID_DateBegin_DateEnd_SearchStringToExcelAsync(filter?: AnnualLeaveRequestFilter) {
    const url = this.APIURL + this.Controller + '/GetByCompanyID_DateBegin_DateEnd_SearchStringToExcelAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(filter || this.BaseParameter));
    return this.httpClient.post(url, formUpload, {
      headers: this.Headers,
      observe: 'response',
      responseType: 'blob',
    }).pipe(
      map((response: HttpResponse<Blob>) => this.CreateExcelDownload(response)),
    );
  }
  GetByDateBegin_DateEnd_SearchStringToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByDateBegin_DateEnd_SearchStringToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }

  private CreateExcelDownload(response: HttpResponse<Blob>): AnnualLeaveRequestExcelDownload {
    return {
      Blob: response.body || new Blob(),
      FileName: this.GetFileNameFromContentDisposition(response.headers.get('Content-Disposition'))
        || 'AnnualLeaveRequest.xlsx',
    };
  }

  private GetFileNameFromContentDisposition(contentDisposition: string | null): string | null {
    if (!contentDisposition) {
      return null;
    }

    const encodedFileNameMatch = contentDisposition.match(/filename\*=UTF-8''([^;]+)/i);
    if (encodedFileNameMatch && encodedFileNameMatch[1]) {
      try {
        return decodeURIComponent(encodedFileNameMatch[1].trim().replace(/^"|"$/g, ''));
      } catch {
        return encodedFileNameMatch[1].trim().replace(/^"|"$/g, '');
      }
    }

    const fileNameMatch = contentDisposition.match(/filename="?([^";]+)"?/i);
    return fileNameMatch && fileNameMatch[1] ? fileNameMatch[1].trim() : null;
  }
}
