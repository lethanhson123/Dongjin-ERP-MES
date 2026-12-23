import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { MembershipMenuGroup } from './MembershipMenuGroup.model';
import { MembershipMenuGroupDetail } from './MembershipMenuGroupDetail.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class MembershipMenuGroupService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'Name', 'CreateDate', 'CreateUserName', 'UpdateDate', 'UpdateUserName', 'Active', 'Action'];
    DisplayColumns002: string[] = ['Display', 'CategoryMenuName', 'Active'];

    List: MembershipMenuGroup[] | undefined;
    ListFilter: MembershipMenuGroup[] | undefined;
    FormData!: MembershipMenuGroup;
    APIURL: string = environment.APIMembershipURL;
    APIRootURL: string = environment.APIMembershipRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "MembershipMenuGroup";
    }

    SaveWithPermissionsAsync(externalRolePermissions: MembershipMenuGroupDetail[] = []) {
        let url = this.APIURL + this.Controller + '/SaveWithPermissionsAsync';
        const formUpload: FormData = new FormData();
        const requestParameter = {
            ...this.BaseParameter,
            ExternalRolePermissions: externalRolePermissions
        };
        formUpload.append('BaseParameter', JSON.stringify(requestParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }

    CopyGroupAsync() {
        let url = this.APIURL + this.Controller + '/CopyGroupAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }

    GetByParentID_ApplicationIDToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByParentID_ApplicationIDToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetDetailByParentIDToListAsync() {
        let url = this.APIURL + this.Controller + '/GetDetailByParentIDToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    CopyBySearchStringAsync() {
        let url = this.APIURL + this.Controller + '/CopyBySearchStringAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
}
