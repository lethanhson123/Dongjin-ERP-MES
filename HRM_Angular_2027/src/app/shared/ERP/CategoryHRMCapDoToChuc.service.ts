import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CategoryHRMCapDoToChuc } from './CategoryHRMCapDoToChuc.model';
import { BaseService } from './Base.service';

@Injectable({
  providedIn: 'root'
})
export class CategoryHRMCapDoToChucService extends BaseService {
  DisplayColumns001: string[] = ['No', 'ID', 'Code', 'Name', 'Display', 'Description', 'SortOrder', 'IsManagement', 'Active', 'Save'];

  List: CategoryHRMCapDoToChuc[] = [];

  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'CategoryHRMCapDoToChuc';
  }
}
