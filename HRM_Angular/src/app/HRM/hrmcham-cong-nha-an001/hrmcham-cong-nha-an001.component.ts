import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { BaseFilter } from 'src/app/shared/ERP/BaseFilter.model';

import { HRMChamCongNhaAn } from 'src/app/shared/ERP/HRMChamCongNhaAn.model';
import { HRMChamCongNhaAnService } from 'src/app/shared/ERP/HRMChamCongNhaAn.service';

import { CompanyService } from 'src/app/shared/ERP/Company.service';

@Component({
  selector: 'app-hrmcham-cong-nha-an001',
  templateUrl: './hrmcham-cong-nha-an001.component.html',
  styleUrls: ['./hrmcham-cong-nha-an001.component.css'],
})
export class HRMChamCongNhaAn001Component implements OnInit {
  @ViewChild('HRMChamCongNhaAnSort') HRMChamCongNhaAnSort: MatSort;
  @ViewChild('HRMChamCongNhaAnPaginator') HRMChamCongNhaAnPaginator: MatPaginator;

  @ViewChild('HRMChamCongNhaAnSortFilter') HRMChamCongNhaAnSortFilter: MatSort;
  @ViewChild('HRMChamCongNhaAnPaginatorFilter') HRMChamCongNhaAnPaginatorFilter: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,
    public HRMChamCongNhaAnService: HRMChamCongNhaAnService,
    public CompanyService: CompanyService,
  ) {
    this.HRMChamCongNhaAnService.BaseParameter.CompanyID = 16;
    this.CompanySearch();
  }

  ngOnInit(): void {}

  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.HRMChamCongNhaAnService);
  }

  ngAfterViewInit() {
    this.HRMChamCongNhaAnSearch();
  }
  DateBegin(value) {
    this.HRMChamCongNhaAnService.BaseParameter.DateBegin = new Date(value);
  }
  DateEnd(value) {
    this.HRMChamCongNhaAnService.BaseParameter.DateEnd = new Date(value);
  }
  HRMChamCongNhaAnSearch() {
    this.HRMChamCongNhaAnService.IsShowLoading = true;
    this.HRMChamCongNhaAnService.GetByCompanyID_DateBegin_DateEnd_SearchStringToListAsync().subscribe(
      (res) => {
        this.HRMChamCongNhaAnService.List = (res as BaseResult).List;
        this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List;
        this.HRMChamCongNhaAnDataSource();

        this.HRMChamCongNhaAnService.ListFilter = (res as BaseResult).ListFilter;
        this.HRMChamCongNhaAnService.DataSourceFilter = new MatTableDataSource(this.HRMChamCongNhaAnService.ListFilter);
        this.HRMChamCongNhaAnService.DataSourceFilter.sort = this.HRMChamCongNhaAnSortFilter;
        this.HRMChamCongNhaAnService.DataSourceFilter.paginator = this.HRMChamCongNhaAnPaginatorFilter;

        this.HRMChamCongNhaAnService.Filter001 = this.DownloadService.GetListFilter(this.HRMChamCongNhaAnService.List, 'CategoryHRMSuatAnName');
        this.HRMChamCongNhaAnService.Filter002 = this.DownloadService.GetListFilter(this.HRMChamCongNhaAnService.List, 'MembershipName');
        this.HRMChamCongNhaAnService.Filter003 = this.DownloadService.GetListFilter(this.HRMChamCongNhaAnService.List, 'Date');
        this.HRMChamCongNhaAnService.Filter004 = this.DownloadService.GetListFilter(this.HRMChamCongNhaAnService.List, 'ID');
      },
      (err) => {},
      () => {
        this.HRMChamCongNhaAnService.IsShowLoading = false;
      },
    );
  }
  HRMChamCongNhaAnDataSource() {
    this.HRMChamCongNhaAnService.DataSource = new MatTableDataSource(this.HRMChamCongNhaAnService.ListParent);
    this.HRMChamCongNhaAnService.DataSource.sort = this.HRMChamCongNhaAnSort;
    this.HRMChamCongNhaAnService.DataSource.paginator = this.HRMChamCongNhaAnPaginator;
  }
  Filter001ChangeAll(event) {
    this.HRMChamCongNhaAnService.Filter001.forEach((item) => (item.Active = event.target.checked));
    this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List;
    this.HRMChamCongNhaAnDataSource();
  }
  Filter001Change() {
    this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List;
    let List = this.HRMChamCongNhaAnService.Filter001.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List.filter((o) => o.CategoryHRMSuatAnName && List.includes(o.CategoryHRMSuatAnName.toString()));
    }
    console.log(List);
    console.log(this.HRMChamCongNhaAnService.ListParent);
    this.HRMChamCongNhaAnDataSource();
  }
  Filter001Search() {
    this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List;
    if (this.HRMChamCongNhaAnService.BaseParameter.SearchStringFilter && this.HRMChamCongNhaAnService.BaseParameter.SearchStringFilter.length > 0) {
      this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List.filter(
        (o) => o.CategoryHRMSuatAnName && o.CategoryHRMSuatAnName.toString().toLowerCase().includes(this.HRMChamCongNhaAnService.BaseParameter.SearchStringFilter.toLowerCase()),
      );
    }
    this.HRMChamCongNhaAnDataSource();
  }
  Filter002ChangeAll(event) {
    this.HRMChamCongNhaAnService.Filter002.forEach((item) => (item.Active = event.target.checked));
    this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List;
    this.HRMChamCongNhaAnDataSource();
  }
  Filter002Change() {
    this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List;
    let List = this.HRMChamCongNhaAnService.Filter002.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List.filter((o) => o.MembershipName && List.includes(o.MembershipName.toString()));
    }
    console.log(List);
    console.log(this.HRMChamCongNhaAnService.ListParent);
    this.HRMChamCongNhaAnDataSource();
  }
  Filter002Search() {
    this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List;
    if (this.HRMChamCongNhaAnService.BaseParameter.SearchStringFilter && this.HRMChamCongNhaAnService.BaseParameter.SearchStringFilter.length > 0) {
      this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List.filter(
        (o) => o.MembershipName && o.MembershipName.toString().toLowerCase().includes(this.HRMChamCongNhaAnService.BaseParameter.SearchStringFilter.toLowerCase()),
      );
    }
    this.HRMChamCongNhaAnDataSource();
  }
  Filter003ChangeAll(event) {
    this.HRMChamCongNhaAnService.Filter003.forEach((item) => (item.Active = event.target.checked));
    this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List;
    this.HRMChamCongNhaAnDataSource();
  }
  Filter003Change() {
    this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List;
    let List = this.HRMChamCongNhaAnService.Filter003.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List.filter((o) => o.Date && List.includes(o.Date.toString()));
    }
    console.log(List);
    console.log(this.HRMChamCongNhaAnService.ListParent);
    this.HRMChamCongNhaAnDataSource();
  }
  Filter003Search() {
    this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List;
    if (this.HRMChamCongNhaAnService.BaseParameter.SearchStringFilter && this.HRMChamCongNhaAnService.BaseParameter.SearchStringFilter.length > 0) {
      this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List.filter(
        (o) => o.Date && o.Date.toString().toLowerCase().includes(this.HRMChamCongNhaAnService.BaseParameter.SearchStringFilter.toLowerCase()),
      );
    }
    this.HRMChamCongNhaAnDataSource();
  }
  Filter004ChangeAll(event) {
    this.HRMChamCongNhaAnService.Filter004.forEach((item) => (item.Active = event.target.checked));
    this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List;
    this.HRMChamCongNhaAnDataSource();
  }
  Filter004Change() {
    this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List;
    let List = this.HRMChamCongNhaAnService.Filter004.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List.filter((o) => o.ID && List.includes(o.ID.toString()));
    }
    console.log(List);
    console.log(this.HRMChamCongNhaAnService.ListParent);
    this.HRMChamCongNhaAnDataSource();
  }
  Filter004Search() {
    this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List;
    if (this.HRMChamCongNhaAnService.BaseParameter.SearchStringFilter && this.HRMChamCongNhaAnService.BaseParameter.SearchStringFilter.length > 0) {
      this.HRMChamCongNhaAnService.ListParent = this.HRMChamCongNhaAnService.List.filter(
        (o) => o.ID && o.ID.toString().toLowerCase().includes(this.HRMChamCongNhaAnService.BaseParameter.SearchStringFilter.toLowerCase()),
      );
    }
    this.HRMChamCongNhaAnDataSource();
  }
  HRMChamCongNhaAnExcel() {
    this.HRMChamCongNhaAnService.IsShowLoading = true;
    this.HRMChamCongNhaAnService.GetByCompanyID_DateBegin_DateEnd_SearchStringToExcelAsync().subscribe(
      (res) => {
        let url = (res as BaseResult).Message;
        window.open(url, '_blank');
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.HRMChamCongNhaAnService.IsShowLoading = false;
      },
    );
  }
}
