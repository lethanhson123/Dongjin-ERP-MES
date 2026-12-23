import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { TORDERLIST } from './TORDERLIST.model';
import { BaseService } from '../ERP/Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
  providedIn: 'root',
})
export class TORDERLISTService extends BaseService {
  DisplayColumns001: string[] = [
    'No',
    'ORDER_IDX',
    'OR_NO',
    'WORK_WEEK',
    'LEAD_NO',
    'PROJECT',
    'TOT_QTY',
    'ADJ_AF_QTY',
    'CUR_LEADS',
    'CT_LEADS',
    'CT_LEADS_PR',
    'GRP',
    'PRT',
    'DT',
    'MC',
    'MC2',
    'BUNDLE_SIZE',
    'HOOK_RACK',
    'WIRE',
    'T1_DIR',
    'TERM1',
    'STRIP1',
    'SEAL1',
    'CCH_W1',
    'ICH_W1',
    'T2_DIR',
    'TERM2',
    'STRIP2',
    'SEAL2',
    'CCH_W2',
    'ICH_W2',
    'SP_ST',
    'REP',
    'DSCN_YN',
    'PERFORMN',
    'CONDITION',
    'CREATE_DTM',
    'CREATE_USER',
    'UPDATE_DTM',
    'UPDATE_USER',
    'FCTRY_NM',
    'MTRL_RQUST',
    'TORDER_FG',
    'TOEXCEL_QTY',
    'PO_ID',
    'BOM_ID',
    'POID',
    'POCode',
    'BOMID',
    'BOMECN',
    'BOMVersion',
    'ProductionOrderOutputScheduleID',
    'WorkOrder',
    'Save',
  ];
  DisplayColumns002: string[] = [
    'No',
    'ORDER_IDX',
    'CREATE_DTM',
    'CREATE_USER',
    'UPDATE_DTM',
    'UPDATE_USER',
    'CONDITION',
    'PROJECT',
    'TORDER_FG',
    'LEAD_NO',
    'TOEXCEL_QTY',
    'PERFORMN',
    'MC',
    'MC2',
    'POCode',
    'BOMCode',
    'BOMECN',
    'WorkOrder',
  ];

  List: TORDERLIST[] | undefined;
  ListFilter: TORDERLIST[] | undefined;
  FormData!: TORDERLIST;
  APIURL: string = environment.APIMESURL;
  APIRootURL: string = environment.APIMESRootURL;
  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'TORDERLIST';
  }
  GetByCompanyID_Begin_End_SearchStringToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByCompanyID_Begin_End_SearchStringToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetByCompanyID_IDToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByCompanyID_IDToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
}
