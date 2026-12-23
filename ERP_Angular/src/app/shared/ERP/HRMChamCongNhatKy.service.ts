import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { HRMChamCongNhatKy } from './HRMChamCongNhatKy.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class HRMChamCongNhatKyService extends BaseService {
    DisplayColumns001: string[] = ['Save', 'Active', 'IsCompleteBegin', 'IsCompleteEnd', 'No', 'CategoryProcessName', 'Note', 'CompanyName', 'MembershipCode', 'DateBegin', 'CategoryDepartmentNameBegin', 'DateEnd', 'CategoryDepartmentNameEnd', 'CategoryHRMSuatAnName',  'MembershipFileName', 'FileNameBegin', 'FileNameEnd', 'NoteBegin', 'NoteEnd', 'Hour', 'Minute', 'Second', 'Code'];
    DisplayColumns002: string[] = ['No', 'CompanyName', 'MembershipCode', 'MembershipName', 'DateBegin', 'CategoryDepartmentNameBegin', 'DateEnd', 'CategoryDepartmentNameEnd', 'Hour', 'Minute', 'Second', 'CategoryHRMSuatAnName', 'Note',];
    DisplayColumns003: string[] = ['Save', 'Active', 'No', 'Note', 'CompanyName', 'MembershipCode', 'CategoryProcessName', 'CategoryHRMCaLamViecName', 'DateBegin', 'CategoryDepartmentNameBegin', 'DateEnd', 'CategoryDepartmentNameEnd', 'CategoryHRMSuatAnName',  'MembershipFileName', 'FileNameBegin', 'FileNameEnd', 'NoteBegin', 'NoteEnd', 'Hour', 'Minute', 'Second', 'Code'];


    List: HRMChamCongNhatKy[] | undefined;
    ListFilter: HRMChamCongNhatKy[] | undefined;
    FormData!: HRMChamCongNhatKy;
    APIURL: string = environment.APIHRMURL;
    APIRootURL: string = environment.APIHRMRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "HRMChamCongNhatKy";
    }
    Save2026Async() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/Save2026Async';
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
    GetByCompanyID_DateBegin_DateEndToExcelAsync() {
        let url = this.APIURL + this.Controller + '/GetByCompanyID_DateBegin_DateEndToExcelAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByCompanyID_CategoryDepartmentID_DateBegin_DateEndToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByCompanyID_CategoryDepartmentID_DateBegin_DateEndToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByCompanyID_CategoryDepartmentID_DateBegin_DateEndToExcelAsync() {
        let url = this.APIURL + this.Controller + '/GetByCompanyID_CategoryDepartmentID_DateBegin_DateEndToExcelAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToExcelAsync() {
        let url = this.APIURL + this.Controller + '/GetByCompanyID_CategoryDepartmentID_DateBegin_DateEnd_SearchStringToExcelAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
}

