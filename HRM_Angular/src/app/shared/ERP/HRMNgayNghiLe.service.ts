import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BaseService } from './Base.service';
import { HRMNgayNghiLe } from './HRMNgayNghiLe.model';
import { BaseResult } from './BaseResult.model';

@Injectable({ providedIn: 'root' })
export class HRMNgayNghiLeService extends BaseService {
  List: HRMNgayNghiLe[] = [];
  ListFilter: HRMNgayNghiLe[] = [];
  FormData: HRMNgayNghiLe = {};
  DisplayColumns001: string[] = ['No', 'ID', 'Name', 'DateBegin', 'DateEnd', 'Year', 'Description', 'Active', 'Actions'];

  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'HRMNgayNghiLe';
  }

  GetByCompanyIDAndYear(companyID: number, year: number) {
    return this.httpClient.get<BaseResult>(this.APIURL + this.Controller + '/GetByCompanyIDAndYearAndEmpty', {
      params: { companyID: String(companyID), year: String(year) },
      headers: this.Headers,
    });
  }
}
