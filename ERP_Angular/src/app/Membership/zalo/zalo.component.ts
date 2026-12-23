import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { ZaloZNS } from 'src/app/shared/ERP/ZaloZNS.model';
import { ZaloZNSService } from 'src/app/shared/ERP/ZaloZNS.service';

import { ZaloPhone } from 'src/app/shared/ERP/ZaloPhone.model';
import { ZaloPhoneService } from 'src/app/shared/ERP/ZaloPhone.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

@Component({
  selector: 'app-zalo',
  templateUrl: './zalo.component.html',
  styleUrls: ['./zalo.component.css']
})
export class ZaloComponent implements OnInit {

  @ViewChild('ZaloPhoneSort') ZaloPhoneSort: MatSort;
  @ViewChild('ZaloPhonePaginator') ZaloPhonePaginator: MatPaginator;

  URLTemplate: string;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public ZaloZNSService: ZaloZNSService,
    public ZaloPhoneService: ZaloPhoneService,
    public CompanyService: CompanyService,

  ) {
    this.URLTemplate = this.ZaloZNSService.APIRootURL + "Download/Zalo.xlsx";
  }

  ngOnInit(): void {
    this.CompanySearch();
  }
  ngAfterViewInit() {
  }
  ngOnDestroy(): void {

  }
  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.ZaloPhoneService);
  }
  DateBegin(value) {
    this.ZaloPhoneService.BaseParameter.DateBegin = new Date(value);
  }
  DateEnd(value) {
    this.ZaloPhoneService.BaseParameter.DateEnd = new Date(value);
  }
  ZaloZNSSend() {
    this.ZaloPhoneService.IsShowLoading = true;
    this.ZaloZNSService.SendZaloTuyenDungCongNhan2026Async().subscribe(
      res => {
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
      },
      () => {
        this.ZaloPhoneService.IsShowLoading = false;
      }
    );
  }
  ZaloPhoneChange(event, files: FileList) {
    if (files) {
      this.ZaloPhoneService.FileToUpload = files;
      this.ZaloPhoneService.BaseParameter.Active = false;
      this.ZaloPhoneService.BaseParameter.Event = event;
    }
  }
  Save() {
    this.ZaloPhoneService.IsShowLoading = true;
    this.ZaloPhoneService.SaveAndUploadFileAsync().subscribe(
      res => {
        this.ZaloPhoneService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.ZaloPhoneSearch();
        this.ZaloPhoneService.FileToUpload = null;
        this.ZaloPhoneService.BaseParameter.Event = null;
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ZaloPhoneService.IsShowLoading = false;
      }
    );
  }
  ZaloPhoneSearch() {
    if (this.ZaloPhoneService.BaseParameter.SearchString.length > 0) {
      this.ZaloPhoneService.BaseParameter.SearchString = this.ZaloPhoneService.BaseParameter.SearchString.trim();
      if (this.ZaloPhoneService.DataSource) {
        this.ZaloPhoneService.DataSource.filter = this.ZaloPhoneService.BaseParameter.SearchString.toLowerCase();
      }
    }
    else {
      this.ZaloPhoneService.IsShowLoading = true;
      this.ZaloPhoneService.GetByCompanyID_DateBegin_DateEndToListAsync().subscribe(
        res => {
          this.ZaloPhoneService.List = (res as BaseResult).List.sort((a, b) => (a.DateBegin < b.DateBegin ? 1 : -1));
          this.ZaloPhoneService.DataSource = new MatTableDataSource(this.ZaloPhoneService.List);
          this.ZaloPhoneService.DataSource.sort = this.ZaloPhoneSort;
          this.ZaloPhoneService.DataSource.paginator = this.ZaloPhonePaginator;
        },
        err => {
        },
        () => {
          this.ZaloPhoneService.IsShowLoading = false;
        }
      );
    }
  }
  ZaloPhoneSave(element: ZaloPhone) {
    this.ZaloPhoneService.IsShowLoading = true;
    element.CompanyID = this.ZaloPhoneService.BaseParameter.CompanyID;
    this.ZaloPhoneService.BaseParameter.BaseModel = element;
    this.ZaloPhoneService.SaveAsync().subscribe(
      res => {
        this.NotificationService.warn(environment.SaveSuccess);
        this.ZaloPhoneSearch();
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ZaloPhoneService.IsShowLoading = false;
      }
    );
  }
}
