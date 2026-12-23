import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { BOMTaktTime } from 'src/app/shared/ERP/BOMTaktTime.model';
import { BOMTaktTimeService } from 'src/app/shared/ERP/BOMTaktTime.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { BOMTaktTimeModalComponent } from '../bomtakt-time-modal/bomtakt-time-modal.component';

@Component({
  selector: 'app-bomtakt-time',
  templateUrl: './bomtakt-time.component.html',
  styleUrls: ['./bomtakt-time.component.css']
})
export class BOMTaktTimeComponent implements OnInit {

  @ViewChild('BOMTaktTimeSort') BOMTaktTimeSort: MatSort;
  @ViewChild('BOMTaktTimePaginator') BOMTaktTimePaginator: MatPaginator;

  URLTemplate: string;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public BOMTaktTimeService: BOMTaktTimeService,
    public CompanyService: CompanyService,
  ) {
    this.URLTemplate = this.BOMTaktTimeService.APIRootURL + "Download/BOMTaktTime.xlsx";
    this.CompanySearch();
  }

  ngOnInit(): void {

  }
  ngAfterViewInit() {

  }
  BOMTaktTimeChange(event, files: FileList) {
    if (files) {
      this.BOMTaktTimeService.FileToUpload = files;
      this.BOMTaktTimeService.BaseParameter.Active = false;
      this.BOMTaktTimeService.BaseParameter.Event = event;
    }
  }
  Save() {
    this.BOMTaktTimeService.IsShowLoading = true;
    this.BOMTaktTimeService.SaveAndUploadFileAsync().subscribe(
      res => {
        this.BOMTaktTimeSearch();
      },
      err => {
      },
      () => {
        this.BOMTaktTimeService.IsShowLoading = false;
      }
    );
  }
  CompanySearch() {
    this.BOMTaktTimeService.IsShowLoading = true;
    this.CompanyService.BaseParameter.Active = true;
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      res => {
        this.CompanyService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        if (this.CompanyService.ListFilter && this.CompanyService.ListFilter.length > 0) {
          this.BOMTaktTimeService.BaseParameter.CompanyID = this.CompanyService.ListFilter[0].ID;
        }
        this.BOMTaktTimeSearch();
      },
      err => {
      },
      () => {
        this.BOMTaktTimeService.IsShowLoading = false;
      }
    );
  }
  BOMTaktTimeSearch() {
    if (this.BOMTaktTimeService.BaseParameter.SearchString.length > 0) {
      this.BOMTaktTimeService.BaseParameter.SearchString = this.BOMTaktTimeService.BaseParameter.SearchString.trim();
      if (this.BOMTaktTimeService.DataSource) {
        this.BOMTaktTimeService.DataSource.filter = this.BOMTaktTimeService.BaseParameter.SearchString.toLowerCase();
      }
    }
    else {
      this.BOMTaktTimeService.IsShowLoading = true;
      this.BOMTaktTimeService.GetByCompanyIDToListAsync().subscribe(
        res => {
          this.BOMTaktTimeService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
          this.BOMTaktTimeService.DataSource = new MatTableDataSource(this.BOMTaktTimeService.List);
          this.BOMTaktTimeService.DataSource.sort = this.BOMTaktTimeSort;
          this.BOMTaktTimeService.DataSource.paginator = this.BOMTaktTimePaginator;
        },
        err => {
        },
        () => {
          this.BOMTaktTimeService.IsShowLoading = false;
        }
      );
    }
  }
  BOMTaktTimeModal(ID: number) {
    this.BOMTaktTimeService.IsShowLoading = true;
    this.BOMTaktTimeService.BaseParameter.ID = ID;
    this.BOMTaktTimeService.GetByIDAsync().subscribe(
      res => {
        this.BOMTaktTimeService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        const dialogConfig = new MatDialogConfig();
        dialogConfig.disableClose = true;
        dialogConfig.autoFocus = true;
        dialogConfig.width = environment.DialogConfigWidth;
        const dialog = this.Dialog.open(BOMTaktTimeModalComponent, dialogConfig);
        dialog.afterClosed().subscribe(() => {
          this.BOMTaktTimeSearch();
        });
      },
      err => {
      },
      () => {
        this.BOMTaktTimeService.IsShowLoading = false;
      }
    );

  }
}