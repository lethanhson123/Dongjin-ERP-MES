import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { Membership } from './Membership.model';
import { OrganizationChartMember } from './OrganizationChartMember.model';
import { OrganizationChartDepartmentOption } from './OrganizationChartDepartmentOption.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
  providedIn: 'root',
})
export class MembershipService extends BaseService {
  DisplayColumns001: string[] = ['No', 'UserName', 'Name'];
  DisplayColumns002: string[] = [
    'No',
    'ID',
    'CompanyName',
    'CategoryHRMPhongBanName',
    'CategoryHRMChucDanhName',
    'UserName',
    'Name',
    'Email',
    'Phone',
    'CCCD',
    'CategoryHRMTinhTrangLamViecName',
    'NgayVaoLam',
    'NgayNghiViec',
    'Active',
  ];
  DisplayColumns003: string[] = [
    'Save',
    'No',
    'ID',
    'CompanyName',
    'CategoryHRMPhongBanName',
    'CategoryHRMChucDanhName',
    'UserName',
    'Name',
    'Email',
    'Phone',
    'CCCD',
    'CategoryHRMTinhTrangLamViecName',
    'NgayVaoLam',
    'NgayNghiViec',
    'Active',
  ];
  DisplayColumns004: string[] = [
    'No',
    'ID',
    'UserName',
    'Name',
    'CategoryHRMKyNangName',
    'CategoryDepartmentName',
    'CategoryProcessName',
    'CategoryHRMCaLamViecName',
    'NgayVaoLam',
    'Year',
    'Month',
    'Day',
    'IsOnline',
  ];
  DisplayColumns005: string[] = ['Save', 'No', 'ID', 'CompanyName', 'CategoryHRMPhongBanName', 'CategoryHRMChucDanhName', 'UserName', 'Name', 'Active'];
  DisplayColumns006: string[] = ['UserName', 'Name', 'CategoryHRMKyNangName', 'CategoryProcessName', 'CategoryHRMCaLamViecName', 'IsOnline'];
  DisplayColumns101: string[] = ['Active', 'ID', 'Code', 'Name', 'Display'];
  DisplayColumns007: string[] = ['Save', 'ID'];

  List: Membership[] | undefined;
  ListFilter: Membership[] | undefined;
  FormData!: Membership;
  APIURL: string = environment.APIHRMURL;
  APIRootURL: string = environment.APIHRMRootURL;
  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'Membership';
  }
  ComponentGetByCategoryDepartmentID_ActiveToListAsync(Service: BaseService) {
    this.GetByCategoryDepartmentID_ActiveToListAsync().subscribe(
      (res) => {
        this.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
      },
      (err) => { },
      () => { },
    );
  }
  ComponentGetByCategoryDepartmentID_CategoryPositionID_ActiveToListAsync(Service: BaseService) {
    this.GetByCategoryDepartmentID_CategoryPositionID_ActiveToListAsync().subscribe(
      (res) => {
        this.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
      },
      (err) => { },
      () => { },
    );
  }
  AuthenticationAsync() {
    let url = this.APIURL + this.Controller + '/AuthenticationAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetOrganizationMembersPagedAsync() {
    const url = this.APIURL + this.Controller + '/GetOrganizationMembersPagedAsync';
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post<BaseResult>(url, formUpload, { headers: this.Headers });
  }

  GetOrganizationChartNodesAsync() {
    const url = this.APIURL + this.Controller + '/GetOrganizationChartNodesAsync';
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post<BaseResult>(url, formUpload, { headers: this.Headers });
  }

  GetOrganizationDepartmentOptionsAsync() {
    const url = this.APIURL + this.Controller + '/GetOrganizationDepartmentOptionsAsync';
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post<OrganizationChartDepartmentOption[]>(url, formUpload, { headers: this.Headers });
  }

  GetOrganizationManagerCandidatesAsync() {
    const url = this.APIURL + this.Controller + '/GetOrganizationManagerCandidatesAsync';
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }

  GetOrganizationDirectManagerIDsAsync() {
    const url = this.APIURL + this.Controller + '/GetOrganizationDirectManagerIDsAsync';
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }

  UpdateOrganizationAssignmentAsync() {
    const url = this.APIURL + this.Controller + '/UpdateOrganizationAssignmentAsync';
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }

  Save2026Async() {
    this.Initialization();
    let url = this.APIURL + this.Controller + '/Save2026Async';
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
  Save20260928Async() {
    this.Initialization();
    let url = this.APIURL + this.Controller + '/Save20260928Async';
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
  SaveList2026Async() {
    this.Initialization();
    let url = this.APIURL + this.Controller + '/SaveList2026Async';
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

  GetByUserNameAsync() {
    let url = this.APIURL + this.Controller + '/GetByUserNameAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }

  GetByCategoryHRMPhongBanIdAsync() {
    let url = this.APIURL + this.Controller + '/GetByCategoryHRMPhongBanIdAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  
  GetByCategoryDepartmentID_ActiveToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByCategoryDepartmentID_ActiveToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetByCategoryDepartmentID_CategoryPositionID_ActiveToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByCategoryDepartmentID_CategoryPositionID_ActiveToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  IsPasswordValidWithRegex() {
    let url = this.APIURL + this.Controller + '/IsPasswordValidWithRegex';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  PrintAsync() {
    let url = this.APIURL + this.Controller + '/PrintAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  PrintByListAsync() {
    let url = this.APIURL + this.Controller + '/PrintByListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetByCompanyID_SearchStringToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByCompanyID_SearchStringToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetByParentIDCategoryPhongBanIDAsync() {
    let url = this.APIURL + this.Controller + '/GetByParentIDCategoryPhongBanIDAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetByCompanyID_SearchString_DateToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByCompanyID_SearchString_DateToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetByCompanyIDToExcelAsync() {
    let url = this.APIURL + this.Controller + '/GetByCompanyIDToExcelAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  GetByCompanyIDToExcel20260905Async() {
    let url = this.APIURL + this.Controller + '/GetByCompanyIDToExcel20260905Async';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
  TranslateKoreanAsync() {
    let url = this.APIURL + this.Controller + '/TranslateKoreanAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }

  SyncFileName() {
    let url = this.APIURL + this.Controller + '/SyncFileName';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
}
