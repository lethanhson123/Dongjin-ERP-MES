import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { CategoryDepartment } from 'src/app/shared/ERP/CategoryDepartment.model';
import { CategoryDepartmentService } from 'src/app/shared/ERP/CategoryDepartment.service';


@Component({
  selector: 'app-category-department-modal',
  templateUrl: './category-department-modal.component.html',
  styleUrls: ['./category-department-modal.component.css']
})
export class CategoryDepartmentModalComponent implements OnInit {

  constructor(
    public Dialog: MatDialog,
    public DialogRef: MatDialogRef<CategoryDepartmentModalComponent>,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CategoryDepartmentService: CategoryDepartmentService,

  ) {

  }

  ngOnInit(): void {
  }
  Close() {
    this.DialogRef.close();
  }
  Save() {
    this.CategoryDepartmentService.IsShowLoading = true;    
    this.CategoryDepartmentService.BaseParameter.BaseModel.Active = true;
    this.CategoryDepartmentService.BaseParameter.BaseModel.CompanyID = this.CategoryDepartmentService.BaseParameter.CompanyID;
    this.CategoryDepartmentService.BaseParameter.BaseModel.ParentID = 26;
    if (this.CategoryDepartmentService.BaseParameter.BaseModel.CompanyID == 17) {
      this.CategoryDepartmentService.BaseParameter.BaseModel.ParentID = 196;
    }
    this.CategoryDepartmentService.SaveAsync().subscribe(
      res => {
        this.CategoryDepartmentService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.CategoryDepartmentService.IsShowLoading = false;
      }
    );
  }

}
