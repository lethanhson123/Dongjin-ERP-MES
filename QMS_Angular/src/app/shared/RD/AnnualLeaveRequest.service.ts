import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { AnnualLeaveRequest } from './AnnualLeaveRequest.model';
import { BaseService } from '../ERP/Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
  providedIn: 'root',
})
export class AnnualLeaveRequestService extends BaseService {
  DisplayColumns001: string[] = ['No', 'Id', 'Status', 'RequestCode', 'EmployeeCode', 'EmployeeName', 'LeaveDays', 'SubmitDate', 'CompletedDate', 'Detail'];
  DisplayColumns002: string[] = ['EmployeeCode', 'EmployeeName', 'LeaveDays'];
  DisplayColumns003: string[] = ['EmployeeCode', 'LeaveDays'];
  DisplayColumns004: string[] = ['No', 'Id', 'Status', 'RequestCode', 'EmployeeCode', 'LeaveDays', 'Detail', 'SubmitDate', 'CompletedDate',];

  List: AnnualLeaveRequest[] | undefined;
  ListFilter: AnnualLeaveRequest[] | undefined;
  ListSummary: AnnualLeaveRequest[] | undefined;
  DataSourceSummary: any;
  FormData!: AnnualLeaveRequest;
  APIURL: string = environment.APIRDURL;
  APIRootURL: string = environment.APIRDRootURL;
  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'AnnualLeaveRequest';
  }

  GetByCompanyID_DateBegin_DateEnd_SearchStringToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByCompanyID_DateBegin_DateEnd_SearchStringToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetByCompanyID_DateBegin_DateEnd_SearchStringToExcelAsync() {
    let url = this.APIURL + this.Controller + '/GetByCompanyID_DateBegin_DateEnd_SearchStringToExcelAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetByDateBegin_DateEnd_SearchStringToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByDateBegin_DateEnd_SearchStringToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
}
