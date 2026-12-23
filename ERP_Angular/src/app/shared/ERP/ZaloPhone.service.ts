import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { ZaloPhone } from 'src/app/shared/ERP/ZaloPhone.model';
import { BaseService } from './Base.service';
@Injectable({
    providedIn: 'root'
})
export class ZaloPhoneService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'Code', 'DateBegin', 'Active', 'IsSync', 'Note', 'Save',];

    List: ZaloPhone[] | undefined;
    ListFilter: ZaloPhone[] | undefined;
    FormData!: ZaloPhone;
    APIURL: string = environment.APIHRMURL;
    APIRootURL: string = environment.APIHRMRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "ZaloPhone";
    }
    SendZaloTuyenDungCongNhan2026Async() {
        let url = this.APIURL + this.Controller + '/SendZaloTuyenDungCongNhan2026Async';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByCompanyID_DateBegin_DateEndToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByCompanyID_DateBegin_DateEndToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
}

