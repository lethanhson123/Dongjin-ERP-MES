import { AfterViewInit, Component, Inject, OnDestroy, ViewChild } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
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
import { ProductionOrderSPSTOrder } from 'src/app/shared/ERP/ProductionOrderSPSTOrder.model';
import { ProductionOrderSPSTOrderService } from 'src/app/shared/ERP/ProductionOrderSPSTOrder.service';

@Component({
  selector: 'app-production-order-info-spst',
  templateUrl: './production-order-info-spst.component.html',
  styleUrls: ['./production-order-info-spst.component.css'],
  providers: [ProductionOrderSPSTOrderService],
})
export class ProductionOrderInfoSPSTComponent implements AfterViewInit, OnDestroy {
  @ViewChild('ProductionOrderSPSTOrderSort') ProductionOrderSPSTOrderSort: MatSort;
  @ViewChild('ProductionOrderSPSTOrderPaginator') ProductionOrderSPSTOrderPaginator: MatPaginator;
  ERPURL: string = environment.ERPURL;
  IsShowLoading: boolean = false;
  IsShowProductionPlan: boolean = false;
  SPSTDisplayColumns: string[] = ['No', 'WorkOrder', 'Code', 'BOMECN01', 'MaterialCode01', 'MaterialCode', 'QuantityTotal', 'Quantity', 'Machine', 'BundleSize', 'Date', 'SPST'];
  private PreviewCache = new Map<string, ProductionOrderSPSTOrder[]>();
  private SelectedDateKeys = new Set<string>();
  private PendingDateKeys = new Set<string>();
  private FailedDateKeys = new Set<string>();
  private PreviewRequests = new Subscription();
  IsLoadingDateSuggestions = false;
  IsDateSuggestionsFailed = false;
  ListDateQuantityGAPDistinct: { Date: Date; DateKey: string }[] = [];
  ListDateQuantityGAPCandidate: { Date: Date; DateKey: string }[] = [];

  constructor(
    public DialogRef: MatDialogRef<ProductionOrderInfoSPSTComponent>,
    @Inject(MAT_DIALOG_DATA) public DialogData: ProductionOrderPreviewDialogData,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,
    public ProductionOrderService: ProductionOrderService,
    public ProductionOrderSPSTOrderService: ProductionOrderSPSTOrderService,
  ) {
    console.info('[ProductionBOM][SP/ST] BOM từ tab Production', this.DialogData.SelectedProductionPlans
      .map(({ ID, FinishGoods, ECN, BOMID, BOMECNVersion }) => ({ ID, FinishGoods, ECN, BOMID, BOMECNVersion })));
    this.ProductionOrderSPSTOrderService.BaseParameter.Active = true;
    this.ProductionOrderSPSTOrderService.List = [];
    this.ProductionOrderSPSTOrderService.ListParent = [];
    this.ProductionOrderSPSTOrderService.ListFilter = [];
    this.ProductionOrderSPSTOrderService.DataSource = new MatTableDataSource(this.ProductionOrderSPSTOrderService.ListFilter);
    this.ListDateQuantityGAPCandidate = this.GetListDateQuantityGAPDistinct();
  }

  ngAfterViewInit(): void {
    this.ProductionOrderSPSTOrderService.DataSource.sort = this.ProductionOrderSPSTOrderSort;
    this.ProductionOrderSPSTOrderService.DataSource.paginator = this.ProductionOrderSPSTOrderPaginator;
    setTimeout(() => this.LoadDateSuggestions());
  }

  ngOnDestroy(): void {
    this.PreviewRequests.unsubscribe();
  }

  ProductionOrderSPSTOrderDate(DateKey: string) {
    if (this.IsShowLoading || !this.ListDateQuantityGAPDistinct.some((item) => item.DateKey === DateKey)) {
      return;
    }
    if (this.SelectedDateKeys.delete(DateKey)) {
      this.FailedDateKeys.delete(DateKey);
    } else {
      this.SelectedDateKeys.add(DateKey);
      this.LoadPreviewDate(DateKey);
    }

    this.ProductionOrderSPSTOrderService.BaseParameter.SearchString = '';
    this.UpdatePreviewRows();
    this.ProductionOrderSPSTOrderSearch();
    this.ProductionOrderSPSTOrderPaginator?.firstPage();
  }

  GetListDateQuantityGAPDistinct(): { Date: Date; DateKey: string }[] {
    const ListResult: { Date: Date; DateKey: string }[] = [];
    (this.DialogData?.SelectedProductionPlans || []).forEach((plan) => {
      (plan.DateQuantityGAP || []).forEach((item) => {
        const DateKey = this.GetDateKey(item.Date);
        if (!DateKey || ListResult.some((o) => o.DateKey === DateKey)) {
          return;
        }
        const [Year, Month, Day] = DateKey.split('-').map(Number);
        ListResult.push({ Date: new Date(Year, Month - 1, Day), DateKey });
      });
    });
    return ListResult.sort((a, b) => a.DateKey.localeCompare(b.DateKey));
  }

  private GetDateKey(DateValue: string | Date): string {
    // Giữ ngày lịch từ API khi đối chiếu các ngày gợi ý, không đổi theo múi giờ trình duyệt.
    if (typeof DateValue === 'string') {
      return /^(\d{4}-\d{2}-\d{2})(?:T|$)/.exec(DateValue)?.[1] || '';
    }
    if (!DateValue || isNaN(DateValue.getTime())) {
      return '';
    }
    return DateValue.getFullYear() + '-' + (DateValue.getMonth() + 1).toString().padStart(2, '0') + '-' + DateValue.getDate().toString().padStart(2, '0');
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
      && this.ProductionOrderSPSTOrderService.List.length > 0;
  }

  CloseModal() {
    this.DialogRef.close();
  }

  ProductionOrderSPSTOrderSearch() {
    const Parameter = this.ProductionOrderSPSTOrderService.BaseParameter;
    Parameter.SearchString = (Parameter.SearchString || '').trim();
    this.ProductionOrderSPSTOrderService.DataSource.filter = Parameter.SearchString.toLowerCase();
  }

  LoadDateSuggestions() {
    if (this.PreviewRequests.closed || this.IsLoadingDateSuggestions || !this.ListDateQuantityGAPCandidate.length) {
      return;
    }
    const DateKey = this.ListDateQuantityGAPCandidate[0].DateKey;
    this.IsLoadingDateSuggestions = true;
    this.IsDateSuggestionsFailed = false;
    this.PreviewRequests.add(this.RequestPreview(DateKey).pipe(
      finalize(() => { this.IsLoadingDateSuggestions = false; }),
    ).subscribe(
      (res) => {
        const Result = res as BaseResult;
        if (Result.StatusCode !== 200) {
          this.IsDateSuggestionsFailed = true;
          return;
        }
        const ValidDateKeys = new Set((Result.List01 || []).map((item) => this.GetDateKey(item.Date)));
        this.ListDateQuantityGAPDistinct = this.ListDateQuantityGAPCandidate.filter((item) => ValidDateKeys.has(item.DateKey));
        if (ValidDateKeys.has(DateKey)) {
          this.PreviewCache.set(DateKey, (Result.List || []) as ProductionOrderSPSTOrder[]);
        }
      },
      () => { this.IsDateSuggestionsFailed = true; },
    ));
  }

  private RequestPreview(DateKey: string) {
    const ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
    const ListID = (this.DialogData?.SelectedProductionPlans || []).map((plan) => plan.ID);
    return this.ProductionOrderSPSTOrderService.PreviewByParentID_DateToListAsync20261215(ParentID, ListID, DateKey);
  }

  private LoadPreviewDate(DateKey: string) {
    if (this.PreviewCache.has(DateKey) || this.PendingDateKeys.has(DateKey)) {
      return;
    }
    this.PendingDateKeys.add(DateKey);
    this.PreviewRequests.add(this.RequestPreview(DateKey).subscribe(
      (res) => {
        const Result = res as BaseResult;
        if (Result.StatusCode === 200) {
          this.PreviewCache.set(DateKey, (Result.List || []) as ProductionOrderSPSTOrder[]);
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
    const List: ProductionOrderSPSTOrder[] = [];
    Array.from(this.SelectedDateKeys).sort().forEach((DateKey) => {
      (this.PreviewCache.get(DateKey) || []).forEach((item) => List.push(item));
    });
    const Service = this.ProductionOrderSPSTOrderService;
    Service.List = List;
    Service.ListParent = List;
    Service.DataSource.data = List;
    Service.Filter001 = this.DownloadService.GetListFilter(List.filter((item) => item.MaterialCode01 != null), 'MaterialCode01');
    Service.Filter002 = this.DownloadService.GetListFilter(List.filter((item) => item.MaterialCode != null), 'MaterialCode');
    Service.Filter003 = this.DownloadService.GetListFilter(List.filter((item) => item.BOMECN01 != null), 'BOMECN01');
  }

  ProductionOrderSPSTOrderDataSource() {
    this.ProductionOrderSPSTOrderService.DataSource = new MatTableDataSource(this.ProductionOrderSPSTOrderService.ListParent);
    this.ProductionOrderSPSTOrderService.DataSource.sort = this.ProductionOrderSPSTOrderSort;
    this.ProductionOrderSPSTOrderService.DataSource.paginator = this.ProductionOrderSPSTOrderPaginator;
  }

  ProductionOrderSPSTOrderFilter001Change() {
    this.ProductionOrderSPSTOrderService.ListParent = this.ProductionOrderSPSTOrderService.List;
    const List = this.ProductionOrderSPSTOrderService.Filter001.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.ProductionOrderSPSTOrderService.ListParent = this.ProductionOrderSPSTOrderService.List.filter((o) => o.MaterialCode01 && List.includes(o.MaterialCode01.toString()));
    }
    this.ProductionOrderSPSTOrderDataSource();
  }

  ProductionOrderSPSTOrderFilter002Change() {
    this.ProductionOrderSPSTOrderService.ListParent = this.ProductionOrderSPSTOrderService.List;
    const List = this.ProductionOrderSPSTOrderService.Filter002.filter((o) => o.Active == true).map((item) => item.Name);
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
    const List = this.ProductionOrderSPSTOrderService.Filter003.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.ProductionOrderSPSTOrderService.ListParent = this.ProductionOrderSPSTOrderService.List.filter((o) => o.BOMECN01 && List.includes(o.BOMECN01.toString()));
    }
    this.ProductionOrderSPSTOrderDataSource();
  }

  ProductionOrderSPSTOrderDownload() {
    if (!this.CanUsePreview) {
      return;
    }
    this.IsShowLoading = true;
    this.ProductionOrderSPSTOrderService.BaseParameter.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
    this.ProductionOrderSPSTOrderService.BaseParameter.List = this.ProductionOrderSPSTOrderService.List;
    this.ProductionOrderSPSTOrderService.ExportPreviewToExcelAsync().pipe(
      finalize(() => { this.IsShowLoading = false; }),
    ).subscribe(
      (res) => {
        const ExportResult = res as BaseResult;
        if (ExportResult.StatusCode !== 200 || !ExportResult.Message) {
          this.NotificationService.warn(ExportResult.Message || environment.SaveNotSuccess);
          return;
        }
        window.open(ExportResult.Message, '_blank');
      },
      () => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
    );
  }

  ProductionOrderSPSTOrderSyncMESC06() {
    if (!this.CanUsePreview) {
      return;
    }

    this.IsShowLoading = true;
    this.ProductionOrderSPSTOrderService.BaseParameter.ParentID = this.ProductionOrderService.BaseParameter.BaseModel.ID;
    this.ProductionOrderSPSTOrderService.BaseParameter.List = this.ProductionOrderSPSTOrderService.List;
    this.ProductionOrderSPSTOrderService.ExportPreviewToExcelAndSaveFileForC06Async().subscribe(
      (res) => {
        const ExportResult = res as BaseResult;
        if (ExportResult.StatusCode !== 200 || !ExportResult.BaseModel?.ID) {
          this.NotificationService.warn(ExportResult.Message || environment.SaveNotSuccess);
          this.IsShowLoading = false;
          return;
        }

        this.ProductionOrderSPSTOrderService.BaseParameter.GeneralID = ExportResult.BaseModel.ID;
        this.ProductionOrderSPSTOrderService.SyncPreviewToMESC06Async().pipe(
          finalize(() => { this.IsShowLoading = false; }),
        ).subscribe(
          (syncRes) => {
            const SyncResult = syncRes as BaseResult;
            if (SyncResult.StatusCode === 200) {
              this.NotificationService.warn(environment.SaveSuccess);
              this.DialogRef.close(true);
              return;
            }
            this.NotificationService.warn(SyncResult.Message || 'Đồng bộ MES C06 không thành công. File export và lịch sử đã được lưu.');
          },
          () => {
            this.NotificationService.warn('Đồng bộ MES C06 không thành công. File export và lịch sử đã được lưu.');
          },
        );
      },
      () => {
        this.NotificationService.warn(environment.SaveNotSuccess);
        this.IsShowLoading = false;
      },
    );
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

}
