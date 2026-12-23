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

import { WarehouseInputDetailBarcode } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.model';
import { WarehouseInputDetailBarcodeService } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.service';

import { CategoryDepartment } from 'src/app/shared/ERP/CategoryDepartment.model';
import { CategoryDepartmentService } from 'src/app/shared/ERP/CategoryDepartment.service';

@Component({
  selector: 'app-warehouse-input-detail-barcode-scan',
  templateUrl: './warehouse-input-detail-barcode-scan.component.html',
  styleUrls: ['./warehouse-input-detail-barcode-scan.component.css'],
})
export class WarehouseInputDetailBarcodeScanComponent {
  @ViewChild('WarehouseInputDetailBarcodeSort') WarehouseInputDetailBarcodeSort: MatSort;
  @ViewChild('WarehouseInputDetailBarcodePaginator') WarehouseInputDetailBarcodePaginator: MatPaginator;

  @ViewChild('SearchString') SearchString!: ElementRef;
  @ViewChild('SearchStringFilter') SearchStringFilter!: ElementRef;

  URLTemplate: string;

  constructor(
    public ActiveRouter: ActivatedRoute,
    public Router: Router,
    public Dialog: MatDialog,

    public NotificationService: NotificationService,
    public DownloadService: DownloadService,
    public WarehouseInputDetailBarcodeService: WarehouseInputDetailBarcodeService,
    public CategoryDepartmentService: CategoryDepartmentService,
  ) {
    this.URLTemplate = this.CategoryDepartmentService.APIRootURL + 'Download/Location2026.xlsx';
    this.WarehouseInputDetailBarcodeService.BaseParameter.Active = true;
    this.CategoryDepartmentSearch();
  }

  ngOnInit(): void {}
  ngAfterViewInit() {
    this.WarehouseInputDetailBarcodeService.BaseParameter.ListChild = [];
    this.SearchString.nativeElement.focus();
  }
  WarehouseInputDetailBarcodeChange(event, files: FileList) {
    if (files) {
      this.WarehouseInputDetailBarcodeService.FileToUpload = files;
      this.WarehouseInputDetailBarcodeService.BaseParameter.Active = false;
      this.WarehouseInputDetailBarcodeService.BaseParameter.Event = event;

      const target: DataTransfer = <DataTransfer>event.target;
      if (target.files.length !== 1) throw new Error('Không thể chọn nhiều file cùng lúc');

      const reader: FileReader = new FileReader();
      reader.onload = (e: any) => {
        const bstr: string = e.target.result;
        const wb: XLSX.WorkBook = XLSX.read(bstr, { type: 'binary' });

        /* Lấy sheet đầu tiên */
        const wsname: string = wb.SheetNames[0];
        const ws: XLSX.WorkSheet = wb.Sheets[wsname];

        /* Chuyển thành dữ liệu JSON */
        const List = XLSX.utils.sheet_to_json(ws);
        for (let i = 0; i < List.length; i++) {
          let WarehouseInputDetailBarcode = {
            Barcode: List[i]['PARTNO'],
            CategoryLocationName: List[i]['Location'],
          };
          this.WarehouseInputDetailBarcodeService.BaseParameter.ListChild.push(WarehouseInputDetailBarcode);
        }

        this.WarehouseInputDetailBarcodeService.DataSource = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.BaseParameter.ListChild);
        this.WarehouseInputDetailBarcodeService.DataSource.sort = this.WarehouseInputDetailBarcodeSort;
        this.WarehouseInputDetailBarcodeService.DataSource.paginator = this.WarehouseInputDetailBarcodePaginator;
      };
      reader.readAsBinaryString(target.files[0]);
      this.WarehouseInputDetailBarcodeService.BaseParameter.Active = true;
    }
  }
  CategoryDepartmentSearch() {
    this.CategoryDepartmentService.BaseParameter.Active = true;
    this.CategoryDepartmentService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CategoryDepartmentService.GetByMembershipID_ActiveToListAsync().subscribe(
      (res) => {
        this.CategoryDepartmentService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        if (this.CategoryDepartmentService.ListFilter && this.CategoryDepartmentService.ListFilter.length > 0) {
          this.WarehouseInputDetailBarcodeService.BaseParameter.CategoryDepartmentID = this.CategoryDepartmentService.ListFilter[0].ID;
          if (this.CategoryDepartmentService.ListFilter.length > 1) {
            let List = this.CategoryDepartmentService.ListFilter.filter((o) => o.Code.includes('Warehouse') || o.Code.includes('FinishGoods') || o.Code.includes('HOOK_RACK'));
            if (List && List.length > 0) {
              this.WarehouseInputDetailBarcodeService.BaseParameter.CategoryDepartmentID = List[0].ID;
            }
          }
        }
      },
      (err) => {},
      () => {},
    );
  }
  WarehouseInputDetailBarcodeSearchString() {
    let IsCheck = false;
    if (this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString && this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString.length > 0) {      
      this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString = this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString.trim();
      this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString = this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString.split('/').pop();
      if (this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString.length < 10) {
        IsCheck = true;
      }
    }
    if (IsCheck == false) {
      let audio = new Audio('/Media/SuccessNot.wav');
      audio.play();
      this.SearchString.nativeElement.focus();
    } else {
      let audio = new Audio('/Media/Success.wav');
      audio.play();
      this.SearchStringFilter.nativeElement.focus();
    }
  }
  WarehouseInputDetailBarcodeSearchStringFilter() {
    if (this.WarehouseInputDetailBarcodeService.BaseParameter.SearchStringFilter && this.WarehouseInputDetailBarcodeService.BaseParameter.SearchStringFilter.length > 0) {
      if (this.WarehouseInputDetailBarcodeService.BaseParameter.SearchStringFilter == this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString) {
        this.Save();
      } else {
        let WarehouseInputDetailBarcode: WarehouseInputDetailBarcode;
        WarehouseInputDetailBarcode = {};
        WarehouseInputDetailBarcode.UpdateUserID = Number(localStorage.getItem(environment.UserID));
        WarehouseInputDetailBarcode.Active = true;
        WarehouseInputDetailBarcode.IsScan = true;
        WarehouseInputDetailBarcode.CategoryDepartmentID = this.WarehouseInputDetailBarcodeService.BaseParameter.CategoryDepartmentID;
        WarehouseInputDetailBarcode.CategoryLocationName = this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString;
        WarehouseInputDetailBarcode.Barcode = this.WarehouseInputDetailBarcodeService.BaseParameter.SearchStringFilter;
        WarehouseInputDetailBarcode.PageSize = this.WarehouseInputDetailBarcodeService.BaseParameter.PageSize;
        this.WarehouseInputDetailBarcodeService.BaseParameter.ListChild.push(WarehouseInputDetailBarcode);

        let audio = new Audio('/Media/Success.wav');
        audio.play();

        this.WarehouseInputDetailBarcodeService.DataSource = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.BaseParameter.ListChild);
        this.WarehouseInputDetailBarcodeService.DataSource.sort = this.WarehouseInputDetailBarcodeSort;
        this.WarehouseInputDetailBarcodeService.DataSource.paginator = this.WarehouseInputDetailBarcodePaginator;

        this.WarehouseInputDetailBarcodeService.BaseParameter.SearchStringFilter = environment.InitializationString;
        this.WarehouseInputDetailBarcodeService.BaseParameter.PageSize = null;
        this.SearchStringFilter.nativeElement.focus();
      }
    }
  }
  Save() {
    this.WarehouseInputDetailBarcodeService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeService.BaseParameter.List = this.WarehouseInputDetailBarcodeService.BaseParameter.ListChild;
    this.WarehouseInputDetailBarcodeService.BaseParameter.ListChild = [];
    this.WarehouseInputDetailBarcodeService.DataSource = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.BaseParameter.ListChild);
    this.WarehouseInputDetailBarcodeService.DataSource.sort = this.WarehouseInputDetailBarcodeSort;
    this.WarehouseInputDetailBarcodeService.DataSource.paginator = this.WarehouseInputDetailBarcodePaginator;
    this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString = environment.InitializationString;
    this.SearchString.nativeElement.focus();
    this.WarehouseInputDetailBarcodeService.IsShowLoading = false;

    this.WarehouseInputDetailBarcodeService.SaveListScanLocationAsync().subscribe(
      (res) => {},
      (err) => {},
      () => {
        this.WarehouseInputDetailBarcodeService.IsShowLoading = false;
      },
    );
  }
  Print() {
    this.Save();
    this.WarehouseInputDetailBarcodePrint();
  }
  WarehouseInputDetailBarcodePrint() {
    this.WarehouseInputDetailBarcodeService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeService.PrintByList20261214Async().subscribe(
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
}
