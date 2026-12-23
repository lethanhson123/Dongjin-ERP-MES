import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';

import { CategoryHRMCaLamViec } from 'src/app/shared/ERP/CategoryHRMCaLamViec.model';
import { CategoryHRMCaLamViecService } from 'src/app/shared/ERP/CategoryHRMCaLamViec.service';

@Component({
  selector: 'app-category-hrmca-lam-viec',
  templateUrl: './category-hrmca-lam-viec.component.html',
  styleUrls: ['./category-hrmca-lam-viec.component.css']
})
export class CategoryHRMCaLamViecComponent implements OnInit {

  @ViewChild('CategoryHRMCaLamViecSort') CategoryHRMCaLamViecSort: MatSort;
  @ViewChild('CategoryHRMCaLamViecPaginator') CategoryHRMCaLamViecPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CategoryHRMCaLamViecService: CategoryHRMCaLamViecService,
  ) { }

  ngOnInit(): void {

  }
  ngAfterViewInit() {
    this.CategoryHRMCaLamViecSearch();
  }
  CategoryHRMCaLamViecSearch() {
    this.CategoryHRMCaLamViecService.SearchAll(this.CategoryHRMCaLamViecSort, this.CategoryHRMCaLamViecPaginator);
  }
  CategoryHRMCaLamViecSave(element: CategoryHRMCaLamViec) {
    this.CategoryHRMCaLamViecService.BaseParameter.BaseModel = element;
    this.NotificationService.warn(this.CategoryHRMCaLamViecService.ComponentSaveAll(this.CategoryHRMCaLamViecSort, this.CategoryHRMCaLamViecPaginator));
  }
  CategoryHRMCaLamViecDelete(element: CategoryHRMCaLamViec) {
    this.CategoryHRMCaLamViecService.BaseParameter.ID = element.ID;
    this.NotificationService.warn(this.CategoryHRMCaLamViecService.ComponentDeleteAll(this.CategoryHRMCaLamViecSort, this.CategoryHRMCaLamViecPaginator));
  }
}