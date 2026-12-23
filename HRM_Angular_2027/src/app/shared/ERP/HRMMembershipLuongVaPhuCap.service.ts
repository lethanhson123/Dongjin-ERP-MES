import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BaseService } from './Base.service';
import { environment } from 'src/environments/environment';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class HRMMembershipLuongVaPhuCapService extends BaseService {
  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'HRMMembershipLuongVaPhuCap';
  }

  private createSalaryParameter(parameter: any): FormData {
    const form = new FormData();
    form.append('BaseParameter', JSON.stringify(parameter));
    return form;
  }

  SaveBasicSalary(parameter: any, selfService: boolean): Observable<any> {
    const route = selfService ? 'SaveBasicSalaryForEmployeeAsync' : 'SaveBasicSalaryAsync';
    return this.httpClient.post(this.APIURL + this.Controller + '/' + route,
      this.createSalaryParameter(parameter), { headers: this.Headers });
  }

  GetByMemberShipCodeAndDate(): Observable<any> {
    const url = this.APIURL + this.Controller + '/GetByMemberShipCodeAndDate';
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }

  GetCurrentMembership(): Observable<any> {
    const url = this.APIURL + this.Controller + '/GetCurrentMembershipAsync';
    const formUpload = new FormData();
    formUpload.append('BaseParameter', '{}');
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }

  GetSalarySlip(parameter: any): Observable<string> {
    const url = this.APIURL + this.Controller + '/GetMembershipByCodeAndCompanyAsync';
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(parameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers, responseType: 'text' });
  }

  GetSalarySlipEmployees(parameter: any): Observable<any> {
    const url = this.APIURL + this.Controller + '/GetSalarySlipEmployeesAsync';
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(parameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }

  GetSalarySlipForEmployee(parameter: any): Observable<string> {
    const url = this.APIURL + this.Controller + '/GetSalarySlipForEmployeeAsync';
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(parameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers, responseType: 'text' });
  }

  private createImportParameter(rows: any[]): any {
    return {
      BaseModel: { Description: JSON.stringify(rows) },
      MembershipID: Number(localStorage.getItem(environment.UserID)) || undefined,
    };
  }

  PreviewImport(rows: any[]): Observable<any> {
    const url = this.APIURL + this.Controller + '/PreviewImport';
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.createImportParameter(rows)));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }

  SaveAndUploadExcelFile(rows: any[]): Observable<any> {
    const url = this.APIURL + this.Controller + '/SaveAndUploadExcelFile';
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.createImportParameter(rows)));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
}
