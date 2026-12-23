import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { HRMPhanHoi } from './HRMPhanHoi.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class HRMPhanHoiService extends BaseService {
    DisplayColumns001: string[] = ['Save', 'No', 'ID', 'FileName', 'CompanyName', 'UpdateDate', 'Code', 'Note', 'Description'];

    List: HRMPhanHoi[] | undefined;
    ListFilter: HRMPhanHoi[] | undefined;
    FormData!: HRMPhanHoi;
    APIURL: string = environment.APIHRMURL;
    APIRootURL: string = environment.APIHRMRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "HRMPhanHoi";
    }
    GetByCompanyID_Begin_EndToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByCompanyID_Begin_EndToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
}

