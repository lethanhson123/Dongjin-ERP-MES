import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { IQC_NG } from './IQC_NG.model';
import { BaseService } from '../ERP/Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
  providedIn: 'root',
})
export class IQC_NGService extends BaseService {
  DisplayColumns001: string[] = ['ID', 'CreateDate', 'CreateUser', 'MaterialCode', 'ErrorInfo', 'NGQty', 'Barcode'];
  DisplayColumns002: string[] = ['MaterialCode', 'NGQty', ];

  List: IQC_NG[] | undefined;
  ListFilter: IQC_NG[] | undefined;
  FormData!: IQC_NG;
  APIURL: string = environment.APIMESURL;
  APIRootURL: string = environment.APIMESRootURL;
  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'IQC_NG';
  }
  GetByCompanyID_Begin_End_SearchStringToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByCompanyID_Begin_End_SearchStringToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
}
