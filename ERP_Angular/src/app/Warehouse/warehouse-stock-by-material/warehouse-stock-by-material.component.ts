import { Component, OnInit, ViewChild } from '@angular/core';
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

import { WarehouseStockByMaterial } from 'src/app/shared/ERP/WarehouseStockByMaterial.model';
import { WarehouseStockService } from 'src/app/shared/ERP/WarehouseStock.service';

import { CategoryDepartment } from 'src/app/shared/ERP/CategoryDepartment.model';
import { CategoryDepartmentService } from 'src/app/shared/ERP/CategoryDepartment.service';

import { CategoryFamilyService } from 'src/app/shared/ERP/CategoryFamily.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

import { Material } from 'src/app/shared/ERP/Material.model';
import { MaterialService } from 'src/app/shared/ERP/Material.service';

import { MaterialModalComponent } from 'src/app/PC/material-modal/material-modal.component';
import { WarehouseStockByValueStockModalComponent } from 'src/app/Warehouse/warehouse-stock-by-value-stock-modal/warehouse-stock-by-value-stock-modal.component';

import { ProductionOrder } from 'src/app/shared/ERP/ProductionOrder.model';
import { ProductionOrderService } from 'src/app/shared/ERP/ProductionOrder.service';

@Component({
  selector: 'app-warehouse-stock-by-material',
  templateUrl: './warehouse-stock-by-material.component.html',
  styleUrls: ['./warehouse-stock-by-material.component.css']
})
export class WarehouseStockByMaterialComponent {

  @ViewChild('WarehouseStockSort') WarehouseStockSort: MatSort;
  @ViewChild('WarehouseStockPaginator') WarehouseStockPaginator: MatPaginator;

  PageSize: number = environment.PageSize;
  OEMOptions: string[] = [];
  SelectedOEMs: string[] = [];
  WarehouseStockByMaterialSearchFilterColumns: string[] = ['FilterNo', 'FilterID', 'FilterSupplierName', 'FilterFileName', 'FilterCategoryFamilyName', 'FilterCode', 'FilterName', 'FilterQuantitySNP', 'FilterQuantityInput00', 'FilterQuantityOutput00', 'FilterQuantity00', 'FilterDateScan', 'FilterDescription'];
  WarehouseStockByMaterialColumnSearches: { [columnName: string]: string } = {
    ID: '',
    SupplierName: '',
    FileName: '',
    CategoryFamilyName: '',
    Code: '',
    Name: '',
    QuantitySNP: '',
    QuantityInput00: '',
    QuantityOutput00: '',
    Quantity00: '',
    DateScan: '',
    Description: ''
  };
  private WarehouseStockByMaterialSearchTimeout: any;
  IsResettingWarehouseStockByMaterialFilters: boolean = false;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public WarehouseStockService: WarehouseStockService,
    public CompanyService: CompanyService,
    public MaterialService: MaterialService,
    public CategoryDepartmentService: CategoryDepartmentService,
    public CategoryFamilyService: CategoryFamilyService,

    public ProductionOrderService: ProductionOrderService,

  ) {
    this.WarehouseStockService.BaseParameter.Action = 1;
    this.WarehouseStockService.BaseParameter.GeneralID = 0;
    this.WarehouseStockService.BaseParameter.IsSplitLocation = false;
    this.CompanySearch();
    this.CategoryFamilySearch();
  }

  ngOnInit(): void {

  }
  ngAfterViewInit() {

  }
  FileChange(event, files: FileList) {
    if (files) {
      this.WarehouseStockService.FileToUpload = files;
      this.WarehouseStockService.BaseParameter.Event = event;
    }
  }
  CompanySearch() {
    this.WarehouseStockService.IsShowLoading = true;
    this.CompanyService.BaseParameter.Active = true;
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      res => {
        this.CompanyService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        if (this.CompanyService.ListFilter && this.CompanyService.ListFilter.length > 0) {
          this.WarehouseStockService.BaseParameter.CompanyID = this.CompanyService.ListFilter[0].ID;
        }
        this.CompanyChange();
      },
      err => {
      },
      () => {
        this.WarehouseStockService.IsShowLoading = false;
      }
    );
  }
  CompanyChange() {
    this.CategoryDepartmentSearch();
  }
  CategoryFamilySearch() {
    this.CategoryFamilyService.BaseParameter.Active = true;
    this.CategoryFamilyService.ComponentGetByActiveToListAsync(this.WarehouseStockService);
  }
  CategoryDepartmentSearch() {
    this.WarehouseStockService.IsShowLoading = true;
    this.CategoryDepartmentService.BaseParameter.Active = true;
    this.CategoryDepartmentService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CategoryDepartmentService.BaseParameter.CompanyID = this.WarehouseStockService.BaseParameter.CompanyID;
    this.CategoryDepartmentService.GetByMembershipID_CompanyID_ActiveToListAsync().subscribe(
      res => {
        this.CategoryDepartmentService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        if (this.CategoryDepartmentService.ListFilter && this.CategoryDepartmentService.ListFilter.length > 0) {
          if (this.CategoryDepartmentService.BaseParameter.CompanyID == environment.CompanyIDDJG) {
            this.WarehouseStockService.BaseParameter.CategoryDepartmentID = environment.DepartmentID;
          }
          else {
            this.WarehouseStockService.BaseParameter.CategoryDepartmentID = this.CategoryDepartmentService.ListFilter[0].ID;
          }
        }
      },
      err => {
      },
      () => {
        this.WarehouseStockService.IsShowLoading = false;
        if (this.IsResettingWarehouseStockByMaterialFilters) {
          this.IsResettingWarehouseStockByMaterialFilters = false;
          this.WarehouseStockByMaterialSearch();
        }
      }
    );
  }
  WarehouseStockByMaterialSearch() {
    if (this.WarehouseStockService.BaseParameter.SearchString) {
      this.WarehouseStockService.BaseParameter.SearchString = this.WarehouseStockService.BaseParameter.SearchString.trim();
    }
    this.WarehouseStockService.IsShowLoading = true;
    this.WarehouseStockService.GetStockByMaterialRealtimeToListAsync().subscribe(
         res => {
          this.WarehouseStockService.List = (res as BaseResult).List;
          this.SelectedOEMs = [];
          this.WarehouseStockByMaterialBuildOEMOptions(this.WarehouseStockService.List || []);
          this.WarehouseStockService.DataSource = new MatTableDataSource(this.WarehouseStockService.List);
           this.WarehouseStockByMaterialConfigureFilterPredicate();
           this.WarehouseStockService.DataSource.sort = this.WarehouseStockSort;
           this.WarehouseStockService.DataSource.paginator = this.WarehouseStockPaginator;
           this.WarehouseStockByMaterialApplyFilters();
        },
        err => {
        },
        () => {
          this.WarehouseStockService.IsShowLoading = false;
        }
       );
    }
    WarehouseStockByMaterialBuildOEMOptions(stockList: WarehouseStockByMaterial[]) {
      const uniqueOEMs = new Set<string>();
      stockList.forEach(stock => {
        const fileNameOEMs = (stock.FileName || '').split(',');
        fileNameOEMs.forEach(oem => {
          const normalizedOEM = oem.trim();
          if (normalizedOEM) {
            uniqueOEMs.add(normalizedOEM);
          }
        });
      });

      this.OEMOptions = Array.from(uniqueOEMs).sort((firstOEM, secondOEM) =>
        firstOEM.localeCompare(secondOEM, undefined, { numeric: true, sensitivity: 'base' })
      );
    }
    WarehouseStockByMaterialFormatDateScan(dateValue: any): string {
     const date = new Date(dateValue);
     if (isNaN(date.getTime())) {
       return dateValue.toString().trim();
     }

     const formatNumber = (value: number) => value.toString().padStart(2, '0');
     return `${formatNumber(date.getDate())}/${formatNumber(date.getMonth() + 1)}/${date.getFullYear()} ${formatNumber(date.getHours())}:${formatNumber(date.getMinutes())}:${formatNumber(date.getSeconds())}`;
   }
   WarehouseStockByMaterialConfigureFilterPredicate() {
     this.WarehouseStockService.DataSource.filterPredicate = (element, filter) => {
        let searchValues: { [columnName: string]: string } = {};

        try {
          searchValues = JSON.parse(filter || '{}');
        }
       catch (error) {
         return true;
       }

         const matchesColumnSearches = Object.keys(searchValues).every(columnName => {
           const searchValue = (searchValues[columnName] || '').toString().trim().toLowerCase();
           if (!searchValue) {
             return true;
          }

          let elementValue = element[columnName] == null ? '' : element[columnName].toString().trim();
          if (columnName === 'DateScan' && element[columnName]) {
            elementValue = this.WarehouseStockByMaterialFormatDateScan(element[columnName]);
          }

           elementValue = elementValue.toLowerCase();
           return elementValue.includes(searchValue);
         });

         if (!matchesColumnSearches) {
           return false;
         }

         if (!this.SelectedOEMs || this.SelectedOEMs.length === 0) {
           return true;
         }

         const rowOEMs = (element.FileName || '')
           .split(',')
           .map(oem => oem.trim().toLowerCase())
           .filter(oem => oem.length > 0);
         return this.SelectedOEMs.some(selectedOEM => rowOEMs.includes(selectedOEM.trim().toLowerCase()));
      };
     }
    WarehouseStockByMaterialOEMSelectionChanged(selectedOEMs: string[]) {
      this.SelectedOEMs = selectedOEMs || [];
      this.WarehouseStockByMaterialApplyFilters();
    }
     WarehouseStockByMaterialApplyFilters() {
     if (!this.WarehouseStockService.DataSource) {
       return;
     }

      this.WarehouseStockService.DataSource.filter = JSON.stringify(this.WarehouseStockByMaterialColumnSearches);
     if (this.WarehouseStockPaginator) {
       this.WarehouseStockPaginator.firstPage();
      }
    }
    WarehouseStockByMaterialSearchValueChanged(columnName: string, searchValue: string) {
      this.WarehouseStockByMaterialColumnSearches[columnName] = searchValue || '';
      clearTimeout(this.WarehouseStockByMaterialSearchTimeout);
      this.WarehouseStockByMaterialSearchTimeout = setTimeout(() => {
        this.WarehouseStockByMaterialApplyFilters();
      }, 200);
    }
     WarehouseStockByMaterialResetFilters() {
       clearTimeout(this.WarehouseStockByMaterialSearchTimeout);
       this.SelectedOEMs = [];
       this.WarehouseStockByMaterialApplyFilters();
       this.WarehouseStockService.BaseParameter.CompanyID = 0;
     this.WarehouseStockService.BaseParameter.CategoryDepartmentID = 0;
     this.WarehouseStockService.BaseParameter.GeneralID = 0;
     this.WarehouseStockService.BaseParameter.IsSplitLocation = false;
     this.WarehouseStockService.BaseParameter.SearchString = environment.InitializationString;
      this.WarehouseStockByMaterialColumnSearches = {
        ID: '',
        SupplierName: '',
        FileName: '',
        CategoryFamilyName: '',
        Code: '',
        Name: '',
        QuantitySNP: '',
        QuantityInput00: '',
        QuantityOutput00: '',
        Quantity00: '',
        DateScan: '',
        Description: ''
      };
     this.IsResettingWarehouseStockByMaterialFilters = true;
     this.CompanySearch();
   }
  StockModal(element: WarehouseStockByMaterial) {
    this.WarehouseStockService.BaseParameter.BaseModel = element;
    const dialogConfig = new MatDialogConfig();
    dialogConfig.disableClose = true;
    dialogConfig.autoFocus = true;
    dialogConfig.width = environment.DialogConfigWidth;
    const dialog = this.Dialog.open(WarehouseStockByValueStockModalComponent, dialogConfig);
    dialog.afterClosed().subscribe(() => {

    });
  }
  MaterialModal(element: WarehouseStockByMaterial) {
    this.WarehouseStockService.IsShowLoading = true;
    this.MaterialService.BaseParameter.ID = element.ParentID;
    this.MaterialService.GetByIDAsync().subscribe(
      res => {
        this.MaterialService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        const dialogConfig = new MatDialogConfig();
        dialogConfig.disableClose = true;
        dialogConfig.autoFocus = true;
        dialogConfig.width = environment.DialogConfigWidth;
        const dialog = this.Dialog.open(MaterialModalComponent, dialogConfig);
        dialog.afterClosed().subscribe(() => {

        });
      },
      err => {
      },
       () => {
         this.WarehouseStockService.IsShowLoading = false;
       }
     );
  }
  WarehouseStockByMaterialExcel() {
    const filteredData = this.WarehouseStockService.DataSource
      ? this.WarehouseStockService.DataSource.filteredData
      : [];
    const worksheetData = [
      ['No', 'Material ID', 'Supplier', 'OEM', 'Type', 'Material Code', 'Material Name', 'SNP', 'Input', 'Output', 'Stock', 'FIFO', 'Location'],
      ...filteredData.map((element, index) => [
        index + 1,
        element.ID,
        element.SupplierName,
        element.FileName,
        element.CategoryFamilyName,
        element.Code,
        element.Name,
        element.QuantitySNP,
        element.QuantityInput00,
        element.QuantityOutput00,
        element.Quantity00,
        element.DateScan,
        element.Description
      ])
    ];
    const ws: XLSX.WorkSheet = XLSX.utils.aoa_to_sheet(worksheetData);
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, "Sheet1");

    let ListCompany = this.CompanyService.ListFilter.filter(o => o.ID == this.WarehouseStockService.BaseParameter.CompanyID);
    if (ListCompany && ListCompany.length > 0) {
      this.CompanyService.BaseParameter.BaseModel = ListCompany[0];
    }

    let ListCategoryDepartment = this.CategoryDepartmentService.ListFilter.filter(o => o.ID == this.WarehouseStockService.BaseParameter.CategoryDepartmentID);
    if (ListCategoryDepartment && ListCategoryDepartment.length > 0) {
      this.CategoryDepartmentService.BaseParameter.BaseModel = ListCategoryDepartment[0];
    }
    let DateNow = new Date();
    let DateCode = DateNow.getFullYear().toString().substring(2, 4) + ("0" + (DateNow.getMonth() + 1)).slice(-2) + ("0" + DateNow.getDate()).slice(-2) + ("0" + DateNow.getHours()).slice(-2) + ("0" + DateNow.getMinutes()).slice(-2) + ("0" + DateNow.getSeconds()).slice(-2);
    let filename = this.CompanyService.BaseParameter.BaseModel.Code + "-" + this.CategoryDepartmentService.BaseParameter.BaseModel.Code + "-StockByMaterial-" + DateCode + ".xlsx";
    XLSX.writeFile(wb, filename);
  }
}

