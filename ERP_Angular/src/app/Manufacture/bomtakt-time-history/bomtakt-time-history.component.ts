import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { BOMTaktTimeHistory } from 'src/app/shared/ERP/BOMTaktTimeHistory.model';
import { BOMTaktTimeHistoryService } from 'src/app/shared/ERP/BOMTaktTimeHistory.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { BOMTaktTimeModalComponent } from '../bomtakt-time-modal/bomtakt-time-modal.component';

@Component({
  selector: 'app-bomtakt-time-history',
  templateUrl: './bomtakt-time-history.component.html',
  styleUrls: ['./bomtakt-time-history.component.css'],
})
export class BOMTaktTimeHistoryComponent implements OnInit {
  @ViewChild('BOMTaktTimeHistorySort') BOMTaktTimeHistorySort: MatSort;
  @ViewChild('BOMTaktTimeHistoryPaginator')
  BOMTaktTimeHistoryPaginator: MatPaginator;

  URLTemplate: string;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public BOMTaktTimeHistoryService: BOMTaktTimeHistoryService,
    public CompanyService: CompanyService,
  ) {
    this.URLTemplate =
      this.BOMTaktTimeHistoryService.APIRootURL +
      'Download/BOMTaktTimeHistory.xlsx';
    this.CompanySearch();
  }

  ngOnInit(): void {}
  ngAfterViewInit() {}

  BOMTaktTimeChange(event, files: FileList) {
    if (files) {
      this.BOMTaktTimeHistoryService.FileToUpload = files;
      this.BOMTaktTimeHistoryService.BaseParameter.Active = false;
      this.BOMTaktTimeHistoryService.BaseParameter.Event = event;
    }
  }
  Save() {
    this.BOMTaktTimeHistoryService.IsShowLoading = true;
    this.BOMTaktTimeHistoryService.SaveAndUploadFileAsync().subscribe(
      (res) => {
        this.BOMTaktTimeHistorySearch();
      },
      (err) => {},
      () => {
        this.BOMTaktTimeHistoryService.IsShowLoading = false;
      },
    );
  }
  CompanySearch() {
    this.BOMTaktTimeHistoryService.IsShowLoading = true;
    this.CompanyService.BaseParameter.Active = true;
    this.CompanyService.BaseParameter.MembershipID = Number(
      localStorage.getItem(environment.UserID),
    );
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      (res) => {
        this.CompanyService.ListFilter = (res as BaseResult).List.sort(
          (a, b) => (a.SortOrder > b.SortOrder ? 1 : -1),
        );
        if (
          this.CompanyService.ListFilter &&
          this.CompanyService.ListFilter.length > 0
        ) {
          this.BOMTaktTimeHistoryService.BaseParameter.CompanyID =
            this.CompanyService.ListFilter[0].ID;
        }
        this.BOMTaktTimeHistorySearch();
      },
      (err) => {},
      () => {
        this.BOMTaktTimeHistoryService.IsShowLoading = false;
      },
    );
  }
  BOMTaktTimeHistorySearch() {
    if (this.BOMTaktTimeHistoryService.BaseParameter.SearchString.length > 0) {
      this.BOMTaktTimeHistoryService.BaseParameter.SearchString =
        this.BOMTaktTimeHistoryService.BaseParameter.SearchString.trim();
      if (this.BOMTaktTimeHistoryService.DataSource) {
        this.BOMTaktTimeHistoryService.DataSource.filter =
          this.BOMTaktTimeHistoryService.BaseParameter.SearchString.toLowerCase();
      }
    } else {
      this.BOMTaktTimeHistoryService.IsShowLoading = true;
      this.BOMTaktTimeHistoryService.GetByCompanyIDToListAsync().subscribe(
        (res) => {
          this.BOMTaktTimeHistoryService.List = (res as BaseResult).List.sort(
            (a, b) => (a.SortOrder > b.SortOrder ? 1 : -1),
          );
          this.BOMTaktTimeHistoryService.DataSource = new MatTableDataSource(
            this.BOMTaktTimeHistoryService.List,
          );
          this.BOMTaktTimeHistoryService.DataSource.sort =
            this.BOMTaktTimeHistorySort;
          this.BOMTaktTimeHistoryService.DataSource.paginator =
            this.BOMTaktTimeHistoryPaginator;
        },
        (err) => {},
        () => {
          this.BOMTaktTimeHistoryService.IsShowLoading = false;
        },
      );
    }
  }
  BOMTaktTimeHistoryModal(element: BOMTaktTimeHistory) {
    this.BOMTaktTimeHistoryService.BaseParameter.BaseModel = element;
    const dialogConfig = new MatDialogConfig();
    dialogConfig.disableClose = true;
    dialogConfig.autoFocus = true;
    dialogConfig.width = environment.DialogConfigWidth;
    const dialog = this.Dialog.open(BOMTaktTimeModalComponent, dialogConfig);
    dialog.afterClosed().subscribe(() => {
      this.BOMTaktTimeHistorySearch();
    });
  }
}
