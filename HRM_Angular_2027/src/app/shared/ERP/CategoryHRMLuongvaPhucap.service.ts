import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { CategoryHRMLuongvaPhucap } from './CategoryHRMLuongvaPhucap.model';
import { BaseService } from './Base.service';
import { BaseResult } from './BaseResult.model';

@Injectable({
  providedIn: 'root'
})
export class CategoryHRMLuongvaPhucapService extends BaseService {
  DisplayColumns001: string[] = [
    'No', 'ID', 'ParentID', 'ParentName', 'CreateDate', 'CreateUserID',
    'CreateUserCode', 'CreateUserName', 'UpdateDate', 'UpdateUserID',
    'UpdateUserCode', 'UpdateUserName', 'RowVersion', 'SortOrder', 'Active',
    'Code', 'Name', 'Display', 'Description', 'Note', 'Price', 'CompanyID', 'CompanyName', 'Save'
  ];

  List: CategoryHRMLuongvaPhucap[] | undefined;
  ListFilter: CategoryHRMLuongvaPhucap[] | undefined;
  FormData!: CategoryHRMLuongvaPhucap;

  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'CategoryHRMLuongvaPhucap';
  }

  SearchByCompany(sort: any, paginator: any): void {
    this.IsShowLoading = true;
    this.GetByCompanyIDToListAsync().subscribe(
      (res) => {
        const list = ((res as BaseResult).List || []) as CategoryHRMLuongvaPhucap[];
        this.List = list;
        this.ListFilter = list;
        this.DataSource = new MatTableDataSource(list);
        this.DataSource.sort = sort;
        this.DataSource.paginator = paginator;
      },
      () => {},
      () => { this.IsShowLoading = false; },
    );
  }
}
