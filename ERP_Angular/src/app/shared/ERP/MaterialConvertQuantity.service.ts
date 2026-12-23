import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { MaterialConvertQuantity } from './MaterialConvertQuantity.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
  providedIn: 'root',
})
export class MaterialConvertQuantityService extends BaseService {
  DisplayColumns001: string[] = ['No', 'ID', 'CompanyName', 'ParentName', 'Quantity01', 'CategoryUnitName01', 'Quantity02', 'CategoryUnitName02', 'Note', 'SortOrder', 'Active', 'Save'];
  DisplayColumns002: string[] = ['Save', 'No', 'Date', 'ParentName', 'QuantityInventory', 'MaterialCode', 'Quantity'];

  List: MaterialConvertQuantity[] | undefined;
  ListFilter: MaterialConvertQuantity[] | undefined;
  FormData!: MaterialConvertQuantity;
  APIURL: string = environment.APIMaterialURL;
  APIRootURL: string = environment.APIMaterialRootURL;
  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'MaterialConvertQuantity';
  }
  GetByCompanyID_Date_EmptyToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByCompanyID_Date_EmptyToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  SyncToWarehouseInputDetailBarcodeByCodeAsync() {
    let url = this.APIURL + this.Controller + '/SyncToWarehouseInputDetailBarcodeByCodeAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
}
