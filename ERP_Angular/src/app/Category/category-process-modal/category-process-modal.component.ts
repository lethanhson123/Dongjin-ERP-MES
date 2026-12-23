import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { CategoryProcess } from 'src/app/shared/ERP/CategoryProcess.model';
import { CategoryProcessService } from 'src/app/shared/ERP/CategoryProcess.service';

@Component({
  selector: 'app-category-process-modal',
  templateUrl: './category-process-modal.component.html',
  styleUrls: ['./category-process-modal.component.css']
})
export class CategoryProcessModalComponent implements OnInit {

  constructor(
    public Dialog: MatDialog,
    public DialogRef: MatDialogRef<CategoryProcessModalComponent>,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CategoryProcessService: CategoryProcessService,

  ) {

  }

  ngOnInit(): void {
  }
  Close() {
    this.DialogRef.close();
  }
  Save() {
    this.CategoryProcessService.IsShowLoading = true;    
    this.CategoryProcessService.BaseParameter.BaseModel.Active = true;
    this.CategoryProcessService.BaseParameter.BaseModel.CompanyID = this.CategoryProcessService.BaseParameter.CompanyID;
    this.CategoryProcessService.SaveAsync().subscribe(
      res => {
        this.CategoryProcessService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.CategoryProcessService.IsShowLoading = false;
      }
    );
  }

}