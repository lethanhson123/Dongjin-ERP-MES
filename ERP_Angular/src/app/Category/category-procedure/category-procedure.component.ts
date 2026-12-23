import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';

import { CategoryProcedure } from 'src/app/shared/ERP/CategoryProcedure.model';
import { CategoryProcedureService } from 'src/app/shared/ERP/CategoryProcedure.service';

@Component({
  selector: 'app-category-procedure',
  templateUrl: './category-procedure.component.html',
  styleUrls: ['./category-procedure.component.css']
})
export class CategoryProcedureComponent implements OnInit {

  @ViewChild('CategoryProcedureSort') CategoryProcedureSort: MatSort;
  @ViewChild('CategoryProcedurePaginator') CategoryProcedurePaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CategoryProcedureService: CategoryProcedureService,
  ) { }

  ngOnInit(): void {

  }
  ngAfterViewInit() {
    this.CategoryProcedureSearch();
  }
  CategoryProcedureSearch() {
    this.CategoryProcedureService.SearchAll(this.CategoryProcedureSort, this.CategoryProcedurePaginator);
  }
  CategoryProcedureSave(element: CategoryProcedure) {
    this.CategoryProcedureService.BaseParameter.BaseModel = element;
    this.NotificationService.warn(this.CategoryProcedureService.ComponentSaveAll(this.CategoryProcedureSort, this.CategoryProcedurePaginator));
  }
  CategoryProcedureDelete(element: CategoryProcedure) {
    this.CategoryProcedureService.BaseParameter.ID = element.ID;
    this.NotificationService.warn(this.CategoryProcedureService.ComponentDeleteAll(this.CategoryProcedureSort, this.CategoryProcedurePaginator));
  }
}
