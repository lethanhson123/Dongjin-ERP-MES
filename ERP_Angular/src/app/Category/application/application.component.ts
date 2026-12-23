import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';

import { Application } from 'src/app/shared/ERP/Application.model';
import { ApplicationService } from 'src/app/shared/ERP/Application.service';

@Component({
  selector: 'app-application',
  templateUrl: './application.component.html',
  styleUrls: ['./application.component.css']
})
export class ApplicationComponent implements OnInit {

  @ViewChild('ApplicationSort') ApplicationSort: MatSort;
  @ViewChild('ApplicationPaginator') ApplicationPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public ApplicationService: ApplicationService,
  ) { }

  ngOnInit(): void {

  }
  ngAfterViewInit() {
    this.ApplicationSearch();
  }
  ApplicationChange(event, files: FileList) {
    if (files) {
      this.ApplicationService.FileToUpload = files;
      this.ApplicationService.BaseParameter.Event = event;
    }
  }
  ApplicationSearch() {
    this.ApplicationService.SearchAll(this.ApplicationSort, this.ApplicationPaginator);
  }

  ApplicationSave(element: Application) {
    this.ApplicationService.IsShowLoading = true;
    this.ApplicationService.BaseParameter.BaseModel = element;
    this.ApplicationService.SaveAndUploadFileAsync().subscribe(
      res => {
        this.ApplicationSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ApplicationService.IsShowLoading = false;
      }
    );
  }
  ApplicationDelete(element: Application) {
    this.ApplicationService.BaseParameter.ID = element.ID;
    this.NotificationService.warn(this.ApplicationService.ComponentDeleteAll(this.ApplicationSort, this.ApplicationPaginator));
  }
}