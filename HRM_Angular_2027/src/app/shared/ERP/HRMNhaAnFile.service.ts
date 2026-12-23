import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { HRMNhaAnFile } from './HRMNhaAnFile.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
  providedIn: 'root',
})
export class HRMNhaAnFileService extends BaseService {
  DisplayColumns001: string[] = ['No', 'ID', 'UpdateUserCode', 'SortOrder', 'UpdateDate', 'FileName', 'Save'];

  List: HRMNhaAnFile[] | undefined;
  ListFilter: HRMNhaAnFile[] | undefined;
  FormData!: HRMNhaAnFile;
  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'HRMNhaAnFile';
  }
  GetByUpdateDateToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByUpdateDateToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
}
