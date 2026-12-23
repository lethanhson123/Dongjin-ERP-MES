import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { MembershipMenu } from './MembershipMenu.model';
import { BaseService } from './Base.service';
@Injectable({
  providedIn: 'root',
})
export class MembershipMenuService extends BaseService {
  DisplayColumns001: string[] = ['Display', 'CategoryMenuName', 'Active'];
  DisplayColumns002: string[] = ['No', 'ID', 'SortOrder', 'Display', 'CategoryMenuName', 'Active'];

  List: MembershipMenu[] | undefined;
  ListFilter: MembershipMenu[] | undefined;
  FormData!: MembershipMenu;
  APIURL: string = environment.APIMembershipURL;
  APIRootURL: string = environment.APIMembershipRootURL;
  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'MembershipMenu';
  }
  CopyBySearchStringAsync() {
    let url = this.APIURL + this.Controller + '/CopyBySearchStringAsync';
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
  GetExternalRolesAsync() {
    let url = this.APIURL + this.Controller + '/GetExternalRolesAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  UpdateExternalRoleAsync() {
    let url = this.APIURL + this.Controller + '/UpdateExternalRoleAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  CreateAutoAsync() {
    let url = this.APIURL + this.Controller + '/CreateAutoAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
}
