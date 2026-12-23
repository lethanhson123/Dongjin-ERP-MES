import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { HRMChamCongNhatKyCount } from './HRMChamCongNhatKyCount.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class HRMChamCongNhatKyCountService extends BaseService {
    DisplayColumns001: string[] = ['No', 'Date', 'CompanyName', 'CategoryDepartmentName', 'CategoryProcessName', 'Count'];

    List: HRMChamCongNhatKyCount[] | undefined;
    ListFilter: HRMChamCongNhatKyCount[] | undefined;
    FormData!: HRMChamCongNhatKyCount;
    APIURL: string = environment.APIHRMURL;
    APIRootURL: string = environment.APIHRMRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "HRMChamCongNhatKyCount";
    }
    GetByCompanyID_DateToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByCompanyID_DateToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
}

