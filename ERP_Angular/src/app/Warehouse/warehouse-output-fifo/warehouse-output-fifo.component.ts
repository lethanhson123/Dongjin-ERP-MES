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

@Component({
  selector: 'app-warehouse-output-fifo',
  templateUrl: './warehouse-output-fifo.component.html',
  styleUrls: ['./warehouse-output-fifo.component.css'],
})
export class WarehouseOutputFIFOComponent implements OnInit {
  @ViewChild('WarehouseInputDetailBarcodeSort03') WarehouseInputDetailBarcodeSort03: MatSort;
  @ViewChild('WarehouseInputDetailBarcodePaginator03') WarehouseInputDetailBarcodePaginator03: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public DialogRef: MatDialogRef<WarehouseOutputFIFOComponent>,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public WarehouseInputDetailBarcodeService: WarehouseInputDetailBarcodeService,
  ) {
    this.WarehouseInputDetailBarcodeService.BaseParameter.IsFIFO = true;
    this.WarehouseInputDetailBarcodeService.BaseParameter.UserName = localStorage.getItem(environment.UserName);
    if (
      this.WarehouseInputDetailBarcodeService.BaseParameter.UserName == '25050201' ||
      this.WarehouseInputDetailBarcodeService.BaseParameter.UserName == '25050202' ||
      this.WarehouseInputDetailBarcodeService.BaseParameter.UserName == '17092804' ||
      this.WarehouseInputDetailBarcodeService.BaseParameter.UserName == '17122301'
    ) {
      this.WarehouseInputDetailBarcodeService.BaseParameter.IsFIFO = false;
    }
    this.WarehouseInputDetailBarcodeSearch();
  }

  ngOnInit(): void {}
  Close() {
    this.DialogRef.close();
  }
  WarehouseInputDetailBarcodeSearch() {
    this.WarehouseInputDetailBarcodeService.BaseResult.List = this.WarehouseInputDetailBarcodeService.BaseResult.List.sort((a, b) => (a.DateScan < b.DateScan ? 1 : -1));
    this.WarehouseInputDetailBarcodeService.DataSource03 = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.BaseResult.List);
    this.WarehouseInputDetailBarcodeService.DataSource03.sort = this.WarehouseInputDetailBarcodeSort03;
    this.WarehouseInputDetailBarcodeService.DataSource03.paginator = this.WarehouseInputDetailBarcodePaginator03;
  }
  WarehouseInputDetailBarcodeSave() {
    this.WarehouseInputDetailBarcodeService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeService.BaseParameter.List = this.WarehouseInputDetailBarcodeService.BaseResult.List.filter((o) => o.Active != true);
    this.WarehouseInputDetailBarcodeService.UpdateRangeAsync().subscribe(
      (res) => {
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseInputDetailBarcodeService.IsShowLoading = false;
      },
    );
    this.WarehouseInputDetailBarcodeService.BaseParameter.List = [];
  }
}
