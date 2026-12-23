import { Component, OnDestroy, OnInit } from '@angular/core';
import { PageEvent } from '@angular/material/paginator';
import { Sort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { Subscription } from 'rxjs';
import { LanguageService } from 'src/app/shared/Language.service';
import { OpenWindowByURL } from 'src/app/shared/PopupWindow.service';
import { AnnualLeaveWorkerRequestService } from 'src/app/shared/RD/AnnualLeaveWorkerRequest.service';
import { AnnualLeaveWorkerRequestListItem, AnnualLeaveWorkerRequestSortField } from 'src/app/shared/RD/AnnualLeaveWorkerRequest.model';

@Component({
  selector: 'app-annual-leave-worker',
  templateUrl: './annual-leave-worker.component.html',
  styleUrls: ['./annual-leave-worker.component.css'],
})
export class AnnualLeaveWorkerComponent implements OnInit, OnDestroy {
  DisplayColumns = [
    'No', 'Id', 'RequestCode', 'CreatedByName', 'CreatedByDepartment',
    'WorkerDepartments', 'EmployeeCount', 'Status', 'CreatedDate', 'Actions',
  ];
  DataSource = new MatTableDataSource<AnnualLeaveWorkerRequestListItem>();
  FromDate = '';
  ToDate = '';
  DateFilterMode: 'created' | 'period' = 'created';
  SearchString = '';
  SortBy: AnnualLeaveWorkerRequestSortField = 'CreatedDate';
  SortDirection: 'asc' | 'desc' = 'desc';
  PageIndex = 0;
  PageSize = 10;
  TotalCount = 0;
  IsShowLoading = false;
  IsExporting = false;
  IsCreating = false;
  private IsDestroyed = false;
  private ExportSubscription?: Subscription;
  ErrorKey = '';
  ErrorMessage = '';
  ActionMessageKey = '';
  ActionRequestCode = '';
  private AppliedFromDate = '';
  private AppliedToDate = '';
  private AppliedDateFilterMode: 'created' | 'period' = 'created';
  private AppliedSearchString = '';
  private ListSubscription?: Subscription;
  private DeleteSubscription?: Subscription;
  DeletingApprovalRequestId = 0;
  private readonly OnFormMessage = (event: MessageEvent): void => {
    if (event.origin !== window.location.origin) return;
    if (!event.data || event.data.type !== 'AnnualLeaveWorkerChanged') return;
    this.Search();
  };

  constructor(private AnnualLeaveWorkerRequestService: AnnualLeaveWorkerRequestService,
    private LanguageService: LanguageService) {}

  ngOnInit(): void {
    window.addEventListener('message', this.OnFormMessage);
    const today = new Date();
    this.SetDefaultDateRange(today);
    this.Search();
  }

  ngOnDestroy(): void {
    this.IsDestroyed = true;
    window.removeEventListener('message', this.OnFormMessage);
    this.ExportSubscription?.unsubscribe();
    this.ListSubscription?.unsubscribe();
    this.DeleteSubscription?.unsubscribe();
  }

  Search(): void {
    if (this.FromDate && this.ToDate && this.FromDate > this.ToDate) {
      this.ErrorKey = 'annual-leave-worker.invalidDateRange';
      return;
    }
    this.ErrorKey = '';
    this.ActionMessageKey = '';
    this.AppliedFromDate = this.FromDate;
    this.AppliedToDate = this.ToDate;
    this.AppliedDateFilterMode = this.DateFilterMode;
    this.AppliedSearchString = this.SearchString;
    this.PageIndex = 0;
    this.LoadList();
  }

  ResetFilters(): void {
    this.SetDefaultDateRange(new Date());
    this.DateFilterMode = 'created';
    this.SearchString = '';
    this.SortBy = 'CreatedDate';
    this.SortDirection = 'desc';
    this.Search();
  }

  SortChange(sort: Sort): void {
    if (!sort.direction) return;
    this.SortBy = sort.active as AnnualLeaveWorkerRequestSortField;
    this.SortDirection = sort.direction;
    this.PageIndex = 0;
    this.LoadList();
  }

  PageChange(event: PageEvent): void {
    this.PageIndex = event.pageIndex;
    this.PageSize = event.pageSize;
    this.LoadList();
  }

  ShowMockAction(action: 'create' | 'open' | 'export', row?: AnnualLeaveWorkerRequestListItem): void {
    if (action === 'export') {
      this.ExportExcel();
      return;
    }
    if (action === 'create') {
      this.CreateDraftPopup();
      return;
    }
  }

  DeleteDraft(row: AnnualLeaveWorkerRequestListItem): void {
    if (!row || row.ApprovalRequestId <= 0 || row.Status !== 'Draft' || this.DeletingApprovalRequestId > 0) return;
    const confirmed = window.confirm(this.LanguageService.TranslateService.instant('annual-leave-worker.confirmDeleteDraft', { code: row.RequestCode }));
    if (!confirmed) return;

    this.DeleteSubscription?.unsubscribe();
    this.DeletingApprovalRequestId = row.ApprovalRequestId;
    this.DeleteSubscription = this.AnnualLeaveWorkerRequestService.DeleteDraftAsync(row.ApprovalRequestId).subscribe(() => {
      this.DeletingApprovalRequestId = 0;
      this.Search();
    }, error => {
      this.DeletingApprovalRequestId = 0;
      this.ErrorKey = '';
      this.ErrorMessage = typeof error?.error?.Message === 'string'
        ? error.error.Message : this.LanguageService.TranslateService.instant('annual-leave-worker.deleteFailed');
    });
  }

  GetDetailUrl(approvalRequestId: number): string {
    return `${window.location.href.split('#')[0]}#/AnnualLeaveWorker/Detail/${approvalRequestId}`;
  }

  OpenEdit(row?: AnnualLeaveWorkerRequestListItem): void {
    if (!row || row.ApprovalRequestId <= 0) return;
    const baseUrl = window.location.href.split('#')[0];
    const popup = OpenWindowByURL(`${baseUrl}#/AnnualLeaveWorker/Detail/${row.ApprovalRequestId}`, 0, 100);
    if (!popup) {
      this.ErrorKey = 'annual-leave-worker.popupBlocked';
      this.ErrorMessage = '';
    }
  }

  private CreateDraftPopup(): void {
    if (this.IsCreating || this.IsShowLoading) return;
    // Mở cửa sổ ngay trong sự kiện click để trình duyệt không chặn popup trong lúc chờ API.
    const popup = OpenWindowByURL('about:blank', 0, 100);
    if (!popup) {
      this.ErrorKey = 'annual-leave-worker.popupBlocked';
      this.ErrorMessage = '';
      return;
    }

    this.IsCreating = true;
    this.ErrorKey = '';
    this.ErrorMessage = '';
    this.ActionMessageKey = '';
    try {
      popup.document.body.innerHTML = '<p style="font-family:sans-serif;padding:24px">Đang tạo nháp phiếu...</p>';
    } catch { /* about:blank cùng origin; bỏ qua nếu trình duyệt chưa sẵn sàng */ }

    this.AnnualLeaveWorkerRequestService.CreateDraftAsync().subscribe(result => {
      this.IsCreating = false;
      if (!result || result.StatusCode !== 200 || result.ApprovalRequestId <= 0 || result.WorkerRequestId <= 0) {
        popup.close();
        this.ErrorKey = 'annual-leave-worker.createDraftFailed';
        this.ErrorMessage = result?.Message || '';
        return;
      }
      // Chuyển thông tin nháp thật sang popup; Không resolve ID trong mock store.
      sessionStorage.setItem(`annualLeaveWorkerDraft_${result.ApprovalRequestId}`, JSON.stringify(result));
      const baseUrl = window.location.href.split('#')[0];
      popup.location.href = `${baseUrl}#/AnnualLeaveWorker/Detail/${result.ApprovalRequestId}`;
      this.ActionRequestCode = '';
      this.ActionMessageKey = '';
      this.Search();
    }, error => {
      this.IsCreating = false;
      popup.close();
      this.ErrorKey = 'annual-leave-worker.createDraftFailed';
      this.ErrorMessage = typeof error?.error?.Message === 'string' ? error.error.Message : '';
    });
  }

  private SetDefaultDateRange(today: Date): void {
    const fromDate = new Date(today.getFullYear(), today.getMonth(), today.getDate() - 30);
    this.FromDate = this.FormatDate(fromDate);
    this.ToDate = this.FormatDate(today);
  }

  private ExportExcel(): void {
    if (this.IsExporting || this.IsShowLoading) return;
    this.IsExporting = true;
    this.ErrorKey = '';
    this.ErrorMessage = '';
    this.ActionMessageKey = '';
    this.ExportSubscription = this.AnnualLeaveWorkerRequestService.ExportExcelAsync({
      Page: 1, PageSize: this.PageSize,
      FromDate: this.AppliedFromDate || null, ToDate: this.AppliedToDate || null,
      DateFilterMode: this.AppliedDateFilterMode, Search: this.AppliedSearchString,
      SortBy: this.SortBy, SortDirection: this.SortDirection
    }, this.LanguageService.Language).subscribe(response => {
      this.IsExporting = false;
      if (!response.body || response.body.size === 0) {
        this.ErrorKey = 'annual-leave-worker.exportFailed';
        return;
      }
      const disposition = response.headers.get('Content-Disposition');
      const fileName = disposition?.match(/filename="?([^";]+)"?/i)?.[1] || 'AnnualLeaveWorker.xlsx';
      const url = URL.createObjectURL(response.body);
      const link = document.createElement('a');
      link.href = url;
      link.download = fileName;
      document.body.appendChild(link);
      link.click();
      link.remove();
      setTimeout(() => URL.revokeObjectURL(url), 1000);
    }, async error => {
      let body = error.error;
      if (body instanceof Blob) {
        try { body = JSON.parse(await body.text()); } catch { body = null; }
      }
      if (this.IsDestroyed) return;
      this.IsExporting = false;
      if (typeof body?.Message === 'string' && body.Message.trim()) this.ErrorMessage = body.Message;
      else this.ErrorKey = 'annual-leave-worker.exportFailed';
    });
  }

  private LoadList(): void {
    this.ListSubscription?.unsubscribe();
    this.IsShowLoading = true;
    this.ErrorKey = '';
    this.ErrorMessage = '';
    this.DataSource.data = [];
    this.TotalCount = 0;
    this.ListSubscription = this.AnnualLeaveWorkerRequestService.GetListAsync({
        Page: this.PageIndex + 1,
        PageSize: this.PageSize,
        FromDate: this.AppliedFromDate || null,
        ToDate: this.AppliedToDate || null,
        DateFilterMode: this.AppliedDateFilterMode,
        Search: this.AppliedSearchString,
        SortBy: this.SortBy,
        SortDirection: this.SortDirection,
      }).subscribe(result => {
        this.DataSource.data = result.Items;
        this.TotalCount = result.TotalCount;
        this.PageIndex = result.Page - 1;
        this.PageSize = result.PageSize;
        this.IsShowLoading = false;
      }, error => {
        const message = error.error?.Message;
        if (typeof message === 'string' && message.trim()) this.ErrorMessage = message;
        else this.ErrorKey = 'annual-leave-worker.loadFailed';
        this.IsShowLoading = false;
      });
  }

  private FormatDate(date: Date): string {
    return `${date.getFullYear()}-${('0' + (date.getMonth() + 1)).slice(-2)}-${('0' + date.getDate()).slice(-2)}`;
  }
}
