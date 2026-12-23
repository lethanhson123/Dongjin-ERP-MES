import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';

import { CategoryProcess } from 'src/app/shared/ERP/CategoryProcess.model';
import { CategoryProcessService } from 'src/app/shared/ERP/CategoryProcess.service';

import { CategoryProcedure } from 'src/app/shared/ERP/CategoryProcedure.model';
import { CategoryProcedureService } from 'src/app/shared/ERP/CategoryProcedure.service';

@Component({
  selector: 'app-category-process',
  templateUrl: './category-process.component.html',
  styleUrls: ['./category-process.component.css']
})
export class CategoryProcessComponent implements OnInit {

  @ViewChild('CategoryProcessSort') CategoryProcessSort: MatSort;
  @ViewChild('CategoryProcessPaginator') CategoryProcessPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CategoryProcessService: CategoryProcessService,
    public CategoryProcedureService: CategoryProcedureService,
  ) { 
    this.CategoryProcedureSearch();
  }

  ngOnInit(): void {

  }
  ngAfterViewInit() {
    this.CategoryProcessSearch();
  }
  CategoryProcedureSearch() {
    this.CategoryProcedureService.ComponentGetByActiveToListAsync(this.CategoryProcessService);
  }
  CategoryProcessSearch() {
    this.CategoryProcessService.SearchAll(this.CategoryProcessSort, this.CategoryProcessPaginator);
  }
  CategoryProcessSave(element: CategoryProcess) {
    this.CategoryProcessService.BaseParameter.BaseModel = element;
    this.NotificationService.warn(this.CategoryProcessService.ComponentSaveAll(this.CategoryProcessSort, this.CategoryProcessPaginator));
  }
  CategoryProcessDelete(element: CategoryProcess) {
    this.CategoryProcessService.BaseParameter.ID = element.ID;
    this.NotificationService.warn(this.CategoryProcessService.ComponentDeleteAll(this.CategoryProcessSort, this.CategoryProcessPaginator));
  }
}