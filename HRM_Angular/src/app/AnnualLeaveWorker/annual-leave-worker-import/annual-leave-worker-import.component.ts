import { Component, Inject, OnDestroy } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { Subscription } from 'rxjs';
import { LanguageService } from 'src/app/shared/Language.service';
import { AnnualLeaveWorkerExcelRow, AnnualLeaveWorkerExcelValidationResult } from 'src/app/shared/RD/AnnualLeaveWorkerRequest.model';
import { AnnualLeaveWorkerRequestService } from 'src/app/shared/RD/AnnualLeaveWorkerRequest.service';
import { CalculateAnnualLeaveWorkerDays } from '../annual-leave-worker-form.model';

@Component({
  selector: 'app-annual-leave-worker-import',
  templateUrl: './annual-leave-worker-import.component.html',
  styleUrls: ['./annual-leave-worker-import.component.css'],
})
export class AnnualLeaveWorkerImportComponent implements OnDestroy {
  ImportFile: File | null = null;
  ImportResult: AnnualLeaveWorkerExcelValidationResult | null = null;
  ImportError = '';
  IsValidatingImport = false;
  IsApplyingImport = false;
  IsDownloadingTemplate = false;
  IsDragOver = false;
  private ImportSubscription: Subscription;
  private TemplateSubscription: Subscription;
  private IsImportCancelled = false;

  constructor(
    @Inject(MAT_DIALOG_DATA) private Data: { ApprovalRequestId: number; CompanyId: number },
    private DialogRef: MatDialogRef<AnnualLeaveWorkerImportComponent, AnnualLeaveWorkerExcelRow[]>,
    private RequestService: AnnualLeaveWorkerRequestService,
    private LanguageService: LanguageService,
  ) {}

  ngOnDestroy(): void {
    this.ImportSubscription?.unsubscribe();
    this.TemplateSubscription?.unsubscribe();
  }

  Close(): void {
    if (!this.IsApplyingImport) this.DialogRef.close();
  }

  Invalidate(): void {
    this.IsImportCancelled = true;
    this.Close();
  }

  ImportFileChanged(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.SelectImportFile(input.files?.[0] || null, input, true);
  }

  OpenFilePicker(input: HTMLInputElement): void {
    if (!this.IsApplyingImport) input.click();
  }

  DragOver(event: DragEvent): void {
    event.preventDefault();
    if (!this.IsApplyingImport) this.IsDragOver = true;
  }

  DragLeave(event: DragEvent): void {
    event.preventDefault();
    this.IsDragOver = false;
  }

  DropFile(event: DragEvent): void {
    event.preventDefault();
    this.IsDragOver = false;
    if (this.IsApplyingImport) return;
    const files = event.dataTransfer?.files;
    if (!files?.length) return;
    if (files.length !== 1) {
      this.SelectImportFile(null);
      this.ShowError('importInvalidFile');
      return;
    }
    this.SelectImportFile(files[0], undefined, true);
  }

  private SelectImportFile(file: File | null, input?: HTMLInputElement, preview = false): void {
    if (this.IsApplyingImport) return;
    this.ImportSubscription?.unsubscribe();
    this.IsValidatingImport = false;
    this.ImportFile = null;
    this.ImportResult = null;
    this.ImportError = '';
    if (file && (!file.name.toLowerCase().endsWith('.xlsx') || file.size === 0 || file.size > 5 * 1024 * 1024)) {
      this.ShowError('importInvalidFile');
      if (input) input.value = '';
      return;
    }
    this.ImportFile = file;
    if (preview && file) this.PreviewImport();
  }

  PreviewImport(): void {
    if (!this.ImportFile || this.IsValidatingImport || this.IsApplyingImport) return;
    this.ImportResult = null;
    this.ImportError = '';
    this.IsValidatingImport = true;
    this.ImportSubscription = this.RequestService.ValidateUploadExcelAsync(
      this.ImportFile, this.Data.ApprovalRequestId, this.Data.CompanyId,
    ).subscribe(result => {
      this.IsValidatingImport = false;
      if (Array.isArray(result?.Rows)) this.ImportResult = result;
      else this.ShowError('importPreviewFailed');
    }, error => {
      this.IsValidatingImport = false;
      this.ShowError('importPreviewFailed', error?.error?.Message);
    });
  }

  get CanApplyImport(): boolean {
    return !!this.ImportFile && this.IsValidResult(this.ImportResult) && !this.IsValidatingImport && !this.IsApplyingImport;
  }

  ApplyImport(): void {
    if (!this.CanApplyImport) return;
    this.IsApplyingImport = true;
    this.DialogRef.disableClose = true;
    this.ImportError = '';
    this.ImportSubscription = this.RequestService.SaveUploadedExcelFileAsync(
      this.ImportFile, this.Data.ApprovalRequestId, this.Data.CompanyId,
    ).subscribe(result => {
      if (this.IsImportCancelled || this.IsValidResult(result)) {
        this.DialogRef.close(this.IsImportCancelled ? undefined : result.Rows);
        return;
      }
      this.IsApplyingImport = false;
      this.DialogRef.disableClose = false;
      this.ImportResult = result;
      this.ShowError('importApplyFailed');
    }, error => {
      if (this.IsImportCancelled) {
        this.DialogRef.close();
        return;
      }
      this.IsApplyingImport = false;
      this.DialogRef.disableClose = false;
      this.ImportResult = null;
      this.ShowError('importApplyFailed', error?.error?.Message);
    });
  }

  DownloadTemplate(): void {
    if (this.IsDownloadingTemplate || this.IsApplyingImport) return;
    this.IsDownloadingTemplate = true;
    this.ImportError = '';
    this.TemplateSubscription = this.RequestService.DownloadTemplateAsync().subscribe(response => {
      this.IsDownloadingTemplate = false;
      if (!response.body?.size) {
        this.ShowError('templateDownloadFailed');
        return;
      }
      const downloadUrl = window.URL.createObjectURL(response.body);
      const link = document.createElement('a');
      link.href = downloadUrl;
      link.download = 'AnnualLeaveWorker_Template.xlsx';
      link.click();
      setTimeout(() => window.URL.revokeObjectURL(downloadUrl), 100);
    }, () => {
      this.IsDownloadingTemplate = false;
      this.ShowError('templateDownloadFailed');
    });
  }

  Days(row: AnnualLeaveWorkerExcelRow): number | string {
    return CalculateAnnualLeaveWorkerDays(row) ?? '-';
  }

  private IsValidResult(result: AnnualLeaveWorkerExcelValidationResult | null): boolean {
    return result?.IsValid === true && !!result.Rows?.length && !result.Errors?.length
      && result.Rows.every(row => row.MembershipId > 0 && !row.Errors?.length);
  }

  private ShowError(key: string, message?: unknown): void {
    this.ImportError = typeof message === 'string' ? message
      : this.LanguageService.TranslateService.instant('annual-leave-worker.form.' + key);
  }
}
