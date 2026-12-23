import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { HRMCauHoiDapAn } from './HRMCauHoiDapAn.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class HRMCauHoiDapAnService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'Name', 'Display', 'SortOrder', 'Active', 'Save'];

    List: HRMCauHoiDapAn[] | undefined;
    ListFilter: HRMCauHoiDapAn[] | undefined;
    FormData!: HRMCauHoiDapAn;
    APIURL: string = environment.APIHRMURL;
    APIRootURL: string = environment.APIHRMRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "HRMCauHoiDapAn";
    }
}

