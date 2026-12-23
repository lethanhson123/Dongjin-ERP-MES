import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import * as XLSX from 'xlsx';
import * as FileSaver from 'file-saver';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

import { WarehouseInputDetailBarcode } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.model';
import { WarehouseInputDetailBarcodeService } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.service';
import { WarehouseInputDetailBarcodeQCErrorDialogComponent } from '../warehouse-input-detail-barcode-qcerror-dialog/warehouse-input-detail-barcode-qcerror-dialog.component';

@Component({
  selector: 'app-iqchistory',
  templateUrl: './iqchistory.component.html',
  styleUrls: ['./iqchistory.component.css'],
})
export class IQCHistoryComponent implements OnInit {
  @ViewChild('WarehouseInputDetailBarcodeSort') WarehouseInputDetailBarcodeSort: MatSort;
  @ViewChild('WarehouseInputDetailBarcodePaginator') WarehouseInputDetailBarcodePaginator: MatPaginator;

  @ViewChild('WarehouseInputDetailBarcodeSortFilter') WarehouseInputDetailBarcodeSortFilter: MatSort;
  @ViewChild('WarehouseInputDetailBarcodePaginatorFilter') WarehouseInputDetailBarcodePaginatorFilter: MatPaginator;

  @ViewChild('SearchString') SearchString!: ElementRef;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public WarehouseInputDetailBarcodeService: WarehouseInputDetailBarcodeService,
    public CompanyService: CompanyService,
  ) {
    this.CompanySearch();
  }

  ngOnInit(): void {}
  ngAfterViewInit() {
    this.WarehouseInputDetailBarcodeService.List = [];
    this.WarehouseInputDetailBarcodeDataSource();
  }
  DateBegin(value) {
    this.WarehouseInputDetailBarcodeService.BaseParameter.DateBegin = new Date(value);
  }
  DateEnd(value) {
    this.WarehouseInputDetailBarcodeService.BaseParameter.DateEnd = new Date(value);
  }
  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.WarehouseInputDetailBarcodeService);
  }
  WarehouseInputDetailBarcodeSearch() {
    this.WarehouseInputDetailBarcodeService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeService.GetIQCByCompanyID_Begin_EndToListAsync().subscribe(
      (res) => {
        this.WarehouseInputDetailBarcodeService.BaseResult = res as BaseResult;
        this.WarehouseInputDetailBarcodeDataSource();
      },
      (err) => {},
      () => {
        this.WarehouseInputDetailBarcodeService.IsShowLoading = false;
      },
    );
  }
  WarehouseInputDetailBarcodeDataSource() {
    this.WarehouseInputDetailBarcodeService.List = this.WarehouseInputDetailBarcodeService.BaseResult.List;
    this.WarehouseInputDetailBarcodeService.ListFilter = this.WarehouseInputDetailBarcodeService.BaseResult.ListFilter;
    this.WarehouseInputDetailBarcodeService.List = this.WarehouseInputDetailBarcodeService.List.sort((a: any, b: any) => {
      const timeA = a?.UpdateDate ? new Date(a.UpdateDate).getTime() : 0;
      const timeB = b?.UpdateDate ? new Date(b.UpdateDate).getTime() : 0;
      return timeB - timeA;
    });
    this.WarehouseInputDetailBarcodeService.DataSource = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.List);
    this.WarehouseInputDetailBarcodeService.DataSource.sort = this.WarehouseInputDetailBarcodeSort;
    this.WarehouseInputDetailBarcodeService.DataSource.paginator = this.WarehouseInputDetailBarcodePaginator;

    this.WarehouseInputDetailBarcodeService.ListFilter = this.WarehouseInputDetailBarcodeService.ListFilter.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
    this.WarehouseInputDetailBarcodeService.DataSourceFilter = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.ListFilter);

    this.WarehouseInputDetailBarcodeService.DataSource01 = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.BaseResult.List01);
    this.WarehouseInputDetailBarcodeService.DataSource02 = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.BaseResult.List02);
    this.WarehouseInputDetailBarcodeService.DataSource03 = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.BaseResult.List03);
    this.WarehouseInputDetailBarcodeService.DataSource04 = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.BaseResult.List04);
  }
  WarehouseInputDetailBarcodePrint(element: WarehouseInputDetailBarcode) {
    this.WarehouseInputDetailBarcodeService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeService.BaseParameter.ID = element.ID;
    this.WarehouseInputDetailBarcodeService.BaseParameter.IsQC = true;
    this.WarehouseInputDetailBarcodeService.PrintAsync().subscribe(
      (res) => {
        this.WarehouseInputDetailBarcodeService.BaseResult = res as BaseResult;
        this.NotificationService.OpenWindowByURL(this.WarehouseInputDetailBarcodeService.BaseResult.Message);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseInputDetailBarcodeService.IsShowLoading = false;
      },
    );
  }
  WarehouseInputDetailBarcodeDialog(element: WarehouseInputDetailBarcode) {
    this.WarehouseInputDetailBarcodeService.BaseParameter.BaseModel = element;
    this.WarehouseInputDetailBarcodeService.BaseParameter.ID = element.ID;
    this.WarehouseInputDetailBarcodeService.BaseParameter.Active = true;
    const dialogConfig = new MatDialogConfig();
    dialogConfig.disableClose = true;
    dialogConfig.autoFocus = true;
    dialogConfig.width = environment.DialogConfigWidth;
    const dialog = this.Dialog.open(WarehouseInputDetailBarcodeQCErrorDialogComponent, dialogConfig);
    dialog.afterClosed().subscribe(() => {
      //this.WarehouseInputDetailBarcodeSearch();
    });
  }
  WarehouseInputDetailBarcodeExcel() {
    this.WarehouseInputDetailBarcodeExcel01();
    this.WarehouseInputDetailBarcodeExcel02();
    this.WarehouseInputDetailBarcodeExcel03();
    this.WarehouseInputDetailBarcodeExcel04();
  }
  WarehouseInputDetailBarcodeExcel01() {
    const filteredData = this.WarehouseInputDetailBarcodeService.DataSource01 ? this.WarehouseInputDetailBarcodeService.DataSource01.filteredData : [];
    const worksheetData = [['PARTNO', 'Quantity', 'NG'], ...filteredData.map((element, index) => [element.Name, element.Quantity, element.QuantityIQCNG])];
    const ws: XLSX.WorkSheet = XLSX.utils.aoa_to_sheet(worksheetData);
    const colWidths = worksheetData[0].map((_, colIndex) => {
      const maxLength = worksheetData.reduce((max, row) => {
        const value = row[colIndex] != null ? row[colIndex].toString() : '';
        return Math.max(max, value.length);
      }, 0);
      return { wch: maxLength + 3 };
    });
    ws['!cols'] = colWidths;

    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Sheet1');

    let DateNow = new Date();
    let DateCode =
      DateNow.getFullYear().toString().substring(2, 4) +
      ('0' + (DateNow.getMonth() + 1)).slice(-2) +
      ('0' + DateNow.getDate()).slice(-2) +
      ('0' + DateNow.getHours()).slice(-2) +
      ('0' + DateNow.getMinutes()).slice(-2) +
      ('0' + DateNow.getSeconds()).slice(-2);
    let filename = 'IQC-PARTNO-' + DateCode + '.xlsx';
    XLSX.writeFile(wb, filename);
  }
  WarehouseInputDetailBarcodeExcel02() {
    const filteredData = this.WarehouseInputDetailBarcodeService.DataSource02 ? this.WarehouseInputDetailBarcodeService.DataSource02.filteredData : [];
    const worksheetData = [['PARENT', 'Quantity', 'NG'], ...filteredData.map((element, index) => [element.Name, element.Quantity, element.QuantityIQCNG])];
    const ws: XLSX.WorkSheet = XLSX.utils.aoa_to_sheet(worksheetData);
    const colWidths = worksheetData[0].map((_, colIndex) => {
      const maxLength = worksheetData.reduce((max, row) => {
        const value = row[colIndex] != null ? row[colIndex].toString() : '';
        return Math.max(max, value.length);
      }, 0);
      return { wch: maxLength + 3 };
    });
    ws['!cols'] = colWidths;

    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Sheet1');

    let DateNow = new Date();
    let DateCode =
      DateNow.getFullYear().toString().substring(2, 4) +
      ('0' + (DateNow.getMonth() + 1)).slice(-2) +
      ('0' + DateNow.getDate()).slice(-2) +
      ('0' + DateNow.getHours()).slice(-2) +
      ('0' + DateNow.getMinutes()).slice(-2) +
      ('0' + DateNow.getSeconds()).slice(-2);
    let filename = 'IQC-PARENT-' + DateCode + '.xlsx';
    XLSX.writeFile(wb, filename);
  }
  WarehouseInputDetailBarcodeExcel03() {
    const filteredData = this.WarehouseInputDetailBarcodeService.DataSource03 ? this.WarehouseInputDetailBarcodeService.DataSource03.filteredData : [];
    const worksheetData = [['OEM', 'Quantity', 'NG'], ...filteredData.map((element, index) => [element.Name, element.Quantity, element.QuantityIQCNG])];
    const ws: XLSX.WorkSheet = XLSX.utils.aoa_to_sheet(worksheetData);
    const colWidths = worksheetData[0].map((_, colIndex) => {
      const maxLength = worksheetData.reduce((max, row) => {
        const value = row[colIndex] != null ? row[colIndex].toString() : '';
        return Math.max(max, value.length);
      }, 0);
      return { wch: maxLength + 3 };
    });
    ws['!cols'] = colWidths;

    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Sheet1');

    let DateNow = new Date();
    let DateCode =
      DateNow.getFullYear().toString().substring(2, 4) +
      ('0' + (DateNow.getMonth() + 1)).slice(-2) +
      ('0' + DateNow.getDate()).slice(-2) +
      ('0' + DateNow.getHours()).slice(-2) +
      ('0' + DateNow.getMinutes()).slice(-2) +
      ('0' + DateNow.getSeconds()).slice(-2);
    let filename = 'IQC-OEM-' + DateCode + '.xlsx';
    XLSX.writeFile(wb, filename);
  }
  WarehouseInputDetailBarcodeExcel04() {
    const filteredData = this.WarehouseInputDetailBarcodeService.DataSource04 ? this.WarehouseInputDetailBarcodeService.DataSource04.filteredData : [];
    const worksheetData = [['Error', 'Quantity'], ...filteredData.map((element, index) => [element.Name, element.Quantity])];
    const ws: XLSX.WorkSheet = XLSX.utils.aoa_to_sheet(worksheetData);
    const colWidths = worksheetData[0].map((_, colIndex) => {
      const maxLength = worksheetData.reduce((max, row) => {
        const value = row[colIndex] != null ? row[colIndex].toString() : '';
        return Math.max(max, value.length);
      }, 0);
      return { wch: maxLength + 3 };
    });
    ws['!cols'] = colWidths;

    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Sheet1');

    let DateNow = new Date();
    let DateCode =
      DateNow.getFullYear().toString().substring(2, 4) +
      ('0' + (DateNow.getMonth() + 1)).slice(-2) +
      ('0' + DateNow.getDate()).slice(-2) +
      ('0' + DateNow.getHours()).slice(-2) +
      ('0' + DateNow.getMinutes()).slice(-2) +
      ('0' + DateNow.getSeconds()).slice(-2);
    let filename = 'IQC-Error-' + DateCode + '.xlsx';
    XLSX.writeFile(wb, filename);
  }
}
