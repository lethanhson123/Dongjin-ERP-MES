import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { Traceability } from './Traceability.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
  providedIn: 'root',
})
export class TraceabilityService extends BaseService {
  DisplayColumns001: string[] = ['No', 'ID', 'CompanyName', 'Active', 'MESID', 'Date', 'MaterialCode', 'BOMID', 'BundleSize', 'Quantity', 'Barcode'];
  DisplayColumns002: string[] = ['CompanyName', 'Date', 'Barcode'];
  DisplayColumns003: string[] = ['Date', 'Barcode'];
  DisplayColumns004: string[] = ['No', 'Active', 'CompanyName', 'POID', 'ID', 'Date', 'MaterialCode', 'BOMID', 'BundleSize', 'Quantity', 'Barcode'];
  DisplayColumns005: string[] = ['No', 'Date', 'MaterialCode', 'Quantity', 'Barcode',  ];
  DisplayColumns006: string[] = ['No', 'ParentID', 'MaterialCode', 'Quantity', 'Barcode', ];
  DisplayColumns007: string[] = ['No', 'MaterialCode', 'Quantity', 'Barcode',  ];
  DisplayColumns008: string[] = ['No', 'MaterialCode', 'Quantity', 'Description',];
  DisplayColumns009: string[] = ['No', 'MaterialCode', 'Code01', 'Code02', 'Code03', 'Description',];
  DisplayColumns010: string[] = ['No', 'MaterialCode', 'Quantity',];
  DisplayColumns011: string[] = ['No', 'Description', 'MaterialCode', 'Code01', 'Code02', 'Code03', 'Code04', 'Quantity', 'Code05',];

  List: Traceability[] | undefined;
  ListFilter: Traceability[] | undefined;
  FormData!: Traceability;
  APIURL: string = environment.APITraceabilityURL;
  APIRootURL: string = environment.APITraceabilityRootURL;
  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'Traceability';
  }

  GetByCompanyID_Begin_End_SearchStringToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByCompanyID_Begin_End_SearchStringToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetByRandomToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByRandomToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetBySearchStringAsync() {
    let url = this.APIURL + this.Controller + '/GetBySearchStringAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetByCompanyID_Begin_End_SearchString_ActionToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByCompanyID_Begin_End_SearchString_ActionToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetBySearchStringViaBarcodeRawMaterialToListAsync() {
    let url = this.APIURL + this.Controller + '/GetBySearchStringViaBarcodeRawMaterialToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetByPOIDToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByPOIDToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetDashboardByCompanyID_ProductionOrderDetailIDToListAsync() {
    let url = this.APIURL + this.Controller + '/GetDashboardByCompanyID_ProductionOrderDetailIDToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetDashboardByCompanyID_Date_ProductionOrderProductionPlanIDToListAsync() {
    let url = this.APIURL + this.Controller + '/GetDashboardByCompanyID_Date_ProductionOrderProductionPlanIDToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetDashboardByCompanyID_DateToListAsync() {
    let url = this.APIURL + this.Controller + '/GetDashboardByCompanyID_DateToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
}
