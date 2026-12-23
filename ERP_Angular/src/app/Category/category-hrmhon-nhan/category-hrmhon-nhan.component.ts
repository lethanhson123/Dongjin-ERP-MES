import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';

import { CategoryHRMHonNhan } from 'src/app/shared/ERP/CategoryHRMHonNhan.model';
import { CategoryHRMHonNhanService } from 'src/app/shared/ERP/CategoryHRMHonNhan.service';

@Component({
  selector: 'app-category-hrmhon-nhan',
  templateUrl: './category-hrmhon-nhan.component.html',
  styleUrls: ['./category-hrmhon-nhan.component.css']
})
export class CategoryHRMHonNhanComponent implements OnInit {

  @ViewChild('CategoryHRMHonNhanSort') CategoryHRMHonNhanSort: MatSort;
  @ViewChild('CategoryHRMHonNhanPaginator') CategoryHRMHonNhanPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CategoryHRMHonNhanService: CategoryHRMHonNhanService,
  ) { }

  ngOnInit(): void {

  }
  ngAfterViewInit() {
    this.CategoryHRMHonNhanSearch();
  }
  CategoryHRMHonNhanSearch() {
    this.CategoryHRMHonNhanService.SearchAll(this.CategoryHRMHonNhanSort, this.CategoryHRMHonNhanPaginator);
  }
  CategoryHRMHonNhanSave(element: CategoryHRMHonNhan) {
    this.CategoryHRMHonNhanService.BaseParameter.BaseModel = element;
    this.NotificationService.warn(this.CategoryHRMHonNhanService.ComponentSaveAll(this.CategoryHRMHonNhanSort, this.CategoryHRMHonNhanPaginator));
  }
  CategoryHRMHonNhanDelete(element: CategoryHRMHonNhan) {
    this.CategoryHRMHonNhanService.BaseParameter.ID = element.ID;
    this.NotificationService.warn(this.CategoryHRMHonNhanService.ComponentDeleteAll(this.CategoryHRMHonNhanSort, this.CategoryHRMHonNhanPaginator));
  }
}
