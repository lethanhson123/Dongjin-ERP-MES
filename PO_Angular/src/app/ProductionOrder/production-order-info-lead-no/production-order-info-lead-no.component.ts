import { AfterViewInit, Component, Inject, OnDestroy, ViewChild } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { Subscription } from 'rxjs';
import { finalize } from 'rxjs/operators';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { ProductionOrderService } from 'src/app/shared/ERP/ProductionOrder.service';
import { ProductionOrderPreviewDialogData } from 'src/app/shared/ERP/ProductionOrderProductionPlan.model';
import { ProductionOrderCuttingOrder } from 'src/app/shared/ERP/ProductionOrderCuttingOrder.model';
import { ProductionOrderCuttingOrderService } from 'src/app/shared/ERP/ProductionOrderCuttingOrder.service';
import { ProductionOrderSPSTOrderService } from 'src/app/shared/ERP/ProductionOrderSPSTOrder.service';

@Component({
  selector: 'app-production-order-info-lead-no',
  templateUrl: './production-order-info-lead-no.component.html',
  styleUrls: ['./production-order-info-lead-no.component.css'],
  providers: [ProductionOrderCuttingOrderService],
})
export class ProductionOrderInfoLeadNoComponent implements AfterViewInit, OnDestroy {
  @ViewChild('ProductionOrderCuttingOrderSort') ProductionOrderCuttingOrderSort: MatSort;
  @ViewChild('ProductionOrderCuttingOrderPaginator') ProductionOrderCuttingOrderPaginator: MatPaginator;
  ERPURL: string = environment.ERPURL;
  IsShowLoading: boolean = false;
  IsFileSaved: boolean = false;
  IsShowProductionPlan: boolean = false;
  LeadNoDisplayColumns: string[] = ['No', 'WorkOrder', 'Code', 'BOMECN01', 'MaterialCode01', 'MaterialCode', 'Project', 'QuantityTotal', 'Quantity', 'CurrentLeads', 'CTLeads', 'CTLeadsPr', 'Group', 'Print', 'Date', 'Machine', 'BundleSize', 'HookRack', 'Wire', 'T1Dir', 'Term1', 'Strip1', 'Seal1', 'CCHW1', 'ICHW1', 'T2Dir', 'Term2', 'Strip2', 'Seal2', 'CCHW2', 'ICHW2', 'SPST'];
  private PreviewCache = new Map<string, ProductionOrderCuttingOrder[]>();
  private SelectedDateKeys = new Set<string>();
  private PendingDateKeys = new Set<string>();
  private FailedDateKeys = new Set<string>();
  private PreviewRequests = new Subscription();
  ListDateQuantityGAPDistinct: { Date: Date; DateKey: string }[] = [];

  constructor(
    public Dialog: MatDialog,
    public DialogRef: MatDialogRef<ProductionOrderInfoLeadNoComponent>,
    @Inject(MAT_DIALOG_DATA) public DialogData: ProductionOrderPreviewDialogData,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,
    public ProductionOrderService: ProductionOrderService,
    public ProductionOrderCuttingOrderService: ProductionOrderCuttingOrderService,
    public ProductionOrderSPSTOrderService: ProductionOrderSPSTOrderService,
  ) {
    console.info('[ProductionBOM][Lead-No] BOM từ tab Production', this.DialogData.SelectedProductionPlans
      .map(({ ID, FinishGoods, ECN, BOMID, BOMECNVersion }) => ({ ID, FinishGoods, ECN, BOMID, BOMECNVersion })));
    this.ProductionOrderCuttingOrderService.BaseParameter.Active = true;
    this.ProductionOrderCuttingOrderService.List = [];
    this.ProductionOrderCuttingOrderService.ListParent = [];
    this.ProductionOrderCuttingOrderService.ListFilter = [];
    this.ProductionOrderCuttingOrderService.DataSource = new MatTableDataSource(this.ProductionOrderCuttingOrderService.ListFilter);
    this.ListDateQuantityGAPDistinct = this.GetListDateQuantityGAPDistinct();
  }

  ngAfterViewInit(): void {
    this.ProductionOrderCuttingOrderService.DataSource.sort = this.ProductionOrderCuttingOrderSort;
    this.ProductionOrderCuttingOrderService.DataSource.paginator = this.ProductionOrderCuttingOrderPaginator;
  }

  ngOnDestroy(): void {
    this.PreviewRequests.unsubscribe();
  }

  ProductionOrderCuttingOrderDate(DateKey: string) {
    if (this.IsShowLoading || !this.ListDateQuantityGAPDistinct.some((item) => item.DateKey === DateKey)) {
      return;
    }
    if (this.SelectedDateKeys.delete(DateKey)) {
      this.FailedDateKeys.delete(DateKey);
    } else {
      this.SelectedDateKeys.add(DateKey);
      this.LoadPreviewDate(DateKey);
    }

    this.ProductionOrderCuttingOrderService.BaseParameter.SearchString = '';
    this.UpdatePreviewRows();
    this.ProductionOrderCuttingOrderSearch();
    this.ProductionOrderCuttingOrderPaginator?.firstPage();
  }

  GetListDateQuantityGAPDistinct(): { Date: Date; DateKey: string }[] {
    const ListResult: { Date: Date; DateKey: string }[] = [];
    (this.DialogData?.SelectedProductionPlans || []).forEach((plan) => {
      (plan.DateQuantityGAP || []).forEach((item) => {
        const DateSource = item.Date;
        const DateParts = typeof DateSource === 'string' && /^(\d{4})-(\d{2})-(\d{2})(?:T|$)/.exec(DateSource);
        // Ngày kế hoạch lấy theo giá trị lịch từ API, không đổi theo múi giờ của trình duyệt.
        const DateValue = DateParts
          ? new Date(Number(DateParts[1]), Number(DateParts[2]) - 1, Number(DateParts[3]))
          : new Date(DateSource);
        if (isNaN(DateValue.getTime())) {
          return;
        }
        const DateKey = DateValue.getFullYear() + '-' + (DateValue.getMonth() + 1).toString().padStart(2, '0') + '-' + DateValue.getDate().toString().padStart(2, '0');
        if (ListResult.some((o) => o.DateKey === DateKey)) {
          return;
        }
        ListResult.push({ Date: DateValue, DateKey: DateKey });
      });
    });
    return ListResult.sort((a, b) => a.DateKey.localeCompare(b.DateKey));
  }

  IsSelectedDate(DateKey: string): boolean {
    return this.SelectedDateKeys.has(DateKey);
  }

  get IsPreviewLoading(): boolean {
    return Array.from(this.SelectedDateKeys).some((DateKey) => this.PendingDateKeys.has(DateKey));
  }

  get PreviewFailedDates(): string {
    return Array.from(this.FailedDateKeys).sort().join(', ');
  }

  get CanUsePreview(): boolean {
    return !this.IsShowLoading && !this.IsPreviewLoading && this.FailedDateKeys.size === 0
      && this.ProductionOrderCuttingOrderService.List.length > 0;
  }

  CloseModal() {
    this.DialogRef.close(this.IsFileSaved);
  }

  ProductionOrderCuttingOrderSearch() {
    const Parameter = this.ProductionOrderCuttingOrderService.BaseParameter;
    Parameter.SearchString = (Parameter.SearchString || '').trim();
    this.ProductionOrderCuttingOrderService.DataSource.filter = Parameter.SearchString.toLowerCase();
  }

  private LoadPreviewDate(DateKey: string) {
    if (this.PreviewCache.has(DateKey) || this.PendingDateKeys.has(DateKey)) {
      return;
    }
    const ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
    const ListID = (this.DialogData?.SelectedProductionPlans || []).map((plan) => plan.ID);
    this.PendingDateKeys.add(DateKey);
    this.PreviewRequests.add(this.ProductionOrderCuttingOrderService.PreviewByParentID_DateToListAsync(
      ParentID, ListID, DateKey,
    ).subscribe(
      (res) => {
        const Result = res as BaseResult;
        if (Result.StatusCode === 200) {
          this.PreviewCache.set(DateKey, (Result.List || []) as ProductionOrderCuttingOrder[]);
        }
        this.FinishPreviewDate(DateKey);
      },
      () => this.FinishPreviewDate(DateKey),
    ));
  }

  private FinishPreviewDate(DateKey: string) {
    this.PendingDateKeys.delete(DateKey);
    if (this.SelectedDateKeys.has(DateKey)) {
      if (!this.PreviewCache.has(DateKey)) {
        this.FailedDateKeys.add(DateKey);
      }
      this.UpdatePreviewRows();
    }
  }

  private UpdatePreviewRows() {
    const List: ProductionOrderCuttingOrder[] = [];
    Array.from(this.SelectedDateKeys).sort().forEach((DateKey) => {
      (this.PreviewCache.get(DateKey) || []).forEach((item) => List.push(item));
    });
    const Service = this.ProductionOrderCuttingOrderService;
    Service.List = List;
    Service.ListParent = List;
    Service.DataSource.data = List;
    Service.Filter001 = this.DownloadService.GetListFilter(List.filter((item) => item.MaterialCode01 != null), 'MaterialCode01');
    Service.Filter002 = this.DownloadService.GetListFilter(List.filter((item) => item.MaterialCode != null), 'MaterialCode');
    Service.Filter003 = this.DownloadService.GetListFilter(List.filter((item) => item.BOMECN01 != null), 'BOMECN01');
  }

  ProductionOrderCuttingOrderDataSource() {
    this.ProductionOrderCuttingOrderService.DataSource = new MatTableDataSource(this.ProductionOrderCuttingOrderService.ListParent);
    this.ProductionOrderCuttingOrderService.DataSource.sort = this.ProductionOrderCuttingOrderSort;
    this.ProductionOrderCuttingOrderService.DataSource.paginator = this.ProductionOrderCuttingOrderPaginator;
  }

  ProductionOrderCuttingOrderFilter001Change() {
    this.ProductionOrderCuttingOrderService.ListParent = this.ProductionOrderCuttingOrderService.List;
    const List = this.ProductionOrderCuttingOrderService.Filter001.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.ProductionOrderCuttingOrderService.ListParent = this.ProductionOrderCuttingOrderService.List.filter((o) => o.MaterialCode01 && List.includes(o.MaterialCode01.toString()));
    }
    this.ProductionOrderCuttingOrderDataSource();
  }

  ProductionOrderCuttingOrderFilter002Change() {
    this.ProductionOrderCuttingOrderService.ListParent = this.ProductionOrderCuttingOrderService.List;
    const List = this.ProductionOrderCuttingOrderService.Filter002.filter((o) => o.Active == true).map((item) => item.Name);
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
    const List = this.ProductionOrderCuttingOrderService.Filter003.filter((o) => o.Active == true).map((item) => item.Name);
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

  ProductionOrderCuttingOrderDownload() {
    if (!this.CanUsePreview) {
      return;
    }
    this.IsShowLoading = true;
    this.ProductionOrderCuttingOrderService.BaseParameter.List = this.ProductionOrderCuttingOrderService.List;
    this.ProductionOrderCuttingOrderService.ExportPreviewToExcelAsync().pipe(
      finalize(() => { this.IsShowLoading = false; }),
    ).subscribe(
      (res) => {
        const url = (res as BaseResult).Message;
        window.open(url, '_blank');
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
    );
  }

  ProductionOrderCuttingOrderSyncMES() {
    if (!this.CanUsePreview) {
      return;
    }
    this.IsShowLoading = true;
    this.ProductionOrderCuttingOrderService.BaseParameter.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
    this.ProductionOrderCuttingOrderService.BaseParameter.List = this.ProductionOrderCuttingOrderService.List;
    this.ProductionOrderCuttingOrderService.ExportPreviewToExcelAndSaveFileAsync().subscribe(
      (res) => {
        const ExportResult = res as BaseResult;
        if (ExportResult.StatusCode !== 200) {
          this.NotificationService.warn(ExportResult.Message || environment.SaveNotSuccess);
          this.IsShowLoading = false;
          return;
        }

        this.IsFileSaved = true;
        const FileID = ExportResult.BaseModel?.ID;
        this.ProductionOrderCuttingOrderService.BaseParameter.GeneralID = FileID;
        this.ProductionOrderCuttingOrderService.SyncMESByParentID_DateToListAsync20261210().pipe(
          finalize(() => { this.IsShowLoading = false; }),
        ).subscribe(
          (syncRes) => {
            const SyncResult = syncRes as BaseResult;
            if (SyncResult.StatusCode === 200) {
              this.IsFileSaved = true;
              this.NotificationService.warn(environment.SaveSuccess);
              this.CloseModal();
            } else {
              this.IsFileSaved = true;
              this.NotificationService.warn(SyncResult.Message || 'Đồng bộ MES không thành công. File export và lịch sử đã được lưu.');
            }
          },
          () => {
            this.IsFileSaved = true;
            this.NotificationService.warn('Đồng bộ MES không thành công. File export và lịch sử đã được lưu.');
          },
        );
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
        this.IsShowLoading = false;
      },
    );
  }
}
