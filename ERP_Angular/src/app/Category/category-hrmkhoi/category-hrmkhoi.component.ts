import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';

import { CategoryHRMKhoi } from 'src/app/shared/ERP/CategoryHRMKhoi.model';
import { CategoryHRMKhoiService } from 'src/app/shared/ERP/CategoryHRMKhoi.service';

@Component({
  selector: 'app-category-hrmkhoi',
  templateUrl: './category-hrmkhoi.component.html',
  styleUrls: ['./category-hrmkhoi.component.css']
})
export class CategoryHRMKhoiComponent implements OnInit {

 @ViewChild('CategoryHRMKhoiSort') CategoryHRMKhoiSort: MatSort;
  @ViewChild('CategoryHRMKhoiPaginator') CategoryHRMKhoiPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CategoryHRMKhoiService: CategoryHRMKhoiService,
  ) { }

  ngOnInit(): void {

  }
  ngAfterViewInit() {
    this.CategoryHRMKhoiSearch();
  }
  CategoryHRMKhoiSearch() {
    this.CategoryHRMKhoiService.SearchAll(this.CategoryHRMKhoiSort, this.CategoryHRMKhoiPaginator);
  }
  CategoryHRMKhoiSave(element: CategoryHRMKhoi) {
    this.CategoryHRMKhoiService.BaseParameter.BaseModel = element;
    this.NotificationService.warn(this.CategoryHRMKhoiService.ComponentSaveAll(this.CategoryHRMKhoiSort, this.CategoryHRMKhoiPaginator));
  }
  CategoryHRMKhoiDelete(element: CategoryHRMKhoi) {
    this.CategoryHRMKhoiService.BaseParameter.ID = element.ID;
    this.NotificationService.warn(this.CategoryHRMKhoiService.ComponentDeleteAll(this.CategoryHRMKhoiSort, this.CategoryHRMKhoiPaginator));
  }
}
