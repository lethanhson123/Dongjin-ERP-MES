import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { BOM } from './BOM.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
  providedIn: 'root',
})
export class BOMService extends BaseService {
  List: BOM[] | undefined;
  ListFilter: BOM[] | undefined;
  FormData!: BOM;
  APIURL: string = environment.APIMaterialURL;
  APIRootURL: string = environment.APIMaterialRootURL;
  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'BOM';
  }

  GetByApprovalPartNoL1ToListAsync() {
    const token = localStorage.getItem(environment.Token);
    const headers = this.Headers.set('Authorization', 'Bearer ' + token);
    const url = this.APIURL + this.Controller + '/GetByApprovalPartNoL1ToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers });
  }
}
