import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { HRMChamCongLichSu } from './HRMChamCongLichSu.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
  providedIn: 'root',
})
export class HRMChamCongLichSuService extends BaseService {
  DisplayColumns001: string[] = [
    'Save',
    'No',
    'ID',    
    'Active',
    'CategoryHRMPhongBanName',
    'MembershipCode',    
    'Date',   
  ];

  List: HRMChamCongLichSu[] | undefined;
  ListFilter: HRMChamCongLichSu[] | undefined;
  FormData!: HRMChamCongLichSu;
  APIURL: string = environment.APIHRMURL;
  APIRootURL: string = environment.APIHRMRootURL;

  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'HRMChamCongLichSu';
  }
  SaveByBarcodeAsync() {
    this.Initialization();
    let url = this.APIURL + this.Controller + '/SaveByBarcodeAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  SaveByUserNameAsync() {
    this.Initialization();
    let url = this.APIURL + this.Controller + '/SaveByUserNameAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToExcelAsync() {
        let url = this.APIURL + this.Controller + '/GetByCompanyID_CategoryHRMPhongBanID_DateBegin_DateEnd_SearchStringToExcelAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
}
