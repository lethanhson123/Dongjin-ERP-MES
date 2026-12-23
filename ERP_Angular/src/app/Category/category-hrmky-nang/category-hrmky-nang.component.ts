import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';

import { CategoryHRMKyNang } from 'src/app/shared/ERP/CategoryHRMKyNang.model';
import { CategoryHRMKyNangService } from 'src/app/shared/ERP/CategoryHRMKyNang.service';

@Component({
  selector: 'app-category-hrmky-nang',
  templateUrl: './category-hrmky-nang.component.html',
  styleUrls: ['./category-hrmky-nang.component.css']
})
export class CategoryHRMKyNangComponent implements OnInit {

  @ViewChild('CategoryHRMKyNangSort') CategoryHRMKyNangSort: MatSort;
  @ViewChild('CategoryHRMKyNangPaginator') CategoryHRMKyNangPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CategoryHRMKyNangService: CategoryHRMKyNangService,
  ) { }

  ngOnInit(): void {

  }
  ngAfterViewInit() {
    this.CategoryHRMKyNangSearch();
  }
  CategoryHRMKyNangSearch() {
    this.CategoryHRMKyNangService.SearchAll(this.CategoryHRMKyNangSort, this.CategoryHRMKyNangPaginator);
  }
  CategoryHRMKyNangSave(element: CategoryHRMKyNang) {
    this.CategoryHRMKyNangService.BaseParameter.BaseModel = element;
    this.NotificationService.warn(this.CategoryHRMKyNangService.ComponentSaveAll(this.CategoryHRMKyNangSort, this.CategoryHRMKyNangPaginator));
  }
  CategoryHRMKyNangDelete(element: CategoryHRMKyNang) {
    this.CategoryHRMKyNangService.BaseParameter.ID = element.ID;
    this.NotificationService.warn(this.CategoryHRMKyNangService.ComponentDeleteAll(this.CategoryHRMKyNangSort, this.CategoryHRMKyNangPaginator));
  }
}
