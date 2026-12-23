import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { HRMNhanSuKeHoachCaLamViecDetail } from './HRMNhanSuKeHoachCaLamViecDetail.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class HRMNhanSuKeHoachCaLamViecDetailService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'MembershipCode', 'MembershipName', 'CategoryHRMCaLamViecID'];

    List: HRMNhanSuKeHoachCaLamViecDetail[] | undefined;
    ListFilter: HRMNhanSuKeHoachCaLamViecDetail[] | undefined;
    FormData!: HRMNhanSuKeHoachCaLamViecDetail;
    APIURL: string = environment.APIHRMURL;
    APIRootURL: string = environment.APIHRMRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "HRMNhanSuKeHoachCaLamViecDetail";
    }
}

