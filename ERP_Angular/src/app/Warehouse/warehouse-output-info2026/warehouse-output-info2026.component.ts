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

import { Material } from 'src/app/shared/ERP/Material.model';
import { MaterialService } from 'src/app/shared/ERP/Material.service';
import { CategoryUnit } from 'src/app/shared/ERP/CategoryUnit.model';
import { CategoryUnitService } from 'src/app/shared/ERP/CategoryUnit.service';
import { MaterialConvert } from 'src/app/shared/ERP/MaterialConvert.model';
import { MaterialConvertService } from 'src/app/shared/ERP/MaterialConvert.service';

import { WarehouseRequest } from 'src/app/shared/ERP/WarehouseRequest.model';
import { WarehouseRequestService } from 'src/app/shared/ERP/WarehouseRequest.service';
import { MaterialModalComponent } from 'src/app/PC/material-modal/material-modal.component';
import { WarehouseOutputDetailBarcodeModalComponent } from '../warehouse-output-detail-barcode-modal/warehouse-output-detail-barcode-modal.component';
import { WarehouseOutputFIFOComponent } from '../warehouse-output-fifo/warehouse-output-fifo.component';

@Component({
  selector: 'app-warehouse-output-info2026',
  templateUrl: './warehouse-output-info2026.component.html',
  styleUrls: ['./warehouse-output-info2026.component.css'],
})
export class WarehouseOutputInfo2026Component implements OnInit {
  @ViewChild('WarehouseOutputDetailSort') WarehouseOutputDetailSort: MatSort;
  @ViewChild('WarehouseOutputDetailPaginator') WarehouseOutputDetailPaginator: MatPaginator;

  @ViewChild('WarehouseOutputDetailBarcodeSort') WarehouseOutputDetailBarcodeSort: MatSort;
  @ViewChild('WarehouseOutputDetailBarcodePaginator') WarehouseOutputDetailBarcodePaginator: MatPaginator;

  @ViewChild('WarehouseInputDetailBarcodeSort') WarehouseInputDetailBarcodeSort: MatSort;
  @ViewChild('WarehouseInputDetailBarcodePaginator') WarehouseInputDetailBarcodePaginator: MatPaginator;

  @ViewChild('Barcode') Barcode!: ElementRef;

  ProductionOrderURL: string = environment.ProductionOrderURL;

  constructor(
    public ActiveRouter: ActivatedRoute,
    public Router: Router,
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public WarehouseOutputService: WarehouseOutputService,
    public WarehouseOutputDetailService: WarehouseOutputDetailService,
    public WarehouseOutputDetailBarcodeService: WarehouseOutputDetailBarcodeService,
    public WarehouseInputDetailBarcodeService: WarehouseInputDetailBarcodeService,

    public CategoryDepartmentService: CategoryDepartmentService,
    public CompanyService: CompanyService,
    public MaterialService: MaterialService,
    public MaterialConvertService: MaterialConvertService,
    public CategoryUnitService: CategoryUnitService,
    public WarehouseRequestService: WarehouseRequestService,
  ) {
    this.WarehouseOutputService.BaseParameter.BaseModel = {};

    this.WarehouseOutputDetailService.List = [];
    this.WarehouseOutputDetailService.DataSource = new MatTableDataSource(this.WarehouseOutputDetailService.List);
    this.WarehouseOutputDetailService.DataSource.sort = this.WarehouseOutputDetailSort;
    this.WarehouseOutputDetailService.DataSource.paginator = this.WarehouseOutputDetailPaginator;

    this.WarehouseOutputDetailBarcodeService.List = [];
    this.WarehouseOutputDetailBarcodeService.DataSource = new MatTableDataSource(this.WarehouseOutputDetailBarcodeService.List);
    this.WarehouseOutputDetailBarcodeService.DataSource.sort = this.WarehouseOutputDetailBarcodeSort;
    this.WarehouseOutputDetailBarcodeService.DataSource.paginator = this.WarehouseOutputDetailBarcodePaginator;

    //this.WarehouseRequestSearch();
    //this.MaterialConvertSearch();
    this.CategoryUnitSearch();
    //this.MaterialSearch();
    this.CompanySearch();
    this.Router.events.forEach((event) => {
      if (event instanceof NavigationEnd) {
        this.WarehouseOutputService.BaseParameter.ID = Number(this.ActiveRouter.snapshot.params.ID);
        this.WarehouseOutputSearch();
      }
    });
  }

  ngOnInit(): void {}
  ngAfterViewInit() {}
  RowNextFocus(currentIndex: number) {
    // Tính toán index của dòng tiếp theo
    const nextIndex = currentIndex + 1;

    // Đợi một chút để Angular ổn định DOM (nếu cần)
    setTimeout(() => {
      const nextInput = document.getElementById('WarehouseInputDetailBarcodeQuantity' + nextIndex) as HTMLInputElement;

      if (nextInput) {
        nextInput.focus();
        nextInput.select();
      } else {
      }
    }, 10);
  }
  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.WarehouseOutputService);
    this.CompanyChange();
  }
  CompanyChange() {
    this.CategoryDepartmentSearch();
  }
  CategoryDepartmentSearch() {
    this.CategoryDepartmentService.BaseParameter.CompanyID = this.WarehouseOutputService.BaseParameter.BaseModel.CompanyID;
    this.CategoryDepartmentService.ComponentGetByMembershipID_CompanyID_ActiveToListAsync(this.WarehouseOutputService);
    this.CategoryDepartmentService.ComponentGetByCompanyIDAndActiveToList(this.WarehouseOutputService);
  }
  WarehouseRequestSearch() {
    this.WarehouseRequestService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.WarehouseRequestService.ComponentGetByMembershipID_ConfirmToListAsync(this.WarehouseOutputService);
  }
  CategoryUnitSearch() {
    this.CategoryUnitService.BaseParameter.Active = true;
    this.CategoryUnitService.ComponentGetByActiveToListAsync(this.WarehouseOutputService);
  }
  MaterialConvertSearch() {
    this.MaterialConvertService.BaseParameter.Active = true;
    this.MaterialConvertService.ComponentGetByActiveToListAsync(this.WarehouseOutputService);
  }
  MaterialSearchByWarehouseOutputID() {
    this.MaterialService.BaseParameter.GeneralID = this.WarehouseOutputService.BaseParameter.BaseModel.ID;
    this.MaterialService.ComponentGetByWarehouseOutputIDToListAsync(this.WarehouseOutputService);
  }
  MaterialSearch() {
    this.MaterialService.BaseParameter.Active = true;
    this.MaterialService.ComponentGetByActiveToListAsync(this.WarehouseOutputService);
  }
  MaterialFilter(searchString: string) {
    this.MaterialService.Filter(searchString);
  }
  MaterialFilter02(searchString: string) {
    this.MaterialService.Filter02(searchString);
  }
  Date(value) {
    this.WarehouseOutputService.BaseParameter.BaseModel.Date = new Date(value);
  }
  WarehouseOutputFileNameChange(files: FileList) {
    if (files) {
      this.WarehouseOutputService.FileToUpload = files;
      this.WarehouseOutputService.File = files.item(0);
    }
  }
  WarehouseOutputSearch() {
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseOutputService.GetByIDAsync().subscribe(
      (res) => {
        this.WarehouseOutputService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.CompanyChange();
        this.WarehouseOutputDetailSearch();
        this.MaterialSearchByWarehouseOutputID();
        this.WarehouseOutputDetailBarcodeSearch();
      },
      (err) => {},
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
  }
  Add(ID: number) {
    this.Router.navigateByUrl('WarehouseOutputInfo/' + ID);
    this.WarehouseOutputService.BaseParameter.ID = ID;
    this.WarehouseOutputSearch();
  }
  Save() {
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseOutputService.BaseParameter.ID = this.WarehouseOutputService.BaseParameter.BaseModel.ID;
    this.WarehouseOutputService.SaveAsync().subscribe(
      (res) => {
        this.WarehouseOutputService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.WarehouseOutputService.FileToUpload = null;
        this.WarehouseOutputService.BaseParameter.Event = null;
        this.NotificationService.warn(environment.SaveSuccess);
        if (this.WarehouseOutputService.BaseParameter.ID == 0) {
          this.Add(this.WarehouseOutputService.BaseParameter.BaseModel.ID);
        }
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
    this.NotificationService.warn(environment.SaveSuccess);
  }
  WarehouseOutputPrint() {
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseOutputService.BaseParameter.ID = this.WarehouseOutputService.BaseParameter.BaseModel.ID;
    this.WarehouseOutputService.BaseParameter.Active = this.WarehouseOutputService.BaseParameter.BaseModel.IsComplete;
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
  WarehouseOutputDetailSearch() {
    if (this.WarehouseOutputDetailService.BaseParameter.SearchString.length > 0) {
      this.WarehouseOutputDetailService.BaseParameter.SearchString = this.WarehouseOutputDetailService.BaseParameter.SearchString.trim();
      if (this.WarehouseOutputDetailService.DataSource) {
        this.WarehouseOutputDetailService.DataSource.filter = this.WarehouseOutputDetailService.BaseParameter.SearchString.toLowerCase();
      }
    } else {
      this.WarehouseOutputDetailService.BaseParameter.ParentID = this.WarehouseOutputService.BaseParameter.BaseModel.ID;
      this.WarehouseOutputService.IsShowLoading = true;
      this.WarehouseOutputDetailService.GetByParentIDAndEmptyToListAsync().subscribe(
        (res) => {
          this.WarehouseOutputDetailService.List = (res as BaseResult).List.sort((a, b) => (a.Code > b.Code ? 1 : -1));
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
  }
  WarehouseOutputDetailDelete(element: WarehouseOutputDetail) {
    this.WarehouseOutputDetailService.BaseParameter.ID = element.ID;
    if (confirm(environment.DeleteConfirm)) {
      this.WarehouseOutputService.IsShowLoading = true;
      this.WarehouseOutputDetailService.RemoveAsync().subscribe(
        (res) => {
          this.WarehouseOutputDetailSearch();
          this.NotificationService.warn(environment.DeleteSuccess);
        },
        (err) => {
          this.NotificationService.warn(environment.DeleteNotSuccess);
        },
        () => {
          this.WarehouseOutputService.IsShowLoading = false;
        },
      );
    }
  }
  WarehouseOutputDetailSave(element: WarehouseOutputDetail) {
    this.WarehouseOutputService.IsShowLoading = true;
    element.ParentID = this.WarehouseOutputService.BaseParameter.BaseModel.ID;
    this.WarehouseOutputDetailService.BaseParameter.BaseModel = element;
    this.WarehouseOutputDetailService.SaveAsync().subscribe(
      (res) => {
        this.WarehouseOutputDetailSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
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
  MaterialModal(element: WarehouseOutputDetail) {
    this.WarehouseOutputService.IsShowLoading = true;
    this.MaterialService.BaseParameter.ID = element.MaterialID;
    this.MaterialService.GetByIDAsync().subscribe(
      (res) => {
        this.MaterialService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.MaterialModalOpen(this.MaterialService.BaseParameter.BaseModel);
      },
      (err) => {},
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
  }
  MaterialChange(element: WarehouseOutputDetail) {
    let List = this.MaterialService.ListFilter.filter((item) => item.ID == element.MaterialID);
    if (List) {
      if (List.length > 0) {
      }
    }
  }
  WarehouseOutputDetailBarcodeModal(element: WarehouseOutputDetail) {
    this.WarehouseOutputDetailBarcodeService.BaseParameter.GeneralID = element.ID;
    const dialogConfig = new MatDialogConfig();
    dialogConfig.disableClose = true;
    dialogConfig.autoFocus = true;
    dialogConfig.width = environment.DialogConfigWidth;
    const dialog = this.Dialog.open(WarehouseOutputDetailBarcodeModalComponent, dialogConfig);
    dialog.afterClosed().subscribe(() => {});
  }
  WarehouseOutputDetailBarcodeSearch() {
    if (this.WarehouseOutputDetailBarcodeService.BaseParameter.SearchString.length > 0) {
      this.WarehouseOutputDetailBarcodeService.BaseParameter.SearchString = this.WarehouseOutputDetailBarcodeService.BaseParameter.SearchString.trim();
      if (this.WarehouseOutputDetailBarcodeService.DataSource) {
        this.WarehouseOutputDetailBarcodeService.DataSource.filter = this.WarehouseOutputDetailBarcodeService.BaseParameter.SearchString.toLowerCase();
      }
    } else {
      this.WarehouseOutputDetailBarcodeService.BaseParameter.ParentID = this.WarehouseOutputService.BaseParameter.BaseModel.ID;
      this.WarehouseOutputService.IsShowLoading = true;
      this.WarehouseOutputDetailBarcodeService.GetByParentIDAndEmptyToListAsync().subscribe(
        (res) => {
          this.WarehouseOutputDetailBarcodeService.List = (res as BaseResult).List.sort((a, b) => (a.Code > b.Code ? 1 : -1));
          this.WarehouseOutputDetailBarcodeService.DataSource = new MatTableDataSource(this.WarehouseOutputDetailBarcodeService.List);
          this.WarehouseOutputDetailBarcodeService.DataSource.sort = this.WarehouseOutputDetailBarcodeSort;
          this.WarehouseOutputDetailBarcodeService.DataSource.paginator = this.WarehouseOutputDetailBarcodePaginator;
        },
        (err) => {},
        () => {
          this.WarehouseOutputService.IsShowLoading = false;
        },
      );
    }
  }
  WarehouseOutputDetailBarcodeDelete(element: WarehouseOutputDetailBarcode) {
    this.WarehouseOutputDetailBarcodeService.BaseParameter.ID = element.ID;
    if (confirm(environment.DeleteConfirm)) {
      this.WarehouseOutputService.IsShowLoading = true;
      this.WarehouseOutputDetailBarcodeService.RemoveAsync().subscribe(
        (res) => {
          this.WarehouseOutputDetailBarcodeSearch();
          this.NotificationService.warn(environment.DeleteSuccess);
        },
        (err) => {
          this.NotificationService.warn(environment.DeleteNotSuccess);
        },
        () => {
          this.WarehouseOutputService.IsShowLoading = false;
        },
      );
    }
  }
  WarehouseOutputDetailBarcodeSave(element: WarehouseOutputDetailBarcode) {
    this.WarehouseOutputService.IsShowLoading = true;
    element.ParentID = this.WarehouseOutputService.BaseParameter.BaseModel.ID;
    this.WarehouseOutputDetailBarcodeService.BaseParameter.BaseModel = element;
    this.WarehouseOutputDetailBarcodeService.SaveAsync().subscribe(
      (res) => {
        this.WarehouseOutputDetailSearch();
        this.WarehouseOutputDetailBarcodeSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
  }
  WarehouseInputDetailBarcodeSearch() {
    this.WarehouseInputDetailBarcodeService.BaseParameter.Barcode = this.WarehouseInputDetailBarcodeService.BaseParameter.Barcode.trim();
    let IsCheck = true;
    if (this.WarehouseInputDetailBarcodeService.BaseParameter.IsFIFO == true) {
      IsCheck = false;
      this.WarehouseOutputDetailBarcodeService.BaseParameter.BaseModel = this.WarehouseOutputDetailBarcodeService.List.find(
        (o) => o.Barcode == this.WarehouseInputDetailBarcodeService.BaseParameter.Barcode,
      );
      if (this.WarehouseOutputDetailBarcodeService.BaseParameter.BaseModel && this.WarehouseOutputDetailBarcodeService.BaseParameter.BaseModel.ID > 0) {
        IsCheck = true;
      }
    }

    if (IsCheck == false) {
      let audio = new Audio('/Media/SuccessNot.wav');
      audio.play();

      let MaterialName = this.WarehouseInputDetailBarcodeService.BaseParameter.Barcode.split('$$')[0];
      this.WarehouseOutputDetailBarcodeService.ListYear = this.WarehouseOutputDetailBarcodeService.List.filter(
        (o) => o.MaterialName != null && o.MaterialName.length > 0 && o.MaterialName.toLowerCase() == MaterialName.toLowerCase(),
      );
      this.WarehouseOutputDetailBarcodeService.BaseParameter.Barcode = this.WarehouseInputDetailBarcodeService.BaseParameter.Barcode;

      const dialogConfig = new MatDialogConfig();
      dialogConfig.disableClose = true;
      dialogConfig.autoFocus = true;
      dialogConfig.width = environment.DialogConfigWidth;
      const dialog = this.Dialog.open(WarehouseOutputFIFOComponent, dialogConfig);
      dialog.afterClosed().subscribe(() => {
        this.WarehouseOutputDetailBarcodeSearch();
      });
    } else {
      this.WarehouseOutputService.IsShowLoading = true;
      this.WarehouseInputDetailBarcodeService.BaseParameter.CategoryDepartmentID = this.WarehouseOutputService.BaseParameter.BaseModel.SupplierID;
      this.WarehouseInputDetailBarcodeService.GetByCategoryDepartmentID_BarcodeAsync().subscribe(
        (res) => {
          this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel = (res as BaseResult).BaseModel;
          this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel.SortOrder = 1;
          if (this.WarehouseInputDetailBarcodeService.ListFilter && this.WarehouseInputDetailBarcodeService.ListFilter.length > 0) {
            this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel.SortOrder = this.WarehouseInputDetailBarcodeService.ListFilter.length + 1;
          }
          if (this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel && this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel.ID > 0) {
            let PushCheck = true;
            if (this.WarehouseInputDetailBarcodeService.ListFilter && this.WarehouseInputDetailBarcodeService.ListFilter.length > 0) {
              let ListWarehouseInputDetailBarcode = this.WarehouseInputDetailBarcodeService.ListFilter.filter((o) => o.ID == this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel.ID);
              if (ListWarehouseInputDetailBarcode && ListWarehouseInputDetailBarcode.length > 0) {
                PushCheck = false;
              }
            }

            if (PushCheck == true) {
              if (this.WarehouseInputDetailBarcodeService.BaseParameter.Active == true) {
                let ListWarehouseOutputDetail = this.WarehouseOutputDetailService.List.filter((o) => o.MaterialID == this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel.MaterialID);
                if (ListWarehouseOutputDetail && ListWarehouseOutputDetail.length > 0) {
                  this.WarehouseInputDetailBarcodeService.ListFilter.push(this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel);
                }
              } else {
                this.WarehouseInputDetailBarcodeService.ListFilter.push(this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel);
              }
            }
            this.WarehouseInputDetailBarcodeService.ListFilter = this.WarehouseInputDetailBarcodeService.ListFilter.sort((a, b) => (a.SortOrder < b.SortOrder ? 1 : -1));
            this.WarehouseInputDetailBarcodeService.DataSource = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.ListFilter);
            this.WarehouseInputDetailBarcodeService.DataSource.sort = this.WarehouseInputDetailBarcodeSort;
            this.WarehouseInputDetailBarcodeService.DataSource.paginator = this.WarehouseInputDetailBarcodePaginator;
          }
        },
        (err) => {},
        () => {
          this.WarehouseOutputService.IsShowLoading = false;
        },
      );
    }

    // this.WarehouseOutputService.IsShowLoading = true;
    // this.WarehouseInputDetailBarcodeService.BaseParameter.CategoryDepartmentID = this.WarehouseOutputService.BaseParameter.BaseModel.SupplierID;
    // this.WarehouseInputDetailBarcodeService.GetByCategoryDepartmentID_BarcodeAsync().subscribe(
    //   res => {
    //     this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel = (res as BaseResult).BaseModel;
    //     this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel.SortOrder = 1;
    //     if (this.WarehouseInputDetailBarcodeService.ListFilter && this.WarehouseInputDetailBarcodeService.ListFilter.length > 0) {
    //       this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel.SortOrder = this.WarehouseInputDetailBarcodeService.ListFilter.length + 1;
    //     }
    //     if (this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel && this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel.ID > 0) {
    //       let PushCheck = true;
    //       if (this.WarehouseInputDetailBarcodeService.ListFilter && this.WarehouseInputDetailBarcodeService.ListFilter.length > 0) {
    //         let ListWarehouseInputDetailBarcode = this.WarehouseInputDetailBarcodeService.ListFilter.filter(o => o.ID == this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel.ID);
    //         if (ListWarehouseInputDetailBarcode && ListWarehouseInputDetailBarcode.length > 0) {
    //           PushCheck = false;
    //         }
    //       }

    //       if (PushCheck == true) {
    //         if (this.WarehouseInputDetailBarcodeService.BaseParameter.Active == true) {
    //           let ListWarehouseOutputDetail = this.WarehouseOutputDetailService.List.filter(o => o.MaterialID == this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel.MaterialID);
    //           if (ListWarehouseOutputDetail && ListWarehouseOutputDetail.length > 0) {
    //             this.WarehouseInputDetailBarcodeService.ListFilter.push(this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel);
    //           }
    //         }
    //         else {
    //           this.WarehouseInputDetailBarcodeService.ListFilter.push(this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel);
    //         }
    //       }
    //       this.WarehouseInputDetailBarcodeService.ListFilter = this.WarehouseInputDetailBarcodeService.ListFilter.sort((a, b) => (a.SortOrder < b.SortOrder ? 1 : -1));
    //       this.WarehouseInputDetailBarcodeService.DataSource = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.ListFilter);
    //       this.WarehouseInputDetailBarcodeService.DataSource.sort = this.WarehouseInputDetailBarcodeSort;
    //       this.WarehouseInputDetailBarcodeService.DataSource.paginator = this.WarehouseInputDetailBarcodePaginator;
    //     }
    //   },
    //   err => {
    //   },
    //   () => {
    //     this.WarehouseOutputService.IsShowLoading = false;
    //   }
    // );

    this.WarehouseInputDetailBarcodeService.BaseParameter.Barcode = environment.InitializationString;
    this.Barcode.nativeElement.focus();
  }
  WarehouseInputDetailBarcodeSave() {
    for (let i = 0; i < this.WarehouseInputDetailBarcodeService.ListFilter.length; i++) {
      let WarehouseInputDetailBarcode = this.WarehouseInputDetailBarcodeService.ListFilter[i];
      let element: WarehouseOutputDetailBarcode = {
        ID: 0,
        Active: true,
        ParentID: this.WarehouseOutputService.BaseParameter.BaseModel.ID,
        Barcode: WarehouseInputDetailBarcode.Barcode,
        MaterialID: WarehouseInputDetailBarcode.MaterialID,
        Quantity: WarehouseInputDetailBarcode.QuantityInventory,
      };
      this.WarehouseOutputDetailBarcodeSave(element);
    }
    this.WarehouseInputDetailBarcodeService.ListFilter01 = this.WarehouseInputDetailBarcodeService.ListFilter;
    this.WarehouseInputDetailBarcodeService.ListFilter = [];
  }
  WarehouseInputDetailBarcodeSave2026() {
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseOutputDetailBarcodeService.BaseParameter.ParentID = this.WarehouseOutputService.BaseParameter.BaseModel.ID;
    this.WarehouseOutputDetailBarcodeService.BaseParameter.List = [];
    for (let i = 0; i < this.WarehouseInputDetailBarcodeService.ListFilter.length; i++) {
      let WarehouseInputDetailBarcode = this.WarehouseInputDetailBarcodeService.ListFilter[i];
      let element: WarehouseOutputDetailBarcode = {
        ID: 0,
        Active: true,
        ParentID: this.WarehouseOutputService.BaseParameter.BaseModel.ID,
        CompanyID: this.WarehouseOutputService.BaseParameter.BaseModel.CompanyID,
        Barcode: WarehouseInputDetailBarcode.Barcode,
        MaterialName: WarehouseInputDetailBarcode.MaterialName,
        MaterialID: WarehouseInputDetailBarcode.MaterialID,
        Quantity: WarehouseInputDetailBarcode.QuantityInventory,
        WarehouseInputDetailBarcodeID: WarehouseInputDetailBarcode.ID,
      };
      this.WarehouseOutputDetailBarcodeService.BaseParameter.List.push(element);
    }
    this.WarehouseOutputDetailBarcodeService.SaveList2026Async().subscribe(
      (res) => {
        this.WarehouseOutputDetailSearch();
        this.WarehouseOutputDetailBarcodeSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
    this.WarehouseInputDetailBarcodeService.ListFilter01 = this.WarehouseInputDetailBarcodeService.ListFilter;
    this.WarehouseInputDetailBarcodeService.ListFilter = [];
  }
  WarehouseInputDetailBarcodeSave20261007() {
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseOutputDetailBarcodeService.BaseParameter.ParentID = this.WarehouseOutputService.BaseParameter.BaseModel.ID;
    this.WarehouseOutputDetailBarcodeService.BaseParameter.List = [];
    for (let i = 0; i < this.WarehouseInputDetailBarcodeService.ListFilter.length; i++) {
      let WarehouseInputDetailBarcode = this.WarehouseInputDetailBarcodeService.ListFilter[i];
      let element: WarehouseOutputDetailBarcode = {
        ID: 0,
        Active: true,
        ParentID: this.WarehouseOutputService.BaseParameter.BaseModel.ID,
        Barcode: WarehouseInputDetailBarcode.Barcode,
        MaterialID: WarehouseInputDetailBarcode.MaterialID,
        Quantity: WarehouseInputDetailBarcode.QuantityInventory,
      };
      this.WarehouseOutputDetailBarcodeService.BaseParameter.List.push(element);
    }
    this.WarehouseOutputDetailBarcodeService.SaveList20261007Async().subscribe(
      (res) => {
        this.WarehouseOutputDetailSearch();
        this.WarehouseOutputDetailBarcodeSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
    this.WarehouseInputDetailBarcodeService.ListFilter01 = this.WarehouseInputDetailBarcodeService.ListFilter;
    this.WarehouseInputDetailBarcodeService.ListFilter = [];
  }
  WarehouseInputDetailBarcodePrint(element: WarehouseInputDetailBarcode) {
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeService.BaseParameter.ID = element.ID;
    this.WarehouseInputDetailBarcodeService.PrintAsync().subscribe(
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
  WarehouseInputDetailBarcodeDelete(element: WarehouseInputDetailBarcode) {
    this.WarehouseInputDetailBarcodeService.ListFilter = this.WarehouseInputDetailBarcodeService.ListFilter.filter((o) => o.ID != element.ID);
    this.WarehouseInputDetailBarcodeService.ListFilter = this.WarehouseInputDetailBarcodeService.ListFilter.sort((a, b) => (a.SortOrder < b.SortOrder ? 1 : -1));
    this.WarehouseInputDetailBarcodeService.DataSource = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.ListFilter);
    this.WarehouseInputDetailBarcodeService.DataSource.sort = this.WarehouseInputDetailBarcodeSort;
    this.WarehouseInputDetailBarcodeService.DataSource.paginator = this.WarehouseInputDetailBarcodePaginator;
  }
  WarehouseInputDetailBarcodePrint2025() {
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeService.BaseParameter.List = this.WarehouseInputDetailBarcodeService.ListFilter01;
    this.WarehouseInputDetailBarcodeService.PrintByListAsync().subscribe(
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
  @ViewChild('WarehouseOutputDetailTABLE') WarehouseOutputDetailTable: ElementRef;
  WarehouseInputDetailExcel() {
    const ws: XLSX.WorkSheet = XLSX.utils.table_to_sheet(this.WarehouseOutputDetailTable.nativeElement);
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Sheet1');
    let filename = this.WarehouseOutputService.BaseParameter.BaseModel.Code + '-WarehouseInputDetail.xlsx';
    XLSX.writeFile(wb, filename);
  }
  @ViewChild('WarehouseOutputDetailBarcodeTABLE') WarehouseOutputDetailBarcodeTable: ElementRef;
  WarehouseInputDetailBarcodeExcel() {
    const ws: XLSX.WorkSheet = XLSX.utils.table_to_sheet(this.WarehouseOutputDetailBarcodeTable.nativeElement);
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Sheet1');
    let filename = this.WarehouseOutputService.BaseParameter.BaseModel.Code + '-WarehouseInputDetailBarcode.xlsx';
    XLSX.writeFile(wb, filename);
  }
}
