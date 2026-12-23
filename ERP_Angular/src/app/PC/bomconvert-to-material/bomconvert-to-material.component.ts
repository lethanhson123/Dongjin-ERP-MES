import { Component, NgZone, OnDestroy, OnInit, TemplateRef, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig, MatDialogRef } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { BOMConvertToMaterial } from 'src/app/shared/ERP/BOMConvertToMaterial.model';
import { BOMConvertToMaterialService } from 'src/app/shared/ERP/BOMConvertToMaterial.service';
import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

@Component({
  selector: 'app-bomconvert-to-material',
  templateUrl: './bomconvert-to-material.component.html',
  styleUrls: ['./bomconvert-to-material.component.css']
})
export class BOMConvertToMaterialComponent implements OnInit, OnDestroy {

  @ViewChild('BOMConvertToMaterialSort') BOMConvertToMaterialSort: MatSort;
  @ViewChild('BOMConvertToMaterialPaginator') BOMConvertToMaterialPaginator: MatPaginator;
  @ViewChild('BOMConvertToMaterialProgressDialog') BOMConvertToMaterialProgressDialog: TemplateRef<any>;

  URLTemplate: string;
  ProgressProcessed: number = 0;
  ProgressTotal: number = 0;
  ProgressStatus: string = '';
  ProgressAbortController: AbortController | null = null;
  ProgressDialogRef: MatDialogRef<any> = null;
  ProgressCloseTimer: any = null;
  IsSaving: boolean = false;
  IsDestroyed: boolean = false;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public BOMConvertToMaterialService: BOMConvertToMaterialService,
    public CompanyService: CompanyService,
    public NgZone: NgZone,
  ) {
    this.URLTemplate = this.BOMConvertToMaterialService.APIRootURL + "Download/BOMConvertToMaterial.xlsx";
    this.CompanySearch();
  }

  ngOnInit(): void {
  }
  ngOnDestroy(): void {
    this.IsDestroyed = true;
    this.ProgressAbortController?.abort();
    this.ProgressAbortController = null;
    this.CloseProgressDialog(0);
  }
  ngAfterViewInit() {
    this.BOMConvertToMaterialSearch();
  }
  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.BOMConvertToMaterialService);
  }
  BOMConvertToMaterialSearch() {
    this.BOMConvertToMaterialService.IsShowLoading = true;
    this.BOMConvertToMaterialService.BaseParameter.SearchString = this.BOMConvertToMaterialService.BaseParameter.SearchString.trim();
    this.BOMConvertToMaterialService.GetByCodeToListAsync().subscribe(
      res => {
        this.BOMConvertToMaterialService.List = (res as BaseResult).List.sort((a, b) => (a.BOMID > b.BOMID ? 1 : -1));
        this.BOMConvertToMaterialService.DataSource = new MatTableDataSource(this.BOMConvertToMaterialService.List);
        this.BOMConvertToMaterialService.DataSource.sort = this.BOMConvertToMaterialSort;
        this.BOMConvertToMaterialService.DataSource.paginator = this.BOMConvertToMaterialPaginator;
      },
      err => {
      },
      () => {
        this.BOMConvertToMaterialService.IsShowLoading = false;
      }
    );
  }
  BOMConvertToMaterialChange(event, files: FileList) {
    if (files) {
      this.BOMConvertToMaterialService.FileToUpload = files;      
      this.BOMConvertToMaterialService.BaseParameter.Event = event;
    }
  }
  Save() {
    this.ProgressProcessed = 0;
    this.ProgressTotal = 0;
    this.ProgressStatus = 'Đang chuẩn bị...';
    this.IsSaving = true;

    // Backend sinh mã đợt đúng định dạng InitializationDateTimeCode để gắn vào dữ liệu import.
    this.BOMConvertToMaterialService.CreateBatchCode().subscribe(
      res => {
        let Code = (res as BaseResult).Message;
        this.BOMConvertToMaterialService.BaseParameter.Code = Code;
        const dialogConfig = new MatDialogConfig();
        dialogConfig.disableClose = true;
        dialogConfig.width = '380px';
        dialogConfig.maxWidth = '90vw';
        dialogConfig.panelClass = 'bomConvertToMaterialProgressDialog';
        this.ProgressDialogRef = this.Dialog.open(this.BOMConvertToMaterialProgressDialog, dialogConfig);
        this.ProgressAbortController = new AbortController();
        this.BOMConvertToMaterialService.SaveAndUploadFileAsync20261120Stream(
          (processed, total) => {
            this.NgZone.run(() => {
              this.ProgressProcessed = processed;
              this.ProgressTotal = total;
              this.ProgressStatus = 'Đang xử lý';
            });
          },
          this.ProgressAbortController.signal
        ).then(doneEvent => {
          this.NgZone.run(() => {
            if (this.IsDestroyed) {
              return;
            }
            const result = doneEvent.data || doneEvent.Data;
            const resultCode = doneEvent.message || doneEvent.Message || Code;
            this.BOMConvertToMaterialService.BaseResult = result || new BaseResult();
            this.BOMConvertToMaterialService.BaseParameter.Code = resultCode;
            this.BOMConvertToMaterialService.FileToUpload = null;
            this.BOMConvertToMaterialService.BaseParameter.Event = null;
            this.ProgressProcessed = this.ProgressTotal;
            this.ProgressStatus = 'Hoàn tất';
            this.NotificationService.warn(environment.SaveSuccess);
            this.BOMConvertToMaterialSearch();
            this.CloseProgressDialog(1000);
            this.IsSaving = false;
            this.BOMConvertToMaterialService.IsShowLoading = false;
            this.ProgressAbortController = null;
          });
        }).catch(errSave => {
          this.NgZone.run(() => {
            if (this.IsDestroyed || errSave?.name === 'AbortError') {
              return;
            }
            this.ProgressStatus = errSave?.message || 'Có lỗi khi xử lý';
            this.CloseProgressDialog(1000);
            this.IsSaving = false;
            this.BOMConvertToMaterialService.IsShowLoading = false;
            this.ProgressAbortController = null;
            this.NotificationService.warn(environment.SaveNotSuccess);
          });
        });
      },
      err => {
        if (this.IsDestroyed) {
          return;
        }
        this.CloseProgressDialog(0);
        this.IsSaving = false;
        this.NotificationService.warn(environment.SaveNotSuccess);
      }
    );
  }

  CloseProgressDialog(Delay: number) {
    if (this.ProgressCloseTimer) {
      clearTimeout(this.ProgressCloseTimer);
      this.ProgressCloseTimer = null;
    }
    if (Delay > 0) {
      this.ProgressCloseTimer = setTimeout(() => {
        if (this.ProgressDialogRef) {
          this.ProgressDialogRef.close();
          this.ProgressDialogRef = null;
        }
        this.ProgressCloseTimer = null;
      }, Delay);
    }
    else if (this.ProgressDialogRef) {
      this.ProgressDialogRef.close();
      this.ProgressDialogRef = null;
    }
  }

  BOMConvertToMaterialDownload() {
    this.BOMConvertToMaterialService.IsShowLoading = true;
    this.BOMConvertToMaterialService.ExportByCodeToExcelAsync().subscribe(
      res => {
        this.BOMConvertToMaterialService.BaseResult = (res as BaseResult);
        window.open(this.BOMConvertToMaterialService.BaseResult.Message, "_blank");

      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.BOMConvertToMaterialService.IsShowLoading = false;
      }
    );
  }
}
