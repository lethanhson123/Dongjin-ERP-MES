import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { BOMTerm } from 'src/app/shared/ERP/BOMTerm.model';
import { BOMTermService } from 'src/app/shared/ERP/BOMTerm.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

@Component({
  selector: 'app-bomterm',
  templateUrl: './bomterm.component.html',
  styleUrls: ['./bomterm.component.css']
})
export class BOMTermComponent implements OnInit {

  @ViewChild('BOMTermSort') BOMTermSort: MatSort;
  @ViewChild('BOMTermPaginator') BOMTermPaginator: MatPaginator;

  URLTemplate: string;
  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public BOMTermService: BOMTermService,
    public CompanyService: CompanyService,
  ) {
    this.URLTemplate = this.BOMTermService.APIRootURL + "Download/BOMTerm.xlsx";
    this.CompanySearch();
  }

  ngOnInit(): void {

  }
  ngAfterViewInit() {

  }
  CompanySearch() {
    this.BOMTermService.IsShowLoading = true;
    this.CompanyService.BaseParameter.Active = true;
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      res => {
        this.CompanyService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        if (this.CompanyService.ListFilter && this.CompanyService.ListFilter.length > 0) {
          this.BOMTermService.BaseParameter.CompanyID = this.CompanyService.ListFilter[0].ID;
        }
        this.BOMTermSearch();
      },
      err => {
      },
      () => {
        this.BOMTermService.IsShowLoading = false;
      }
    );
  }
  BOMTermSearch() {
    if (this.BOMTermService.BaseParameter.SearchString.length > 0) {
      this.BOMTermService.BaseParameter.SearchString = this.BOMTermService.BaseParameter.SearchString.trim();
      if (this.BOMTermService.DataSource) {
        this.BOMTermService.DataSource.filter = this.BOMTermService.BaseParameter.SearchString.toLowerCase();
      }
    }
    else {
      this.BOMTermService.IsShowLoading = true;
      this.BOMTermService.GetByCompanyIDAndEmptyToListAsync().subscribe(
        res => {
          this.BOMTermService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
          this.BOMTermService.DataSource = new MatTableDataSource(this.BOMTermService.List);
          this.BOMTermService.DataSource.sort = this.BOMTermSort;
          this.BOMTermService.DataSource.paginator = this.BOMTermPaginator;
        },
        err => {
        },
        () => {
          this.BOMTermService.IsShowLoading = false;
        }
      );
    }
  }
  BOMTermSave(element: BOMTerm) {
    this.BOMTermService.IsShowLoading = true;
    element.CompanyID = this.BOMTermService.BaseParameter.CompanyID;
    this.BOMTermService.BaseParameter.BaseModel = element;
    this.BOMTermService.SaveAsync().subscribe(
      res => {
        this.NotificationService.warn(environment.SaveSuccess);
        this.BOMTermSearch();
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.BOMTermService.IsShowLoading = false;
      }
    );
  }
  BOMTermDelete(element: BOMTerm) {
    if (confirm(environment.DeleteConfirm)) {
      this.BOMTermService.IsShowLoading = true;
      this.BOMTermService.BaseParameter.ID = element.ID;
      this.BOMTermService.RemoveAsync().subscribe(
        res => {
          this.NotificationService.warn(environment.DeleteSuccess);
          this.BOMTermSearch();
        },
        err => {
          this.NotificationService.warn(environment.DeleteNotSuccess);
        },
        () => {
          this.BOMTermService.IsShowLoading = false;
        }
      );
    }
  }
  BOMTermChange(event, files: FileList) {
    if (files) {
      this.BOMTermService.FileToUpload = files;
      this.BOMTermService.BaseParameter.Active = false;
      this.BOMTermService.BaseParameter.Event = event;
    }
  }
  Save() {
    this.BOMTermService.IsShowLoading = true;
    this.BOMTermService.SaveAndUploadFileAsync().subscribe(
      res => {
        this.BOMTermService.BaseResult = (res as BaseResult);
        this.NotificationService.warn(environment.SaveSuccess);
        this.BOMTermSearch();
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.BOMTermService.IsShowLoading = false;
      }
    );
  }
}