import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';

import { CategoryQCError } from 'src/app/shared/ERP/CategoryQCError.model';
import { CategoryQCErrorService } from 'src/app/shared/ERP/CategoryQCError.service';

@Component({
  selector: 'app-category-qcerror',
  templateUrl: './category-qcerror.component.html',
  styleUrls: ['./category-qcerror.component.css']
})
export class CategoryQCErrorComponent implements OnInit {

   @ViewChild('CategoryQCErrorSort') CategoryQCErrorSort: MatSort;
  @ViewChild('CategoryQCErrorPaginator') CategoryQCErrorPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CategoryQCErrorService: CategoryQCErrorService,
  ) { }

  ngOnInit(): void {

  }
  ngAfterViewInit() {
    this.CategoryQCErrorSearch();
  }
  CategoryQCErrorSearch() {
    this.CategoryQCErrorService.SearchAll(this.CategoryQCErrorSort, this.CategoryQCErrorPaginator);
  }
  CategoryQCErrorSave(element: CategoryQCError) {
    this.CategoryQCErrorService.BaseParameter.BaseModel = element;
    this.NotificationService.warn(this.CategoryQCErrorService.ComponentSaveAll(this.CategoryQCErrorSort, this.CategoryQCErrorPaginator));
  }
  CategoryQCErrorDelete(element: CategoryQCError) {
    this.CategoryQCErrorService.BaseParameter.ID = element.ID;
    this.NotificationService.warn(this.CategoryQCErrorService.ComponentDeleteAll(this.CategoryQCErrorSort, this.CategoryQCErrorPaginator));
  }
}
