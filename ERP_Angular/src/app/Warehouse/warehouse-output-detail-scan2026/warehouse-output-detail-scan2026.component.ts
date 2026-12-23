import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { WarehouseOutput } from 'src/app/shared/ERP/WarehouseOutput.model';
import { WarehouseOutputService } from 'src/app/shared/ERP/WarehouseOutput.service';

import { WarehouseOutputDetail } from 'src/app/shared/ERP/WarehouseOutputDetail.model';
import { WarehouseOutputDetailService } from 'src/app/shared/ERP/WarehouseOutputDetail.service';

import { WarehouseOutputDetailBarcode } from 'src/app/shared/ERP/WarehouseOutputDetailBarcode.model';
import { WarehouseOutputDetailBarcodeService } from 'src/app/shared/ERP/WarehouseOutputDetailBarcode.service';

import { WarehouseInputDetailBarcode } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.model';
import { WarehouseInputDetailBarcodeService } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.service';

import { CategoryDepartment } from 'src/app/shared/ERP/CategoryDepartment.model';
import { CategoryDepartmentService } from 'src/app/shared/ERP/CategoryDepartment.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

import { Membership } from 'src/app/shared/ERP/Membership.model';
import { MembershipService } from 'src/app/shared/ERP/Membership.service';
import { WarehouseOutputFIFOComponent } from '../warehouse-output-fifo/warehouse-output-fifo.component';

@Component({
  selector: 'app-warehouse-output-detail-scan2026',
  templateUrl: './warehouse-output-detail-scan2026.component.html',
  styleUrls: ['./warehouse-output-detail-scan2026.component.css']
})
export class WarehouseOutputDetailScan2026Component implements OnInit {

  @ViewChild('WarehouseOutputSort') WarehouseOutputSort: MatSort;
  @ViewChild('WarehouseOutputPaginator') WarehouseOutputPaginator: MatPaginator;

  @ViewChild('WarehouseOutputDetailSort') WarehouseOutputDetailSort: MatSort;
  @ViewChild('WarehouseOutputDetailPaginator') WarehouseOutputDetailPaginator: MatPaginator;

  @ViewChild('WarehouseOutputDetailBarcodeSort') WarehouseOutputDetailBarcodeSort: MatSort;
  @ViewChild('WarehouseOutputDetailBarcodePaginator') WarehouseOutputDetailBarcodePaginator: MatPaginator;

  WarehouseOutputDetailBarcodeActiveCount: number = environment.InitializationNumber;

  IsBarcodeView: boolean = false;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public WarehouseOutputService: WarehouseOutputService,
    public WarehouseOutputDetailService: WarehouseOutputDetailService,
    public WarehouseOutputDetailBarcodeService: WarehouseOutputDetailBarcodeService,
    public WarehouseInputDetailBarcodeService: WarehouseInputDetailBarcodeService,
    public CompanyService: CompanyService,
    public CategoryDepartmentService: CategoryDepartmentService,

    public MembershipService: MembershipService,
  ) {
    this.WarehouseOutputService.List = [];
    this.WarehouseOutputDetailService.List = [];
    this.WarehouseOutputDetailBarcodeService.List = [];
    this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString = environment.InitializationString;
    this.MembershipSearch();
    this.CompanySearch();
  }

  ngOnInit(): void {}
  ngAfterViewInit() {
    setTimeout(() => {
      this.WarehouseOutputSearch();
    });
    this.StartTimer();
  }
  StartTimer() {
    setInterval(() => {
      this.WarehouseOutputSearch();
    }, environment.Timer);
  }
  Date(value) {
    this.WarehouseOutputService.BaseParameter.Date = new Date(value);
  }
  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.WarehouseOutputService);
    this.CompanyChange();
  }
  CompanyChange() {
    this.CategoryDepartmentSearch();
  }
  CategoryDepartmentSearch() {
    this.CategoryDepartmentService.BaseParameter.CompanyID = this.WarehouseOutputService.BaseParameter.CompanyID;
    this.CategoryDepartmentService.ComponentGetByMembershipID_CompanyID_ActiveToListAsync(this.WarehouseOutputService);
    this.CategoryDepartmentService.ComponentGetByCompanyIDAndActiveToList(this.WarehouseOutputService);
  }
  WarehouseOutputPrintByCategoryDepartmentID_Date_20261130() {
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseOutputService.PrintByCategoryDepartmentID_Date_20261130Async().subscribe(
      (res) => {
        this.WarehouseOutputService.BaseResult = res as BaseResult;
        this.NotificationService.OpenWindowByURL(this.WarehouseOutputService.BaseResult.Message);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
  }
  MembershipSearch() {
    this.MembershipService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.MembershipService.BaseParameter.CategoryPositionID = environment.CategoryPositionID;
    this.MembershipService.BaseParameter.Active = true;
    this.MembershipService.GetByMembershipID_CategoryPositionID_ActiveToListAsync().subscribe(
      (res) => {
        this.MembershipService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.Name > b.Name ? 1 : -1));
      },
      (err) => {},
      () => {},
    );
  }
  WarehouseOutputScan() {
    this.WarehouseOutputService.BaseParameter.SearchString = this.WarehouseOutputService.BaseParameter.SearchString.trim();

    let IsCheck = true;
    if (this.WarehouseInputDetailBarcodeService.BaseParameter.IsFIFO == true) {
      IsCheck = false;
      let BarcodeArray = this.WarehouseInputDetailBarcodeService.BaseParameter.Barcode.split('$$');
      BarcodeArray.pop();
      let GroupCode = BarcodeArray.join('$$');

      let ListWarehouseOutputDetailBarcodeCheck = this.WarehouseOutputDetailBarcodeService.List;
      ListWarehouseOutputDetailBarcodeCheck = ListWarehouseOutputDetailBarcodeCheck.filter(
        (o) => o.Barcode != null && o.Barcode.length > 0 && o.Barcode?.toLowerCase().includes(GroupCode.toLowerCase()),
      );

      if (ListWarehouseOutputDetailBarcodeCheck && ListWarehouseOutputDetailBarcodeCheck.length > 0) {
        IsCheck = true;
      }
    }

    if (IsCheck == false) {
      let audio = new Audio('/Media/SuccessNot.wav');
      audio.play();

      let MaterialName = this.WarehouseOutputService.BaseParameter.SearchString.split('$$')[0];
      this.WarehouseOutputDetailBarcodeService.ListYear = this.WarehouseOutputDetailBarcodeService.List.filter(
        (o) => o.MaterialName != null && o.MaterialName.length > 0 && o.MaterialName.toLowerCase() == MaterialName.toLowerCase(),
      );
      this.WarehouseOutputDetailBarcodeService.BaseParameter.Barcode = this.WarehouseOutputService.BaseParameter.SearchString;

      const dialogConfig = new MatDialogConfig();
      dialogConfig.disableClose = true;
      dialogConfig.autoFocus = true;
      dialogConfig.width = environment.DialogConfigWidth;
      const dialog = this.Dialog.open(WarehouseOutputFIFOComponent, dialogConfig);
      dialog.afterClosed().subscribe(() => {
        this.WarehouseOutputDetailBarcodeSearch(this.WarehouseOutputService.BaseParameter.BaseModel);
      });
    } else {
      if (this.WarehouseOutputService.BaseParameter.SearchString && this.WarehouseOutputService.BaseParameter.SearchString.length > 0) {
        let IsSave = true;
        if (this.WarehouseOutputService.BaseParameter.SearchString == this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString) {
          IsSave = false;
        } else {
          this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString = this.WarehouseOutputService.BaseParameter.SearchString;
        }
        if (IsSave == false) {
          this.NotificationService.warn(environment.ScanNotSuccess);
          let audio = new Audio('/Media/SuccessNot.wav');
          audio.play();
        }
        if (IsSave == true) {
          let IsCheck = false;
          if (this.WarehouseOutputDetailBarcodeService.List && this.WarehouseOutputDetailBarcodeService.List.length > 0) {
            for (let i = 0; i < this.WarehouseOutputDetailBarcodeService.List.length; i++) {
              if (this.WarehouseOutputDetailBarcodeService.List[i].Barcode == this.WarehouseOutputService.BaseParameter.SearchString) {
                IsCheck = true;
                this.WarehouseOutputDetailBarcodeService.List[i].Active = IsCheck;
                this.WarehouseOutputDetailBarcodeService.List[i].DateScan = new Date();
                i = this.WarehouseOutputDetailBarcodeService.List.length;
              }
            }
          }
          if (IsCheck == true) {
            this.NotificationService.warn(environment.ScanSuccess);
            let audio = new Audio('/Media/Success.wav');
            audio.play();
          } else {
            this.NotificationService.warn(environment.ScanSuccess);
            let audio = new Audio('/Media/Success.wav');
            audio.play();
          }
          this.WarehouseOutputDetailBarcodeCheck();

          this.WarehouseOutputService.BaseParameter.ID = this.WarehouseOutputService.BaseParameter.BaseModel.ID;
          this.WarehouseOutputService.BaseParameter.UpdateUserID = Number(localStorage.getItem(environment.UserID));
          this.WarehouseOutputService.GetByBarcodeFreedomNoFIFOAsync().subscribe(
            (res) => {
              this.WarehouseOutputService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
              this.WarehouseOutputDetailSearch(this.WarehouseOutputService.BaseParameter.BaseModel);
              this.WarehouseOutputDetailBarcodeSearch(this.WarehouseOutputService.BaseParameter.BaseModel);
            },
            (err) => {},
            () => {},
          );
        }
      }
    }

    // if (this.WarehouseOutputService.BaseParameter.SearchString && this.WarehouseOutputService.BaseParameter.SearchString.length > 0) {
    //   let IsSave = true;
    //   if (this.WarehouseOutputService.BaseParameter.SearchString == this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString) {
    //     IsSave = false;
    //   }
    //   else {
    //     this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString = this.WarehouseOutputService.BaseParameter.SearchString;
    //   }
    //   if (IsSave == false) {
    //     this.NotificationService.warn(environment.ScanNotSuccess);
    //     let audio = new Audio("/Media/SuccessNot.wav");
    //     audio.play();
    //   }
    //   if (IsSave == true) {
    //     let IsCheck = false;
    //     if (this.WarehouseOutputDetailBarcodeService.List && this.WarehouseOutputDetailBarcodeService.List.length > 0) {
    //       for (let i = 0; i < this.WarehouseOutputDetailBarcodeService.List.length; i++) {
    //         if (this.WarehouseOutputDetailBarcodeService.List[i].Barcode == this.WarehouseOutputService.BaseParameter.SearchString) {
    //           IsCheck = true;
    //           this.WarehouseOutputDetailBarcodeService.List[i].Active = IsCheck;
    //           this.WarehouseOutputDetailBarcodeService.List[i].DateScan = new Date();
    //           i = this.WarehouseOutputDetailBarcodeService.List.length;
    //         }
    //       }
    //     }
    //     if (IsCheck == true) {
    //       this.NotificationService.warn(environment.ScanSuccess);
    //       let audio = new Audio("/Media/Success.wav");
    //       audio.play();
    //     }
    //     else {
    //       this.NotificationService.warn(environment.ScanNotSuccess);
    //       let audio = new Audio("/Media/SuccessNot.wav");
    //       audio.play();
    //     }
    //     this.WarehouseOutputDetailBarcodeCheck();

    //     this.WarehouseOutputService.BaseParameter.ID = this.WarehouseOutputService.BaseParameter.BaseModel.ID;
    //     this.WarehouseOutputService.BaseParameter.UpdateUserID = Number(localStorage.getItem(environment.UserID));
    //     this.WarehouseOutputService.GetByBarcodeFreedomNoFIFOAsync().subscribe(
    //       res => {
    //         this.WarehouseOutputService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
    //         this.WarehouseOutputDetailSearch(this.WarehouseOutputService.BaseParameter.BaseModel);
    //         this.WarehouseOutputDetailBarcodeSearch(this.WarehouseOutputService.BaseParameter.BaseModel);
    //       },
    //       err => {
    //       },
    //       () => {
    //       }
    //     );
    //   }
    // }
    this.WarehouseOutputService.BaseParameter.SearchString = environment.InitializationString;
  }
  WarehouseOutputSearch() {
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseOutputService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.WarehouseOutputService.BaseParameter.Active = true;
    this.WarehouseOutputService.BaseParameter.IsComplete = false;
    this.WarehouseOutputService.BaseParameter.Action = 1;
    this.WarehouseOutputService.GetByMembershipID_Active_IsComplete_ActionToListAsync().subscribe(
      (res) => {
        this.WarehouseOutputService.List = (res as BaseResult).List.sort((a, b) => (a.Date < b.Date ? 1 : -1));
        for (let i = 0; i < this.WarehouseOutputService.List.length; i++) {
          this.WarehouseOutputService.List[i].Root = false;
        }
        this.WarehouseOutputService.DataSource = new MatTableDataSource(this.WarehouseOutputService.List);
        this.WarehouseOutputService.DataSource.sort = this.WarehouseOutputSort;
        this.WarehouseOutputService.DataSource.paginator = this.WarehouseOutputPaginator;

        let audio = new Audio('/Media/Success.wav');
        audio.play();
      },
      (err) => {},
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
  }
  WarehouseOutputSave(element: WarehouseOutput) {
    //this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseOutputService.BaseParameter.BaseModel = element;
    this.WarehouseOutputService.SaveAsync().subscribe(
      (res) => {
        this.WarehouseOutputService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.WarehouseOutputSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
    if (element.IsComplete == true) {
      this.WarehouseOutputService.List = this.WarehouseOutputService.List.filter((o) => o.ID != element.ID);
      this.WarehouseOutputService.DataSource = new MatTableDataSource(this.WarehouseOutputService.List);
      this.WarehouseOutputService.DataSource.sort = this.WarehouseOutputSort;
      this.WarehouseOutputService.DataSource.paginator = this.WarehouseOutputPaginator;
    }
    let audio = new Audio('/Media/Success.wav');
    audio.play();
  }
  WarehouseOutputPrint(element: WarehouseOutput) {
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseOutputService.BaseParameter.ID = element.ID;
    this.WarehouseOutputService.BaseParameter.Active = element.IsComplete;
    this.WarehouseOutputService.Print20260926Async().subscribe(
      (res) => {
        this.WarehouseOutputService.BaseResult = res as BaseResult;
        this.NotificationService.OpenWindowByURL(this.WarehouseOutputService.BaseResult.Message);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
  }
  WarehouseOutputPrint20261007(element: WarehouseOutput) {
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseOutputService.BaseParameter.ID = element.ID;
    this.WarehouseOutputService.BaseParameter.Active = element.IsComplete;
    this.WarehouseOutputService.Print20261007Async().subscribe(
      (res) => {
        this.WarehouseOutputService.BaseResult = res as BaseResult;
        this.NotificationService.OpenWindowByURL(this.WarehouseOutputService.BaseResult.Message);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
  }
  WarehouseOutputPrint2026(element: WarehouseOutput) {
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseOutputService.BaseParameter.ID = element.ID;
    this.WarehouseOutputService.BaseParameter.Active = element.IsComplete;
    this.WarehouseOutputService.PrintGroup2026Async().subscribe(
      (res) => {
        this.WarehouseOutputService.BaseResult = res as BaseResult;
        this.NotificationService.OpenWindowByURL(this.WarehouseOutputService.BaseResult.Message);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
  }
  WarehouseOutputChange(element: WarehouseOutput) {
    this.WarehouseOutputDetailBarcodeSearch(element);
    this.WarehouseOutputDetailSearch(element);
  }
  WarehouseOutputDetailSearch(element: WarehouseOutput) {
    this.WarehouseOutputDetailService.List = [];
    this.WarehouseOutputDetailService.BaseParameter.Active = true;
    this.WarehouseOutputDetailService.BaseParameter.ParentID = element.ID;
    this.WarehouseOutputDetailService.GetByParentIDAndActiveToListAsync().subscribe(
      (res) => {
        this.WarehouseOutputDetailService.List = (res as BaseResult).List;
        this.WarehouseOutputDetailService.DataSource = new MatTableDataSource(this.WarehouseOutputDetailService.List);
        this.WarehouseOutputDetailService.DataSource.sort = this.WarehouseOutputDetailSort;
        this.WarehouseOutputDetailService.DataSource.paginator = this.WarehouseOutputDetailPaginator;
      },
      (err) => {},
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
  }
  WarehouseOutputDetailBarcodeSearch(element: WarehouseOutput) {
    this.WarehouseOutputDetailBarcodeService.List = [];
    this.WarehouseOutputService.BaseParameter.BaseModel = element;
    this.WarehouseOutputDetailBarcodeService.BaseParameter.ParentID = this.WarehouseOutputService.BaseParameter.BaseModel.ID;
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseOutputDetailBarcodeService.GetByParentIDToListAsync().subscribe(
      (res) => {
        this.WarehouseOutputDetailBarcodeService.List = (res as BaseResult).List;
        this.WarehouseOutputDetailBarcodeService.DataSource = new MatTableDataSource(this.WarehouseOutputDetailBarcodeService.List);
        this.WarehouseOutputDetailBarcodeService.DataSource.sort = this.WarehouseOutputDetailBarcodeSort;
        this.WarehouseOutputDetailBarcodeService.DataSource.paginator = this.WarehouseOutputDetailBarcodePaginator;
        if (this.WarehouseOutputDetailBarcodeService.List.length == 0) {
          this.IsBarcodeView = false;
        }
        this.WarehouseOutputDetailBarcodeCheck();
      },
      (err) => {},
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
  }
  WarehouseOutputDetailBarcodeCheck() {
    if (this.WarehouseOutputDetailBarcodeService.List) {
      if (this.WarehouseOutputDetailBarcodeService.List.length > 0) {
        this.WarehouseOutputDetailBarcodeActiveCount = environment.InitializationNumber;
        let IsCheck = true;
        for (let i = 0; i < this.WarehouseOutputDetailBarcodeService.List.length; i++) {
          if (this.WarehouseOutputDetailBarcodeService.List[i].Active == true) {
            this.WarehouseOutputDetailBarcodeActiveCount = this.WarehouseOutputDetailBarcodeActiveCount + 1;
          } else {
            IsCheck = false;
          }
        }
        if (IsCheck == true) {
          this.WarehouseOutputSearch();
        }
      }
    }
  }
  WarehouseOutputDetailBarcodeSave(element: WarehouseOutputDetailBarcode) {
    this.WarehouseOutputService.IsShowLoading = true;
    element.ParentID = this.WarehouseOutputService.BaseParameter.BaseModel.ID;
    this.WarehouseOutputDetailBarcodeService.BaseParameter.BaseModel = element;
    this.WarehouseOutputDetailBarcodeService.SaveAsync().subscribe(
      (res) => {
        this.NotificationService.warn(environment.SaveSuccess);
        this.WarehouseOutputSearch();
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
  }
  WarehouseInputDetailBarcodePrint(element: WarehouseOutputDetailBarcode) {
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeService.BaseParameter.ParentID = element.ParentID;
    this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString = element.Barcode;
    this.WarehouseInputDetailBarcodeService.PrintBarcode_WarehouseOutputIDAsync().subscribe(
      (res) => {
        this.WarehouseInputDetailBarcodeService.BaseResult = res as BaseResult;
        this.NotificationService.OpenWindowByURL(this.WarehouseInputDetailBarcodeService.BaseResult.Message);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
  }
}