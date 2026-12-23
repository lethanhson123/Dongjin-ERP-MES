import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { finalize } from 'rxjs/operators';
import { Subscription } from 'rxjs';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { BOM } from 'src/app/shared/ERP/BOM.model';
import { BOMService } from 'src/app/shared/ERP/BOM.service';

import { Material } from 'src/app/shared/ERP/Material.model';
import { MaterialService } from 'src/app/shared/ERP/Material.service';
import { MaterialModalComponent } from 'src/app/PC/material-modal/material-modal.component';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

@Component({
  selector: 'app-bom',
  templateUrl: './bom.component.html',
  styleUrls: ['./bom.component.css'],
})
export class BOMComponent {
  @ViewChild('BOMSort') BOMSort: MatSort;
  @ViewChild('BOMPaginator') BOMPaginator: MatPaginator;

  UploadErrorMessage: string = '';
  SyncRADErrorMessage: string = '';
  IsSyncingRAD: boolean = false;
  URLTemplate: string;
  URLTemplateRawMaterial: string;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public BOMService: BOMService,
    public MaterialService: MaterialService,
    public CompanyService: CompanyService,
  ) {
    this.BOMService.BaseParameter.IsShow = true;
    this.URLTemplate = this.BOMService.APIRootURL + 'Download/BOMLead.xlsx';
    this.URLTemplateRawMaterial = this.BOMService.APIRootURL + 'Download/BOMRawMaterial2026.xlsx';
    this.CompanySearch();
  }

  ngOnInit(): void {}
  ngAfterViewInit() {
    this.BOMSearch();
  }
  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.BOMService);
  }
  TotalBOM = 0;
  PageIndex = 0;
  private pageRequest: Subscription;

  BOMSearch(page = 0, size = this.BOMPaginator?.pageSize || 12) {
    this.pageRequest?.unsubscribe();
    this.PageIndex = page;
    this.BOMService.IsShowLoading = true;
    this.pageRequest = this.BOMService.GetByCompanyID_PageAndPageSizeToListAsync20261217(page, size, false)
      .pipe(finalize(() => this.BOMService.IsShowLoading = false))
      .subscribe(res => {
        this.TotalBOM = res.Count || 0;
        this.BOMService.List = res.List || [];
        this.BOMService.BaseParameter.IsComplete = false;
        this.BOMService.List.forEach(item => item.IsFinishGoods = false);
        this.BOMService.DataSource = new MatTableDataSource(this.BOMService.List);
        this.BOMService.DataSource.sort = this.BOMSort;
      }, () => this.NotificationService.warn('Không tải được danh sách BOM.'));
  }
  ngOnDestroy() {
    this.pageRequest?.unsubscribe();
  }
  BOMSearchLegacy() {
    if (this.BOMService.BaseParameter.SearchString.length > 0) {
      this.BOMService.IsShowLoading = true;
      this.BOMService.BaseParameter.SearchString = this.BOMService.BaseParameter.SearchString.trim();
      this.BOMService.GetByCompanyID_SearchStringToListAsync().subscribe(
        (res) => {
          this.BOMService.List = (res as BaseResult).List.sort((a, b) => (a.UpdateDate < b.UpdateDate ? 1 : -1));
          for (let i = 0; i < this.BOMService.List.length; i++) {
            this.BOMService.List[i].IsFinishGoods = false;
          }
          this.BOMService.DataSource = new MatTableDataSource(this.BOMService.List);
          this.BOMService.DataSource.sort = this.BOMSort;
          this.BOMService.DataSource.paginator = this.BOMPaginator;
        },
        (err) => {
          this.BOMService.IsShowLoading = false;
        },
        () => {
          this.BOMService.IsShowLoading = false;
        },
      );
    } else {
      if (this.BOMService.BaseParameter.CompanyID > 0) {
        this.BOMService.IsShowLoading = true;
        this.BOMService.BaseParameter.Page = 0;
        this.BOMService.BaseParameter.PageSize = 36;
        this.BOMService.GetByCompanyID_PageAndPageSizeToListAsync().subscribe(
          (res) => {
            this.BOMService.List = (res as BaseResult).List.sort((a, b) => (a.UpdateDate < b.UpdateDate ? 1 : -1));
            for (let i = 0; i < this.BOMService.List.length; i++) {
              this.BOMService.List[i].IsFinishGoods = false;
            }
            this.BOMService.DataSource = new MatTableDataSource(this.BOMService.List);
            this.BOMService.DataSource.sort = this.BOMSort;
            this.BOMService.DataSource.paginator = this.BOMPaginator;
          },
          (err) => {
            this.BOMService.IsShowLoading = false;
          },
          () => {
            this.BOMService.IsShowLoading = false;
          },
        );
      }
    }
  }
  BOMDelete(element: BOM) {
    this.BOMService.BaseParameter.ID = element.ID;
    this.NotificationService.warn(this.BOMService.ComponentDelete(this.BOMSort, this.BOMPaginator));
  }
  CreateAutoAsync() {
    this.BOMService.IsShowLoading = true;
    this.BOMService.CreateAutoAsync().subscribe(
      (res) => {},
      (err) => {},
      () => {
        this.BOMService.IsShowLoading = false;
      },
    );
  }
  ConfirmSyncRAD() {
    if (this.IsSyncingRAD) {
      return;
    }
    this.SyncRADErrorMessage = '';
    const CompanyID = Number(this.BOMService.BaseParameter.CompanyID);
    if (!(CompanyID > 0)) {
      this.SyncRADErrorMessage = 'Vui lòng chọn công ty trước khi đồng bộ từ RAD.';
      return;
    }
    const Confirmed = confirm(
      'Đồng bộ các thông tin từ RAD cho toàn bộ BOM cấp gốc của công ty đang chọn:\n' +
        '• L0 Code / L0 Name\n' +
        '• Car Marker Code / Car Marker Name\n' +
        '• Vehicle Code / Vehicle Name\n' +
        '• SubModel\n' +
        '• OEM\n' +
        'Đồng bộ mã Dongjin cho BOMDetail của các BOM thành phẩm.\n' +
        'Xác nhận tiếp tục đồng bộ?',
    );
    if (!Confirmed) {
      return;
    }

    this.IsSyncingRAD = true;
    this.BOMService.SyncRADInfoByCompanyIDAsync(CompanyID)
      .pipe(finalize(() => {
        this.IsSyncingRAD = false;
      }))
      .subscribe(
        (res) => {
          if (res.StatusCode !== 200) {
            this.SyncRADErrorMessage = res.Message || 'Không thể đồng bộ thông tin BOM từ RAD.';
            return;
          }
          this.NotificationService.warn('Đã hoàn tất đồng bộ thông tin BOM từ RAD.');
          if (Number(this.BOMService.BaseParameter.CompanyID) === CompanyID) {
            this.BOMSearch();
          }
        },
        () => {
          this.SyncRADErrorMessage = 'Không thể đồng bộ thông tin BOM từ RAD. Vui lòng thử lại.';
        },
      );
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
    this.BOMService.IsShowLoading = true;
    this.MaterialService.BaseParameter.ID = ID;
    this.MaterialService.GetByIDAsync().subscribe(
      (res) => {
        this.MaterialService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.MaterialModalOpen(this.MaterialService.BaseParameter.BaseModel);
      },
      (err) => {},
      () => {
        this.BOMService.IsShowLoading = false;
      },
    );
  }
  BOMChange(event, files: FileList) {
    if (files) {
      this.BOMService.FileToUpload = files;
      this.BOMService.BaseParameter.Event = event;
    }
  }
  SaveLead() {
    this.UploadErrorMessage = '';
    if (!this.BOMService.BaseParameter.CompanyID || this.BOMService.BaseParameter.CompanyID <= 0) {
      this.UploadErrorMessage = 'Vui lòng chọn công ty trước khi tải lên.';
      return;
    }
    if (!this.BOMService.FileToUpload || this.BOMService.FileToUpload.length == 0) {
      this.UploadErrorMessage = 'Vui lòng chọn tệp trước khi tải lên.';
      return;
    }
    this.BOMService.IsShowLoading = true;
    this.BOMService.SaveByLEAD20260723AndUploadFilesAsync().subscribe(
      (res) => {
        if ((res as BaseResult).StatusCode != 200) {
          this.BOMService.IsShowLoading = false;
          this.UploadErrorMessage = (res as BaseResult).Message;
          return;
        }
        //this.BOMService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.BOMSearch();
        this.BOMService.FileToUpload = null;
        this.BOMService.BaseParameter.Event = null;
        this.UploadErrorMessage = '';
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.BOMService.IsShowLoading = false;
        this.UploadErrorMessage = 'Không thể tải lên tệp BOM do lỗi kết nối hoặc lỗi hệ thống. Vui lòng thử lại.';
      },
      () => {
        this.BOMService.IsShowLoading = false;
      },
    );
  }
  SaveLead2026() {
    this.BOMService.IsShowLoading = true;
    this.BOMService.SaveByLEAD20260707AndUploadFileAsync().subscribe(
      (res) => {
        //this.BOMService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.BOMSearch();
        this.BOMService.FileToUpload = null;
        this.BOMService.BaseParameter.Event = null;
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.BOMService.IsShowLoading = false;
      },
    );
  }
  SaveBOMRawMaterial() {
    this.UploadErrorMessage = '';
    if (!this.BOMService.BaseParameter.CompanyID || this.BOMService.BaseParameter.CompanyID <= 0) {
      this.UploadErrorMessage = 'Vui lòng chọn công ty trước khi tải lên.';
      return;
    }
    if (!this.BOMService.FileToUpload || this.BOMService.FileToUpload.length == 0) {
      this.UploadErrorMessage = 'Vui lòng chọn tệp trước khi tải lên.';
      return;
    }
    this.BOMService.IsShowLoading = true;
    this.BOMService.SaveByBOMRawMaterial20260723AndUploadFilesAsync().subscribe(
      (res) => {
        if ((res as BaseResult).StatusCode != 200) {
          this.BOMService.IsShowLoading = false;
          this.UploadErrorMessage = (res as BaseResult).Message;
          return;
        }
        this.BOMSearch();
        this.BOMService.FileToUpload = null;
        this.BOMService.BaseParameter.Event = null;
        this.UploadErrorMessage = '';
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.BOMService.IsShowLoading = false;
        this.UploadErrorMessage = 'Không thể tải lên tệp nguyên liệu do lỗi kết nối hoặc lỗi hệ thống. Vui lòng thử lại.';
      },
      () => {
        this.BOMService.IsShowLoading = false;
      },
    );
  }
  SaveBOMRawMaterial2026() {
    this.BOMService.IsShowLoading = true;
    this.BOMService.SaveByBOMRawMaterial20260707AndUploadFileAsync().subscribe(
      (res) => {
        this.BOMSearch();
        this.BOMService.FileToUpload = null;
        this.BOMService.BaseParameter.Event = null;
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.BOMService.IsShowLoading = false;
      },
    );
  }
  BOMDownload() {
    this.BOMService.IsShowLoading = true;
    this.BOMService.BaseParameter.List = this.BOMService.List;
    this.BOMService.ExportBOMLeadByECNToExcelAsync().subscribe(
      (res) => {
        this.BOMService.ListParent = (res as BaseResult).List;
        for (let i = 0; i < this.BOMService.ListParent.length; i++) {
          window.open(this.BOMService.ListParent[i].Code, '_blank');
        }
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.BOMService.IsShowLoading = false;
      },
    );
  }
  BOMIsFinishGoodsAllChange() {
    for (let i = 0; i < this.BOMService.List.length; i++) {
      this.BOMService.List[i].IsFinishGoods = this.BOMService.BaseParameter.IsComplete;
    }
  }
}
