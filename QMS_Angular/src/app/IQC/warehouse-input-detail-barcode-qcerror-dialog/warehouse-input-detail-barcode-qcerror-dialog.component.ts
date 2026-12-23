import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { WarehouseInputDetailBarcode } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.model';
import { WarehouseInputDetailBarcodeService } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.service';

import { WarehouseInputDetailBarcodeQCError } from 'src/app/shared/ERP/WarehouseInputDetailBarcodeQCError.model';
import { WarehouseInputDetailBarcodeQCErrorService } from 'src/app/shared/ERP/WarehouseInputDetailBarcodeQCError.service';

import { WarehouseInputDetailBarcodeQCErrorFile } from 'src/app/shared/ERP/WarehouseInputDetailBarcodeQCErrorFile.model';
import { WarehouseInputDetailBarcodeQCErrorFileService } from 'src/app/shared/ERP/WarehouseInputDetailBarcodeQCErrorFile.service';

import { Membership } from 'src/app/shared/ERP/Membership.model';
import { MembershipService } from 'src/app/shared/ERP/Membership.service';

@Component({
  selector: 'app-warehouse-input-detail-barcode-qcerror-dialog',
  templateUrl: './warehouse-input-detail-barcode-qcerror-dialog.component.html',
  styleUrls: ['./warehouse-input-detail-barcode-qcerror-dialog.component.css'],
})
export class WarehouseInputDetailBarcodeQCErrorDialogComponent implements OnInit {
  @ViewChild('WarehouseInputDetailBarcodeQCErrorSort') WarehouseInputDetailBarcodeQCErrorSort: MatSort;
  @ViewChild('WarehouseInputDetailBarcodeQCErrorPaginator') WarehouseInputDetailBarcodeQCErrorPaginator: MatPaginator;
  constructor(
    public Dialog: MatDialog,
    public DialogRef: MatDialogRef<WarehouseInputDetailBarcodeQCErrorDialogComponent>,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public WarehouseInputDetailBarcodeService: WarehouseInputDetailBarcodeService,
    public WarehouseInputDetailBarcodeQCErrorService: WarehouseInputDetailBarcodeQCErrorService,
    public WarehouseInputDetailBarcodeQCErrorFileService: WarehouseInputDetailBarcodeQCErrorFileService,
    public MembershipService: MembershipService,
  ) {
    this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.Active = false;
    this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.Total = 0;
    this.MembershipSearch();
  }
  ngOnInit(): void {}
  ngAfterViewInit() {
    this.WarehouseInputDetailBarcodeQCErrorSearch();
  }
  Close() {
    this.DialogRef.close();
  }
  MembershipSearch() {
    this.MembershipService.ListChild = this.MembershipService.ListParent;
    if (this.MembershipService.ListParent) {
      if (this.MembershipService.ListParent.length == 0) {
        this.WarehouseInputDetailBarcodeQCErrorService.IsShowLoading = true;
        this.MembershipService.BaseParameter.SearchString = '25082001,23021105,26052006,26060834,26092808,26102808,26092808,26102808';
        this.MembershipService.GetByListUserNameToListAsync().subscribe(
          (res) => {
            this.MembershipService.BaseResult = res as BaseResult;
            this.MembershipService.ListParent = this.MembershipService.BaseResult.List.sort((a, b) => (a.UserName > b.UserName ? 1 : -1));
            this.MembershipService.ListChild = this.MembershipService.ListParent;
          },
          (err) => {},
          () => {
            this.WarehouseInputDetailBarcodeQCErrorService.IsShowLoading = false;
          },
        );
      }
    }
  }
  MembershipFilter(SearchString: string) {
    this.MembershipService.ListChild = this.MembershipService.ListParent;
    if (this.MembershipService.BaseParameter.SearchStringFilter.length > 0) {
      this.MembershipService.BaseParameter.SearchStringFilter = this.MembershipService.BaseParameter.SearchStringFilter.trim();
      this.MembershipService.BaseParameter.SearchStringFilter = this.MembershipService.BaseParameter.SearchStringFilter.toLowerCase();
      this.MembershipService.ListChild = this.MembershipService.ListParent.filter((o) => o.UserName && o.UserName.toLowerCase().includes(this.MembershipService.BaseParameter.SearchStringFilter));
      if (this.MembershipService.ListChild.length == 0) {
        this.MembershipService.ListChild = this.MembershipService.ListParent.filter((o) => o.Search && o.Search.toLowerCase().includes(this.MembershipService.BaseParameter.SearchStringFilter));
      }
      if (this.MembershipService.ListChild.length == 0) {
        this.MembershipService.ListChild = this.MembershipService.ListParent.filter((o) => o.Name && o.Name.toLowerCase().includes(this.MembershipService.BaseParameter.SearchStringFilter));
      }
    }
  }
  WarehouseInputDetailBarcodeQCErrorSearch() {
    if (this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.SearchString.length > 0) {
      this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.SearchString = this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.SearchString.trim();
      if (this.WarehouseInputDetailBarcodeQCErrorService.DataSource) {
        this.WarehouseInputDetailBarcodeQCErrorService.DataSource.filter = this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.SearchString.toLowerCase();
      }
    } else {
      this.WarehouseInputDetailBarcodeQCErrorService.IsShowLoading = true;
      this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.ID = this.WarehouseInputDetailBarcodeService.BaseParameter.ID;
      this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.Active = this.WarehouseInputDetailBarcodeService.BaseParameter.Active;
      this.WarehouseInputDetailBarcodeQCErrorService.GetByWarehouseInputDetailBarcodeIDToListAsync().subscribe(
        (res) => {
          this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
          this.WarehouseInputDetailBarcodeQCErrorService.DataSource = new MatTableDataSource(this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.List);
          this.WarehouseInputDetailBarcodeQCErrorService.DataSource.sort = this.WarehouseInputDetailBarcodeQCErrorSort;
          this.WarehouseInputDetailBarcodeQCErrorService.DataSource.paginator = this.WarehouseInputDetailBarcodeQCErrorPaginator;

          this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.Total = this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.List.reduce((sum: number, o: any) => {
            const val = Number(o?.Quantity);
            return sum + (Number.isNaN(val) ? 0 : val);
          }, 0);

          this.WarehouseInputDetailBarcodeQCErrorFileSearch();
        },
        (err) => {},
        () => {
          this.WarehouseInputDetailBarcodeQCErrorService.IsShowLoading = false;
        },
      );
    }
  }
  Save() {
    if (this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.List && this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.List.length > 0) {
      this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.Total = this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.List.reduce((sum: number, o: any) => {
        const val = Number(o?.Quantity);
        return sum + (Number.isNaN(val) ? 0 : val);
      }, 0);

      if (this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.Total > this.WarehouseInputDetailBarcodeService.BaseParameter.BaseModel.Quantity) {
        alert('Lỗi: Tổng NG lớn hơn Số lượng  | 오류: 총 NG 값이 수량보다 큽니다 | Error: Total NG is greater than Quantity');
      } else {
        this.WarehouseInputDetailBarcodeQCErrorService.IsShowLoading = true;
        this.WarehouseInputDetailBarcodeQCErrorService.UpdateRangeByWarehouseInputDetailBarcodeIDToListAsync().subscribe(
          (res) => {
            this.NotificationService.warn(environment.SaveSuccess);
          },
          (err) => {
            this.NotificationService.warn(environment.SaveNotSuccess);
          },
          () => {
            this.WarehouseInputDetailBarcodeQCErrorService.IsShowLoading = false;
          },
        );
      }
    }
  }

  WarehouseInputDetailBarcodeQCErrorFileSearch() {
    this.WarehouseInputDetailBarcodeQCErrorService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeQCErrorFileService.BaseParameter.ID = this.WarehouseInputDetailBarcodeService.BaseParameter.ID;
    this.WarehouseInputDetailBarcodeQCErrorFileService.GetByWarehouseInputDetailBarcodeIDToListAsync().subscribe(
      (res) => {
        this.WarehouseInputDetailBarcodeQCErrorFileService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
      },
      (err) => {},
      () => {
        this.WarehouseInputDetailBarcodeQCErrorService.IsShowLoading = false;
      },
    );
  }
  WarehouseInputDetailBarcodeQCErrorFileSearch001(element: WarehouseInputDetailBarcodeQCError) {
    return this.WarehouseInputDetailBarcodeQCErrorFileService.List.filter((o) => o.ParentID == element.ID);
  }
  WarehouseInputDetailBarcodeQCErrorFileChange(event, files: FileList) {
    if (files) {
      this.WarehouseInputDetailBarcodeQCErrorFileService.FileToUpload = files;
      this.WarehouseInputDetailBarcodeQCErrorFileService.BaseParameter.Event = event;
    }
  }
  WarehouseInputDetailBarcodeQCErrorSave(element: WarehouseInputDetailBarcodeQCError) {
    this.WarehouseInputDetailBarcodeQCErrorService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.BaseModel = element;    
    this.WarehouseInputDetailBarcodeQCErrorService.SaveAsync().subscribe(
      (res) => {
        this.NotificationService.warn(environment.SaveSuccess);
        this.WarehouseInputDetailBarcodeQCErrorFileSave();
        this.WarehouseInputDetailBarcodeService.BaseParameter.BaseModel.QuantityIQCNG = 0;
        for (let i = 0; i < this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.List.length; i++) {
          this.WarehouseInputDetailBarcodeService.BaseParameter.BaseModel.QuantityIQCNG =
            this.WarehouseInputDetailBarcodeService.BaseParameter.BaseModel.QuantityIQCNG + this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.List[i].Quantity;
        }
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseInputDetailBarcodeQCErrorService.IsShowLoading = false;
      },
    );
  }
  WarehouseInputDetailBarcodeQCErrorFileSave() {
    this.WarehouseInputDetailBarcodeQCErrorService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeQCErrorFileService.BaseParameter.ParentID = this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.BaseModel.ID;
    this.WarehouseInputDetailBarcodeQCErrorFileService.BaseParameter.ID = this.WarehouseInputDetailBarcodeQCErrorService.BaseParameter.BaseModel.WarehouseInputDetailBarcodeID;
    this.WarehouseInputDetailBarcodeQCErrorFileService.SaveAndUploadFilesAsync().subscribe(
      (res) => {
        this.WarehouseInputDetailBarcodeQCErrorFileSearch();
        this.WarehouseInputDetailBarcodeQCErrorFileService.FileToUpload = null;
        this.WarehouseInputDetailBarcodeQCErrorFileService.BaseParameter.Event = null;
      },
      (err) => {},
      () => {
        this.WarehouseInputDetailBarcodeQCErrorService.IsShowLoading = false;
      },
    );
  }
}
