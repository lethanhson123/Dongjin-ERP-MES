import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { HRMNhanSuKeHoachCaLamViec } from './HRMNhanSuKeHoachCaLamViec.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class HRMNhanSuKeHoachCaLamViecService extends BaseService {
    DisplayColumns001: string[] = ['Save', 'No', 'CategoryDepartmentName', 'Display', 'CategoryProcessName', 'Quantity01', 'Quantity02', 'Quantity03', 'Quantity05', 'Quantity04', 'Quantity06'];
    DisplayColumns002: string[] = ['CategoryDepartmentName', 'Display', 'CategoryProcessName', 'Quantity01', 'Quantity02', 'Quantity03', 'Quantity04',];
    DisplayColumns003: string[] = ['CategoryDepartmentName', 'Display', 'CategoryProcessName', 'Quantity01', 'Quantity02', 'Quantity03', 'Quantity04', 'Quantity05', 'Quantity06',];
    DisplayColumns004: string[] = ['Display', 'CategoryProcessName', 'Quantity01', 'Quantity02', 'Quantity03', 'Quantity04', 'Quantity05', 'Quantity06', 'Quantity07', 'Quantity08',];
    DisplayColumns005: string[] = ['CategoryDepartmentName', 'Quantity01', 'Quantity02', 'Quantity03', 'Quantity04', 'Quantity05', 'Note',];
    DisplayColumns006: string[] = ['CategoryDepartmentName', 'Quantity01', 'Quantity02', 'Quantity03',];
    DisplayColumns007: string[] = ['CategoryDepartmentName', 'Display', 'CategoryProcessName', 'Quantity02', 'Quantity10', 'Quantity04', 'Quantity05',];
    DisplayColumns008: string[] = ['CategoryDepartmentName', 'Display', 'CategoryProcessName', 'Quantity11', 'Quantity12', 'Quantity13', 'Quantity02', 'Quantity03', 'Quantity04', 'Quantity05', 'Quantity06',];
    DisplayColumns009: string[] = ['CategoryDepartmentName', 'Display', 'CategoryProcessName', 'Quantity01', 'Quantity02', 'Quantity03', 'Quantity04', 'Quantity05', 'Quantity06', 'Save',];
    DisplayColumns010: string[] = ['CategoryDepartmentName', 'Display', 'CategoryProcessName', 'Quantity11', 'Quantity12', 'Quantity13', 'Quantity02', 'Quantity03', 'Quantity04', 'Quantity05', 'Quantity06', 'Save'];
    DisplayColumns011: string[] = ['CategoryDepartmentName', 'Display', 'CategoryProcessName', 'Quantity01', 'Quantity02', 'Quantity03', 'Quantity04', 'Quantity05', 'Quantity06', 'Save'];

    List: HRMNhanSuKeHoachCaLamViec[] | undefined;
    ListFilter: HRMNhanSuKeHoachCaLamViec[] | undefined;
    List01: HRMNhanSuKeHoachCaLamViec[] | undefined;
    List02: HRMNhanSuKeHoachCaLamViec[] | undefined;
    List03: HRMNhanSuKeHoachCaLamViec[] | undefined;
    List04: HRMNhanSuKeHoachCaLamViec[] | undefined;
    List05: HRMNhanSuKeHoachCaLamViec[] | undefined;
    FormData!: HRMNhanSuKeHoachCaLamViec;
    APIURL: string = environment.APIHRMURL;
    APIRootURL: string = environment.APIHRMRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "HRMNhanSuKeHoachCaLamViec";
    }
    GetByCompanyID_DateToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByCompanyID_DateToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByCategoryDepartmentID_ActionToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByCategoryDepartmentID_ActionToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByCompanyID_ActionToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByCompanyID_ActionToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByID_ActionToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByID_ActionToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByTEST01ToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByTEST01ToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByTEST02ToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByTEST02ToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByTEST03ToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByTEST03ToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByTEST04ToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByTEST04ToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByTEST05ToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByTEST05ToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByID_ActionToExcelAsync() {
        let url = this.APIURL + this.Controller + '/GetByID_ActionToExcelAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    SaveAndUploadFile002Async() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/SaveAndUploadFile002Async';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        if (this.FileToUpload) {
            if (this.FileToUpload.length > 0) {
                for (var i = 0; i < this.FileToUpload.length; i++) {
                    formUpload.append('file[]', this.FileToUpload[i]);
                }
            }
        }
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    SaveAndUploadFile003Async() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/SaveAndUploadFile003Async';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        if (this.FileToUpload) {
            if (this.FileToUpload.length > 0) {
                for (var i = 0; i < this.FileToUpload.length; i++) {
                    formUpload.append('file[]', this.FileToUpload[i]);
                }
            }
        }
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
}

