import { Injectable } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { BaseService } from '../ERP/Base.service';
import {
  BangCongDepartmentOption,
  BangCongDetail,
  BangCongEmployeeOptionsPage,
  BangCongReportFilter,
  BangCongReportPage,
} from './HRMBangCong.model';

@Injectable({ providedIn: 'root' })
export class HRMBangCongService extends BaseService {
  APIURL = environment.APIRDURL;

  GetPage(filter: BangCongReportFilter, page: number, pageSize: number) {
    const url = this.APIURL + 'HRMBangCong/GetPagedAsync';
    if (filter.EmployeeCodes.length || filter.DepartmentIds.length
      || filter.IsOffice !== undefined || filter.IsForeign !== undefined) {
      return this.httpClient.post<BangCongReportPage>(url, {
        ...filter, Page: page, PageSize: pageSize,
      }, {
        headers: this.Headers,
      });
    }

    return this.httpClient.get<BangCongReportPage>(url, {
      headers: this.Headers,
      params: {
        CompanyID: String(filter.CompanyID),
        Period: filter.Period,
        SearchString: filter.SearchString,
        Page: String(page),
        PageSize: String(pageSize),
        Language: filter.Language,
      },
    });
  }

  ExportExcel(filter: BangCongReportFilter, showDetails: boolean) {
    return this.httpClient.post(this.APIURL + 'HRMBangCong/ExportExcelAsync', filter, {
      headers: this.Headers,
      params: { showDetails: String(showDetails) },
      responseType: 'blob',
    });
  }

  GetDetail(period: string, language: string, membershipID?: number, routeToken?: string | null) {
    let params = new HttpParams().set('Period', period).set('Language', language);
    if (membershipID !== undefined) {
      params = params.set('MembershipID', String(membershipID));
    }
    const token = routeToken ?? localStorage.getItem(environment.Token);
    return this.httpClient.get<BangCongDetail>(this.APIURL + 'HRMBangCong/GetDetailAsync', {
      headers: token ? this.Headers.set('Authorization', 'Bearer ' + token) : this.Headers,
      params,
    });
  }

  GetEmployeeOptions(companyID: number, search: string, page: number, departmentIds: number[]) {
    return this.httpClient.get<BangCongEmployeeOptionsPage>(this.APIURL + 'HRMBangCong/GetEmployeeOptionsAsync', {
      headers: this.Headers,
      params: new HttpParams({ fromObject: {
        CompanyID: String(companyID),
        SearchString: search,
        Page: String(page),
        DepartmentIds: departmentIds.map(id => String(id)),
      } }),
    });
  }

  GetDepartmentOptions(companyID: number, language: string) {
    return this.httpClient.get<BangCongDepartmentOption[]>(this.APIURL + 'HRMBangCong/GetDepartmentOptionsAsync', {
      headers: this.Headers,
      params: { CompanyID: String(companyID), Language: language },
    });
  }
}
