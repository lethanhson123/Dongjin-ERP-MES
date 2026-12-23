import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { BOMTaktTime } from 'src/app/shared/ERP/BOMTaktTime.model';
import { BOMTaktTimeService } from 'src/app/shared/ERP/BOMTaktTime.service';

import { BOMTaktTimeHistory } from 'src/app/shared/ERP/BOMTaktTimeHistory.model';
import { BOMTaktTimeHistoryService } from 'src/app/shared/ERP/BOMTaktTimeHistory.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

@Component({
  selector: 'app-bomtakt-time-modal',
  templateUrl: './bomtakt-time-modal.component.html',
  styleUrls: ['./bomtakt-time-modal.component.css']
})
export class BOMTaktTimeModalComponent implements OnInit {

  @ViewChild('BOMTaktTimeHistorySort') BOMTaktTimeHistorySort: MatSort;
  @ViewChild('BOMTaktTimeHistoryPaginator') BOMTaktTimeHistoryPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public DialogRef: MatDialogRef<BOMTaktTimeModalComponent>,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public BOMTaktTimeService: BOMTaktTimeService,
    public BOMTaktTimeHistoryService: BOMTaktTimeHistoryService,
    public CompanyService: CompanyService,
  ) {
    this.BOMTaktTimeHistorySearch();
  }
  ngOnInit(): void {
  }
  ngAfterViewInit() {
  }
  Close() {
    this.DialogRef.close();
  }
  CompanySearch() {
    this.CompanyService.BaseParameter.Active = true;
    this.CompanyService.ComponentGetByActiveToListAsync(this.BOMTaktTimeService);
  }
  Save() {
    this.BOMTaktTimeService.IsShowLoading = true;
    this.BOMTaktTimeService.SaveAsync().subscribe(
      res => {
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.BOMTaktTimeService.IsShowLoading = false;
      }
    );
  }
  BOMTaktTimeHistorySearch() {
    if (this.BOMTaktTimeHistoryService.BaseParameter.SearchString.length > 0) {
      this.BOMTaktTimeHistoryService.BaseParameter.SearchString = this.BOMTaktTimeHistoryService.BaseParameter.SearchString.trim();
      if (this.BOMTaktTimeHistoryService.DataSource) {
        this.BOMTaktTimeHistoryService.DataSource.filter = this.BOMTaktTimeHistoryService.BaseParameter.SearchString.toLowerCase();
      }
    }
    else {
      this.BOMTaktTimeHistoryService.IsShowLoading = true;
      this.BOMTaktTimeHistoryService.BaseParameter.ParentID = this.BOMTaktTimeService.BaseParameter.BaseModel.ID;
      this.BOMTaktTimeHistoryService.GetByParentIDAndEmptyToListAsync().subscribe(
        res => {
          this.BOMTaktTimeHistoryService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
          this.BOMTaktTimeHistoryService.DataSource = new MatTableDataSource(this.BOMTaktTimeHistoryService.List);
          this.BOMTaktTimeHistoryService.DataSource.sort = this.BOMTaktTimeHistorySort;
          this.BOMTaktTimeHistoryService.DataSource.paginator = this.BOMTaktTimeHistoryPaginator;
        },
        err => {
        },
        () => {
          this.BOMTaktTimeHistoryService.IsShowLoading = false;
        }
      );
    }
  }
  BOMTaktTimeHistorySave(element: BOMTaktTimeHistory) {
    this.BOMTaktTimeHistoryService.IsShowLoading = true;
    this.BOMTaktTimeHistoryService.BaseParameter.BaseModel = element;
    this.BOMTaktTimeHistoryService.SaveAsync().subscribe(
      res => {
        this.NotificationService.warn(environment.SaveSuccess);
        this.BOMTaktTimeHistorySearch();
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.BOMTaktTimeHistoryService.IsShowLoading = false;
      }
    );
  }
  BOMTaktTimeHistoryDelete(element: BOMTaktTimeHistory) {
    if (confirm(environment.DeleteConfirm)) {
      this.BOMTaktTimeHistoryService.IsShowLoading = true;
      this.BOMTaktTimeHistoryService.BaseParameter.ID = element.ID;
      this.BOMTaktTimeHistoryService.RemoveAsync().subscribe(
        res => {
          this.NotificationService.warn(environment.DeleteSuccess);
          this.BOMTaktTimeHistorySearch();
        },
        err => {
          this.NotificationService.warn(environment.DeleteNotSuccess);
        },
        () => {
          this.BOMTaktTimeHistoryService.IsShowLoading = false;
        }
      );
    }
  }
}