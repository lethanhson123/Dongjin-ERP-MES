import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { WarehouseInputDetailBarcodeQCError } from './WarehouseInputDetailBarcodeQCError.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
  providedIn: 'root',
})
export class WarehouseInputDetailBarcodeQCErrorService extends BaseService {
  DisplayColumns001: string[] = ['No', 'ID', 'Note', 'Code', 'Name', 'Quantity', 'FileName', 'UpdateDate', 'UpdateUserCode', 'ParentName', 'ParentID', 'Save'];

  List: WarehouseInputDetailBarcodeQCError[] | undefined;
  ListFilter: WarehouseInputDetailBarcodeQCError[] | undefined;
  FormData!: WarehouseInputDetailBarcodeQCError;
  APIURL: string = environment.APIWarehouseInputDetailBarcodeURL;
  APIRootURL: string = environment.APIWarehouseInputDetailBarcodeRootURL;
  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'WarehouseInputDetailBarcodeQCError';
  }
  GetByWarehouseInputDetailBarcodeIDToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByWarehouseInputDetailBarcodeIDToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  UpdateRangeByWarehouseInputDetailBarcodeIDToListAsync() {
    let url = this.APIURL + this.Controller + '/UpdateRangeByWarehouseInputDetailBarcodeIDToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  SaveAsync() {    
    let url = this.APIURL + this.Controller + '/SaveAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
}
