import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { MembershipMenuGroupDetail } from './MembershipMenuGroupDetail.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class MembershipMenuGroupDetailService extends BaseService {
    List: MembershipMenuGroupDetail[] | undefined;
    ListFilter: MembershipMenuGroupDetail[] | undefined;
    FormData!: MembershipMenuGroupDetail;
    APIURL: string = environment.APIMembershipURL;
    APIRootURL: string = environment.APIMembershipRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "MembershipMenuGroupDetail";
    }

    GetCompanyPermissionByParentIDToListAsync() {
        let url = this.APIURL + this.Controller + '/GetCompanyPermissionByParentIDToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }

    GetDepartmentPermissionByParentIDToListAsync() {
        let url = this.APIURL + this.Controller + '/GetDepartmentPermissionByParentIDToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }

    GetApplicationPermissionByParentIDToListAsync() {
        let url = this.APIURL + this.Controller + '/GetApplicationPermissionByParentIDToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }

    GetMenuPermissionByParentIDToListAsync() {
        let url = this.APIURL + this.Controller + '/GetMenuPermissionByParentIDToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }

    GetExternalRolePermissionByParentIDToListAsync() {
        let url = this.APIURL + this.Controller + '/GetExternalRolePermissionByParentIDToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }

    SyncCompanyPermissionsAsync() {
        let url = this.APIURL + this.Controller + '/SyncCompanyPermissionsAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }

    SyncDepartmentPermissionsAsync() {
        let url = this.APIURL + this.Controller + '/SyncDepartmentPermissionsAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }

    SyncApplicationPermissionsAsync() {
        let url = this.APIURL + this.Controller + '/SyncApplicationPermissionsAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }

    SyncMenuPermissionsAsync() {
        let url = this.APIURL + this.Controller + '/SyncMenuPermissionsAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
}
