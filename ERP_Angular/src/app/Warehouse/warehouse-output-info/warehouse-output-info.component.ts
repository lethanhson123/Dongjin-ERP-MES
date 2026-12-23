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

import { CategoryDepartment } from 'src/app/shared/ERP/CategoryDepartment.model';
import { CategoryDepartmentService } from 'src/app/shared/ERP/CategoryDepartment.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

import { Material } from 'src/app/shared/ERP/Material.model';
import { MaterialService } from 'src/app/shared/ERP/Material.service';

import { WarehouseOutput } from 'src/app/shared/ERP/WarehouseOutput.model';
import { WarehouseOutputService } from 'src/app/shared/ERP/WarehouseOutput.service';

import { WarehouseOutputDetail } from 'src/app/shared/ERP/WarehouseOutputDetail.model';
import { WarehouseOutputDetailService } from 'src/app/shared/ERP/WarehouseOutputDetail.service';

import { WarehouseOutputDetailBarcode } from 'src/app/shared/ERP/WarehouseOutputDetailBarcode.model';
import { WarehouseOutputDetailBarcodeService } from 'src/app/shared/ERP/WarehouseOutputDetailBarcode.service';

import { WarehouseInputDetailBarcode } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.model';
import { WarehouseInputDetailBarcodeService } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.service';
import { WarehouseOutputFIFOComponent } from '../warehouse-output-fifo/warehouse-output-fifo.component';
import { MaterialModalComponent } from 'src/app/PC/material-modal/material-modal.component';

@Component({
  selector: 'app-warehouse-output-info',
  templateUrl: './warehouse-output-info.component.html',
  styleUrls: ['./warehouse-output-info.component.css'],
})
export class WarehouseOutputInfoComponent {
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
  ) {
    this.WarehouseInputDetailBarcodeService.ListFilter = [];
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
    const nextIndex = currentIndex + 1;
    setTimeout(() => {
      const nextInput = document.getElementById('WarehouseInputDetailBarcodeQuantityInventory' + nextIndex) as HTMLInputElement;
      if (nextInput) {
        nextInput.focus();
        nextInput.select();
      } else {
      }
    }, 10);
  }
  Date(value) {
    this.WarehouseOutputService.BaseParameter.BaseModel.Date = new Date(value);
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
  WarehouseInputDetailBarcodeDelete(element: WarehouseInputDetailBarcode) {
    this.WarehouseInputDetailBarcodeService.ListFilter = this.WarehouseInputDetailBarcodeService.ListFilter.filter((o) => o.ID != element.ID);
    this.WarehouseInputDetailBarcodeService.ListFilter = this.WarehouseInputDetailBarcodeService.ListFilter.sort((a, b) => (a.SortOrder < b.SortOrder ? 1 : -1));
    this.WarehouseInputDetailBarcodeService.DataSource = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.ListFilter);
    this.WarehouseInputDetailBarcodeService.DataSource.sort = this.WarehouseInputDetailBarcodeSort;
    this.WarehouseInputDetailBarcodeService.DataSource.paginator = this.WarehouseInputDetailBarcodePaginator;
  }
  WarehouseInputDetailBarcodeSearch() {
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeService.BaseParameter.CategoryDepartmentID = this.WarehouseOutputService.BaseParameter.BaseModel.SupplierID;
    this.WarehouseInputDetailBarcodeService.BaseParameter.ID = this.WarehouseOutputService.BaseParameter.BaseModel.ID;
    this.WarehouseInputDetailBarcodeService.ScanOutByCategoryDepartmentID_Barcode_WarehouseOutputIDAsync().subscribe(
      (res) => {
        this.WarehouseInputDetailBarcodeService.BaseResult = res as BaseResult;
        if (this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel && this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel.ID > 0) {
          if (this.WarehouseInputDetailBarcodeService.BaseResult.Count == 0) {
            let audio = new Audio('/Media/SuccessNot.wav');
            audio.play();
            alert('Sai mã nguyên vật liệu | 잘못된 자재 코드 | Incorrect PART NO');
          }
          if (this.WarehouseInputDetailBarcodeService.BaseResult.List && this.WarehouseInputDetailBarcodeService.BaseResult.List.length > 0) {
            this.WarehouseInputDetailBarcodeService.BaseResult.List.push(this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel);
            let audio = new Audio('/Media/SuccessNot.wav');
            audio.play();
            const dialogConfig = new MatDialogConfig();
            dialogConfig.disableClose = true;
            dialogConfig.autoFocus = true;
            dialogConfig.width = environment.DialogConfigWidth;
            const dialog = this.Dialog.open(WarehouseOutputFIFOComponent, dialogConfig);
            dialog.afterClosed().subscribe(() => {});
          }
          if (this.WarehouseInputDetailBarcodeService.BaseResult.IsCheck == true) {
            if (this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel && this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel.ID > 0) {
              this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel.SortOrder = 1;
              if (this.WarehouseInputDetailBarcodeService.ListFilter && this.WarehouseInputDetailBarcodeService.ListFilter.length > 0) {
                this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel.SortOrder = this.WarehouseInputDetailBarcodeService.ListFilter.length + 1;
              }
              let WarehouseInputDetailBarcode = this.WarehouseInputDetailBarcodeService.ListFilter.find((o) => o.ID == this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel.ID);
              if (WarehouseInputDetailBarcode == null) {
                this.WarehouseInputDetailBarcodeService.ListFilter.push(this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel);
              } else {
                for (let i = 0; i < this.WarehouseInputDetailBarcodeService.ListFilter.length; i++) {
                  if (this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel.ID == this.WarehouseInputDetailBarcodeService.ListFilter[i].ID) {
                    this.WarehouseInputDetailBarcodeService.ListFilter[i].SortOrder = this.WarehouseInputDetailBarcodeService.BaseResult.BaseModel.SortOrder;
                  }
                }
              }
              this.WarehouseInputDetailBarcodeService.ListFilter = this.WarehouseInputDetailBarcodeService.ListFilter.sort((a, b) => (a.SortOrder < b.SortOrder ? 1 : -1));
              this.WarehouseInputDetailBarcodeService.DataSource = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.ListFilter);
              this.WarehouseInputDetailBarcodeService.DataSource.sort = this.WarehouseInputDetailBarcodeSort;
              this.WarehouseInputDetailBarcodeService.DataSource.paginator = this.WarehouseInputDetailBarcodePaginator;
            }
          }
        } else {
          let audio = new Audio('/Media/SuccessNot.wav');
          audio.play();
          alert('Barcode không tồn tại | 바코드가 존재하지 않습니다 | Barcode does not exist');
        }
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.WarehouseOutputService.IsShowLoading = false;
      },
    );
    this.WarehouseInputDetailBarcodeService.BaseParameter.Barcode = environment.InitializationString;
    this.Barcode.nativeElement.focus();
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
        IsSNP: this.WarehouseOutputService.BaseParameter.BaseModel.IsSNP,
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
    
    this.WarehouseOutputDetailBarcodeService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.WarehouseOutputDetailBarcodeService.BaseParameter.Code = localStorage.getItem(environment.UserName);
    this.WarehouseOutputDetailBarcodeService.BaseParameter.Name = localStorage.getItem(environment.FullName);

    this.WarehouseOutputDetailBarcodeService.SaveList2026Async().subscribe(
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
  WarehouseOutputDetailSearch() {
    if (this.WarehouseOutputDetailService.BaseParameter.SearchString.length > 0) {
      this.WarehouseOutputDetailService.BaseParameter.SearchString = this.WarehouseOutputDetailService.BaseParameter.SearchString.trim();
      if (this.WarehouseOutputDetailService.DataSource) {
        this.WarehouseOutputDetailService.DataSource.filter = this.WarehouseOutputDetailService.BaseParameter.SearchString.toLowerCase();
      }
    } else {
      this.WarehouseOutputDetailService.BaseParameter.ParentID = this.WarehouseOutputService.BaseParameter.BaseModel.ID;
      this.WarehouseOutputService.IsShowLoading = true;
      this.WarehouseOutputDetailService.GetByParentIDToListAsync().subscribe(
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
  WarehouseOutputDetailBarcodeSave(element: WarehouseOutputDetailBarcode) {
    this.WarehouseOutputService.IsShowLoading = true;
    element.ParentID = this.WarehouseOutputService.BaseParameter.BaseModel.ID;
    this.WarehouseOutputDetailBarcodeService.BaseParameter.BaseModel = element;
    this.WarehouseOutputDetailBarcodeService.SaveAsync().subscribe(
      (res) => {
        this.WarehouseOutputDetailBarcodeSearch();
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
  WarehouseOutputSearch() {
    this.WarehouseOutputService.IsShowLoading = true;
    this.WarehouseOutputService.GetByIDAsync().subscribe(
      (res) => {
        this.WarehouseOutputService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.CompanyChange();
        this.WarehouseOutputDetailSearch();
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
}
