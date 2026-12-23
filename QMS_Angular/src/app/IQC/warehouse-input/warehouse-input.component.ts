import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

import { WarehouseInput } from 'src/app/shared/ERP/WarehouseInput.model';
import { WarehouseInputService } from 'src/app/shared/ERP/WarehouseInput.service';

import { WarehouseInputDetailBarcode } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.model';
import { WarehouseInputDetailBarcodeService } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.service';

import { WarehouseInputDetailBarcodeQCErrorDialogComponent } from '../warehouse-input-detail-barcode-qcerror-dialog/warehouse-input-detail-barcode-qcerror-dialog.component';

@Component({
  selector: 'app-warehouse-input',
  templateUrl: './warehouse-input.component.html',
  styleUrls: ['./warehouse-input.component.css'],
})
export class WarehouseInputComponent implements OnInit {
  @ViewChild('WarehouseInputSort') WarehouseInputSort: MatSort;
  @ViewChild('WarehouseInputPaginator') WarehouseInputPaginator: MatPaginator;

  @ViewChild('WarehouseInputDetailBarcodeSort') WarehouseInputDetailBarcodeSort: MatSort;
  @ViewChild('WarehouseInputDetailBarcodePaginator') WarehouseInputDetailBarcodePaginator: MatPaginator;

  @ViewChild('SearchString') SearchString!: ElementRef;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public WarehouseInputService: WarehouseInputService,
    public WarehouseInputDetailBarcodeService: WarehouseInputDetailBarcodeService,
    public CompanyService: CompanyService,
  ) {
    this.WarehouseInputDetailBarcodeService.BaseParameter.Active = false;
    this.WarehouseInputDetailBarcodeService.BaseParameter.Count = 0;
    this.CompanySearch();
  }

  ngOnInit(): void {}
  ngAfterViewInit() {
    this.WarehouseInputDetailBarcodeService.List = [];
    this.WarehouseInputDetailBarcodeDataSource();
  }
  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.WarehouseInputService);
  }
  WarehouseInputSearch() {
    this.WarehouseInputService.IsShowLoading = true;
    this.WarehouseInputService.GetByCompanyID_IQCAsync().subscribe(
      (res) => {
        this.WarehouseInputService.List = (res as BaseResult).List.sort((a, b) => (a.Date < b.Date ? 1 : -1));
        this.WarehouseInputService.DataSource = new MatTableDataSource(this.WarehouseInputService.List);
        this.WarehouseInputService.DataSource.sort = this.WarehouseInputSort;
        this.WarehouseInputService.DataSource.paginator = this.WarehouseInputPaginator;

        this.WarehouseInputDetailBarcodeSearchAll();
      },
      (err) => {},
      () => {
        //this.WarehouseInputService.IsShowLoading = false;
      },
    );
  }
  WarehouseInputSearch001() {
    this.WarehouseInputDetailBarcodeService.BaseParameter.Count = this.WarehouseInputDetailBarcodeService.List.filter((o) => o.IsQC == true).length;
    this.WarehouseInputService.BaseParameter.BaseModel.QuantityActual = this.WarehouseInputDetailBarcodeService.List.filter((o) => o.IsQC == true).length;
    this.WarehouseInputService.BaseParameter.BaseModel.QuantityGAP = this.WarehouseInputService.BaseParameter.BaseModel.QuantityBox - this.WarehouseInputService.BaseParameter.BaseModel.QuantityActual;
    for (let i = 0; i < this.WarehouseInputService.List.length; i++) {
      if (this.WarehouseInputService.List[i].ID == this.WarehouseInputService.BaseParameter.BaseModel.ID) {
        this.WarehouseInputDetailBarcodeService.List[i] = this.WarehouseInputService.BaseParameter.BaseModel;
        i = this.WarehouseInputDetailBarcodeService.List.length;
      }
    }
  }
  WarehouseInputChange(element: WarehouseInput) {
    this.WarehouseInputService.BaseParameter.BaseModel = element;
    this.WarehouseInputDetailBarcodeService.BaseParameter.Count = 0;
    this.WarehouseInputDetailBarcodeService.BaseParameter.Count = this.WarehouseInputService.BaseParameter.BaseModel.QuantityActual;
    this.WarehouseInputDetailBarcodeSearch();
  }
  WarehouseInputDetailBarcodeSearchAll() {
    this.WarehouseInputService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeService.BaseParameter.ListID = this.WarehouseInputService.List.map((o) => o.ID);
    this.WarehouseInputDetailBarcodeService.GetIQCByListParentIDToListAsync().subscribe(
      (res) => {
        this.WarehouseInputDetailBarcodeService.ListParent = (res as BaseResult).List;
      },
      (err) => {},
      () => {
        this.WarehouseInputService.IsShowLoading = false;
      },
    );
  }
  WarehouseInputDetailBarcodeSearch() {
    this.WarehouseInputDetailBarcodeService.BaseParameter.ParentID = this.WarehouseInputService.BaseParameter.BaseModel.ID;
    this.WarehouseInputDetailBarcodeService.List = this.WarehouseInputDetailBarcodeService.ListParent.filter((o) => o.ParentID == this.WarehouseInputDetailBarcodeService.BaseParameter.ParentID);
    this.WarehouseInputDetailBarcodeDataSource();
  }
  WarehouseInputDetailBarcodeDataSource() {
    this.WarehouseInputDetailBarcodeService.List = this.WarehouseInputDetailBarcodeService.List.sort((a: any, b: any) => {
      const timeA = a?.UpdateDate ? new Date(a.UpdateDate).getTime() : 0;
      const timeB = b?.UpdateDate ? new Date(b.UpdateDate).getTime() : 0;
      return timeB - timeA;
    });
    this.WarehouseInputDetailBarcodeService.DataSource = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.List);
    this.WarehouseInputDetailBarcodeService.DataSource.sort = this.WarehouseInputDetailBarcodeSort;
    this.WarehouseInputDetailBarcodeService.DataSource.paginator = this.WarehouseInputDetailBarcodePaginator;
  }
  WarehouseInputDetailBarcodeScan() {
    let IsCheck = false;
    this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString = this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString.trim();

    this.WarehouseInputDetailBarcodeService.BaseParameter.BaseModel = this.WarehouseInputDetailBarcodeService.ListParent.find(
      (o) => o.Barcode == this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString,
    );

    if (this.WarehouseInputDetailBarcodeService.BaseParameter.BaseModel == null) {
      //this.NotificationService.warn('Barcode không IQC \n 바코드는 IQC의 일부가 아닙니다 \n Barcode is not part of IQC');
      this.NotificationService.warn('Barcode không thuộc danh sách IQC');
    }

    if (
      this.WarehouseInputDetailBarcodeService.BaseParameter.BaseModel &&
      this.WarehouseInputDetailBarcodeService.BaseParameter.BaseModel.ID > 0 &&
      this.WarehouseInputDetailBarcodeService.BaseParameter.BaseModel.ParentID > 0
    ) {
      this.WarehouseInputService.BaseParameter.BaseModel = this.WarehouseInputService.List.find((o) => o.ID == this.WarehouseInputDetailBarcodeService.BaseParameter.BaseModel.ParentID);
      this.WarehouseInputDetailBarcodeService.List = this.WarehouseInputDetailBarcodeService.ListParent.filter(
        (o) => o.ParentID == this.WarehouseInputDetailBarcodeService.BaseParameter.BaseModel.ParentID,
      );
      if (this.WarehouseInputDetailBarcodeService.List && this.WarehouseInputDetailBarcodeService.List.length > 0) {
        for (let i = 0; i < this.WarehouseInputDetailBarcodeService.List.length; i++) {
          if (this.WarehouseInputDetailBarcodeService.List[i].ID == this.WarehouseInputDetailBarcodeService.BaseParameter.BaseModel.ID) {
            if (this.WarehouseInputDetailBarcodeService.List[i].IsQC == true) {
              //this.NotificationService.warn('Barcode đã IQC \n 바코드에는 IQC 기능이 있습니다 \n Barcode has IQC');
              this.NotificationService.warn('Barcode đã kiểm tra IQC');
            } else {
              IsCheck = true;
              this.WarehouseInputDetailBarcodeService.List[i].UpdateDate = new Date();
              this.WarehouseInputDetailBarcodeService.List[i].UpdateUserID = Number(localStorage.getItem(environment.UserID));
              this.WarehouseInputDetailBarcodeService.List[i].UpdateUserName = localStorage.getItem(environment.UserName);
              this.WarehouseInputDetailBarcodeService.List[i].UpdateUserCode = localStorage.getItem(environment.FullName);
              this.WarehouseInputDetailBarcodeService.List[i].IsQC = true;
              this.WarehouseInputDetailBarcodeService.List[i].Active = true;
            }
            i = this.WarehouseInputDetailBarcodeService.List.length;
          }
        }
        this.WarehouseInputDetailBarcodeDataSource();
      }
    }

    this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString = environment.InitializationString;
    this.SearchString.nativeElement.focus();

    if (IsCheck == false) {
      let audio = new Audio('/Media/SuccessNot.wav');
      audio.play();
    } else {
      let audio = new Audio('/Media/Success.wav');
      audio.play();
    }
  }
  WarehouseInputDetailBarcodePrint(element: WarehouseInputDetailBarcode) {
    this.WarehouseInputService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeService.BaseParameter.BaseModel = element;
    this.WarehouseInputDetailBarcodeService.BaseParameter.ID = element.ID;
    this.WarehouseInputDetailBarcodeService.BaseParameter.MembershipID = element.UpdateUserID;
    this.WarehouseInputDetailBarcodeService.BaseParameter.Name = element.UpdateUserName;
    this.WarehouseInputDetailBarcodeService.BaseParameter.Code = element.UpdateUserCode;
    this.WarehouseInputDetailBarcodeService.BaseParameter.IsQC = true;
    this.WarehouseInputDetailBarcodeService.BaseParameter.Active = true;
    this.WarehouseInputDetailBarcodeService.PrintAsync().subscribe(
      (res) => {
        this.WarehouseInputDetailBarcodeService.BaseResult = res as BaseResult;
        this.NotificationService.OpenWindowByURL(this.WarehouseInputDetailBarcodeService.BaseResult.Message);
        this.WarehouseInputSearch001();
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseInputService.IsShowLoading = false;
      },
    );
  }
  WarehouseInputDetailBarcodeDialog(element: WarehouseInputDetailBarcode) {
    this.WarehouseInputDetailBarcodeService.BaseParameter.BaseModel = element;
    this.WarehouseInputDetailBarcodeService.BaseParameter.ID = element.ID;
    const dialogConfig = new MatDialogConfig();
    dialogConfig.disableClose = true;
    dialogConfig.autoFocus = true;
    dialogConfig.width = environment.DialogConfigWidth;
    const dialog = this.Dialog.open(WarehouseInputDetailBarcodeQCErrorDialogComponent, dialogConfig);
    dialog.afterClosed().subscribe(() => {
      for (let i = 0; i < this.WarehouseInputDetailBarcodeService.List.length; i++) {
        if (this.WarehouseInputDetailBarcodeService.List[i].ID == this.WarehouseInputDetailBarcodeService.BaseParameter.BaseModel.ID) {
          this.WarehouseInputDetailBarcodeService.List[i].QuantityIQCNG = this.WarehouseInputDetailBarcodeService.BaseParameter.BaseModel.QuantityIQCNG;
          i = this.WarehouseInputDetailBarcodeService.List.length;
        }
      }
    });
  }
}
