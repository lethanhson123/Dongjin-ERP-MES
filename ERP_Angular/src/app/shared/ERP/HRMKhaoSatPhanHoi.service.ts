import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { HRMKhaoSatPhanHoi } from './HRMKhaoSatPhanHoi.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class HRMKhaoSatPhanHoiService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'Date', 'Code', 'Name', 'Display', 'Description', 'Note',];
    DisplayColumns002: string[] = ['No', 'ID', 'Date', 'Code', 'Name', 'Display', 'Description', 'Note', 'FileName'];

    List: HRMKhaoSatPhanHoi[] | undefined;
    ListFilter: HRMKhaoSatPhanHoi[] | undefined;
    FormData!: HRMKhaoSatPhanHoi;
    APIURL: string = environment.APIHRMURL;
    APIRootURL: string = environment.APIHRMRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "HRMKhaoSatPhanHoi";
    }
}

