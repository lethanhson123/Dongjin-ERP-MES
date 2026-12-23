import { Component, OnInit, ViewChild } from '@angular/core';
import { Router, NavigationEnd, ActivatedRoute } from '@angular/router';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { LogisticsTem } from 'src/app/shared/ERP/LogisticsTem.model';
import { LogisticsTemService } from 'src/app/shared/ERP/LogisticsTem.service';

@Component({
  selector: 'app-logistics-tem',
  templateUrl: './logistics-tem.component.html',
  styleUrls: ['./logistics-tem.component.css']
})
export class LogisticsTemComponent implements OnInit {

  @ViewChild('LogisticsTemSort') LogisticsTemSort: MatSort;
  @ViewChild('LogisticsTemPaginator') LogisticsTemPaginator: MatPaginator;

  URLTemplate: string;

  constructor(
    public ActiveRouter: ActivatedRoute,
    public Router: Router,
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,


    public LogisticsTemService: LogisticsTemService,


  ) {
    this.URLTemplate = this.LogisticsTemService.APIRootURL + "Download/LogisticsTem.xlsx";
    this.LogisticsTemService.BaseParameter.Active = true;
  }

  ngOnInit(): void {
  }
  ngAfterViewInit() {
    this.LogisticsTemSearchFilter();
    this.LogisticsTemSearch();
  }
  ngOnDestroy(): void {

  }
  Date(value) {
    this.LogisticsTemService.BaseParameter.Date = new Date(value);
  }
  LogisticsTemChange(event, files: FileList) {
    if (files) {
      this.LogisticsTemService.FileToUpload = files;
      this.LogisticsTemService.BaseParameter.Active = false;
      this.LogisticsTemService.BaseParameter.Event = event;
    }
  }
  LogisticsTemSearchFilter() {
    this.LogisticsTemService.IsShowLoading = true;
    this.LogisticsTemService.GetByDate_SearchStringFilterToListAsync().subscribe(
      res => {
        this.LogisticsTemService.ListFilter = (res as BaseResult).ListFilter.sort((a, b) => (a.Note > b.Note ? 1 : -1));
      },
      err => {
      },
      () => {
        this.LogisticsTemService.IsShowLoading = false;
      }
    );
  }
  LogisticsTemSearch() {
    if (this.LogisticsTemService.BaseParameter.SearchString.length > 0) {
      this.LogisticsTemService.BaseParameter.SearchString = this.LogisticsTemService.BaseParameter.SearchString.trim();
      if (this.LogisticsTemService.DataSource) {
        this.LogisticsTemService.DataSource.filter = this.LogisticsTemService.BaseParameter.SearchString.toLowerCase();
      }
    }
    else {
      this.LogisticsTemService.IsShowLoading = true;
      this.LogisticsTemService.GetByDate_SearchStringFilterToListAsync().subscribe(
        res => {
          this.LogisticsTemService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
          for (let i = 0; i < this.LogisticsTemService.List.length; i++) {
            this.LogisticsTemService.List[i].Active = this.LogisticsTemService.BaseParameter.Active;
          }
          this.LogisticsTemService.DataSource = new MatTableDataSource(this.LogisticsTemService.List);
          this.LogisticsTemService.DataSource.sort = this.LogisticsTemSort;
          this.LogisticsTemService.DataSource.paginator = this.LogisticsTemPaginator;
        },
        err => {
        },
        () => {
          this.LogisticsTemService.IsShowLoading = false;
        }
      );
    }

  }
  Save() {
    this.LogisticsTemService.IsShowLoading = true;
    this.LogisticsTemService.SaveAndUploadFileAsync().subscribe(
      res => {
        this.LogisticsTemSearch();
        this.LogisticsTemService.FileToUpload = null;
        this.LogisticsTemService.BaseParameter.Event = null;
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.LogisticsTemService.IsShowLoading = false;
      }
    );
  }
  LogisticsTemSave(element: LogisticsTem) {
    this.LogisticsTemService.BaseParameter.BaseModel = element;
    this.NotificationService.warn(this.LogisticsTemService.ComponentSave(this.LogisticsTemSort, this.LogisticsTemPaginator));
  }
  LogisticsTemDelete(element: LogisticsTem) {
    if (confirm(environment.DeleteConfirm)) {
      this.LogisticsTemService.IsShowLoading = true;
      this.LogisticsTemService.BaseParameter.ID = element.ID;
      this.LogisticsTemService.RemoveAsync().subscribe(
        res => {
          this.LogisticsTemSearch();
          this.NotificationService.warn(environment.DeleteSuccess);
        },
        err => {
          this.NotificationService.warn(environment.DeleteNotSuccess);
        },
        () => {
          this.LogisticsTemService.IsShowLoading = false;
        }
      );
    }
  }
  LogisticsTemDeleteAll() {
    if (confirm(environment.DeleteConfirm)) {
      this.LogisticsTemService.IsShowLoading = true;
      this.LogisticsTemService.BaseParameter.List = this.LogisticsTemService.List;
      this.LogisticsTemService.RemoveRangeAsync().subscribe(
        res => {
          this.LogisticsTemSearch();
          this.NotificationService.warn(environment.DeleteSuccess);
        },
        err => {
          this.NotificationService.warn(environment.DeleteNotSuccess);
        },
        () => {
          this.LogisticsTemService.IsShowLoading = false;
        }
      );
    }
  }
  LogisticsTemPrint(element: LogisticsTem) {
    this.LogisticsTemService.IsShowLoading = true;
    this.LogisticsTemService.BaseParameter.List = [];
    this.LogisticsTemService.BaseParameter.List.push(element);
    this.LogisticsTemService.PrintByListAsync().subscribe(
      res => {
        this.LogisticsTemService.BaseResult = (res as BaseResult);
        this.NotificationService.OpenWindowByURL(this.LogisticsTemService.BaseResult.Message);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.LogisticsTemService.IsShowLoading = false;
      }
    );
  }
  LogisticsTemPrintAll() {
    this.LogisticsTemService.IsShowLoading = true;
    this.LogisticsTemService.BaseParameter.List = [];
    for (let i = 0; i < this.LogisticsTemService.List.length; i++) {
      if (this.LogisticsTemService.List[i].Active == true) {
        this.LogisticsTemService.BaseParameter.List.push(this.LogisticsTemService.List[i]);
      }
    }
    this.LogisticsTemService.PrintByListAsync().subscribe(
      res => {
        this.LogisticsTemService.BaseResult = (res as BaseResult);
        this.NotificationService.OpenWindowByURL(this.LogisticsTemService.BaseResult.Message);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.LogisticsTemService.IsShowLoading = false;
      }
    );
  }
  LogisticsTemActiveAllChange() {
    for (let i = 0; i < this.LogisticsTemService.List.length; i++) {
      this.LogisticsTemService.List[i].Active = this.LogisticsTemService.BaseParameter.Active;
    }
  }
}