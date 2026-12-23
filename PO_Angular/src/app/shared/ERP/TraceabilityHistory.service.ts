import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { TraceabilityHistory } from './TraceabilityHistory.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
  providedIn: 'root',
})
export class TraceabilityHistoryService extends BaseService {
  DisplayColumns001: string[] = ['No', 'ID', 'CompanyName', 'Active', 'ParentID', 'Date', 'Code', 'MaterialCode', 'Barcode'];
  DisplayColumns002: string[] = ['No', 'ID', 'Date', 'POCode', 'WorkOrder', 'BOMECN', 'MaterialCode', 'Quantity', 'Quantity01', 'Quantity02', 'QuantityActual', 'Quantity03', 'QuantityGAP', 'Barcode'];
  DisplayColumns003: string[] = ['No', 'Date', 'MaterialID', 'QuantityGAP', 'ParentID', 'Barcode', 'WorkOrder', 'ID'];
  DisplayColumns004: string[] = ['No', 'ParentID', 'QuantityGAP'];
  DisplayColumns005: string[] = [
    'No',
    'ID',
    'Date',
    'MaterialCode',
    'Quantity',
    'Quantity01',
    'Quantity02',
    'QuantityActual',
    'Quantity03',
    'QuantityGAP',
    'WarehouseOutputID',
    'POCode',
    'WorkOrder',
    'BOMECN',
    'Barcode',
  ];
  DisplayColumns006: string[] = ['No', 'Barcode', 'QuantityGAP', 'Quantity', 'QuantityActual', 'Quantity03'];

  List: TraceabilityHistory[] | undefined;
  ListFilter: TraceabilityHistory[] | undefined;
  FormData!: TraceabilityHistory;
  APIURL: string = environment.APITraceabilityURL;
  APIRootURL: string = environment.APITraceabilityRootURL;
  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'TraceabilityHistory';
  }

  GetByCompanyID_Begin_End_SearchStringToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByCompanyID_Begin_End_SearchStringToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetStockByCompanyID_MaterialIDToListAsync() {
    let url = this.APIURL + this.Controller + '/GetStockByCompanyID_MaterialIDToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
}
