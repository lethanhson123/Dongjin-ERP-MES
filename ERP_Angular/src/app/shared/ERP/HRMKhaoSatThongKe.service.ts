import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { HRMKhaoSatThongKe } from './HRMKhaoSatThongKe.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class HRMKhaoSatThongKeService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'Name', 'Display', 'Description', 'Note', 'Count'];

    List: HRMKhaoSatThongKe[] | undefined;
    ListFilter: HRMKhaoSatThongKe[] | undefined;
    FormData!: HRMKhaoSatThongKe;
    APIURL: string = environment.APIHRMURL;
    APIRootURL: string = environment.APIHRMRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "HRMKhaoSatThongKe";
    }
}

