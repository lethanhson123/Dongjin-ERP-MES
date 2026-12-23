import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { torder_lead_bom } from './torder_lead_bom.model';
import { BaseService } from '../ERP/Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class torder_lead_bomService extends BaseService{
 DisplayColumns001: string[] = ['No', 'LEAD_INDEX', 'LEAD_SCN', 'LEAD_PN', 'BUNDLE_SIZE', 'TARGET_UPH', 'W_PN_IDX', 'T1_PN_IDX', 'S1_PN_IDX', 'T2_PN_IDX', 'S2_PN_IDX', 'STRIP1', 'STRIP2', 'CCH_W1', 'ICH_W1', 'CCH_W2', 'ICH_W2', 'T1NO', 'T2NO', 'W_LINK', 'WR_NO', 'WIRE_NM', 'W_Diameter', 'W_Color', 'W_Length', 'DSCN_YN', 'CREATE_DTM', 'CREATE_USER', 'UPDATE_DTM', 'UPDATE_USER', 'CompanyID', 'ECN', 'BOMID', 'FinishGoods', 'ParentID', 'Terminal01', 'Terminal02', 'SEAL01', 'SEAL02', 'Save'];

    List: torder_lead_bom[] | undefined;
    ListFilter: torder_lead_bom[] | undefined;
    FormData!: torder_lead_bom;
      APIURL: string = environment.APIMESURL;
    APIRootURL: string = environment.APIMESRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "torder_lead_bom";
    }
}

