import { AfterViewInit, Component, EventEmitter, Input, OnDestroy, OnInit, Output, ViewChild } from '@angular/core';
import { ActivatedRoute, NavigationEnd, Router } from '@angular/router';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { environment } from 'src/environments/environment';
import { ProductionOrderInfoLeadNoComponent } from '../production-order-info-lead-no/production-order-info-lead-no.component';
import { ProductionOrderInfoSPSTComponent } from '../production-order-info-spst/production-order-info-spst.component';
import { of, Subject, Subscription } from 'rxjs';
import { catchError, distinctUntilChanged, filter, map, startWith, switchMap } from 'rxjs/operators';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort, Sort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { ProductionOrderProductionPlanService, ProductionOrderProductionResult } from 'src/app/shared/ERP/ProductionOrderProductionPlan.service';
import { ProductionOrderPreviewDialogData, ProductionOrderProductionPlan } from 'src/app/shared/ERP/ProductionOrderProductionPlan.model';
import { ProductionOrderService } from 'src/app/shared/ERP/ProductionOrder.service';
import { NotificationService } from 'src/app/shared/Notification.service';

type ProductionRow = ProductionOrderProductionPlan & {
  IsChecked: boolean;
};

@Component({
  selector: 'app-production-order-info-production',
  templateUrl: './production-order-info-production.component.html',
  styleUrls: ['./production-order-info-production.component.css'],
})
export class ProductionOrderInfoProductionComponent implements OnInit, AfterViewInit, OnDestroy {
  @Input() ProductionOrderProductionPlanService: ProductionOrderProductionPlanService;
  @Input() ProductionOrderService: ProductionOrderService;
  @Input() NotificationService: NotificationService;
  @Input() ERPURL: string;

  @Output() ProductionFileSaved = new EventEmitter<void>();
  @Output() MaterialModalRequested = new EventEmitter<number>();

  DisplayColumnsProduction: string[] = [];
  DataSource = new MatTableDataSource<ProductionRow>();
  ProductionHeader?: ProductionOrderProductionPlan;
  ProductionError = '';
  ProductionCount = 0;
  SearchString = '';
  IsClean = true;
  private ListProduction: ProductionRow[] = [];
  private SortField = '';
  private SortDirection = '';
  private ProductionSearchRequested = new Subject<void>();
  private ProductionSubscription: Subscription;

  @ViewChild('ProductionOrderProductionPlanSort') ProductionOrderProductionPlanSort: MatSort;
  @ViewChild('ProductionOrderProductionPlanPaginator') ProductionOrderProductionPlanPaginator: MatPaginator;

  constructor(private ActiveRouter: ActivatedRoute, private Router: Router, private Dialog: MatDialog) {}

  ngOnInit(): void {
    this.ProductionSubscription = this.Router.events.pipe(
      filter((event) => event instanceof NavigationEnd),
      startWith(null),
      map(() => {
        const Route = this.ActiveRouter.snapshot;
        return Route.queryParamMap.get('tab') === 'Production' ? Number(Route.paramMap.get('ID')) : 0;
      }),
      distinctUntilChanged(),
      switchMap((ParentID) => {
        if (!Number.isSafeInteger(ParentID) || ParentID <= 0) {
          return of(null);
        }
        return this.ProductionSearchRequested.pipe(
          startWith(null),
          switchMap(() => {
            this.SetProductionResult(null);
            return this.ProductionOrderProductionPlanService.GetProductionByParentIDAndSearchStringToListAsync(
              ParentID, this.SearchString, this.SortField, this.SortDirection,
            ).pipe(
              catchError(() => of({
                StatusCode: 500,
                Message: 'Không tải được dữ liệu Production.',
                List: [],
              })),
            );
          }),
        );
      }),
    ).subscribe((Result) => this.SetProductionResult(Result));
  }

  ngOnDestroy(): void {
    this.ProductionSubscription?.unsubscribe();
  }

  ngAfterViewInit(): void {
    this.DataSource.paginator = this.ProductionOrderProductionPlanPaginator;
  }

  ProductionOrderProductionPlanSearch() {
    this.ProductionSearchRequested.next();
  }

  ProductionOrderProductionPlanCleanChange(IsClean: boolean) {
    this.IsClean = IsClean;
    this.UpdateProductionTable();
  }

  private UpdateProductionTable() {
    const List = this.IsClean
      ? this.ListProduction.filter((item) => item.ID === 0 || item.Quantity00 > 0)
      : this.ListProduction;
    this.ProductionHeader = List.find((item) => item.ID > 0 && item.Active === true)
      || List.find((item) => item.ID > 0);
    this.BuildDisplayColumnsProduction();
    this.DataSource.paginator?.firstPage();
    this.DataSource.data = List;
  }

  private GetCheckedProductionPlans(): ProductionRow[] {
    return this.DataSource.data.filter((item) => item.ID > 0 && item.IsChecked);
  }

  HasCheckedProductionPlan(): boolean {
    return this.DataSource.data.some((item) => item.ID > 0 && item.IsChecked);
  }

  CreateSPST() {
    const SelectedPlans = this.GetCheckedProductionPlans().filter((item) => item.Active === true);
    if (!SelectedPlans.length) {
      this.NotificationService.warn('Vui lòng chọn ít nhất một Production Plan.');
      return;
    }
    this.Dialog.open(ProductionOrderInfoSPSTComponent, this.GetPreviewDialogConfig(SelectedPlans));
  }

  CreateCuttingOrder() {
    const SelectedProductionPlans = this.GetCheckedProductionPlans();
    if (!SelectedProductionPlans.length) {
      this.NotificationService.warn('Vui lòng chọn ít nhất một dòng Production Plan.');
      return;
    }

    const InactiveCheckedPlan = SelectedProductionPlans.some((item) => item.Active !== true);
    if (InactiveCheckedPlan) {
      this.NotificationService.warn('Production Plan được chọn không hoạt động.');
      return;
    }

    const dialogRef = this.Dialog.open(ProductionOrderInfoLeadNoComponent, this.GetPreviewDialogConfig(SelectedProductionPlans));
    dialogRef.afterClosed().subscribe((IsFileSaved) => {
      if (IsFileSaved) {
        this.ProductionFileSaved.emit();
      }
    });
  }

  private GetPreviewDialogConfig(Plans: ProductionRow[]): MatDialogConfig<ProductionOrderPreviewDialogData> {
    const dialogConfig = new MatDialogConfig<ProductionOrderPreviewDialogData>();
    dialogConfig.disableClose = true;
    dialogConfig.autoFocus = true;
    dialogConfig.width = environment.DialogConfigWidth;
    dialogConfig.data = {
      SelectedProductionPlans: Plans.map((plan) => {
        const DateQuantityGAP = [];
        for (let index = 1; index <= 105; index++) {
          const suffix = index.toString().padStart(2, '0');
          const date = plan[`Date${suffix}`];
          const quantity = plan[`QuantityGAP${suffix}`];
          if (date && quantity > 0) {
            DateQuantityGAP.push({ Date: date, QuantityGAP: quantity });
          }
        }
        const planBOMID = Number(plan.BOMID);
        return {
          ID: plan.ID,
          FinishGoods: plan.MaterialCode,
          ECN: plan.BOMECN,
          BOMID: planBOMID > 0 ? planBOMID : null,
          BOMECNVersion: plan.BOMECNVersion ?? null,
          DateQuantityGAP,
        };
      }),
    };
    return dialogConfig;
  }

  OnSortChange(sort: Sort): void {
    if (sort.direction && !/^(Date|QuantityActual|QuantityGAP)\d{2,3}$/.test(sort.active)) {
      return;
    }
    this.SortField = sort.direction ? sort.active : '';
    this.SortDirection = sort.direction;
    this.ProductionOrderProductionPlanSearch();
  }

  IsAllChecked(): boolean {
    const list = this.DataSource.data.filter((item) => item.ID > 0);
    return list.length > 0 && list.every((item: any) => item.IsChecked);
  }

  SetAllChecked(isChecked: boolean): void {
    this.DataSource.data.filter((item) => item.ID > 0).forEach((item) => (item.IsChecked = isChecked));
  }

  private BuildDisplayColumnsProduction() {
    const columns = ['Check', 'No', 'MaterialCode', 'ID', 'BOMECN', 'BOMECNVersion', 'CategoryDepartmentName', 'Quantity00'];
    const DateColumns: string[] = [];
    const FormData = this.ListProduction.find((item) => item.ID === 0);
    if (FormData) {
      for (let i = 1; i <= 105; i++) {
        const indexString = i.toString().padStart(2, '0');
        if (FormData[`Quantity${indexString}`] > 0) {
          DateColumns.push(`Date${indexString}`, `QuantityActual${indexString}`, `QuantityGAP${indexString}`);
        }
      }
    }
    this.DisplayColumnsProduction = [...columns, ...DateColumns, 'UpdateDate', 'UpdateUserName'];
  }

  private SetProductionResult(Result: ProductionOrderProductionResult | null) {
    this.ProductionError = (Result?.StatusCode || 0) >= 400
      ? Result.Message || 'Không tải được dữ liệu Production.'
      : '';
    this.ListProduction = (Result?.List || []).map((Plan) => ({
      ...Plan,
      IsChecked: false,
    }));
    this.ProductionCount = this.ListProduction.filter((item) => item.ID > 0).length;
    this.UpdateProductionTable();
  }
}
