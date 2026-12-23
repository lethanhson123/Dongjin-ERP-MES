import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
import { Router, NavigationEnd, ActivatedRoute } from '@angular/router';
import { MatDialog, MatDialogConfig, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import * as XLSX from 'xlsx';
import * as FileSaver from 'file-saver';

import { WarehouseInputDetailBarcode } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.model';
import { WarehouseInputDetailBarcodeService } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.service';

import { WarehouseOutputDetailBarcode } from 'src/app/shared/ERP/WarehouseOutputDetailBarcode.model';
import { WarehouseOutputDetailBarcodeService } from 'src/app/shared/ERP/WarehouseOutputDetailBarcode.service';

import { Material } from 'src/app/shared/ERP/Material.model';
import { MaterialService } from 'src/app/shared/ERP/Material.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

import { CategoryDepartment } from 'src/app/shared/ERP/CategoryDepartment.model';
import { CategoryDepartmentService } from 'src/app/shared/ERP/CategoryDepartment.service';

import { MaterialModalComponent } from 'src/app/PC/material-modal/material-modal.component';
import { WarehouseOutputDetailBarcodeHistoryModalComponent } from '../warehouse-output-detail-barcode-history-modal/warehouse-output-detail-barcode-history-modal.component';

@Component({
  selector: 'app-warehouse-input-detail-barcode',
  templateUrl: './warehouse-input-detail-barcode.component.html',
  styleUrls: ['./warehouse-input-detail-barcode.component.css'],
})
export class WarehouseInputDetailBarcodeComponent {
  @ViewChild('SearchString') SearchString!: ElementRef;

  @ViewChild('WarehouseInputDetailBarcodeSort') WarehouseInputDetailBarcodeSort: MatSort;
  @ViewChild('WarehouseInputDetailBarcodePaginator') WarehouseInputDetailBarcodePaginator: MatPaginator;

  @ViewChild('WarehouseInputDetailBarcodeSort01') WarehouseInputDetailBarcodeSort01: MatSort;
  @ViewChild('WarehouseInputDetailBarcodePaginator01') WarehouseInputDetailBarcodePaginator01: MatPaginator;

  @ViewChild('WarehouseInputDetailBarcodeSort02') WarehouseInputDetailBarcodeSort02: MatSort;
  @ViewChild('WarehouseInputDetailBarcodePaginator02') WarehouseInputDetailBarcodePaginator02: MatPaginator;

  @ViewChild('WarehouseInputDetailBarcodeSort03') WarehouseInputDetailBarcodeSort03: MatSort;
  @ViewChild('WarehouseInputDetailBarcodePaginator03') WarehouseInputDetailBarcodePaginator03: MatPaginator;

  Quantity: number = 0;
  Output: number = 0;
  Stock: number = 0;
  StockBegin: number = 0;

  constructor(
    public ActiveRouter: ActivatedRoute,
    public Router: Router,
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public WarehouseInputDetailBarcodeService: WarehouseInputDetailBarcodeService,
    public WarehouseOutputDetailBarcodeService: WarehouseOutputDetailBarcodeService,
    public MaterialService: MaterialService,
    public CompanyService: CompanyService,
    public CategoryDepartmentService: CategoryDepartmentService,
  ) {
    this.WarehouseInputDetailBarcodeService.BaseParameter.Active = true;
    this.WarehouseInputDetailBarcodeService.BaseParameter.IsComplete = true;
    this.WarehouseInputDetailBarcodeService.BaseParameter.IsShow = true;
    this.WarehouseInputDetailBarcodeService.List = [];
    this.ComponentGetYearList();
    this.ComponentGetMonthList();
    this.ComponentGetDayList();
    this.CompanySearch();

    this.Router.events.forEach((event) => {
      if (event instanceof NavigationEnd) {
        this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString = this.ActiveRouter.snapshot.params.SearchString;
        //this.WarehouseInputDetailBarcodeSearch();
      }
    });
  }
  ngOnInit(): void {}
  ngAfterViewInit() {
    //this.WarehouseInputDetailBarcodeSearch();
  }
  DateBegin(value) {
    this.WarehouseInputDetailBarcodeService.BaseParameter.DateBegin = new Date(value);
  }
  DateEnd(value) {
    this.WarehouseInputDetailBarcodeService.BaseParameter.DateEnd = new Date(value);
  }
  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.WarehouseInputDetailBarcodeService);
    this.CompanyChange();
  }
  CompanyChange() {
    this.CategoryDepartmentSearch();
  }
  CategoryDepartmentSearch() {
    this.CategoryDepartmentService.BaseParameter.CompanyID = this.WarehouseInputDetailBarcodeService.BaseParameter.CompanyID;
    this.CategoryDepartmentService.ComponentGetByMembershipID_CompanyID_ActiveToListAsync(this.WarehouseInputDetailBarcodeService);
    this.CategoryDepartmentService.ComponentGetByCompanyIDAndActiveToList(this.WarehouseInputDetailBarcodeService);
  }
  ComponentGetYearList() {
    this.WarehouseInputDetailBarcodeService.ComponentGetYearList();
  }
  ComponentGetMonthList() {
    this.WarehouseInputDetailBarcodeService.ComponentGetMonthList();
  }
  ComponentGetDayList() {
    this.WarehouseInputDetailBarcodeService.ComponentGetDayList();
  }
  MaterialModal(element: WarehouseInputDetailBarcode) {
    this.WarehouseInputDetailBarcodeService.IsShowLoading = true;
    this.MaterialService.BaseParameter.ID = element.MaterialID;
    this.MaterialService.GetByIDAsync().subscribe(
      (res) => {
        this.MaterialService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        const dialogConfig = new MatDialogConfig();
        dialogConfig.disableClose = true;
        dialogConfig.autoFocus = true;
        dialogConfig.width = environment.DialogConfigWidth;
        const dialog = this.Dialog.open(MaterialModalComponent, dialogConfig);
        dialog.afterClosed().subscribe(() => {});
      },
      (err) => {},
      () => {
        this.WarehouseInputDetailBarcodeService.IsShowLoading = false;
      },
    );
  }
  WarehouseInputDetailBarcodeSearch() {
    this.Quantity = 0;
    this.Output = 0;
    this.Stock = 0;
    this.StockBegin = 0;
    this.WarehouseInputDetailBarcodeService.IsShowLoading = true;
    if (this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString == null) {
      this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString = environment.InitializationString;
    }
    this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString = this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString.trim();
    this.WarehouseInputDetailBarcodeService.GetByCategoryDepartmentID_DateBegin_DateEnd_SearchString_FIFO_StockToListAsync().subscribe(
      (res) => {
        this.WarehouseInputDetailBarcodeService.BaseResult = res as BaseResult;
        this.WarehouseInputDetailBarcodeService.List = this.WarehouseInputDetailBarcodeService.BaseResult.List;
        this.WarehouseInputDetailBarcodeDataSource();
        this.SearchString.nativeElement.focus();

        for (let i = 0; i < this.WarehouseInputDetailBarcodeService.List.length; i++) {
          if (this.WarehouseInputDetailBarcodeService.List[i].Active == true) {
            this.Quantity = this.Quantity + this.WarehouseInputDetailBarcodeService.List[i].Quantity;
            this.Output = this.Output + this.WarehouseInputDetailBarcodeService.List[i].QuantityOutput;
            this.Stock = this.Stock + this.WarehouseInputDetailBarcodeService.List[i].QuantityInventory;
          }
          if (this.WarehouseInputDetailBarcodeService.List[i].IsStock == true) {
            this.StockBegin = this.StockBegin + this.WarehouseInputDetailBarcodeService.List[i].QuantityInventory;
          }
        }


        // this.WarehouseInputDetailBarcodeService.BaseResult.List01 = this.WarehouseInputDetailBarcodeService.BaseResult.List01.sort((a, b) => (a.Quantity < b.Quantity ? 1 : -1));
        // this.WarehouseInputDetailBarcodeService.BaseResult.List02 = this.WarehouseInputDetailBarcodeService.BaseResult.List02.sort((a, b) => (a.Quantity < b.Quantity ? 1 : -1));
        // this.WarehouseInputDetailBarcodeService.BaseResult.List03 = this.WarehouseInputDetailBarcodeService.BaseResult.List03.sort((a, b) => (a.Quantity < b.Quantity ? 1 : -1));

        this.WarehouseInputDetailBarcodeService.DataSource01 = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.BaseResult.List01);
        this.WarehouseInputDetailBarcodeService.DataSource01.sort = this.WarehouseInputDetailBarcodeSort01;
        this.WarehouseInputDetailBarcodeService.DataSource01.paginator = this.WarehouseInputDetailBarcodePaginator01;
        this.WarehouseInputDetailBarcodeService.DataSource02 = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.BaseResult.List02);
        this.WarehouseInputDetailBarcodeService.DataSource02.sort = this.WarehouseInputDetailBarcodeSort02;
        this.WarehouseInputDetailBarcodeService.DataSource02.paginator = this.WarehouseInputDetailBarcodePaginator02;
        this.WarehouseInputDetailBarcodeService.DataSource03 = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.BaseResult.List03);
        this.WarehouseInputDetailBarcodeService.DataSource03.sort = this.WarehouseInputDetailBarcodeSort03;
        this.WarehouseInputDetailBarcodeService.DataSource03.paginator = this.WarehouseInputDetailBarcodePaginator03;

        this.WarehouseInputDetailBarcodeService.Filter001 = this.DownloadService.GetListFilter(this.WarehouseInputDetailBarcodeService.BaseResult.List, 'OriginalEquipmentManufacturer');
        this.WarehouseInputDetailBarcodeService.Filter002 = this.DownloadService.GetListFilter(this.WarehouseInputDetailBarcodeService.BaseResult.List, 'MaterialName');
        this.WarehouseInputDetailBarcodeService.Filter003 = this.DownloadService.GetListFilter(this.WarehouseInputDetailBarcodeService.BaseResult.List, 'ParentName');
      },
      (err) => {},
      () => {
        this.WarehouseInputDetailBarcodeService.IsShowLoading = false;
      },
    );
  }
  WarehouseInputDetailBarcodeDataSource() {
    this.WarehouseInputDetailBarcodeService.DataSource = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.List);
    this.WarehouseInputDetailBarcodeService.DataSource.sort = this.WarehouseInputDetailBarcodeSort;
    this.WarehouseInputDetailBarcodeService.DataSource.paginator = this.WarehouseInputDetailBarcodePaginator;
  }
  WarehouseInputDetailBarcodeFilter001Change() {
    this.WarehouseInputDetailBarcodeService.List = this.WarehouseInputDetailBarcodeService.BaseResult.List;
    let List = this.WarehouseInputDetailBarcodeService.Filter001.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.WarehouseInputDetailBarcodeService.List = this.WarehouseInputDetailBarcodeService.BaseResult.List.filter(
        (o) => o.OriginalEquipmentManufacturer && List.includes(o.OriginalEquipmentManufacturer.toString()),
      );
    }
    this.WarehouseInputDetailBarcodeDataSource();
  }
  WarehouseInputDetailBarcodeFilter002Change() {
    this.WarehouseInputDetailBarcodeService.List = this.WarehouseInputDetailBarcodeService.BaseResult.List;
    let List = this.WarehouseInputDetailBarcodeService.Filter002.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.WarehouseInputDetailBarcodeService.List = this.WarehouseInputDetailBarcodeService.BaseResult.List.filter((o) => o.MaterialName && List.includes(o.MaterialName.toString()));
    }
    this.WarehouseInputDetailBarcodeDataSource();
  }
  WarehouseInputDetailBarcodeFilter003Change() {
    this.WarehouseInputDetailBarcodeService.List = this.WarehouseInputDetailBarcodeService.BaseResult.List;
    let List = this.WarehouseInputDetailBarcodeService.Filter003.filter((o) => o.Active == true).map((item) => item.Name);
    if (List && List.length > 0) {
      this.WarehouseInputDetailBarcodeService.List = this.WarehouseInputDetailBarcodeService.BaseResult.List.filter((o) => o.ParentName && List.includes(o.ParentName.toString()));
    }
    this.WarehouseInputDetailBarcodeDataSource();
  }
  WarehouseOutputDetailBarcodeModal(element: WarehouseInputDetailBarcode) {
    this.WarehouseOutputDetailBarcodeService.BaseParameter.ParentID = element.ParentID;
    this.WarehouseOutputDetailBarcodeService.BaseParameter.Barcode = element.Barcode;
    this.WarehouseOutputDetailBarcodeService.BaseParameter.ID = element.ID;
    this.WarehouseOutputDetailBarcodeService.BaseParameter.Active = true;
    const dialogConfig = new MatDialogConfig();
    dialogConfig.disableClose = true;
    dialogConfig.autoFocus = true;
    dialogConfig.width = environment.DialogConfigWidth;
    const dialog = this.Dialog.open(WarehouseOutputDetailBarcodeHistoryModalComponent, dialogConfig);
    dialog.afterClosed().subscribe(() => {});
  }
  WarehouseInputDetailBarcodeSave(element: WarehouseInputDetailBarcode) {
    this.WarehouseInputDetailBarcodeService.IsShowLoading = true;
    element.Quantity = element.QuantityOutput + element.QuantityInventory;
    this.WarehouseInputDetailBarcodeService.BaseParameter.BaseModel = element;
    this.WarehouseInputDetailBarcodeService.SaveAsync().subscribe(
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
  }
  WarehouseInputDetailBarcodePrint(element: WarehouseInputDetailBarcode) {
    this.WarehouseInputDetailBarcodeService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeService.BaseParameter.ID = element.ID;
    this.WarehouseInputDetailBarcodeService.PrintAsync().subscribe(
      (res) => {
        this.WarehouseInputDetailBarcodeService.BaseResult = res as BaseResult;
        for (let i = 0; i < this.WarehouseInputDetailBarcodeService.List.length; i++) {
          if (this.WarehouseInputDetailBarcodeService.List[i].ID == this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel.ID) {
            this.WarehouseInputDetailBarcodeService.List[i] = this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel;
            i = this.WarehouseInputDetailBarcodeService.List.length;
          }
        }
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
  WarehouseInputDetailBarcodeExcel2026() {
    this.WarehouseInputDetailBarcodeService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeService.APIURL = environment.APITraceabilityURL;
    this.WarehouseInputDetailBarcodeService.APIRootURL = environment.APITraceabilityRootURL;
    this.WarehouseInputDetailBarcodeService.GetByCategoryDepartmentID_DateBegin_DateEnd_SearchString_FIFO_StockToExcelAsync().subscribe(
      (res) => {
        let url = (res as BaseResult).Message;
        window.open(url, '_blank');
        this.WarehouseInputDetailBarcodeService.APIURL = environment.APIWarehouseInputDetailBarcodeURL;
        this.WarehouseInputDetailBarcodeService.APIRootURL = environment.APIWarehouseInputDetailBarcodeRootURL;
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseInputDetailBarcodeService.IsShowLoading = false;
      },
    );
  }
  WarehouseInputDetailBarcodeExcel() {
    const filteredData = this.WarehouseInputDetailBarcodeService.DataSource ? this.WarehouseInputDetailBarcodeService.DataSource.filteredData : [];
    const worksheetData = [
      ['No', 'OEM', 'Parent', 'Dongjin', 'PART NO', 'FIFO', 'Location', 'Quantity', 'Output', 'IQC', 'Stock', 'Barcode', 'Description', 'Maker', 'ID'],
      ...filteredData.map((element, index) => [
        index + 1,
        element.OriginalEquipmentManufacturer,
        element.ParentName,
        element.MaterialName,
        element.Name,
        element.DateScan,
        element.CategoryLocationName,
        element.Quantity,
        element.QuantityOutput,
        element.QuantityMES,
        element.QuantityInventory,
        element.Barcode,
        element.Description,
        element.Maker,
        element.ID,
      ]),
    ];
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
    let filename = 'WarehouseInputDetailBarcode-' + DateCode + '.xlsx';
    XLSX.writeFile(wb, filename);
  }

  @ViewChild('TABLE') table: ElementRef;
  WarehouseInputDetailBarcodeCompareExcel() {
    const ws: XLSX.WorkSheet = XLSX.utils.table_to_sheet(this.table.nativeElement);
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Sheet1');

    let filename = 'Barcode.xlsx';
    XLSX.writeFile(wb, filename);
  }
  WarehouseInputDetailBarcodeAutoSync() {
    this.WarehouseInputDetailBarcodeService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeService.AutoSyncAsync().subscribe(
      (res) => {
        this.WarehouseInputDetailBarcodeSearch();
      },
      (err) => {},
      () => {
        this.WarehouseInputDetailBarcodeService.IsShowLoading = false;
      },
    );
  }
  UpdateByDongjinCodeAsync(element: WarehouseInputDetailBarcode) {
    this.WarehouseInputDetailBarcodeService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeService.BaseParameter.BaseModel = element;
    this.WarehouseInputDetailBarcodeService.BaseParameter.ID = element.ID;
    this.WarehouseInputDetailBarcodeService.UpdateByDongjinCodeAsync().subscribe(
      (res) => {
        this.WarehouseInputDetailBarcodeService.BaseResult = res as BaseResult;
        for (let i = 0; i < this.WarehouseInputDetailBarcodeService.List.length; i++) {
          if (this.WarehouseInputDetailBarcodeService.List[i].ID == this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel.ID) {
            this.WarehouseInputDetailBarcodeService.List[i] = this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel;
            i = this.WarehouseInputDetailBarcodeService.List.length;
          }
        }
      },
      (err) => {},
      () => {
        this.WarehouseInputDetailBarcodeService.IsShowLoading = false;
      },
    );
  }
}
