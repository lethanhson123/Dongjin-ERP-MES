import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { WarehouseOutput } from 'src/app/shared/ERP/WarehouseOutput.model';
import { WarehouseOutputService } from 'src/app/shared/ERP/WarehouseOutput.service';

import { CategoryDepartment } from 'src/app/shared/ERP/CategoryDepartment.model';
import { CategoryDepartmentService } from 'src/app/shared/ERP/CategoryDepartment.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

import { Membership } from 'src/app/shared/ERP/Membership.model';
import { MembershipService } from 'src/app/shared/ERP/Membership.service';
import { WarehouseOutputFIFOComponent } from '../warehouse-output-fifo/warehouse-output-fifo.component';

@Component({
  selector: 'app-warehouse-output-detail-scan',
  templateUrl: './warehouse-output-detail-scan.component.html',
  styleUrls: ['./warehouse-output-detail-scan.component.css'],
})
export class WarehouseOutputDetailScanComponent {
  @ViewChild('WarehouseOutputSort') WarehouseOutputSort: MatSort;
  @ViewChild('WarehouseOutputPaginator') WarehouseOutputPaginator: MatPaginator;

  @ViewChild('WarehouseOutputSortFilter') WarehouseOutputSortFilter: MatSort;
  @ViewChild('WarehouseOutputPaginatorFilter') WarehouseOutputPaginatorFilter: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public WarehouseOutputService: WarehouseOutputService,
    public CompanyService: CompanyService,
    public CategoryDepartmentService: CategoryDepartmentService,

    public MembershipService: MembershipService,
  ) {
    this.WarehouseOutputService.BaseParameter.Active = false;
    this.MembershipSearch();
    this.CompanySearch();
  }

  ngOnInit(): void {}
  ngAfterViewInit() {
    setTimeout(() => {
      this.WarehouseOutputSearch();
    });
    this.StartTimer();
  }
  StartTimer() {
    setInterval(() => {
      this.WarehouseOutputSearch();
    }, environment.Timer);
  }
  DateBegin(value) {
    this.WarehouseOutputService.BaseParameter.DateBegin = new Date(value);
  }
  DateEnd(value) {
    this.WarehouseOutputService.BaseParameter.DateEnd = new Date(value);
  }
  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.WarehouseOutputService);
    this.CompanyChange();
  }
  CompanyChange() {
    this.CategoryDepartmentSearch();
  }
  CategoryDepartmentSearch() {
    this.CategoryDepartmentService.BaseParameter.CompanyID = this.WarehouseOutputService.BaseParameter.CompanyID;
    this.CategoryDepartmentService.ComponentGetByMembershipID_CompanyID_ActiveToListAsync(this.WarehouseOutputService);
    this.CategoryDepartmentService.ComponentGetByCompanyIDAndActiveToList(this.WarehouseOutputService);
  }
  WarehouseOutputPrint20261130() {
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseOutputService.BaseParameter.List = this.WarehouseOutputService.ListFilter.filter((o) => o.Active == true);
    this.WarehouseOutputService.PrintByList20261130Async().subscribe(
      (res) => {
        this.WarehouseOutputService.BaseResult = res as BaseResult;
        this.NotificationService.OpenWindowByURL(this.WarehouseOutputService.BaseResult.Message);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
  }
  MembershipSearch() {
    this.MembershipService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.MembershipService.BaseParameter.CategoryPositionID = environment.CategoryPositionID;
    this.MembershipService.BaseParameter.Active = true;
    this.MembershipService.GetByMembershipID_CategoryPositionID_ActiveToListAsync().subscribe(
      (res) => {
        this.MembershipService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.Name > b.Name ? 1 : -1));
      },
      (err) => {},
      () => {},
    );
  }
  WarehouseOutputSearch() {
    if (this.WarehouseOutputService.BaseParameter.SearchString && this.WarehouseOutputService.BaseParameter.SearchString.length > 0) {
      this.WarehouseOutputService.BaseParameter.SearchString = this.WarehouseOutputService.BaseParameter.SearchString.trim();
      if (this.WarehouseOutputService.DataSource) {
        this.WarehouseOutputService.DataSource.filter = this.WarehouseOutputService.BaseParameter.SearchString.toLowerCase();
      }
    } else {
      this.WarehouseOutputService.IsShowLoading = true;      
      this.WarehouseOutputService.BaseParameter.Active = true;
      this.WarehouseOutputService.BaseParameter.IsComplete = false;      
      this.WarehouseOutputService.GetByCategoryDepartmentID_Active_IsCompleteToListAsync().subscribe(
        (res) => {
          this.WarehouseOutputService.List = (res as BaseResult).List.sort((a, b) => (a.Date < b.Date ? 1 : -1));
          for (let i = 0; i < this.WarehouseOutputService.List.length; i++) {
            this.WarehouseOutputService.List[i].Root = false;
          }
          this.WarehouseOutputService.DataSource = new MatTableDataSource(this.WarehouseOutputService.List);
          this.WarehouseOutputService.DataSource.sort = this.WarehouseOutputSort;
          this.WarehouseOutputService.DataSource.paginator = this.WarehouseOutputPaginator;

          let audio = new Audio('/Media/Success.wav');
          audio.play();
        },
        (err) => {},
        () => {
          this.WarehouseOutputService.IsShowLoading = false;
        },
      );
    }
    this.WarehouseOutputSearch20261130();
  }
  WarehouseOutputSearch20261130() {
    if (this.WarehouseOutputService.BaseParameter.SearchString && this.WarehouseOutputService.BaseParameter.SearchString.length > 0) {
      this.WarehouseOutputService.BaseParameter.SearchString = this.WarehouseOutputService.BaseParameter.SearchString.trim();
      if (this.WarehouseOutputService.DataSourceFilter) {
        this.WarehouseOutputService.DataSourceFilter.filter = this.WarehouseOutputService.BaseParameter.SearchString.toLowerCase();
      }
    } else {
      this.WarehouseOutputService.IsShowLoading = true;
      this.WarehouseOutputService.GetByCategoryDepartmentID20261207ToListAsync().subscribe(
        (res) => {
          this.WarehouseOutputService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.Code > b.Code ? 1 : -1));
          this.WarehouseOutputService.ListFilter.forEach((item) => (item.Active = false));
          this.WarehouseOutputService.DataSourceFilter = new MatTableDataSource(this.WarehouseOutputService.ListFilter);
          this.WarehouseOutputService.DataSourceFilter.sort = this.WarehouseOutputSortFilter;
          this.WarehouseOutputService.DataSourceFilter.paginator = this.WarehouseOutputPaginatorFilter;

          let audio = new Audio('/Media/Success.wav');
          audio.play();
        },
        (err) => {},
        () => {
          this.WarehouseOutputService.IsShowLoading = false;
        },
      );
    }
  }
  WarehouseOutputActiveAllChange() {
    this.WarehouseOutputService.ListFilter.forEach((item) => (item.Active = this.WarehouseOutputService.BaseParameter.Active));
  }
  WarehouseOutputSave(element: WarehouseOutput) {
    //this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseOutputService.BaseParameter.BaseModel = element;
    this.WarehouseOutputService.SaveAsync().subscribe(
      (res) => {
        this.WarehouseOutputService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.WarehouseOutputSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
    if (element.IsComplete == true) {
      this.WarehouseOutputService.List = this.WarehouseOutputService.List.filter((o) => o.ID != element.ID);
      this.WarehouseOutputService.DataSource = new MatTableDataSource(this.WarehouseOutputService.List);
      this.WarehouseOutputService.DataSource.sort = this.WarehouseOutputSort;
      this.WarehouseOutputService.DataSource.paginator = this.WarehouseOutputPaginator;
    }
    let audio = new Audio('/Media/Success.wav');
    audio.play();
  }
  WarehouseOutputPrint(element: WarehouseOutput) {
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseOutputService.BaseParameter.ID = element.ID;
    this.WarehouseOutputService.BaseParameter.Active = element.IsComplete;
    this.WarehouseOutputService.Print20260926Async().subscribe(
      (res) => {
        this.WarehouseOutputService.BaseResult = res as BaseResult;
        this.NotificationService.OpenWindowByURL(this.WarehouseOutputService.BaseResult.Message);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
  }
  WarehouseOutputPrint20261007(element: WarehouseOutput) {
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseOutputService.BaseParameter.ID = element.ID;
    this.WarehouseOutputService.BaseParameter.Active = element.IsComplete;
    this.WarehouseOutputService.Print20261007Async().subscribe(
      (res) => {
        this.WarehouseOutputService.BaseResult = res as BaseResult;
        this.NotificationService.OpenWindowByURL(this.WarehouseOutputService.BaseResult.Message);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
  }
  WarehouseOutputPrint2026(element: WarehouseOutput) {
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseOutputService.BaseParameter.ID = element.ID;
    this.WarehouseOutputService.BaseParameter.Active = element.IsComplete;
    this.WarehouseOutputService.PrintGroup2026Async().subscribe(
      (res) => {
        this.WarehouseOutputService.BaseResult = res as BaseResult;
        this.NotificationService.OpenWindowByURL(this.WarehouseOutputService.BaseResult.Message);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
  }
  WarehouseOutputChange(element: WarehouseOutput) {
    this.WarehouseOutputService.BaseParameter.BaseModel = element;
  }
}
