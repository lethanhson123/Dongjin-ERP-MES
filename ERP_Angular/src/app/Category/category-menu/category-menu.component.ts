import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { CategoryMenu } from 'src/app/shared/ERP/CategoryMenu.model';
import { CategoryMenuService } from 'src/app/shared/ERP/CategoryMenu.service';

import { Application } from 'src/app/shared/ERP/Application.model';
import { ApplicationService } from 'src/app/shared/ERP/Application.service';

@Component({
  selector: 'app-category-menu',
  templateUrl: './category-menu.component.html',
  styleUrls: ['./category-menu.component.css'],
})
export class CategoryMenuComponent {
  @ViewChild('CategoryMenuSort')
  CategoryMenuSort: MatSort;
  @ViewChild('CategoryMenuPaginator')
  CategoryMenuPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CategoryMenuService: CategoryMenuService,
    public ApplicationService: ApplicationService,
  ) {
    
  }

  ngOnInit(): void {}
  ngAfterViewInit() {
    this.ApplicationSearch();
  }
  ApplicationSearch() {
    this.CategoryMenuService.IsShowLoading = true;
    this.ApplicationService.GetAllToListAsync().subscribe(
      (res) => {
        this.ApplicationService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));

        if (this.ApplicationService.ListFilter && this.ApplicationService.ListFilter.length > 0) {
          this.CategoryMenuService.BaseParameter.ApplicationID = this.ApplicationService.ListFilter[0].ID;
          this.CategoryMenuSearch();
        }
      },
      (err) => {},
      () => {
        this.CategoryMenuService.IsShowLoading = false;
      },
    );
  }

  CategoryMenuSearch() {
    if (this.CategoryMenuService.BaseParameter.SearchString.length > 0) {
      this.CategoryMenuService.BaseParameter.SearchString = this.CategoryMenuService.BaseParameter.SearchString.trim();
      if (this.CategoryMenuService.DataSource) {
        this.CategoryMenuService.DataSource.filter = this.CategoryMenuService.BaseParameter.SearchString.toLowerCase();
      }
    } else {
      this.CategoryMenuService.IsShowLoading = true;
      this.CategoryMenuService.GetByApplicationIDAndEmptyToListAsync().subscribe(
        (res) => {
          this.CategoryMenuService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
          this.CategoryMenuService.DataSource = new MatTableDataSource(this.CategoryMenuService.List);
          this.CategoryMenuService.DataSource.sort = this.CategoryMenuSort;
          this.CategoryMenuService.DataSource.paginator = this.CategoryMenuPaginator;
        },
        (err) => {},
        () => {
          this.CategoryMenuService.IsShowLoading = false;
        },
      );
      this.CategoryMenuService.IsShowLoading = true;
      this.CategoryMenuService.GetByApplicationIDToListAsync().subscribe(
        (res) => {
          this.CategoryMenuService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        },
        (err) => {},
        () => {
          this.CategoryMenuService.IsShowLoading = false;
        },
      );
    }
  }
  CategoryMenuSave(element: CategoryMenu) {
    element.ApplicationID = this.CategoryMenuService.BaseParameter.ApplicationID;
    this.CategoryMenuService.BaseParameter.BaseModel = element;
    this.CategoryMenuService.IsShowLoading = true;
    this.CategoryMenuService.SaveAsync().subscribe(
      (res) => {
        // this.CategoryMenuService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        // let CategoryMenuCheck = this.CategoryMenuService.ListFilter.find((o) => o.ID == this.CategoryMenuService.BaseParameter.BaseModel.ID);
        // if (CategoryMenuCheck == null) {
        //   this.CategoryMenuService.ListFilter.push(this.CategoryMenuService.BaseParameter.BaseModel);
        //   this.CategoryMenuService.ListFilter = this.CategoryMenuService.ListFilter.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        // }
        this.CategoryMenuSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.CategoryMenuService.IsShowLoading = false;
      },
    );
  }
  CategoryMenuDelete(element: CategoryMenu) {
    this.CategoryMenuService.BaseParameter.ID = element.ID;
    this.CategoryMenuService.IsShowLoading = true;
    this.CategoryMenuService.RemoveAsync().subscribe(
      (res) => {
        this.CategoryMenuSearch();
        this.NotificationService.warn(environment.DeleteSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.DeleteNotSuccess);
      },
      () => {
        this.CategoryMenuService.IsShowLoading = false;
      },
    );
  }
}
