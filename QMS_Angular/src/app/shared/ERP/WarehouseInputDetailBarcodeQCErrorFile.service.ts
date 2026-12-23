import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { WarehouseInputDetailBarcodeQCErrorFile } from './WarehouseInputDetailBarcodeQCErrorFile.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
  providedIn: 'root',
})
export class WarehouseInputDetailBarcodeQCErrorFileService extends BaseService {
  DisplayColumns001: string[] = ['No', 'ID', 'Note', 'Code', 'Name', 'Quantity'];

  List: WarehouseInputDetailBarcodeQCErrorFile[] | undefined;
  ListFilter: WarehouseInputDetailBarcodeQCErrorFile[] | undefined;
  FormData!: WarehouseInputDetailBarcodeQCErrorFile;
  APIURL: string = environment.APIWarehouseInputDetailBarcodeURL;
  APIRootURL: string = environment.APIWarehouseInputDetailBarcodeRootURL;
  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'WarehouseInputDetailBarcodeQCErrorFile';
  }
  GetByWarehouseInputDetailBarcodeIDToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByWarehouseInputDetailBarcodeIDToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
 
}
