import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';

import { CategoryHRMTaiLieu } from 'src/app/shared/ERP/CategoryHRMTaiLieu.model';
import { CategoryHRMTaiLieuService } from 'src/app/shared/ERP/CategoryHRMTaiLieu.service';

@Component({
  selector: 'app-category-hrmtai-lieu',
  templateUrl: './category-hrmtai-lieu.component.html',
  styleUrls: ['./category-hrmtai-lieu.component.css']
})
export class CategoryHRMTaiLieuComponent implements OnInit {

  @ViewChild('CategoryHRMTaiLieuSort') CategoryHRMTaiLieuSort: MatSort;
  @ViewChild('CategoryHRMTaiLieuPaginator') CategoryHRMTaiLieuPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CategoryHRMTaiLieuService: CategoryHRMTaiLieuService,
  ) { }

  ngOnInit(): void {

  }
  ngAfterViewInit() {
    this.CategoryHRMTaiLieuSearch();
  }
  CategoryHRMTaiLieuSearch() {
    this.CategoryHRMTaiLieuService.SearchAll(this.CategoryHRMTaiLieuSort, this.CategoryHRMTaiLieuPaginator);
  }
  CategoryHRMTaiLieuSave(element: CategoryHRMTaiLieu) {
    this.CategoryHRMTaiLieuService.BaseParameter.BaseModel = element;
    this.NotificationService.warn(this.CategoryHRMTaiLieuService.ComponentSaveAll(this.CategoryHRMTaiLieuSort, this.CategoryHRMTaiLieuPaginator));
  }
  CategoryHRMTaiLieuDelete(element: CategoryHRMTaiLieu) {
    this.CategoryHRMTaiLieuService.BaseParameter.ID = element.ID;
    this.NotificationService.warn(this.CategoryHRMTaiLieuService.ComponentDeleteAll(this.CategoryHRMTaiLieuSort, this.CategoryHRMTaiLieuPaginator));
  }
}
