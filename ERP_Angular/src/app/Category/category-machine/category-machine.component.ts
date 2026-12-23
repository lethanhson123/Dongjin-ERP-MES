import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';

import { CategoryMachine } from 'src/app/shared/ERP/CategoryMachine.model';
import { CategoryMachineService } from 'src/app/shared/ERP/CategoryMachine.service';

import { CategoryProcedure } from 'src/app/shared/ERP/CategoryProcedure.model';
import { CategoryProcedureService } from 'src/app/shared/ERP/CategoryProcedure.service';

@Component({
  selector: 'app-category-machine',
  templateUrl: './category-machine.component.html',
  styleUrls: ['./category-machine.component.css']
})
export class CategoryMachineComponent implements OnInit {

  @ViewChild('CategoryMachineSort') CategoryMachineSort: MatSort;
  @ViewChild('CategoryMachinePaginator') CategoryMachinePaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CategoryMachineService: CategoryMachineService,
    public CategoryProcedureService: CategoryProcedureService,
  ) {
    this.CategoryProcedureSearch();
  }

  ngOnInit(): void {

  }
  ngAfterViewInit() {
    this.CategoryMachineSearch();
  }
  CategoryProcedureSearch() {
    this.CategoryProcedureService.ComponentGetByActiveToListAsync(this.CategoryMachineService);
  }
  CategoryMachineSearch() {
    this.CategoryMachineService.SearchAll(this.CategoryMachineSort, this.CategoryMachinePaginator);
  }
  CategoryMachineSave(element: CategoryMachine) {
    this.CategoryMachineService.BaseParameter.BaseModel = element;
    this.NotificationService.warn(this.CategoryMachineService.ComponentSaveAll(this.CategoryMachineSort, this.CategoryMachinePaginator));
  }
  CategoryMachineDelete(element: CategoryMachine) {
    this.CategoryMachineService.BaseParameter.ID = element.ID;
    this.NotificationService.warn(this.CategoryMachineService.ComponentDeleteAll(this.CategoryMachineSort, this.CategoryMachinePaginator));
  }
}
