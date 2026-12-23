import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { CategoryChuyenLapRap } from 'src/app/shared/ERP/CategoryChuyenLapRap.model';
import { CategoryChuyenLapRapService } from 'src/app/shared/ERP/CategoryChuyenLapRap.service';

@Component({
  selector: 'app-category-chuyen-lap-rap-modal',
  templateUrl: './category-chuyen-lap-rap-modal.component.html',
  styleUrls: ['./category-chuyen-lap-rap-modal.component.css']
})
export class CategoryChuyenLapRapModalComponent implements OnInit {

  constructor(
    public Dialog: MatDialog,
    public DialogRef: MatDialogRef<CategoryChuyenLapRapModalComponent>,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CategoryChuyenLapRapService: CategoryChuyenLapRapService,

  ) {

  }

  ngOnInit(): void {
  }
  Close() {
    this.DialogRef.close();
  }
  Save() {
    this.CategoryChuyenLapRapService.IsShowLoading = true;
    this.CategoryChuyenLapRapService.BaseParameter.BaseModel.Active = true;
    this.CategoryChuyenLapRapService.BaseParameter.BaseModel.CompanyID = this.CategoryChuyenLapRapService.BaseParameter.CompanyID;
    this.CategoryChuyenLapRapService.SaveAsync().subscribe(
      res => {
        this.CategoryChuyenLapRapService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.CategoryChuyenLapRapService.IsShowLoading = false;
      }
    );
  }

}