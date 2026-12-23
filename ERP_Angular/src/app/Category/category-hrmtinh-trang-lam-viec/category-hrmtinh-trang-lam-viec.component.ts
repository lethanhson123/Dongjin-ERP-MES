import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';

import { CategoryHRMTinhTrangLamViec } from 'src/app/shared/ERP/CategoryHRMTinhTrangLamViec.model';
import { CategoryHRMTinhTrangLamViecService } from 'src/app/shared/ERP/CategoryHRMTinhTrangLamViec.service';

@Component({
  selector: 'app-category-hrmtinh-trang-lam-viec',
  templateUrl: './category-hrmtinh-trang-lam-viec.component.html',
  styleUrls: ['./category-hrmtinh-trang-lam-viec.component.css']
})
export class CategoryHRMTinhTrangLamViecComponent implements OnInit {

  @ViewChild('CategoryHRMTinhTrangLamViecSort') CategoryHRMTinhTrangLamViecSort: MatSort;
  @ViewChild('CategoryHRMTinhTrangLamViecPaginator') CategoryHRMTinhTrangLamViecPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CategoryHRMTinhTrangLamViecService: CategoryHRMTinhTrangLamViecService,
  ) { }

  ngOnInit(): void {

  }
  ngAfterViewInit() {
    this.CategoryHRMTinhTrangLamViecSearch();
  }
  CategoryHRMTinhTrangLamViecSearch() {
    this.CategoryHRMTinhTrangLamViecService.SearchAll(this.CategoryHRMTinhTrangLamViecSort, this.CategoryHRMTinhTrangLamViecPaginator);
  }
  CategoryHRMTinhTrangLamViecSave(element: CategoryHRMTinhTrangLamViec) {
    this.CategoryHRMTinhTrangLamViecService.BaseParameter.BaseModel = element;
    this.NotificationService.warn(this.CategoryHRMTinhTrangLamViecService.ComponentSaveAll(this.CategoryHRMTinhTrangLamViecSort, this.CategoryHRMTinhTrangLamViecPaginator));
  }
  CategoryHRMTinhTrangLamViecDelete(element: CategoryHRMTinhTrangLamViec) {
    this.CategoryHRMTinhTrangLamViecService.BaseParameter.ID = element.ID;
    this.NotificationService.warn(this.CategoryHRMTinhTrangLamViecService.ComponentDeleteAll(this.CategoryHRMTinhTrangLamViecSort, this.CategoryHRMTinhTrangLamViecPaginator));
  }
}
