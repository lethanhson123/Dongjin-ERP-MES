import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';

import { CategoryHRMQuanHuyen } from 'src/app/shared/ERP/CategoryHRMQuanHuyen.model';
import { CategoryHRMQuanHuyenService } from 'src/app/shared/ERP/CategoryHRMQuanHuyen.service';

@Component({
  selector: 'app-category-hrmquan-huyen',
  templateUrl: './category-hrmquan-huyen.component.html',
  styleUrls: ['./category-hrmquan-huyen.component.css']
})
export class CategoryHRMQuanHuyenComponent implements OnInit {

  @ViewChild('CategoryHRMQuanHuyenSort') CategoryHRMQuanHuyenSort: MatSort;
  @ViewChild('CategoryHRMQuanHuyenPaginator') CategoryHRMQuanHuyenPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CategoryHRMQuanHuyenService: CategoryHRMQuanHuyenService,
  ) { }

  ngOnInit(): void {

  }
  ngAfterViewInit() {
    this.CategoryHRMQuanHuyenSearch();
  }
  CategoryHRMQuanHuyenSearch() {
    this.CategoryHRMQuanHuyenService.SearchAll(this.CategoryHRMQuanHuyenSort, this.CategoryHRMQuanHuyenPaginator);
  }
  CategoryHRMQuanHuyenSave(element: CategoryHRMQuanHuyen) {
    this.CategoryHRMQuanHuyenService.BaseParameter.BaseModel = element;
    this.NotificationService.warn(this.CategoryHRMQuanHuyenService.ComponentSaveAll(this.CategoryHRMQuanHuyenSort, this.CategoryHRMQuanHuyenPaginator));
  }
  CategoryHRMQuanHuyenDelete(element: CategoryHRMQuanHuyen) {
    this.CategoryHRMQuanHuyenService.BaseParameter.ID = element.ID;
    this.NotificationService.warn(this.CategoryHRMQuanHuyenService.ComponentDeleteAll(this.CategoryHRMQuanHuyenSort, this.CategoryHRMQuanHuyenPaginator));
  }
}