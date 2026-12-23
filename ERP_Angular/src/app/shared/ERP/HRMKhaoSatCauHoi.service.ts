import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { HRMKhaoSatCauHoi } from './HRMKhaoSatCauHoi.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class HRMKhaoSatCauHoiService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'HRMCauHoiID', 'Name', 'Display', 'SortOrder', 'Active', 'Save'];

    List: HRMKhaoSatCauHoi[] | undefined;
    ListFilter: HRMKhaoSatCauHoi[] | undefined;
    FormData!: HRMKhaoSatCauHoi;
    APIURL: string = environment.APIHRMURL;
    APIRootURL: string = environment.APIHRMRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "HRMKhaoSatCauHoi";
    }
    SyncAsync() {
        let url = this.APIURL + this.Controller + '/SyncAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }   
}

