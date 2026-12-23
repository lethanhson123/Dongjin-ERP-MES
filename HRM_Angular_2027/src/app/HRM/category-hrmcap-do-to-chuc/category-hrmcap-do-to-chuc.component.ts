import { Component, OnInit, ViewChild } from '@angular/core';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { CategoryHRMCapDoToChuc } from 'src/app/shared/ERP/CategoryHRMCapDoToChuc.model';
import { CategoryHRMCapDoToChucService } from 'src/app/shared/ERP/CategoryHRMCapDoToChuc.service';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

@Component({
  selector: 'app-category-hrmcap-do-to-chuc',
  templateUrl: './category-hrmcap-do-to-chuc.component.html',
  styleUrls: ['./category-hrmcap-do-to-chuc.component.css']
})
export class CategoryHRMCapDoToChucComponent implements OnInit {
  @ViewChild('CategoryHRMCapDoToChucSort') CategoryHRMCapDoToChucSort: MatSort;
  @ViewChild('CategoryHRMCapDoToChucPaginator') CategoryHRMCapDoToChucPaginator: MatPaginator;

  constructor(
    public NotificationService: NotificationService,
    public CategoryHRMCapDoToChucService: CategoryHRMCapDoToChucService,
    public CompanyService: CompanyService,
  ) { }

  ngOnInit(): void {
    const userID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.BaseParameter.Active = true;
    this.CompanyService.BaseParameter.MembershipID = userID;
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe((res) => {
      this.CompanyService.ListFilter = (((res as BaseResult).List || []) as any[])
        .sort((a, b) => (a.SortOrder || 0) - (b.SortOrder || 0));
      if (this.CompanyService.ListFilter.length > 0) {
        const selectedCompany = this.CompanyService.ListFilter.find(
          company => company.ID === this.CategoryHRMCapDoToChucService.BaseParameter.CompanyID,
        );
        this.CategoryHRMCapDoToChucService.BaseParameter.CompanyID = selectedCompany?.ID ?? this.CompanyService.ListFilter[0].ID;
        this.CategoryHRMCapDoToChucSearch();
      }
    });
  }

  ngAfterViewInit(): void {
    setTimeout(() => {
      if (this.CompanyService.ListFilter?.length && !this.CategoryHRMCapDoToChucService.DataSource) {
        this.CategoryHRMCapDoToChucSearch();
      }
    });
  }

  CategoryHRMCapDoToChucSearch(): void {
    this.CategoryHRMCapDoToChucService.IsShowLoading = true;
    this.CategoryHRMCapDoToChucService.GetByCompanyIDAndEmptyToListAsync().subscribe(
      (res) => {
        const list = ((res as BaseResult).List || []) as CategoryHRMCapDoToChuc[];
        this.CategoryHRMCapDoToChucService.List = list.sort((a, b) => {
          const aIsNew = !a.ID || a.ID === 0;
          const bIsNew = !b.ID || b.ID === 0;
          if (aIsNew && !bIsNew) return -1;
          if (!aIsNew && bIsNew) return 1;
          return (a.SortOrder || 0) - (b.SortOrder || 0);
        });
        this.CategoryHRMCapDoToChucService.List
          .filter(item => !item.ID || item.ID === 0)
          .forEach(item => {
            item.Active = true;
            item.IsManagement = false;
          });
        this.CategoryHRMCapDoToChucService.ListFilter = this.CategoryHRMCapDoToChucService.List;
        this.CategoryHRMCapDoToChucService.DataSource = new MatTableDataSource(this.CategoryHRMCapDoToChucService.List);
        this.CategoryHRMCapDoToChucService.DataSource.sort = this.CategoryHRMCapDoToChucSort;
        this.CategoryHRMCapDoToChucService.DataSource.paginator = this.CategoryHRMCapDoToChucPaginator;
      },
      () => { },
      () => { this.CategoryHRMCapDoToChucService.IsShowLoading = false; },
    );
  }

  CategoryHRMCapDoToChucSearchFilter(): void {
    const value = (this.CategoryHRMCapDoToChucService.BaseParameter.SearchString || '').trim().toLowerCase();
    if (this.CategoryHRMCapDoToChucService.DataSource) {
      this.CategoryHRMCapDoToChucService.DataSource.filter = value;
    }
  }

  CategoryHRMCapDoToChucSave(element: CategoryHRMCapDoToChuc): void {
    const company = this.CompanyService.ListFilter?.find(
      item => Number(item.ID) === Number(this.CategoryHRMCapDoToChucService.BaseParameter.CompanyID),
    );
    this.CategoryHRMCapDoToChucService.BaseParameter.CompanyID = Number(company?.ID || this.CategoryHRMCapDoToChucService.BaseParameter.CompanyID || 0);
    this.CategoryHRMCapDoToChucService.BaseParameter.BaseModel = {
      ...element,
      CompanyID: this.CategoryHRMCapDoToChucService.BaseParameter.CompanyID,
      CompanyName: company?.Name || '',
    };
    this.CategoryHRMCapDoToChucService.IsShowLoading = true;
    this.CategoryHRMCapDoToChucService.SaveAsync().subscribe(
      (res) => {
        const result = res as BaseResult;
        if ((result.StatusCode || 200) >= 400) {
          this.NotificationService.warn(result.Message || environment.SaveNotSuccess);
        } else {
          this.NotificationService.warn(environment.SaveSuccess);
          this.CategoryHRMCapDoToChucSearch();
        }
      },
      (error) => {
        this.NotificationService.warn(error?.error?.Message || error?.error?.message || environment.SaveNotSuccess);
      },
      () => { this.CategoryHRMCapDoToChucService.IsShowLoading = false; },
    );
  }
}
