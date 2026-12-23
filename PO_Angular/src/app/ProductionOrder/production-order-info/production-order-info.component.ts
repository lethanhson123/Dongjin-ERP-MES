import { Component, OnInit, ViewChild } from '@angular/core';
import { ChartOptions, ChartType, ChartDataSets, Chart, ChartConfiguration, ChartData } from 'chart.js';
import { Color, Label, SingleDataSet, monkeyPatchChartJsLegend, monkeyPatchChartJsTooltip } from 'ng2-charts';

import { Router, NavigationEnd, ActivatedRoute } from '@angular/router';
import { MatDialog, MatDialogConfig, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort, Sort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { ProductionOrder } from 'src/app/shared/ERP/ProductionOrder.model';
import { ProductionOrderService } from 'src/app/shared/ERP/ProductionOrder.service';

import { ProductionOrderFile } from 'src/app/shared/ERP/ProductionOrderFile.model';
import { ProductionOrderFileService } from 'src/app/shared/ERP/ProductionOrderFile.service';

import { ProductionOrderDetail } from 'src/app/shared/ERP/ProductionOrderDetail.model';
import { ProductionOrderDetailService } from 'src/app/shared/ERP/ProductionOrderDetail.service';

import { ProductionOrderProductionPlan } from 'src/app/shared/ERP/ProductionOrderProductionPlan.model';
import { ProductionOrderProductionPlanService } from 'src/app/shared/ERP/ProductionOrderProductionPlan.service';

import { ProductionOrderProductionPlanSemi } from 'src/app/shared/ERP/ProductionOrderProductionPlanSemi.model';
import { ProductionOrderProductionPlanSemiService } from 'src/app/shared/ERP/ProductionOrderProductionPlanSemi.service';

import { ProductionOrderProductionPlanMaterial } from 'src/app/shared/ERP/ProductionOrderProductionPlanMaterial.model';
import { ProductionOrderProductionPlanMaterialService } from 'src/app/shared/ERP/ProductionOrderProductionPlanMaterial.service';

import { ProductionOrderMaterial } from 'src/app/shared/ERP/ProductionOrderMaterial.model';
import { ProductionOrderMaterialService } from 'src/app/shared/ERP/ProductionOrderMaterial.service';

import { ProductionOrderBOM } from 'src/app/shared/ERP/ProductionOrderBOM.model';
import { ProductionOrderBOMService } from 'src/app/shared/ERP/ProductionOrderBOM.service';

import { ProductionOrderBOMDetail } from 'src/app/shared/ERP/ProductionOrderBOMDetail.model';
import { ProductionOrderBOMDetailService } from 'src/app/shared/ERP/ProductionOrderBOMDetail.service';

import { ProductionOrderOutputSchedule } from 'src/app/shared/ERP/ProductionOrderOutputSchedule.model';
import { ProductionOrderOutputScheduleService } from 'src/app/shared/ERP/ProductionOrderOutputSchedule.service';

import { ProductionOrderCuttingOrder } from 'src/app/shared/ERP/ProductionOrderCuttingOrder.model';
import { ProductionOrderCuttingOrderService } from 'src/app/shared/ERP/ProductionOrderCuttingOrder.service';

import { ProductionOrderSPSTOrder } from 'src/app/shared/ERP/ProductionOrderSPSTOrder.model';
import { ProductionOrderSPSTOrderService } from 'src/app/shared/ERP/ProductionOrderSPSTOrder.service';

import { ProductionOrderProductionPlanBackup } from 'src/app/shared/ERP/ProductionOrderProductionPlanBackup.model';
import { ProductionOrderProductionPlanBackupService } from 'src/app/shared/ERP/ProductionOrderProductionPlanBackup.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

import { Material } from 'src/app/shared/ERP/Material.model';
import { MaterialService } from 'src/app/shared/ERP/Material.service';

import { MaterialModalComponent } from 'src/app/PC/material-modal/material-modal.component';

import { WarehouseRequest } from 'src/app/shared/ERP/WarehouseRequest.model';
import { WarehouseRequestService } from 'src/app/shared/ERP/WarehouseRequest.service';

import { WarehouseRequestDetail } from 'src/app/shared/ERP/WarehouseRequestDetail.model';
import { WarehouseRequestDetailService } from 'src/app/shared/ERP/WarehouseRequestDetail.service';

import { WarehouseInput } from 'src/app/shared/ERP/WarehouseInput.model';
import { WarehouseInputService } from 'src/app/shared/ERP/WarehouseInput.service';

import { WarehouseOutput } from 'src/app/shared/ERP/WarehouseOutput.model';
import { WarehouseOutputService } from 'src/app/shared/ERP/WarehouseOutput.service';
import { ProductionOrderProductionPlanBackupModalComponent } from '../production-order-production-plan-backup-modal/production-order-production-plan-backup-modal.component';
import { ProductionOrderProductionPlanBackupComponent } from '../production-order-production-plan-backup/production-order-production-plan-backup.component';
import { ProductionOrderInfoLeadNoComponent } from '../production-order-info-lead-no/production-order-info-lead-no.component';
import { ProductionOrderInfoSPSTComponent } from '../production-order-info-spst/production-order-info-spst.component';

@Component({
  selector: 'app-production-order-info',
  templateUrl: './production-order-info.component.html',
  styleUrls: ['./production-order-info.component.css'],
})
export class ProductionOrderInfoComponent {
  @ViewChild('ProductionOrderDetailSort') ProductionOrderDetailSort: MatSort;
  @ViewChild('ProductionOrderDetailPaginator') ProductionOrderDetailPaginator: MatPaginator;

  @ViewChild('ProductionOrderBOMSort') ProductionOrderBOMSort: MatSort;
  @ViewChild('ProductionOrderBOMPaginator') ProductionOrderBOMPaginator: MatPaginator;

  @ViewChild('ProductionOrderBOMDetailSort') ProductionOrderBOMDetailSort: MatSort;
  @ViewChild('ProductionOrderBOMDetailPaginator') ProductionOrderBOMDetailPaginator: MatPaginator;

  @ViewChild('ProductionOrderMaterialSort') ProductionOrderMaterialSort: MatSort;
  @ViewChild('ProductionOrderMaterialPaginator') ProductionOrderMaterialPaginator: MatPaginator;

  @ViewChild('ProductionOrderProductionPlanSort') ProductionOrderProductionPlanSort: MatSort;
  @ViewChild('ProductionOrderProductionPlanPaginator') ProductionOrderProductionPlanPaginator: MatPaginator;

  @ViewChild('ProductionOrderProductionPlanSort01') ProductionOrderProductionPlanSort01: MatSort;
  @ViewChild('ProductionOrderProductionPlanPaginator01') ProductionOrderProductionPlanPaginator01: MatPaginator;

  @ViewChild('ProductionOrderProductionPlanSemiSort') ProductionOrderProductionPlanSemiSort: MatSort;
  @ViewChild('ProductionOrderProductionPlanSemiPaginator') ProductionOrderProductionPlanSemiPaginator: MatPaginator;

  @ViewChild('ProductionOrderProductionPlanMaterialSort') ProductionOrderProductionPlanMaterialSort: MatSort;
  @ViewChild('ProductionOrderProductionPlanMaterialPaginator') ProductionOrderProductionPlanMaterialPaginator: MatPaginator;

  @ViewChild('ProductionOrderFileSort') ProductionOrderFileSort: MatSort;
  @ViewChild('ProductionOrderFilePaginator') ProductionOrderFilePaginator: MatPaginator;

  @ViewChild('ProductionOrderOutputScheduleSort') ProductionOrderOutputScheduleSort: MatSort;
  @ViewChild('ProductionOrderOutputSchedulePaginator') ProductionOrderOutputSchedulePaginator: MatPaginator;

  @ViewChild('ProductionOrderCuttingOrderSort') ProductionOrderCuttingOrderSort: MatSort;
  @ViewChild('ProductionOrderCuttingOrderPaginator') ProductionOrderCuttingOrderPaginator: MatPaginator;

  @ViewChild('ProductionOrderSPSTOrderSort') ProductionOrderSPSTOrderSort: MatSort;
  @ViewChild('ProductionOrderSPSTOrderPaginator') ProductionOrderSPSTOrderPaginator: MatPaginator;

  @ViewChild('WarehouseRequestSort') WarehouseRequestSort: MatSort;
  @ViewChild('WarehouseRequestPaginator') WarehouseRequestPaginator: MatPaginator;

  @ViewChild('WarehouseInputSort') WarehouseInputSort: MatSort;
  @ViewChild('WarehouseInputPaginator') WarehouseInputPaginator: MatPaginator;

  @ViewChild('WarehouseOutputSort') WarehouseOutputSort: MatSort;
  @ViewChild('WarehouseOutputPaginator') WarehouseOutputPaginator: MatPaginator;

  URLTemplate: string;
  URLTemplateProductionOrderProductionPlan: string;
  URLTemplateProductionOrderProductionPlanMaterial: string;
  ERPURL: string = environment.ERPURL;

  constructor(
    public ActiveRouter: ActivatedRoute,
    public Router: Router,
    public Dialog: MatDialog,

    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public ProductionOrderService: ProductionOrderService,
    public ProductionOrderFileService: ProductionOrderFileService,
    public ProductionOrderDetailService: ProductionOrderDetailService,
    public ProductionOrderProductionPlanService: ProductionOrderProductionPlanService,
    public ProductionOrderProductionPlanSemiService: ProductionOrderProductionPlanSemiService,
    public ProductionOrderProductionPlanMaterialService: ProductionOrderProductionPlanMaterialService,
    public ProductionOrderMaterialService: ProductionOrderMaterialService,
    public ProductionOrderBOMService: ProductionOrderBOMService,
    public ProductionOrderBOMDetailService: ProductionOrderBOMDetailService,
    public ProductionOrderOutputScheduleService: ProductionOrderOutputScheduleService,
    public ProductionOrderCuttingOrderService: ProductionOrderCuttingOrderService,
    public ProductionOrderSPSTOrderService: ProductionOrderSPSTOrderService,
    public ProductionOrderProductionPlanBackupService: ProductionOrderProductionPlanBackupService,

    public WarehouseRequestService: WarehouseRequestService,
    public WarehouseRequestDetailService: WarehouseRequestDetailService,
    public WarehouseInputService: WarehouseInputService,
    public WarehouseOutputService: WarehouseOutputService,

    public MaterialService: MaterialService,
    public CompanyService: CompanyService,
  ) {
    this.ProductionOrderProductionPlanSemiService.BaseParameter.Active001 = false;
    this.ProductionOrderProductionPlanService.BaseParameter.Active = true;
    this.ProductionOrderCuttingOrderService.BaseParameter.Active = true;
    this.ProductionOrderDetailService.BaseParameter.Active = true;
    this.ProductionOrderDetailService.BaseParameter.IsShow = true;
    this.ProductionOrderProductionPlanService.BaseParameter.IsShow = true;

    this.ProductionOrderProductionPlanSemiService.BaseParameter.Active = true;
    this.ProductionOrderProductionPlanSemiService.BaseParameter.IsComplete = false;
    this.ProductionOrderProductionPlanSemiService.BaseParameter.IsShow = false;
    this.URLTemplate = this.ProductionOrderService.APIRootURL + 'Download/ProductionOrder2026.xlsx';
    this.URLTemplateProductionOrderProductionPlan = this.ProductionOrderProductionPlanService.APIRootURL + 'Download/ProductionOrderProductionPlan2026.xlsx';
    this.URLTemplateProductionOrderProductionPlanMaterial = this.ProductionOrderProductionPlanMaterialService.APIRootURL + 'Download/ProductionOrderProductionPlanMaterial.xlsx';

    this.ProductionOrderService.BaseParameter.BaseModel = {
      ID: environment.InitializationNumber,
      Date: null,
      Code: environment.InitializationString,
    };

    this.ProductionOrderDetailService.List = [];
    this.ProductionOrderDetailService.DataSource = new MatTableDataSource(this.ProductionOrderDetailService.List);
    this.ProductionOrderDetailService.DataSource.sort = this.ProductionOrderDetailSort;
    this.ProductionOrderDetailService.DataSource.paginator = this.ProductionOrderDetailPaginator;

    this.ProductionOrderProductionPlanService.List = [];
    this.ProductionOrderProductionPlanService.DataSource = new MatTableDataSource(this.ProductionOrderProductionPlanService.List);
    this.ProductionOrderProductionPlanService.DataSource.sort = this.ProductionOrderProductionPlanSort;
    this.ProductionOrderProductionPlanService.DataSource.paginator = this.ProductionOrderProductionPlanPaginator;

    this.ProductionOrderProductionPlanService.List01 = [];
    this.ProductionOrderProductionPlanService.DataSource01 = new MatTableDataSource(this.ProductionOrderProductionPlanService.List01);
    this.ProductionOrderProductionPlanService.DataSource01.sort = this.ProductionOrderProductionPlanSort01;
    this.ProductionOrderProductionPlanService.DataSource01.paginator = this.ProductionOrderProductionPlanPaginator01;

    this.ProductionOrderProductionPlanSemiService.ListFilter = [];
    this.ProductionOrderProductionPlanSemiService.DataSource = new MatTableDataSource(this.ProductionOrderProductionPlanSemiService.ListFilter);
    this.ProductionOrderProductionPlanSemiService.DataSource.sort = this.ProductionOrderProductionPlanSemiSort;
    this.ProductionOrderProductionPlanSemiService.DataSource.paginator = this.ProductionOrderProductionPlanSemiPaginator;

    this.ProductionOrderCuttingOrderService.ListFilter = [];
    this.ProductionOrderCuttingOrderService.DataSource = new MatTableDataSource(this.ProductionOrderCuttingOrderService.ListFilter);
    this.ProductionOrderCuttingOrderService.DataSource.sort = this.ProductionOrderCuttingOrderSort;
    this.ProductionOrderCuttingOrderService.DataSource.paginator = this.ProductionOrderCuttingOrderPaginator;

    this.ProductionOrderSPSTOrderService.ListFilter = [];
    this.ProductionOrderSPSTOrderService.DataSource = new MatTableDataSource(this.ProductionOrderSPSTOrderService.ListFilter);
    this.ProductionOrderSPSTOrderService.DataSource.sort = this.ProductionOrderSPSTOrderSort;
    this.ProductionOrderSPSTOrderService.DataSource.paginator = this.ProductionOrderSPSTOrderPaginator;

    this.CompanySearch();

    this.ActiveRouter.queryParamMap.subscribe((params) => {
      if (params.get('tab') === 'Production') {
        setTimeout(() => this.SelectProductionTab());
      }
    });

    this.Router.events.forEach((event) => {
      if (event instanceof NavigationEnd) {
        this.ProductionOrderService.BaseParameter.ID = Number(this.ActiveRouter.snapshot.params.ID);
        this.ProductionOrderSearch();
      }
    });
  }

  ngOnInit(): void {}
  ngAfterViewInit() {
    if (this.ActiveRouter.snapshot.queryParamMap.get('tab') === 'Production') {
      setTimeout(() => this.SelectProductionTab());
    }
  }

  SelectProductionTab(): void {
    const productionTab = document.getElementById('ATag004');
    if (productionTab && !productionTab.classList.contains('active')) {
      productionTab.click();
    }
  }

  OnTabNavigationClick(event: MouseEvent): void {
    const target = event.target as HTMLElement;
    const tab = target.closest('a[id^="ATag"]') as HTMLAnchorElement | null;
    if (!tab) {
      return;
    }

    const queryParams = tab.id === 'ATag004' ? { tab: 'Production' } : { tab: null };
    this.Router.navigate([], {
      relativeTo: this.ActiveRouter,
      queryParams,
      queryParamsHandling: 'merge',
    });
  }
  ProductionOrderProductionPlanChange(event, files: FileList) {
    if (files) {
      this.ProductionOrderProductionPlanService.FileToUpload = files;
      this.ProductionOrderProductionPlanService.BaseParameter.Event = event;
    }
  }
  ProductionOrderProductionPlanMaterialChange(event, files: FileList) {
    if (files) {
      this.ProductionOrderProductionPlanMaterialService.FileToUpload = files;
      this.ProductionOrderProductionPlanMaterialService.BaseParameter.Event = event;
    }
  }
  ProductionOrderMaterialChange(event, files: FileList) {
    if (files) {
      this.ProductionOrderMaterialService.FileToUpload = files;
      this.ProductionOrderMaterialService.BaseParameter.Event = event;
    }
  }
  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.ProductionOrderService);
  }
  Date(value) {
    this.ProductionOrderService.BaseParameter.BaseModel.Date = new Date(value);
  }
  DateEnd(value) {
    this.ProductionOrderService.BaseParameter.BaseModel.DateEnd = new Date(value);
  }
  ProductionOrderCuttingOrderDate(value) {
    this.ProductionOrderCuttingOrderService.BaseParameter.Date = new Date(value);
  }
  ProductionOrderSPSTOrderDate(value) {
    this.ProductionOrderSPSTOrderService.BaseParameter.Date = new Date(value);
  }
  ProductionOrderChange(event, files: FileList) {
    if (files) {
      this.ProductionOrderService.FileToUpload = files;
      this.ProductionOrderService.BaseParameter.Event = event;
    }
  }
  MaterialModalOpen(element: Material) {
    this.MaterialService.BaseParameter.BaseModel = element;
    const dialogConfig = new MatDialogConfig();
    dialogConfig.disableClose = true;
    dialogConfig.autoFocus = true;
    dialogConfig.width = environment.DialogConfigWidth;
    const dialog = this.Dialog.open(MaterialModalComponent, dialogConfig);
    dialog.afterClosed().subscribe(() => {});
  }
  MaterialModal(ID: number) {
    this.ProductionOrderService.IsShowLoading = true;
    this.MaterialService.BaseParameter.ID = ID;
    this.MaterialService.GetByIDAsync().subscribe(
      (res) => {
        this.MaterialService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.MaterialModalOpen(this.MaterialService.BaseParameter.BaseModel);
      },
      (err) => {},
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderProductionPlanBackupSearch() {
    this.ProductionOrderProductionPlanBackupService.BaseParameter.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
    const dialogConfig = new MatDialogConfig();
    dialogConfig.disableClose = true;
    dialogConfig.autoFocus = true;
    dialogConfig.width = environment.DialogConfigWidth;
    const dialog = this.Dialog.open(ProductionOrderProductionPlanBackupModalComponent, dialogConfig);
    dialog.afterClosed().subscribe(() => {});
  }
  ProductionOrderProductionPlanBackupCuttingSearch() {
    this.ProductionOrderProductionPlanBackupService.BaseParameter.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
    const dialogConfig = new MatDialogConfig();
    dialogConfig.disableClose = true;
    dialogConfig.autoFocus = true;
    dialogConfig.width = environment.DialogConfigWidth;
    const dialog = this.Dialog.open(ProductionOrderProductionPlanBackupComponent, dialogConfig);
    dialog.afterClosed().subscribe(() => {});
  }
  GetProductionPlanDateQuantityGAP(ProductionPlan: any) {
    const ListDateQuantityGAP = [];
    for (let Index = 1; Index <= 105; Index++) {
      const IndexName = Index < 10 ? '0' + Index : Index.toString();
      const DateValue = ProductionPlan['Date' + IndexName];
      const QuantityGAP = ProductionPlan['QuantityGAP' + IndexName];
      if (DateValue && QuantityGAP > 0) {
        ListDateQuantityGAP.push({ Date: DateValue, QuantityGAP: QuantityGAP });
      }
    }
    return ListDateQuantityGAP;
  }

  ProductionOrderSPSTModalOpen() {
    const SelectedProductionPlans = (this.ProductionOrderProductionPlanService.ListParent || [])
      .filter((item: any) => item.ID > 0 && item.IsChecked && item.Active === true)
      .map((item: any) => ({
        ID: item.ID,
        FinishGoods: item.MaterialCode,
        ECN: item.BOMECN,
        DateQuantityGAP: this.GetProductionPlanDateQuantityGAP(item),
      }));
    if (SelectedProductionPlans.length === 0) {
      this.NotificationService.warn('Vui lòng chọn ít nhất một Production Plan.');
      return;
    }
    const dialogConfig = new MatDialogConfig();
    dialogConfig.disableClose = true;
    dialogConfig.autoFocus = true;
    dialogConfig.width = environment.DialogConfigWidth;
    dialogConfig.data = {
      SelectedProductionPlans: SelectedProductionPlans,
    };
    const dialogRef = this.Dialog.open(ProductionOrderInfoSPSTComponent, dialogConfig);
    dialogRef.afterClosed().subscribe(() => {});
  }

  ProductionOrderCuttingOrderModalOpen() {
    const dialogConfig = new MatDialogConfig();
    dialogConfig.disableClose = true;
    dialogConfig.autoFocus = true;
    dialogConfig.width = environment.DialogConfigWidth;
    dialogConfig.data = {
      SelectedProductionPlans: (this.ProductionOrderProductionPlanService.ListParent || [])
        .filter((item: any) => item.ID > 0 && item.IsChecked && item.Active === true)
        .map((item: any) => ({
          ID: item.ID,
          FinishGoods: item.MaterialCode,
          ECN: item.BOMECN,
          DateQuantityGAP: this.GetProductionPlanDateQuantityGAP(item),
        })),
    };
    const dialogRef = this.Dialog.open(ProductionOrderInfoLeadNoComponent, dialogConfig);
    dialogRef.afterClosed().subscribe((IsFileSaved) => {
      if (IsFileSaved) {
        this.ProductionOrderFileSearch();
      }
    });
  }
  ProductionOrderSearch() {
    //this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderService.GetByIDAsync().subscribe(
      (res) => {
        this.ProductionOrderService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;

        this.ProductionOrderService.FileToUpload = null;
        this.ProductionOrderProductionPlanService.FileToUpload = null;
        this.ProductionPlanUploadError = '';
        this.ProductionOrderProductionPlanMaterialService.FileToUpload = null;
        this.ProductionOrderMaterialService.FileToUpload = null;

        this.ProductionOrderService.BaseParameter.SearchString = environment.InitializationString;
        this.ProductionOrderFileService.BaseParameter.SearchString = environment.InitializationString;
        this.ProductionOrderDetailService.BaseParameter.SearchString = environment.InitializationString;
        this.ProductionOrderProductionPlanService.BaseParameter.SearchString = environment.InitializationString;
        this.ProductionOrderBOMService.BaseParameter.SearchString = environment.InitializationString;
        this.ProductionOrderBOMDetailService.BaseParameter.SearchString = environment.InitializationString;
        this.ProductionOrderProductionPlanMaterialService.BaseParameter.SearchString = environment.InitializationString;
        this.ProductionOrderMaterialService.BaseParameter.SearchString = environment.InitializationString;
        this.ProductionOrderOutputScheduleService.BaseParameter.SearchString = environment.InitializationString;

        this.ProductionOrderFileSearch();
        this.ProductionOrderDetailSearch();
        this.ProductionOrderProductionPlanSearch();
        this.ProductionOrderProductionPlanSemiSearch();
        this.ProductionOrderBOMSearch();
        this.ProductionOrderBOMDetailSearch();
        //this.ProductionOrderProductionPlanMaterialSearch();
        //this.ProductionOrderMaterialSearch();
        this.ProductionOrderOutputScheduleSearch();
        this.ProductionOrderCuttingOrderSearch();
        this.ProductionOrderSPSTOrderSearch();
        this.WarehouseRequestSearch();
        this.WarehouseInputSearch();
        this.WarehouseOutputSearch();
      },
      (err) => {},
      () => {},
    );
  }
  Add(ID: number) {
    this.Router.navigateByUrl('ProductionOrderInfo/' + ID);
    this.ProductionOrderService.FileToUpload = null;
    this.ProductionOrderService.BaseParameter.ID = ID;
    this.ProductionOrderSearch();
  }
  Save() {
    this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderService.BaseParameter.ID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
    this.ProductionOrderService.SaveAndUploadFilesAsync().subscribe(
      (res) => {
        this.ProductionOrderService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.ProductionOrderService.FileToUpload = null;
        this.ProductionOrderService.BaseParameter.Event = null;
        this.Add(this.ProductionOrderService.BaseParameter.BaseModel.ID);
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderFileSearch() {
    if (this.ProductionOrderService.BaseParameter.BaseModel.ID > 0) {
      if (this.ProductionOrderFileService.BaseParameter.SearchString && this.ProductionOrderFileService.BaseParameter.SearchString.length > 0) {
        this.ProductionOrderFileService.BaseParameter.SearchString = this.ProductionOrderFileService.BaseParameter.SearchString.trim();
        if (this.ProductionOrderFileService.DataSource) {
          this.ProductionOrderFileService.DataSource.filter = this.ProductionOrderFileService.BaseParameter.SearchString.toLowerCase();
        }
      } else {
        this.ProductionOrderFileService.List = [];
        this.ProductionOrderFileService.BaseParameter.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
        this.ProductionOrderService.IsShowLoading = true;
        this.ProductionOrderFileService.GetByParentIDAndEmptyToListAsync().subscribe(
          (res) => {
            this.ProductionOrderFileService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder < b.SortOrder ? 1 : -1));
            this.ProductionOrderFileService.DataSource = new MatTableDataSource(this.ProductionOrderFileService.List);
            this.ProductionOrderFileService.DataSource.sort = this.ProductionOrderFileSort;
            this.ProductionOrderFileService.DataSource.paginator = this.ProductionOrderFilePaginator;
          },
          (err) => {},
          () => {
            this.ProductionOrderService.IsShowLoading = false;
          },
        );
      }
    } else {
      this.ProductionOrderFileService.List = [];
      this.ProductionOrderFileService.DataSource = new MatTableDataSource(this.ProductionOrderFileService.List);
      this.ProductionOrderFileService.DataSource.sort = this.ProductionOrderFileSort;
      this.ProductionOrderFileService.DataSource.paginator = this.ProductionOrderFilePaginator;
    }
  }
  ProductionOrderFileDelete(element: ProductionOrderFile) {
    this.ProductionOrderFileService.BaseParameter.ID = element.ID;
    if (confirm(environment.DeleteConfirm)) {
      this.ProductionOrderService.IsShowLoading = true;
      this.ProductionOrderFileService.RemoveAsync().subscribe(
        (res) => {
          this.ProductionOrderFileSearch();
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
  ProductionOrderFileSave(element: ProductionOrderFile) {
    this.ProductionOrderService.IsShowLoading = true;
    element.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
    this.ProductionOrderFileService.BaseParameter.BaseModel = element;
    this.ProductionOrderFileService.SaveAndUploadFilesAsync().subscribe(
      (res) => {
        this.ProductionOrderFileSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderDetailCleanChange() {
    this.ProductionOrderDetailService.ListParent = this.ProductionOrderDetailService.List;
    this.ProductionOrderDetailService.DisplayColumns008 = [
      'Save',
      'Active',
      'No',
      'ID',
      'CategoryFamilyName',
      'CategoryUnitName',
      'QuantitySNP',
      'BOMECN',
      'BOMECNVersion',
      'Priority',
      'Quantity00',
      'QuantityActual00',
      'QuantityGAP00',
      'Date01',
      'QuantityActual01',
      'QuantityGAP01',
      'Date02',
      'QuantityActual02',
      'QuantityGAP02',
      'Date03',
      'QuantityActual03',
      'QuantityGAP03',
      'Date04',
      'QuantityActual04',
      'QuantityGAP04',
      'Date05',
      'QuantityActual05',
      'QuantityGAP05',
      'Date06',
      'QuantityActual06',
      'QuantityGAP06',
      'Date07',
      'QuantityActual07',
      'QuantityGAP07',
      'Date08',
      'QuantityActual08',
      'QuantityGAP08',
      'Date09',
      'QuantityActual09',
      'QuantityGAP09',
      'Date10',
      'QuantityActual10',
      'QuantityGAP10',
      'Date11',
      'QuantityActual11',
      'QuantityGAP11',
      'Date12',
      'QuantityActual12',
      'QuantityGAP12',
      'Date13',
      'QuantityActual13',
      'QuantityGAP13',
      'Date14',
      'QuantityActual14',
      'QuantityGAP14',
      'Date15',
      'QuantityActual15',
      'QuantityGAP15',
    ];
    if (this.ProductionOrderDetailService.BaseParameter.IsShow == true) {
      if (this.ProductionOrderDetailService.List != null && this.ProductionOrderDetailService.List.length > 0) {
        this.ProductionOrderDetailService.ListParent = [];
        for (let i = 0; i < this.ProductionOrderDetailService.List.length; i++) {
          if (this.ProductionOrderDetailService.List[i].Quantity00 > 0) {
            this.ProductionOrderDetailService.ListParent.push(this.ProductionOrderDetailService.List[i]);
          }
        }
        this.ProductionOrderDetailService.FormData = this.ProductionOrderDetailService.List[0];
        this.ProductionOrderDetailService.DisplayColumns008 = [
          'Save',
          'Active',
          'No',
          'ID',
          'CategoryFamilyName',
          'CategoryUnitName',
          'QuantitySNP',
          'BOMECN',
          'BOMECNVersion',
          'Priority',
          'Quantity00',
          'QuantityActual00',
          'QuantityGAP00',
        ];
        for (let i = 1; i <= 15; i++) {
          let indexString = i.toString().padStart(2, '0');
          let Quantity = `Quantity${indexString}`;
          let DateName = `Date${indexString}`;
          if ((this.ProductionOrderDetailService.FormData as any)[Quantity] > 0) {
            this.ProductionOrderDetailService.DisplayColumns008.push(DateName);
          }
        }
      }
    }
    this.ProductionOrderDetailDataSource();
  }
  ProductionOrderDetailSearch() {
    if (this.ProductionOrderService.BaseParameter.BaseModel.ID > 0) {
      this.ProductionOrderDetailService.List = [];
      this.ProductionOrderDetailService.BaseParameter.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
      this.ProductionOrderService.IsShowLoading = true;
      this.ProductionOrderDetailService.GetByParentIDAndSearchStringToListAsync().subscribe(
        (res) => {
          this.ProductionOrderDetailService.List = (res as BaseResult).List;
          this.ProductionOrderDetailService.ListFilter = this.ProductionOrderDetailService.List.filter((o) => o.ID > 0);
          this.ProductionOrderDetailService.ListFilter = this.ProductionOrderDetailService.ListFilter.sort((a, b) => (a.ID > b.ID ? 1 : -1));

          this.ProductionOrderDetailService.ListParent = this.ProductionOrderDetailService.List;

          this.ProductionOrderDetailService.Filter001 = this.DownloadService.GetListFilter(this.ProductionOrderDetailService.ListFilter, 'BOMECN');
          this.ProductionOrderDetailService.Filter002 = this.DownloadService.GetListFilter(this.ProductionOrderDetailService.ListFilter, 'MaterialCode');

          this.ProductionOrderDetailCleanChange();
        },
        (err) => {},
        () => {
          this.ProductionOrderService.IsShowLoading = false;
        },
      );
    } else {
      this.ProductionOrderDetailService.List = [];
      this.ProductionOrderDetailService.ListParent = this.ProductionOrderDetailService.List;
      this.ProductionOrderDetailDataSource();
    }
  }
  ProductionOrderDetailDataSource() {
    let ProductionOrderDetail = this.ProductionOrderDetailService.ListParent.find((o) => o.ID == 0);
    if (ProductionOrderDetail == null) {
      this.ProductionOrderDetailService.ListParent.push(this.ProductionOrderDetailService.List.find((o) => o.ID == 0));
    }
    let List = this.ProductionOrderDetailService.ListParent.filter((o) => o.ID > 0 && o.Active == true);
    if (List != null && List.length > 0) {
      this.ProductionOrderDetailService.BaseParameter.BaseModel = List[0];
    }
    this.ProductionOrderDetailService.ListParent = this.ProductionOrderDetailService.ListParent.sort((a, b) => (a.Priority > b.Priority ? 1 : -1));
    this.ProductionOrderDetailService.DataSource = new MatTableDataSource(this.ProductionOrderDetailService.ListParent);
    this.ProductionOrderDetailService.DataSource.sort = this.ProductionOrderDetailSort;
    this.ProductionOrderDetailService.DataSource.paginator = this.ProductionOrderDetailPaginator;
  }
  ProductionOrderDetailFilter001Change() {
    this.ProductionOrderDetailService.ListParent = this.ProductionOrderDetailService.List;
    let List = this.ProductionOrderDetailService.Filter001.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.ProductionOrderDetailService.ListParent = this.ProductionOrderDetailService.List.filter((o) => o.BOMECN && List.includes(o.BOMECN.toString()));
    }
    this.ProductionOrderDetailDataSource();
  }
  ProductionOrderDetail001Search() {
    this.ProductionOrderDetailService.ListParent = this.ProductionOrderDetailService.List;
    if (this.ProductionOrderDetailService.BaseParameter.SearchStringFilter && this.ProductionOrderDetailService.BaseParameter.SearchStringFilter.length > 0) {
      this.ProductionOrderDetailService.ListParent = this.ProductionOrderDetailService.List.filter(
        (o) => o.BOMECN && o.BOMECN.toString().toLowerCase().includes(this.ProductionOrderDetailService.BaseParameter.SearchStringFilter.toLowerCase()),
      );
    }
    this.ProductionOrderDetailDataSource();
  }
  ProductionOrderDetailFilter002Change() {
    this.ProductionOrderDetailService.ListParent = this.ProductionOrderDetailService.List;
    let List = this.ProductionOrderDetailService.Filter002.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.ProductionOrderDetailService.ListParent = this.ProductionOrderDetailService.List.filter((o) => o.MaterialCode && List.includes(o.MaterialCode.toString()));
    }
    this.ProductionOrderDetailDataSource();
  }
  ProductionOrderDetail002Search() {
    this.ProductionOrderDetailService.ListParent = this.ProductionOrderDetailService.List;
    if (this.ProductionOrderDetailService.BaseParameter.SearchStringFilter && this.ProductionOrderDetailService.BaseParameter.SearchStringFilter.length > 0) {
      this.ProductionOrderDetailService.ListParent = this.ProductionOrderDetailService.List.filter(
        (o) => o.MaterialCode && o.MaterialCode.toString().toLowerCase().includes(this.ProductionOrderDetailService.BaseParameter.SearchStringFilter.toLowerCase()),
      );
    }
    this.ProductionOrderDetailDataSource();
  }
  ProductionOrderDetailSave(element: ProductionOrderDetail) {
    this.ProductionOrderService.IsShowLoading = true;
    element.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
    this.ProductionOrderDetailService.BaseParameter.BaseModel = element;
    this.ProductionOrderDetailService.Update20261222Async().subscribe(
      (res) => {
        this.ProductionOrderDetailSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }

  ProductionOrderProductionPlanSync() {
    this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderProductionPlanService.SyncQuantityToQuantityCutAsync().subscribe(
      (res) => {
        this.ProductionOrderProductionPlanSearch();
        this.ProductionOrderProductionPlanSemiSearch();
      },
      (err) => {},
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderProductionPlanSyncQuantityActualByID(ID: number) {
    this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderProductionPlanService.BaseParameter.ID = ID;
    this.ProductionOrderProductionPlanService.SyncQuantityActualByIDAsync().subscribe(
      (res) => {},
      (err) => {},
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderProductionPlanCleanChange() {
    this.ProductionOrderProductionPlanService.ListParent = this.ProductionOrderProductionPlanService.List;
    this.ProductionOrderProductionPlanService.DisplayColumns013 = [
      'Save',
      'Active',
      'No',
      'ID',
      'BOMECN',
      'BOMECNVersion',
      'CategoryDepartmentName',
      'Priority',
      'Quantity00',
      'QuantityActual00',
      'QuantityGAP00',
      ...Array.from({ length: 105 }, (_, i) => {
        const indexString = (i + 1).toString().padStart(2, '0');
        return [`Date${indexString}`, `QuantityActual${indexString}`, `QuantityGAP${indexString}`];
      }).reduce((acc, cur) => acc.concat(cur), []),
    ];
    this.ProductionOrderProductionPlanService.DisplayColumns015 = [
      'Save',
      'Active',
      'No',
      'ID',
      'BOMECN',
      'BOMECNVersion',
      'CategoryDepartmentName',
      'Priority',
      'QuantityCut00',
      ...Array.from({ length: 105 }, (_, i) => {
        const indexString = (i + 1).toString().padStart(2, '0');
        return [`Date${indexString}`, `QuantityActual${indexString}`, `QuantityGAP${indexString}`];
      }).reduce((acc, cur) => acc.concat(cur), []),
    ];
    if (this.ProductionOrderProductionPlanService.BaseParameter.IsShow == true) {
      if (this.ProductionOrderProductionPlanService.List != null && this.ProductionOrderProductionPlanService.List.length > 0) {
        this.ProductionOrderProductionPlanService.ListParent = [];
        for (let i = 0; i < this.ProductionOrderProductionPlanService.List.length; i++) {
          if (this.ProductionOrderProductionPlanService.List[i].Quantity00 > 0) {
            this.ProductionOrderProductionPlanService.ListParent.push(this.ProductionOrderProductionPlanService.List[i]);
          }
        }
        this.ProductionOrderProductionPlanService.FormData = this.ProductionOrderProductionPlanService.List[0];
        this.ProductionOrderProductionPlanService.DisplayColumns013 = ['Save', 'Active', 'No', 'ID', 'BOMECN', 'BOMECNVersion', 'CategoryDepartmentName', 'Priority', 'Quantity00', 'QuantityActual00', 'QuantityGAP00'];
        this.ProductionOrderProductionPlanService.DisplayColumns015 = ['Save', 'Active', 'No', 'ID', 'BOMECN', 'BOMECNVersion', 'CategoryDepartmentName', 'Priority', 'QuantityCut00'];
        for (let i = 1; i <= 105; i++) {
          let indexString = i.toString().padStart(2, '0');
          let Quantity = `Quantity${indexString}`;
          let QuantityCut = `QuantityCut${indexString}`;
          let DateName = `Date${indexString}`;
          let QuantityActual = `QuantityActual${indexString}`;
          let QuantityGAP = `QuantityGAP${indexString}`;
          if ((this.ProductionOrderProductionPlanService.FormData as any)[Quantity] > 0) {
            this.ProductionOrderProductionPlanService.DisplayColumns013.push(DateName);
            this.ProductionOrderProductionPlanService.DisplayColumns013.push(QuantityActual);
            this.ProductionOrderProductionPlanService.DisplayColumns013.push(QuantityGAP);
          }
          if ((this.ProductionOrderProductionPlanService.FormData as any)[QuantityCut] > 0) {
            this.ProductionOrderProductionPlanService.DisplayColumns015.push(DateName);
            this.ProductionOrderProductionPlanService.DisplayColumns015.push(QuantityActual);
            this.ProductionOrderProductionPlanService.DisplayColumns015.push(QuantityGAP);
          }
        }
      }
    }
    this.ProductionOrderProductionPlanService.DisplayColumns013.push('UpdateDate');
    this.ProductionOrderProductionPlanService.DisplayColumns013.push('UpdateUserName');
    this.ProductionOrderProductionPlanService.DisplayColumns015.push('UpdateDate');
    this.ProductionOrderProductionPlanService.DisplayColumns015.push('UpdateUserName');
    this.ProductionOrderProductionPlanDataSource();

    this.ProductionOrderProductionPlanService.DataSource01 = new MatTableDataSource(this.ProductionOrderProductionPlanService.ListParent);
    this.ProductionOrderProductionPlanService.DataSource01.sort = this.ProductionOrderProductionPlanSort01;
    this.ProductionOrderProductionPlanService.DataSource01.paginator = this.ProductionOrderProductionPlanPaginator01;
  }
  ProductionOrderProductionPlanSemiCleanChange() {
    this.ProductionOrderProductionPlanSemiService.ListFilter = this.ProductionOrderProductionPlanSemiService.List;
    if (this.ProductionOrderProductionPlanSemiService.BaseParameter.IsShow == true) {
      if (this.ProductionOrderProductionPlanSemiService.List != null && this.ProductionOrderProductionPlanSemiService.List.length > 0) {
        this.ProductionOrderProductionPlanSemiService.ListFilter = [];
        for (let i = 0; i < this.ProductionOrderProductionPlanSemiService.List.length; i++) {
          if (this.ProductionOrderProductionPlanSemiService.List[i].Quantity00 > 0) {
            this.ProductionOrderProductionPlanSemiService.ListFilter.push(this.ProductionOrderProductionPlanSemiService.List[i]);
          }
        }
        this.ProductionOrderProductionPlanSemiService.FormData = this.ProductionOrderProductionPlanSemiService.List[0];
        this.ProductionOrderProductionPlanSemiService.DisplayColumns003 = ['Save', 'Active', 'No', 'ID', 'Priority', 'IsLeadNo', 'IsSPST', 'Quantity00', 'QuantityActual00', 'QuantityGAP00'];
        for (let i = 1; i <= 105; i++) {
          let indexStr = i.toString().padStart(2, '0');
          let qtyField = `Quantity${indexStr}`;
          let dateField = `Date${indexStr}`;
          if ((this.ProductionOrderProductionPlanSemiService.FormData as any)[qtyField] > 0) {
            this.ProductionOrderProductionPlanSemiService.DisplayColumns003.push(dateField);
            this.ProductionOrderProductionPlanSemiService.DisplayColumns003.push('QuantityActual' + indexStr);
            this.ProductionOrderProductionPlanSemiService.DisplayColumns003.push('QuantityGAP' + indexStr);
          }
        }
      }
    }
    this.ProductionOrderProductionPlanSemiService.DataSource = new MatTableDataSource(this.ProductionOrderProductionPlanSemiService.ListFilter);
    this.ProductionOrderProductionPlanSemiService.DataSource.sort = this.ProductionOrderProductionPlanSemiSort;
    this.ProductionOrderProductionPlanSemiService.DataSource.paginator = this.ProductionOrderProductionPlanSemiPaginator;
  }
  ProductionOrderProductionPlanDataSource() {
    let ProductionOrderProductionPlan = this.ProductionOrderProductionPlanService.ListParent.find((o) => o.ID == 0);
    if (ProductionOrderProductionPlan == null) {
      this.ProductionOrderProductionPlanService.ListParent.push(this.ProductionOrderProductionPlanService.List.find((o) => o.ID == 0));
    }
    let List = this.ProductionOrderProductionPlanService.ListParent.filter((o) => o.ID > 0 && o.Active == true);
    if (List != null && List.length > 0) {
      this.ProductionOrderProductionPlanService.BaseParameter.BaseModel = List[0];
    }
    if (!this.ProductionOrderProductionPlanSortDirection) {
      this.ProductionOrderProductionPlanService.ListParent = this.ProductionOrderProductionPlanService.ListParent.sort((a, b) => (a.Priority > b.Priority ? 1 : -1));
    }
    this.ProductionOrderProductionPlanService.DataSource = new MatTableDataSource(this.ProductionOrderProductionPlanService.ListParent);
    this.ProductionOrderProductionPlanService.DataSource.paginator = this.ProductionOrderProductionPlanPaginator;
  }
  ProductionOrderProductionPlanFilter001Change() {
    this.ProductionOrderProductionPlanService.ListParent = this.ProductionOrderProductionPlanService.List;
    let List = this.ProductionOrderProductionPlanService.Filter001.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.ProductionOrderProductionPlanService.ListParent = this.ProductionOrderProductionPlanService.List.filter((o) => o.BOMECN && List.includes(o.BOMECN.toString()));
    }
    this.ProductionOrderProductionPlanDataSource();
  }
  ProductionOrderProductionPlan001Search() {
    this.ProductionOrderProductionPlanService.ListParent = this.ProductionOrderProductionPlanService.List;
    if (this.ProductionOrderProductionPlanService.BaseParameter.SearchStringFilter && this.ProductionOrderProductionPlanService.BaseParameter.SearchStringFilter.length > 0) {
      this.ProductionOrderProductionPlanService.ListParent = this.ProductionOrderProductionPlanService.List.filter(
        (o) => o.BOMECN && o.BOMECN.toString().toLowerCase().includes(this.ProductionOrderProductionPlanService.BaseParameter.SearchStringFilter.toLowerCase()),
      );
    }
    this.ProductionOrderProductionPlanDataSource();
  }
  ProductionOrderProductionPlanFilter002Change() {
    this.ProductionOrderProductionPlanService.ListParent = this.ProductionOrderProductionPlanService.List;
    let List = this.ProductionOrderProductionPlanService.Filter002.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.ProductionOrderProductionPlanService.ListParent = this.ProductionOrderProductionPlanService.List.filter((o) => o.MaterialCode && List.includes(o.MaterialCode.toString()));
    }
    this.ProductionOrderProductionPlanDataSource();
  }
  ProductionOrderProductionPlan002Search() {
    this.ProductionOrderProductionPlanService.ListParent = this.ProductionOrderProductionPlanService.List;
    if (this.ProductionOrderProductionPlanService.BaseParameter.SearchStringFilter && this.ProductionOrderProductionPlanService.BaseParameter.SearchStringFilter.length > 0) {
      this.ProductionOrderProductionPlanService.ListParent = this.ProductionOrderProductionPlanService.List.filter(
        (o) => o.MaterialCode && o.MaterialCode.toString().toLowerCase().includes(this.ProductionOrderProductionPlanService.BaseParameter.SearchStringFilter.toLowerCase()),
      );
    }
    this.ProductionOrderProductionPlanDataSource();
  }
  ProductionOrderProductionPlanSortField: string | null = null;
  ProductionOrderProductionPlanSortDirection: string | null = null;

  OnProductionOrderProductionPlanSortRequested(sort: { active: string; direction: string }) {
    const IsSupportedSortField = sort.active.startsWith('Date') || sort.active.startsWith('QuantityActual') || sort.active.startsWith('QuantityGAP');
    if (!IsSupportedSortField && sort.direction) {
      return;
    }
    this.ProductionOrderProductionPlanSortField = IsSupportedSortField && sort.direction ? sort.active : null;
    this.ProductionOrderProductionPlanSortDirection = IsSupportedSortField && sort.direction ? sort.direction : null;
    this.ProductionOrderProductionPlanService.BaseParameter.SortField = this.ProductionOrderProductionPlanSortField;
    this.ProductionOrderProductionPlanService.BaseParameter.SortDirection = this.ProductionOrderProductionPlanSortDirection;
    this.ProductionOrderProductionPlanSearch();
  }

  ProductionOrderProductionPlanSearch() {
    if (this.ProductionOrderService.BaseParameter.BaseModel.ID > 0) {
      this.ProductionOrderProductionPlanService.List = [];
      this.ProductionOrderProductionPlanService.BaseParameter.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
      this.ProductionOrderService.IsShowLoading = true;
      this.ProductionOrderProductionPlanService.GetByParentIDAndSearchStringToListAsync20261207().subscribe(
        (res) => {
          this.ProductionOrderProductionPlanService.List = (res as BaseResult).List || [];
          this.ProductionOrderProductionPlanService.ListYear = this.ProductionOrderProductionPlanService.List.filter((o) => o.ID > 0 && o.Active == true);
          this.ProductionOrderProductionPlanService.ListFilter = this.ProductionOrderProductionPlanService.List.filter((o) => o.ID > 0);
          if (!this.ProductionOrderProductionPlanSortField || !this.ProductionOrderProductionPlanSortDirection) {
            this.ProductionOrderProductionPlanService.ListFilter = this.ProductionOrderProductionPlanService.ListFilter.sort((a, b) => (a.ID > b.ID ? 1 : -1));
          }

          this.ProductionOrderProductionPlanService.ListParent = this.ProductionOrderProductionPlanService.List;

          this.ProductionOrderProductionPlanService.Filter001 = this.DownloadService.GetListFilter(this.ProductionOrderProductionPlanService.ListFilter, 'BOMECN');
          this.ProductionOrderProductionPlanService.Filter002 = this.DownloadService.GetListFilter(this.ProductionOrderProductionPlanService.ListFilter, 'MaterialCode');

          this.ProductionOrderProductionPlanService.DataSource01 = new MatTableDataSource(this.ProductionOrderProductionPlanService.List);
          this.ProductionOrderProductionPlanService.DataSource01.sort = this.ProductionOrderProductionPlanSort;
          this.ProductionOrderProductionPlanService.DataSource01.paginator = this.ProductionOrderProductionPlanPaginator;

          this.ProductionOrderProductionPlanCleanChange();
        },
        (err) => {},
        () => {
          this.ProductionOrderService.IsShowLoading = false;
        },
      );
    } else {
      this.ProductionOrderProductionPlanService.List = [];
      this.ProductionOrderProductionPlanService.DataSource = new MatTableDataSource(this.ProductionOrderProductionPlanService.List);
      this.ProductionOrderProductionPlanService.DataSource.sort = this.ProductionOrderProductionPlanSort;
      this.ProductionOrderProductionPlanService.DataSource.paginator = this.ProductionOrderProductionPlanPaginator;

      this.ProductionOrderProductionPlanService.DataSource01 = new MatTableDataSource(this.ProductionOrderProductionPlanService.List);
      this.ProductionOrderProductionPlanService.DataSource01.sort = this.ProductionOrderProductionPlanSort01;
      this.ProductionOrderProductionPlanService.DataSource01.paginator = this.ProductionOrderProductionPlanPaginator01;
    }
  }

  ProductionOrderProductionPlanSave(element: ProductionOrderProductionPlan) {
    this.ProductionOrderService.IsShowLoading = true;
    element.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
    this.ProductionOrderProductionPlanService.BaseParameter.BaseModel = element;
    this.ProductionOrderProductionPlanService.SaveAsync().subscribe(
      (res) => {
        this.ProductionOrderProductionPlanSearch();
        this.ProductionOrderProductionPlanSemiSearch();
        this.ProductionOrderProductionPlanMaterialSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionPlanUploadError = '';

  ProductionOrderProductionPlanSaveAndUploadFile() {
    this.ProductionPlanUploadError = '';
    this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderProductionPlanService.SaveAndUploadFileAsync().subscribe(
      (res) => {
        const UploadResult = res as BaseResult;
        if ((UploadResult.StatusCode ?? 0) >= 400) {
          this.ProductionPlanUploadError = UploadResult.Message || environment.SaveNotSuccess;
          return;
        }
        this.ProductionOrderProductionPlanService.FileToUpload = null;
        this.ProductionOrderProductionPlanService.BaseParameter.Event = null;
        this.ProductionOrderProductionPlanSearch();
        this.ProductionOrderProductionPlanSemiSearch();
        this.ProductionOrderProductionPlanMaterialSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.ProductionPlanUploadError = err.error?.Message || environment.SaveNotSuccess;
        this.ProductionOrderService.IsShowLoading = false;
      },
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderProductionPlanSaveCutAndUploadFile() {
    this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderProductionPlanService.SaveQuantityCutAndUploadFileAsync().subscribe(
      (res) => {
        this.ProductionOrderProductionPlanService.FileToUpload = null;
        this.ProductionOrderProductionPlanService.BaseParameter.Event = null;
        this.ProductionOrderProductionPlanSearch();
        this.ProductionOrderProductionPlanSemiSearch();
        this.ProductionOrderProductionPlanMaterialSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderProductionPlanSemiActiveAllChange() {
    for (let i = 0; i < this.ProductionOrderProductionPlanSemiService.ListFilter.length; i++) {
      this.ProductionOrderProductionPlanSemiService.ListFilter[i].Active = this.ProductionOrderProductionPlanSemiService.BaseParameter.Active001;
    }
  }
  ProductionOrderProductionPlanSemiSearch() {
    if (this.ProductionOrderService.BaseParameter.BaseModel.ID > 0) {
      this.ProductionOrderProductionPlanSemiService.List = [];
      this.ProductionOrderProductionPlanSemiService.BaseParameter.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
      this.ProductionOrderService.IsShowLoading = true;
      this.ProductionOrderProductionPlanSemiService.GetByParentIDAndSearchStringToListAsync().subscribe(
        (res) => {
          this.ProductionOrderProductionPlanSemiService.List = (res as BaseResult).List;
          this.ProductionOrderProductionPlanSemiService.ListFilter = this.ProductionOrderProductionPlanSemiService.List.filter((o) => o.ID > 0);
          this.ProductionOrderProductionPlanSemiService.ListFilter = this.ProductionOrderProductionPlanSemiService.ListFilter.sort((a, b) => (a.ID > b.ID ? 1 : -1));
          if (this.ProductionOrderProductionPlanSemiService.ListFilter != null && this.ProductionOrderProductionPlanSemiService.ListFilter.length > 0) {
            this.ProductionOrderProductionPlanSemiService.BaseParameter.BaseModel = this.ProductionOrderProductionPlanSemiService.ListFilter[0];
          }
          this.ProductionOrderProductionPlanSemiService.DataSource = new MatTableDataSource(this.ProductionOrderProductionPlanSemiService.List);
          this.ProductionOrderProductionPlanSemiService.DataSource.sort = this.ProductionOrderProductionPlanSemiSort;
          this.ProductionOrderProductionPlanSemiService.DataSource.paginator = this.ProductionOrderProductionPlanSemiPaginator;
        },
        (err) => {},
        () => {
          this.ProductionOrderService.IsShowLoading = false;
        },
      );
    } else {
      this.ProductionOrderProductionPlanSemiService.List = [];
      this.ProductionOrderProductionPlanSemiService.DataSource = new MatTableDataSource(this.ProductionOrderProductionPlanSemiService.List);
      this.ProductionOrderProductionPlanSemiService.DataSource.sort = this.ProductionOrderProductionPlanSemiSort;
      this.ProductionOrderProductionPlanSemiService.DataSource.paginator = this.ProductionOrderProductionPlanSemiPaginator;
    }
  }
  ProductionOrderProductionPlanSemiSave(element: ProductionOrderProductionPlanSemi) {
    this.ProductionOrderService.IsShowLoading = true;
    element.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
    this.ProductionOrderProductionPlanSemiService.BaseParameter.BaseModel = element;
    this.ProductionOrderProductionPlanSemiService.SaveAsync().subscribe(
      (res) => {
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderProductionPlanSemiSync() {
    this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderProductionPlanSemiService.SyncByQuantityActualAsync().subscribe(
      (res) => {
        this.ProductionOrderProductionPlanSemiSearch();
      },
      (err) => {},
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderCuttingOrderSearch() {
    if (this.ProductionOrderService.BaseParameter.BaseModel.ID > 0) {
      if (this.ProductionOrderCuttingOrderService.BaseParameter.SearchString && this.ProductionOrderCuttingOrderService.BaseParameter.SearchString.length > 0) {
        this.ProductionOrderCuttingOrderService.BaseParameter.SearchString = this.ProductionOrderCuttingOrderService.BaseParameter.SearchString.trim();
        if (this.ProductionOrderCuttingOrderService.DataSource) {
          this.ProductionOrderCuttingOrderService.DataSource.filter = this.ProductionOrderCuttingOrderService.BaseParameter.SearchString.toLowerCase();
        }
      } else {
        this.ProductionOrderCuttingOrderService.List = [];
        this.ProductionOrderCuttingOrderService.BaseParameter.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
        this.ProductionOrderService.IsShowLoading = true;
        this.ProductionOrderCuttingOrderService.GetByParentID_DateToListAsync().subscribe(
          (res) => {
            this.ProductionOrderCuttingOrderService.List = (res as BaseResult).List;
            this.ProductionOrderCuttingOrderService.ListParent = this.ProductionOrderCuttingOrderService.List;
            this.ProductionOrderCuttingOrderDataSource();

            this.ProductionOrderCuttingOrderService.Filter001 = this.DownloadService.GetListFilter(this.ProductionOrderCuttingOrderService.List, 'MaterialCode01');
            this.ProductionOrderCuttingOrderService.Filter002 = this.DownloadService.GetListFilter(this.ProductionOrderCuttingOrderService.List, 'MaterialCode');
            this.ProductionOrderCuttingOrderService.Filter003 = this.DownloadService.GetListFilter(this.ProductionOrderCuttingOrderService.List, 'BOMECN01');
          },
          (err) => {},
          () => {
            this.ProductionOrderService.IsShowLoading = false;
          },
        );
      }
    } else {
      this.ProductionOrderCuttingOrderService.List = [];
      this.ProductionOrderCuttingOrderService.ListParent = this.ProductionOrderCuttingOrderService.List;
      this.ProductionOrderCuttingOrderDataSource();
    }
  }
  ProductionOrderCuttingOrderDataSource() {
    this.ProductionOrderCuttingOrderService.DataSource = new MatTableDataSource(this.ProductionOrderCuttingOrderService.ListParent);
    this.ProductionOrderCuttingOrderService.DataSource.sort = this.ProductionOrderCuttingOrderSort;
    this.ProductionOrderCuttingOrderService.DataSource.paginator = this.ProductionOrderCuttingOrderPaginator;
  }
  ProductionOrderCuttingOrderFilter001Change() {
    this.ProductionOrderCuttingOrderService.ListParent = this.ProductionOrderCuttingOrderService.List;
    let List = this.ProductionOrderCuttingOrderService.Filter001.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.ProductionOrderCuttingOrderService.ListParent = this.ProductionOrderCuttingOrderService.List.filter((o) => o.MaterialCode01 && List.includes(o.MaterialCode01.toString()));
    }
    this.ProductionOrderCuttingOrderDataSource();
  }
  ProductionOrderCuttingOrder001Search() {
    this.ProductionOrderCuttingOrderService.ListParent = this.ProductionOrderCuttingOrderService.List;
    if (this.ProductionOrderCuttingOrderService.BaseParameter.SearchStringFilter && this.ProductionOrderCuttingOrderService.BaseParameter.SearchStringFilter.length > 0) {
      this.ProductionOrderCuttingOrderService.ListParent = this.ProductionOrderCuttingOrderService.List.filter(
        (o) => o.MaterialCode01 && o.MaterialCode01.toString().toLowerCase().includes(this.ProductionOrderCuttingOrderService.BaseParameter.SearchStringFilter.toLowerCase()),
      );
    }
    this.ProductionOrderCuttingOrderDataSource();
  }
  ProductionOrderCuttingOrderFilter002Change() {
    this.ProductionOrderCuttingOrderService.ListParent = this.ProductionOrderCuttingOrderService.List;
    let List = this.ProductionOrderCuttingOrderService.Filter002.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.ProductionOrderCuttingOrderService.ListParent = this.ProductionOrderCuttingOrderService.List.filter((o) => o.MaterialCode && List.includes(o.MaterialCode.toString()));
    }
    this.ProductionOrderCuttingOrderDataSource();
  }
  ProductionOrderCuttingOrderFilter002Search() {
    this.ProductionOrderCuttingOrderService.ListParent = this.ProductionOrderCuttingOrderService.List;
    if (this.ProductionOrderCuttingOrderService.BaseParameter.SearchStringFilter && this.ProductionOrderCuttingOrderService.BaseParameter.SearchStringFilter.length > 0) {
      this.ProductionOrderCuttingOrderService.ListParent = this.ProductionOrderCuttingOrderService.List.filter(
        (o) => o.MaterialCode && o.MaterialCode.toString().toLowerCase().includes(this.ProductionOrderCuttingOrderService.BaseParameter.SearchStringFilter.toLowerCase()),
      );
    }
    this.ProductionOrderCuttingOrderDataSource();
  }
  ProductionOrderCuttingOrderFilter003Change() {
    this.ProductionOrderCuttingOrderService.ListParent = this.ProductionOrderCuttingOrderService.List;
    let List = this.ProductionOrderCuttingOrderService.Filter003.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.ProductionOrderCuttingOrderService.ListParent = this.ProductionOrderCuttingOrderService.List.filter((o) => o.BOMECN01 && List.includes(o.BOMECN01.toString()));
    }
    this.ProductionOrderCuttingOrderDataSource();
  }
  ProductionOrderCuttingOrderFilter003Search() {
    this.ProductionOrderCuttingOrderService.ListParent = this.ProductionOrderCuttingOrderService.List;
    if (this.ProductionOrderCuttingOrderService.BaseParameter.SearchStringFilter && this.ProductionOrderCuttingOrderService.BaseParameter.SearchStringFilter.length > 0) {
      this.ProductionOrderCuttingOrderService.ListParent = this.ProductionOrderCuttingOrderService.List.filter(
        (o) => o.BOMECN01 && o.BOMECN01.toString().toLowerCase().includes(this.ProductionOrderCuttingOrderService.BaseParameter.SearchStringFilter.toLowerCase()),
      );
    }
    this.ProductionOrderCuttingOrderDataSource();
  }
  ProductionOrderCuttingOrderSave(element: ProductionOrderCuttingOrder) {
    this.ProductionOrderService.IsShowLoading = true;
    element.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
    this.ProductionOrderCuttingOrderService.BaseParameter.BaseModel = element;
    this.ProductionOrderCuttingOrderService.SaveAsync().subscribe(
      (res) => {
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderCuttingOrderSync() {
    this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderCuttingOrderService.SyncByParentID_DateToListAsync().subscribe(
      (res) => {
        this.ProductionOrderCuttingOrderSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderCuttingOrderDownload() {
    this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderCuttingOrderService.ExportToExcelAsync().subscribe(
      (res) => {
        let url = (res as BaseResult).Message;
        window.open(url, '_blank');
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderCuttingOrderSyncMES() {
    this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderCuttingOrderService.SyncMESByParentID_DateToListAsync().subscribe(
      (res) => {
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderSPSTOrderSearch() {
    if (this.ProductionOrderService.BaseParameter.BaseModel.ID > 0) {
      if (this.ProductionOrderSPSTOrderService.BaseParameter.SearchString && this.ProductionOrderSPSTOrderService.BaseParameter.SearchString.length > 0) {
        this.ProductionOrderSPSTOrderService.BaseParameter.SearchString = this.ProductionOrderSPSTOrderService.BaseParameter.SearchString.trim();
        if (this.ProductionOrderSPSTOrderService.DataSource) {
          this.ProductionOrderSPSTOrderService.DataSource.filter = this.ProductionOrderSPSTOrderService.BaseParameter.SearchString.toLowerCase();
        }
      } else {
        this.ProductionOrderSPSTOrderService.List = [];
        this.ProductionOrderSPSTOrderService.BaseParameter.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
        this.ProductionOrderService.IsShowLoading = true;
        this.ProductionOrderSPSTOrderService.GetByParentID_DateToListAsync().subscribe(
          (res) => {
            this.ProductionOrderSPSTOrderService.List = (res as BaseResult).List;
            this.ProductionOrderSPSTOrderService.ListParent = this.ProductionOrderSPSTOrderService.List;
            this.ProductionOrderSPSTOrderDataSource();

            this.ProductionOrderSPSTOrderService.Filter001 = this.DownloadService.GetListFilter(this.ProductionOrderSPSTOrderService.List, 'MaterialCode01');
            this.ProductionOrderSPSTOrderService.Filter002 = this.DownloadService.GetListFilter(this.ProductionOrderSPSTOrderService.List, 'MaterialCode');
            this.ProductionOrderSPSTOrderService.Filter003 = this.DownloadService.GetListFilter(this.ProductionOrderSPSTOrderService.List, 'BOMECN01');
          },
          (err) => {},
          () => {
            this.ProductionOrderService.IsShowLoading = false;
          },
        );
      }
    } else {
      this.ProductionOrderSPSTOrderService.List = [];
      this.ProductionOrderSPSTOrderService.ListParent = this.ProductionOrderSPSTOrderService.List;
      this.ProductionOrderSPSTOrderDataSource();
    }
  }
  ProductionOrderSPSTOrderDataSource() {
    this.ProductionOrderSPSTOrderService.DataSource = new MatTableDataSource(this.ProductionOrderSPSTOrderService.ListParent);
    this.ProductionOrderSPSTOrderService.DataSource.sort = this.ProductionOrderSPSTOrderSort;
    this.ProductionOrderSPSTOrderService.DataSource.paginator = this.ProductionOrderSPSTOrderPaginator;
  }
  ProductionOrderSPSTOrderFilter001Change() {
    this.ProductionOrderSPSTOrderService.ListParent = this.ProductionOrderSPSTOrderService.List;
    let List = this.ProductionOrderSPSTOrderService.Filter001.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.ProductionOrderSPSTOrderService.ListParent = this.ProductionOrderSPSTOrderService.List.filter((o) => o.MaterialCode01 && List.includes(o.MaterialCode01.toString()));
    }
    this.ProductionOrderSPSTOrderDataSource();
  }
  ProductionOrderSPSTOrderFilter001Search() {
    this.ProductionOrderSPSTOrderService.ListParent = this.ProductionOrderSPSTOrderService.List;
    if (this.ProductionOrderSPSTOrderService.BaseParameter.SearchStringFilter && this.ProductionOrderSPSTOrderService.BaseParameter.SearchStringFilter.length > 0) {
      this.ProductionOrderSPSTOrderService.ListParent = this.ProductionOrderSPSTOrderService.List.filter(
        (o) => o.MaterialCode01 && o.MaterialCode01.toString().toLowerCase().includes(this.ProductionOrderSPSTOrderService.BaseParameter.SearchStringFilter.toLowerCase()),
      );
    }
    this.ProductionOrderSPSTOrderDataSource();
  }
  ProductionOrderSPSTOrderFilter002Change() {
    this.ProductionOrderSPSTOrderService.ListParent = this.ProductionOrderSPSTOrderService.List;
    let List = this.ProductionOrderSPSTOrderService.Filter002.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.ProductionOrderSPSTOrderService.ListParent = this.ProductionOrderSPSTOrderService.List.filter((o) => o.MaterialCode && List.includes(o.MaterialCode.toString()));
    }
    this.ProductionOrderSPSTOrderDataSource();
  }
  ProductionOrderSPSTOrderFilter002Search() {
    this.ProductionOrderSPSTOrderService.ListParent = this.ProductionOrderSPSTOrderService.List;
    if (this.ProductionOrderSPSTOrderService.BaseParameter.SearchStringFilter && this.ProductionOrderSPSTOrderService.BaseParameter.SearchStringFilter.length > 0) {
      this.ProductionOrderSPSTOrderService.ListParent = this.ProductionOrderSPSTOrderService.List.filter(
        (o) => o.MaterialCode && o.MaterialCode.toString().toLowerCase().includes(this.ProductionOrderSPSTOrderService.BaseParameter.SearchStringFilter.toLowerCase()),
      );
    }
    this.ProductionOrderSPSTOrderDataSource();
  }
  ProductionOrderSPSTOrderFilter003Change() {
    this.ProductionOrderSPSTOrderService.ListParent = this.ProductionOrderSPSTOrderService.List;
    let List = this.ProductionOrderSPSTOrderService.Filter003.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.ProductionOrderSPSTOrderService.ListParent = this.ProductionOrderSPSTOrderService.List.filter((o) => o.BOMECN01 && List.includes(o.BOMECN01.toString()));
    }
    this.ProductionOrderSPSTOrderDataSource();
  }
  ProductionOrderSPSTOrderFilter003Search() {
    this.ProductionOrderSPSTOrderService.ListParent = this.ProductionOrderSPSTOrderService.List;
    if (this.ProductionOrderSPSTOrderService.BaseParameter.SearchStringFilter && this.ProductionOrderSPSTOrderService.BaseParameter.SearchStringFilter.length > 0) {
      this.ProductionOrderSPSTOrderService.ListParent = this.ProductionOrderSPSTOrderService.List.filter(
        (o) => o.BOMECN01 && o.BOMECN01.toString().toLowerCase().includes(this.ProductionOrderSPSTOrderService.BaseParameter.SearchStringFilter.toLowerCase()),
      );
    }
    this.ProductionOrderSPSTOrderDataSource();
  }
  ProductionOrderSPSTOrderSave(element: ProductionOrderSPSTOrder) {
    this.ProductionOrderService.IsShowLoading = true;
    element.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
    this.ProductionOrderSPSTOrderService.BaseParameter.BaseModel = element;
    this.ProductionOrderSPSTOrderService.SaveAsync().subscribe(
      (res) => {
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderSPSTOrderSync() {
    this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderSPSTOrderService.SyncByParentID_DateToListAsync().subscribe(
      (res) => {
        this.ProductionOrderSPSTOrderSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderSPSTOrderDownload() {
    this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderSPSTOrderService.ExportToExcelAsync().subscribe(
      (res) => {
        let url = (res as BaseResult).Message;
        window.open(url, '_blank');
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderSPSTOrderSyncMES() {
    this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderSPSTOrderService.SyncMESByParentID_DateToListAsync().subscribe(
      (res) => {
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderBOMSearch() {
    if (this.ProductionOrderService.BaseParameter.BaseModel.ID > 0) {
      if (this.ProductionOrderBOMService.BaseParameter.SearchString && this.ProductionOrderBOMService.BaseParameter.SearchString.length > 0) {
        this.ProductionOrderBOMService.BaseParameter.SearchString = this.ProductionOrderBOMService.BaseParameter.SearchString.trim();
        if (this.ProductionOrderBOMService.DataSource) {
          this.ProductionOrderBOMService.DataSource.filter = this.ProductionOrderBOMService.BaseParameter.SearchString.toLowerCase();
        }
      } else {
        this.ProductionOrderBOMService.List = [];
        this.ProductionOrderBOMService.BaseParameter.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
        this.ProductionOrderService.IsShowLoading = true;
        this.ProductionOrderBOMService.GetByParentIDToListAsync().subscribe(
          (res) => {
            this.ProductionOrderBOMService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
            this.ProductionOrderBOMService.DataSource = new MatTableDataSource(this.ProductionOrderBOMService.List);
            this.ProductionOrderBOMService.DataSource.sort = this.ProductionOrderBOMSort;
            this.ProductionOrderBOMService.DataSource.paginator = this.ProductionOrderBOMPaginator;
          },
          (err) => {},
          () => {
            this.ProductionOrderService.IsShowLoading = false;
          },
        );
      }
    } else {
      this.ProductionOrderBOMService.List = [];
      this.ProductionOrderBOMService.DataSource = new MatTableDataSource(this.ProductionOrderBOMService.List);
      this.ProductionOrderBOMService.DataSource.sort = this.ProductionOrderBOMSort;
      this.ProductionOrderBOMService.DataSource.paginator = this.ProductionOrderBOMPaginator;
    }
  }
  ProductionOrderBOMDetailSearch() {
    if (this.ProductionOrderService.BaseParameter.BaseModel.ID > 0) {
      if (this.ProductionOrderBOMDetailService.BaseParameter.SearchString && this.ProductionOrderBOMDetailService.BaseParameter.SearchString.length > 0) {
        this.ProductionOrderBOMDetailService.BaseParameter.SearchString = this.ProductionOrderBOMDetailService.BaseParameter.SearchString.trim();
        if (this.ProductionOrderBOMDetailService.DataSource) {
          this.ProductionOrderBOMDetailService.DataSource.filter = this.ProductionOrderBOMDetailService.BaseParameter.SearchString.toLowerCase();
        }
      } else {
        this.ProductionOrderBOMDetailService.List = [];
        this.ProductionOrderBOMDetailService.BaseParameter.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
        this.ProductionOrderService.IsShowLoading = true;
        this.ProductionOrderBOMDetailService.GetByParentIDToListAsync().subscribe(
          (res) => {
            this.ProductionOrderBOMDetailService.List = (res as BaseResult).List.sort((a, b) => (a.Description > b.Description ? 1 : -1));
            this.ProductionOrderBOMDetailService.DataSource = new MatTableDataSource(this.ProductionOrderBOMDetailService.List);
            this.ProductionOrderBOMDetailService.DataSource.sort = this.ProductionOrderBOMDetailSort;
            this.ProductionOrderBOMDetailService.DataSource.paginator = this.ProductionOrderBOMDetailPaginator;
          },
          (err) => {},
          () => {
            this.ProductionOrderService.IsShowLoading = false;
          },
        );
      }
    } else {
      this.ProductionOrderBOMDetailService.List = [];
      this.ProductionOrderBOMDetailService.DataSource = new MatTableDataSource(this.ProductionOrderBOMDetailService.List);
      this.ProductionOrderBOMDetailService.DataSource.sort = this.ProductionOrderBOMDetailSort;
      this.ProductionOrderBOMDetailService.DataSource.paginator = this.ProductionOrderBOMDetailPaginator;
    }
  }
  ProductionOrderProductionPlanMaterialActiveChange() {
    if (this.ProductionOrderProductionPlanMaterialService.BaseParameter.Active == true) {
      this.ProductionOrderProductionPlanMaterialService.ListFilter = this.ProductionOrderProductionPlanMaterialService.List.filter((o) => o.SortOrder == 1 || o.Priority == -10);
    } else {
      this.ProductionOrderProductionPlanMaterialService.ListFilter = this.ProductionOrderProductionPlanMaterialService.List.filter((o) => o.SortOrder == 1 || o.Priority > -10);
    }
    this.ProductionOrderProductionPlanMaterialService.ListFilter = this.ProductionOrderProductionPlanMaterialService.ListFilter.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
    this.ProductionOrderProductionPlanMaterialService.DataSource = new MatTableDataSource(this.ProductionOrderProductionPlanMaterialService.ListFilter);
    this.ProductionOrderProductionPlanMaterialService.DataSource.sort = this.ProductionOrderProductionPlanMaterialSort;
    this.ProductionOrderProductionPlanMaterialService.DataSource.paginator = this.ProductionOrderProductionPlanMaterialPaginator;
  }
  ProductionOrderProductionPlanMaterialSearch() {
    if (this.ProductionOrderService.BaseParameter.BaseModel.ID > 0) {
      if (this.ProductionOrderProductionPlanMaterialService.BaseParameter.SearchString && this.ProductionOrderProductionPlanMaterialService.BaseParameter.SearchString.length > 0) {
        this.ProductionOrderProductionPlanMaterialService.BaseParameter.SearchString = this.ProductionOrderProductionPlanMaterialService.BaseParameter.SearchString.trim();
        // if (this.ProductionOrderProductionPlanMaterialService.DataSource) {
        //   this.ProductionOrderProductionPlanMaterialService.DataSource.filter = this.ProductionOrderProductionPlanMaterialService.BaseParameter.SearchString.toLowerCase();
        // }
        if (this.ProductionOrderProductionPlanMaterialService.List) {
          if (this.ProductionOrderProductionPlanMaterialService.List.length > 0) {
            let List0 = this.ProductionOrderProductionPlanMaterialService.List.filter((o) => o.MaterialID == environment.InitializationNumber);
            let List = this.ProductionOrderProductionPlanMaterialService.List.filter(
              (o) =>
                (o.MaterialID > 0 && o.MaterialCode && o.MaterialCode.length > 0 && o.MaterialCode.includes(this.ProductionOrderProductionPlanMaterialService.BaseParameter.SearchString)) ||
                (o.MaterialID01 > 0 && o.MaterialCode01 && o.MaterialCode01.length > 0 && o.MaterialCode01.includes(this.ProductionOrderProductionPlanMaterialService.BaseParameter.SearchString)),
            );
            if (List0) {
              if (List0.length > 0) {
                List.push(List0[0]);
              }
            }
            List = List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
            this.ProductionOrderProductionPlanMaterialService.DataSource = new MatTableDataSource(List);
            this.ProductionOrderProductionPlanMaterialService.DataSource.sort = this.ProductionOrderProductionPlanMaterialSort;
            this.ProductionOrderProductionPlanMaterialService.DataSource.paginator = this.ProductionOrderProductionPlanMaterialPaginator;
          }
        }
      } else {
        this.ProductionOrderProductionPlanMaterialService.List = [];
        this.ProductionOrderProductionPlanMaterialService.BaseParameter.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
        this.ProductionOrderService.IsShowLoading = true;
        this.ProductionOrderProductionPlanMaterialService.GetByParentIDToListAsync().subscribe(
          (res) => {
            this.ProductionOrderProductionPlanMaterialService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
            this.ProductionOrderProductionPlanMaterialActiveChange();
          },
          (err) => {},
          () => {
            this.ProductionOrderService.IsShowLoading = false;
          },
        );
      }
    } else {
      this.ProductionOrderProductionPlanMaterialService.ListFilter = [];
      this.ProductionOrderProductionPlanMaterialService.DataSource = new MatTableDataSource(this.ProductionOrderProductionPlanMaterialService.ListFilter);
      this.ProductionOrderProductionPlanMaterialService.DataSource.sort = this.ProductionOrderProductionPlanMaterialSort;
      this.ProductionOrderProductionPlanMaterialService.DataSource.paginator = this.ProductionOrderProductionPlanMaterialPaginator;
    }
  }
  ProductionOrderProductionPlanMaterialSaveList() {
    this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderProductionPlanMaterialService.BaseParameter.List = this.ProductionOrderProductionPlanMaterialService.List;
    this.ProductionOrderProductionPlanMaterialService.SaveListAsync().subscribe(
      (res) => {
        this.ProductionOrderProductionPlanMaterialSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        //this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderProductionPlanMaterialSaveAndUploadFile() {
    this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderProductionPlanMaterialService.SaveAndUploadFileAsync().subscribe(
      (res) => {
        this.ProductionOrderProductionPlanMaterialService.FileToUpload = null;
        this.ProductionOrderProductionPlanMaterialService.BaseParameter.Event = null;
        this.ProductionOrderProductionPlanMaterialSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderMaterialActiveChange() {
    if (this.ProductionOrderMaterialService.BaseParameter.Active == true) {
      this.ProductionOrderMaterialService.ListFilter = this.ProductionOrderMaterialService.List.filter((o) => o.SortOrder == 1 || o.Priority == -10);
    } else {
      this.ProductionOrderMaterialService.ListFilter = this.ProductionOrderMaterialService.List.filter((o) => o.SortOrder == 1 || o.Priority > -10);
    }
    this.ProductionOrderMaterialService.ListFilter = this.ProductionOrderMaterialService.ListFilter.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
    this.ProductionOrderMaterialService.DataSource = new MatTableDataSource(this.ProductionOrderMaterialService.ListFilter);
    this.ProductionOrderMaterialService.DataSource.sort = this.ProductionOrderMaterialSort;
    this.ProductionOrderMaterialService.DataSource.paginator = this.ProductionOrderMaterialPaginator;
  }
  ProductionOrderMaterialSearch() {
    if (this.ProductionOrderService.BaseParameter.BaseModel.ID > 0) {
      if (this.ProductionOrderMaterialService.BaseParameter.SearchString && this.ProductionOrderMaterialService.BaseParameter.SearchString.length > 0) {
        this.ProductionOrderMaterialService.BaseParameter.SearchString = this.ProductionOrderMaterialService.BaseParameter.SearchString.trim();
        if (this.ProductionOrderMaterialService.List) {
          if (this.ProductionOrderMaterialService.List.length > 0) {
            let List0 = this.ProductionOrderMaterialService.List.filter((o) => o.MaterialID == environment.InitializationNumber);
            let List = this.ProductionOrderMaterialService.List.filter(
              (o) =>
                (o.MaterialID > 0 && o.MaterialCode && o.MaterialCode.length > 0 && o.MaterialCode.includes(this.ProductionOrderMaterialService.BaseParameter.SearchString)) ||
                (o.MaterialID01 > 0 && o.MaterialCode01 && o.MaterialCode01.length > 0 && o.MaterialCode01.includes(this.ProductionOrderMaterialService.BaseParameter.SearchString)),
            );
            if (List0) {
              if (List0.length > 0) {
                List.push(List0[0]);
              }
            }
            List = List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
            this.ProductionOrderMaterialService.DataSource = new MatTableDataSource(List);
            this.ProductionOrderMaterialService.DataSource.sort = this.ProductionOrderMaterialSort;
            this.ProductionOrderMaterialService.DataSource.paginator = this.ProductionOrderMaterialPaginator;
          }
        }
      } else {
        this.ProductionOrderMaterialService.List = [];
        this.ProductionOrderMaterialService.BaseParameter.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
        this.ProductionOrderService.IsShowLoading = true;
        this.ProductionOrderMaterialService.GetByParentIDToListAsync().subscribe(
          (res) => {
            this.ProductionOrderMaterialService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
            this.ProductionOrderMaterialActiveChange();
          },
          (err) => {},
          () => {
            this.ProductionOrderService.IsShowLoading = false;
          },
        );
      }
    } else {
      this.ProductionOrderMaterialService.ListFilter = [];
      this.ProductionOrderMaterialService.DataSource = new MatTableDataSource(this.ProductionOrderMaterialService.ListFilter);
      this.ProductionOrderMaterialService.DataSource.sort = this.ProductionOrderMaterialSort;
      this.ProductionOrderMaterialService.DataSource.paginator = this.ProductionOrderMaterialPaginator;
    }
  }
  ProductionOrderMaterialSaveList() {
    this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderMaterialService.BaseParameter.List = this.ProductionOrderMaterialService.List;
    this.ProductionOrderMaterialService.SaveListAsync().subscribe(
      (res) => {
        this.ProductionOrderMaterialSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        //this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderMaterialSaveAndUploadFile() {
    this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderMaterialService.SaveAndUploadFileAsync().subscribe(
      (res) => {
        this.ProductionOrderMaterialService.FileToUpload = null;
        this.ProductionOrderMaterialService.BaseParameter.Event = null;
        this.ProductionOrderMaterialSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderOutputScheduleActiveChange() {
    this.ProductionOrderOutputScheduleService.ListParent = [];
    this.ProductionOrderOutputScheduleService.BaseParameter.BaseModel = this.ProductionOrderOutputScheduleService.List.find((o) => o.ID == 0);
    this.ProductionOrderOutputScheduleService.ListFilter = this.ProductionOrderOutputScheduleService.List.filter((o) => o.ID > 0);
    if (this.ProductionOrderOutputScheduleService.BaseParameter.Active == true) {
      this.ProductionOrderOutputScheduleService.ListFilter = this.ProductionOrderOutputScheduleService.List.filter(
        (o) => o.ID > 0 && o.Active == this.ProductionOrderOutputScheduleService.BaseParameter.Active,
      );
    }
    this.ProductionOrderOutputScheduleService.ListFilter = this.ProductionOrderOutputScheduleService.ListFilter.sort((a, b) => {
      const timeA = new Date(a.Begin).getTime() || 0;
      const timeB = new Date(b.Begin).getTime() || 0;

      if (timeA !== timeB) {
        return timeB - timeA;
      }
      return a.SortOrder > b.SortOrder ? 1 : -1;
    });

    this.ProductionOrderOutputScheduleService.ListParent.push(this.ProductionOrderOutputScheduleService.BaseParameter.BaseModel);
    for (let i = 0; i < this.ProductionOrderOutputScheduleService.ListFilter.length; i++) {
      this.ProductionOrderOutputScheduleService.ListParent.push(this.ProductionOrderOutputScheduleService.ListFilter[i]);
    }
    this.ProductionOrderOutputScheduleService.DataSource = new MatTableDataSource(this.ProductionOrderOutputScheduleService.ListParent);
    this.ProductionOrderOutputScheduleService.DataSource.sort = this.ProductionOrderOutputScheduleSort;
    this.ProductionOrderOutputScheduleService.DataSource.paginator = this.ProductionOrderOutputSchedulePaginator;
  }
  ProductionOrderOutputScheduleSearch() {
    if (this.ProductionOrderService.BaseParameter.BaseModel.ID > 0) {
      if (this.ProductionOrderOutputScheduleService.BaseParameter.SearchString && this.ProductionOrderOutputScheduleService.BaseParameter.SearchString.length > 0) {
        this.ProductionOrderOutputScheduleService.BaseParameter.SearchString = this.ProductionOrderOutputScheduleService.BaseParameter.SearchString.trim();
        if (this.ProductionOrderOutputScheduleService.DataSource) {
          this.ProductionOrderOutputScheduleService.DataSource.filter = this.ProductionOrderOutputScheduleService.BaseParameter.SearchString.toLowerCase();

          const filteredData: ProductionOrderOutputSchedule[] = (
            this.ProductionOrderOutputScheduleService.DataSource ? this.ProductionOrderOutputScheduleService.DataSource.filteredData : []
          ) as ProductionOrderOutputSchedule[];
          this.ProductionOrderOutputScheduleService.BaseParameter.Sum = filteredData.reduce((sum, o) => sum + (o.Quantity || 0), 0);
          this.ProductionOrderOutputScheduleService.BaseParameter.Count = filteredData.length;
        }
      } else {
        this.ProductionOrderOutputScheduleService.List = [];
        this.ProductionOrderOutputScheduleService.BaseParameter.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
        this.ProductionOrderService.IsShowLoading = true;
        this.ProductionOrderOutputScheduleService.GetByParentIDAndEmptyToListAsync().subscribe(
          (res) => {
            this.ProductionOrderOutputScheduleService.List = (res as BaseResult).List.sort((a, b) => (a.Begin < b.Begin ? 1 : -1));
            this.ProductionOrderOutputScheduleActiveChange();

            this.ProductionOrderOutputScheduleService.BaseParameter.Sum = this.ProductionOrderOutputScheduleService.List.reduce((sum, o) => sum + (o.Quantity || 0), 0);
            this.ProductionOrderOutputScheduleService.BaseParameter.Count = this.ProductionOrderOutputScheduleService.List.length;
          },
          (err) => {},
          () => {
            this.ProductionOrderService.IsShowLoading = false;
          },
        );
      }
    } else {
      this.ProductionOrderOutputScheduleService.List = [];
      this.ProductionOrderOutputScheduleService.DataSource = new MatTableDataSource(this.ProductionOrderOutputScheduleService.List);
      this.ProductionOrderOutputScheduleService.DataSource.sort = this.ProductionOrderOutputScheduleSort;
      this.ProductionOrderOutputScheduleService.DataSource.paginator = this.ProductionOrderOutputSchedulePaginator;
    }
  }
  ProductionOrderOutputScheduleSave(element: ProductionOrderOutputSchedule) {
    this.ProductionOrderService.IsShowLoading = true;
    element.ParentID = this.ProductionOrderDetailService.BaseParameter.ParentID;
    element.SortOrder = 0;
    this.ProductionOrderOutputScheduleService.BaseParameter.BaseModel = element;
    this.ProductionOrderOutputScheduleService.SaveAsync().subscribe(
      (res) => {
        this.NotificationService.warn(environment.SaveSuccess);
        this.ProductionOrderOutputScheduleSearch();
        this.WarehouseRequestDetailSync();
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderOutputScheduleBegin(value, element: ProductionOrderOutputSchedule) {
    element.Begin = new Date(value);
  }
  ProductionOrderOutputScheduleEnd(value, element: ProductionOrderOutputSchedule) {
    element.End = new Date(value);
  }

  WarehouseRequestDetailSync() {
    //this.ProductionOrderService.IsShowLoading = true;
    this.WarehouseRequestDetailService.BaseParameter.ParentID = this.ProductionOrderOutputScheduleService.BaseParameter.BaseModel.ParentID;
    this.WarehouseRequestDetailService.BaseParameter.ID = this.ProductionOrderOutputScheduleService.BaseParameter.BaseModel.ProductionOrderProductionPlanID;
    this.WarehouseRequestDetailService.BaseParameter.DateBegin = this.ProductionOrderOutputScheduleService.BaseParameter.BaseModel.Begin;
    this.WarehouseRequestDetailService.BaseParameter.DateEnd = this.ProductionOrderOutputScheduleService.BaseParameter.BaseModel.End;
    this.WarehouseRequestDetailService.SyncWIPByParentID_Begin_EndToListAsync().subscribe(
      (res) => {},
      (err) => {},
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }

  WarehouseOutputSearch() {
    if (this.ProductionOrderService.BaseParameter.BaseModel.ID > 0) {
      if (this.WarehouseOutputService.BaseParameter.SearchString && this.WarehouseOutputService.BaseParameter.SearchString.length > 0) {
        this.WarehouseOutputService.BaseParameter.SearchString = this.WarehouseOutputService.BaseParameter.SearchString.trim();
        if (this.WarehouseOutputService.DataSource) {
          this.WarehouseOutputService.DataSource.filter = this.WarehouseOutputService.BaseParameter.SearchString.toLowerCase();
        }
      } else {
        this.WarehouseOutputService.List = [];
        this.WarehouseOutputService.IsShowLoading = true;
        this.WarehouseOutputService.BaseParameter.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
        this.WarehouseOutputService.GetByParentIDToListAsync().subscribe(
          (res) => {
            this.WarehouseOutputService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder < b.SortOrder ? 1 : -1));
            this.WarehouseOutputService.DataSource = new MatTableDataSource(this.WarehouseOutputService.List);
            this.WarehouseOutputService.DataSource.sort = this.WarehouseOutputSort;
            this.WarehouseOutputService.DataSource.paginator = this.WarehouseOutputPaginator;
          },
          (err) => {},
          () => {
            this.WarehouseOutputService.IsShowLoading = false;
          },
        );
      }
    }
  }
  WarehouseInputSearch() {
    if (this.ProductionOrderService.BaseParameter.BaseModel.ID > 0) {
      if (this.WarehouseInputService.BaseParameter.SearchString && this.WarehouseInputService.BaseParameter.SearchString.length > 0) {
        this.WarehouseInputService.BaseParameter.SearchString = this.WarehouseInputService.BaseParameter.SearchString.trim();
        if (this.WarehouseInputService.DataSource) {
          this.WarehouseInputService.DataSource.filter = this.WarehouseInputService.BaseParameter.SearchString.toLowerCase();
        }
      } else {
        this.WarehouseInputService.List = [];
        this.WarehouseInputService.IsShowLoading = true;
        this.WarehouseInputService.BaseParameter.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
        this.WarehouseInputService.GetByParentIDToListAsync().subscribe(
          (res) => {
            this.WarehouseInputService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder < b.SortOrder ? 1 : -1));
            this.WarehouseInputService.DataSource = new MatTableDataSource(this.WarehouseInputService.List);
            this.WarehouseInputService.DataSource.sort = this.WarehouseInputSort;
            this.WarehouseInputService.DataSource.paginator = this.WarehouseInputPaginator;
          },
          (err) => {},
          () => {
            this.WarehouseInputService.IsShowLoading = false;
          },
        );
      }
    }
  }
  WarehouseRequestSearch() {
    if (this.ProductionOrderService.BaseParameter.BaseModel.ID > 0) {
      if (this.WarehouseRequestService.BaseParameter.SearchString && this.WarehouseRequestService.BaseParameter.SearchString.length > 0) {
        this.WarehouseRequestService.BaseParameter.SearchString = this.WarehouseRequestService.BaseParameter.SearchString.trim();
        if (this.WarehouseRequestService.DataSource) {
          this.WarehouseRequestService.DataSource.filter = this.WarehouseRequestService.BaseParameter.SearchString.toLowerCase();
        }
      } else {
        this.WarehouseRequestService.List = [];
        this.WarehouseRequestService.IsShowLoading = true;
        this.WarehouseRequestService.BaseParameter.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
        this.WarehouseRequestService.GetByParentIDToListAsync().subscribe(
          (res) => {
            this.WarehouseRequestService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder < b.SortOrder ? 1 : -1));

            if (this.WarehouseRequestService.BaseParameter.Active == true) {
              this.WarehouseRequestService.ListFilter = this.WarehouseRequestService.List.filter((o) => o.IsManagerSupplier != true);
            } else {
              this.WarehouseRequestService.ListFilter = this.WarehouseRequestService.List.filter((o) => o.IsManagerSupplier == true);
            }

            this.WarehouseRequestService.DataSource = new MatTableDataSource(this.WarehouseRequestService.ListFilter);
            this.WarehouseRequestService.DataSource.sort = this.WarehouseRequestSort;
            this.WarehouseRequestService.DataSource.paginator = this.WarehouseRequestPaginator;
          },
          (err) => {},
          () => {
            this.WarehouseRequestService.IsShowLoading = false;
          },
        );
      }
    }
  }
  WarehouseRequestDelete(element: WarehouseRequest) {
    if (confirm(environment.DeleteConfirm)) {
      this.WarehouseRequestService.IsShowLoading = true;
      this.WarehouseRequestService.BaseParameter.ID = element.ID;
      this.WarehouseRequestService.RemoveAsync().subscribe(
        (res) => {
          this.WarehouseRequestSearch();
          this.NotificationService.warn(environment.DeleteSuccess);
        },
        (err) => {
          this.NotificationService.warn(environment.DeleteNotSuccess);
        },
        () => {
          this.WarehouseRequestService.IsShowLoading = false;
        },
      );
    }
  }
  ProductionOrderProductionPlanExcel() {
    this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderProductionPlanService.ExportByParentIDToExcelAsync().subscribe(
      (res) => {
        this.ProductionOrderProductionPlanService.BaseResult = res as BaseResult;
        window.open(this.ProductionOrderProductionPlanService.BaseResult.Message, '_blank');
      },
      (err) => {},
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderProductionPlanSemiExcel() {
    this.ProductionOrderService.IsShowLoading = true;
    this.ProductionOrderProductionPlanSemiService.ExportByParentIDToExcelAsync().subscribe(
      (res) => {
        this.ProductionOrderProductionPlanSemiService.BaseResult = res as BaseResult;
        window.open(this.ProductionOrderProductionPlanSemiService.BaseResult.Message, '_blank');
      },
      (err) => {},
      () => {
        this.ProductionOrderService.IsShowLoading = false;
      },
    );
  }
}
