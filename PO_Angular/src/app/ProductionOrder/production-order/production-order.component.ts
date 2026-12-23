import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { ProductionOrder } from 'src/app/shared/ERP/ProductionOrder.model';
import { ProductionOrderService } from 'src/app/shared/ERP/ProductionOrder.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

@Component({
  selector: 'app-production-order',
  templateUrl: './production-order.component.html',
  styleUrls: ['./production-order.component.css'],
})
export class ProductionOrderComponent {
  @ViewChild('ProductionOrderSort') ProductionOrderSort: MatSort;
  @ViewChild('ProductionOrderPaginator') ProductionOrderPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public ProductionOrderService: ProductionOrderService,
    public CompanyService: CompanyService,
  ) {}

  ngOnInit(): void {
    this.ProductionOrderService.BaseParameter.DateBegin = new Date(2000, 0, 1);
    this.CompanySearch();   
  }
  ngAfterViewInit() {
  }
  DateBegin(value) {
    this.ProductionOrderService.BaseParameter.DateBegin = new Date(value);
  }
  DateEnd(value) {
    this.ProductionOrderService.BaseParameter.DateEnd = new Date(value);
  }  
  CompanySearch() {
    if (this.CompanyService.ListFilter && this.CompanyService.ListFilter.length > 0) {
      this.ProductionOrderService.BaseParameter.CompanyID = this.CompanyService.ListFilter[0].ID;
      this.ProductionOrderSearch();
      return;
    }

    this.CompanyService.BaseParameter.Active = true;
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      (res) => {
        this.CompanyService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        if (this.CompanyService.ListFilter && this.CompanyService.ListFilter.length > 0) {
          this.ProductionOrderService.BaseParameter.CompanyID = this.CompanyService.ListFilter[0].ID;
          this.ProductionOrderSearch();
        }
      },
      (err) => {},
    );
  }
  ProductionOrderSearch() {
    this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderService.GetByCompanyID_DateBegin_DateEnd_SearchString_ActionToListAsync().subscribe(
      (res) => {
        this.ProductionOrderService.List = (res as BaseResult).List.sort((a, b) => (a.Date < b.Date ? 1 : -1));
        this.ProductionOrderService.DataSource = new MatTableDataSource(this.ProductionOrderService.List);
        this.ProductionOrderService.DataSource.sort = this.ProductionOrderSort;
        this.ProductionOrderService.DataSource.paginator = this.ProductionOrderPaginator;
      },
      (err) => {},
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderDelete(element: ProductionOrder) {
    if (confirm(environment.DeleteConfirm)) {
      this.ProductionOrderService.BaseParameter.ID = element.ID;
      this.ProductionOrderService.IsShowLoading = true;
      this.ProductionOrderService.RemoveAsync().subscribe(
        (res) => {
          this.ProductionOrderSearch();
          this.NotificationService.warn(environment.DeleteSuccess);
        },
        (err) => {
          this.NotificationService.warn(environment.DeleteNotSuccess);
        },
        () => {
          this.ProductionOrderService.IsShowLoading = false;
        },
      );
    }    
  }
}
