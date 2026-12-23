import { Component, OnInit } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { ProductionOrderDetailService } from 'src/app/shared/ERP/ProductionOrderDetail.service';

import { ProductionOrderService } from 'src/app/shared/ERP/ProductionOrder.service';

import { ProductionOrderProductionPlanService } from 'src/app/shared/ERP/ProductionOrderProductionPlan.service';

import { ProductionOrderProductionPlanSemiService } from 'src/app/shared/ERP/ProductionOrderProductionPlanSemi.service';

@Component({
  selector: 'app-production-order-detail-modal',
  templateUrl: './production-order-detail-modal.component.html',
  styleUrls: ['./production-order-detail-modal.component.css']
})
export class ProductionOrderDetailModalComponent implements OnInit {

  constructor(
    public Dialog: MatDialog,
    public DialogRef: MatDialogRef<ProductionOrderDetailModalComponent>,
    public NotificationService: NotificationService,
    public ProductionOrderService: ProductionOrderService,
    public ProductionOrderDetailService: ProductionOrderDetailService,
    public ProductionOrderProductionPlanService: ProductionOrderProductionPlanService,
    public ProductionOrderProductionPlanSemiService: ProductionOrderProductionPlanSemiService,
  ) {
  }

  ngOnInit(): void {
    this.ProductionOrderDetailService.BaseParameter.Active001 = !(this.ProductionOrderDetailService.List != null && this.ProductionOrderDetailService.List.length > 0);
    if (this.ProductionOrderDetailService.List != null && this.ProductionOrderDetailService.List.length > 0) {
      for (let i = 0; i < this.ProductionOrderDetailService.List.length; i++) {
        if ((this.ProductionOrderDetailService.List[i] as any).MaterialCode == "Sum") {
          continue;
        }
        if ((this.ProductionOrderDetailService.List[i] as any).Date01 == null) {
          continue;
        }
        this.ProductionOrderDetailService.BaseParameter.Active001 = false;
        break;
      }
    }
  }

  ProductionOrderDetailDate(value) {
    this.ProductionOrderDetailService.BaseParameter.BaseModel.Date01 = new Date(value);
    for (let i = 1; i <= 15; i++) {
      this.ProductionOrderDetailService.BaseParameter.BaseModel[`Date${i.toString().padStart(2, '0')}`] = new Date(new Date(value).getTime() + (i - 1) * 24 * 60 * 60 * 1000);
    }
  }

  ProductionOrderDetailModalClose() {
    this.DialogRef.close();
  }

  ProductionOrderDetailModalSave() {
    this.ProductionOrderDetailService.IsShowLoading = true;
    this.ProductionOrderDetailService.BaseParameter.BaseModel.ParentID = this.ProductionOrderDetailService.BaseParameter.ParentID;
    this.ProductionOrderDetailService.BaseParameter.BaseModel.CompanyID = this.ProductionOrderService.BaseParameter.BaseModel.CompanyID;
    this.ProductionOrderDetailService.BaseParameter.BaseModel.CompanyName = this.ProductionOrderService.BaseParameter.BaseModel.CompanyName;
    this.ProductionOrderDetailService.BaseParameter.BaseModel.UpdateUserID = this.ProductionOrderDetailService.BaseParameter.UpdateUserID;
    this.ProductionOrderDetailDateInitialization(this.ProductionOrderDetailService.BaseParameter.BaseModel);
    if (this.ProductionOrderDetailService.BaseParameter.BaseModel.Date01 == null) {
      this.ProductionOrderDetailService.IsShowLoading = false;
      this.NotificationService.warn(environment.SaveNotSuccess);
      return;
    }
    this.ProductionOrderDetailService.SaveAsync().subscribe(
      (res) => {
        this.ProductionOrderDetailService.BaseResult = (res as BaseResult);
        if (this.ProductionOrderDetailService.BaseResult.BaseModel != null && this.ProductionOrderDetailService.BaseResult.BaseModel.ID > 0) {
          this.ProductionOrderDetailService.BaseParameter.ParentID = this.ProductionOrderDetailService.BaseParameter.BaseModel.ParentID;
          this.NotificationService.success(environment.SaveSuccess);
          this.ProductionOrderProductionPlanSync();
        }
        else {
          this.ProductionOrderDetailService.IsShowLoading = false;
          this.NotificationService.warn(environment.SaveNotSuccess);
          return;
        }
        this.NotificationService.warn(environment.SaveSuccess);
        this.ProductionOrderDetailModalClose();
      },
      (err) => {
        this.ProductionOrderDetailService.IsShowLoading = false;
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
      },
    );
  }

  ProductionOrderDetailDateInitialization(element: any) {
    if (this.ProductionOrderDetailService.List == null || this.ProductionOrderDetailService.List.length == 0) {
      return;
    }
    for (let i = 0; i < this.ProductionOrderDetailService.List.length; i++) {
      if ((this.ProductionOrderDetailService.List[i] as any).MaterialCode == "Sum") {
        continue;
      }
      if ((this.ProductionOrderDetailService.List[i] as any).Date01 == null) {
        continue;
      }
      for (let j = 1; j <= 15; j++) {
        element[`Date${j.toString().padStart(2, '0')}`] = (this.ProductionOrderDetailService.List[i] as any)[`Date${j.toString().padStart(2, '0')}`];
        element[`Date${j.toString().padStart(2, '0')}Name`] = (this.ProductionOrderDetailService.List[i] as any)[`Date${j.toString().padStart(2, '0')}Name`];
      }
      return;
    }
  }

  ProductionOrderProductionPlanSync() {
    this.ProductionOrderProductionPlanService.BaseParameter.ParentID = this.ProductionOrderDetailService.BaseParameter.ParentID;
    this.ProductionOrderProductionPlanService.SyncQuantityToQuantityCutAsync().subscribe(
      (res) => {
        this.ProductionOrderProductionPlanSearch();
      },
      (err) => {
        this.ProductionOrderDetailService.IsShowLoading = false;
      },
      () => {
      },
    );
  }

  ProductionOrderProductionPlanSearch() {
    this.ProductionOrderProductionPlanService.BaseParameter.ParentID = this.ProductionOrderDetailService.BaseParameter.ParentID;
    this.ProductionOrderProductionPlanService.GetByParentIDAndSearchStringToListAsync().subscribe(
      (res) => {
        this.ProductionOrderProductionPlanService.List = (res as BaseResult).List;
        this.ProductionOrderProductionPlanSemiSearch();
      },
      (err) => {
        this.ProductionOrderDetailService.IsShowLoading = false;
      },
      () => {
      },
    );
  }

  ProductionOrderProductionPlanSemiSearch() {
    this.ProductionOrderProductionPlanSemiService.BaseParameter.ParentID = this.ProductionOrderDetailService.BaseParameter.ParentID;
    this.ProductionOrderProductionPlanSemiService.GetByParentIDAndSearchStringToListAsync().subscribe(
      (res) => {
        this.ProductionOrderProductionPlanSemiService.List = (res as BaseResult).List;
        this.ProductionOrderDetailService.IsShowLoading = false;
      },
      (err) => {
        this.ProductionOrderDetailService.IsShowLoading = false;
      },
      () => {
        this.ProductionOrderDetailService.IsShowLoading = false;
      },
    );
  }

}
