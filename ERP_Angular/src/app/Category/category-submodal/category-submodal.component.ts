import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { CategorySUB } from 'src/app/shared/ERP/CategorySUB.model';
import { CategorySUBService } from 'src/app/shared/ERP/CategorySUB.service';

@Component({
  selector: 'app-category-submodal',
  templateUrl: './category-submodal.component.html',
  styleUrls: ['./category-submodal.component.css']
})
export class CategorySUBModalComponent implements OnInit {

  constructor(
    public Dialog: MatDialog,
    public DialogRef: MatDialogRef<CategorySUBModalComponent>,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CategorySUBService: CategorySUBService,

  ) {

  }

  ngOnInit(): void {
  }
  Close() {
    this.DialogRef.close();
  }
  Save() {
    this.CategorySUBService.IsShowLoading = true;
    this.CategorySUBService.BaseParameter.BaseModel.Active = true;
    this.CategorySUBService.BaseParameter.BaseModel.CompanyID = this.CategorySUBService.BaseParameter.CompanyID;
    this.CategorySUBService.SaveAsync().subscribe(
      res => {
        this.CategorySUBService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.CategorySUBService.IsShowLoading = false;
      }
    );
  }

}