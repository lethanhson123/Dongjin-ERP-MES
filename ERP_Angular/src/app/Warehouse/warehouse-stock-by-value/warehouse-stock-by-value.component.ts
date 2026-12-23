import { Component, OnInit, ViewChild, ChangeDetectorRef } from '@angular/core';
import { FormControl } from '@angular/forms';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { MatSelect } from '@angular/material/select';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import * as XLSX from 'xlsx';
import * as FileSaver from 'file-saver';

import { WarehouseStock } from 'src/app/shared/ERP/WarehouseStock.model';
import { WarehouseStockService } from 'src/app/shared/ERP/WarehouseStock.service';

import { CategoryDepartment } from 'src/app/shared/ERP/CategoryDepartment.model';
import { CategoryDepartmentService } from 'src/app/shared/ERP/CategoryDepartment.service';

import { CategoryFamilyService } from 'src/app/shared/ERP/CategoryFamily.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

import { Material } from 'src/app/shared/ERP/Material.model';
import { MaterialService } from 'src/app/shared/ERP/Material.service';

import { MaterialModalComponent } from 'src/app/PC/material-modal/material-modal.component';
import { WarehouseStockByValueTotalPriceModalComponent } from 'src/app/Warehouse/warehouse-stock-by-value-total-price-modal/warehouse-stock-by-value-total-price-modal.component';
import { WarehouseStockByValueStockModalComponent } from 'src/app/Warehouse/warehouse-stock-by-value-stock-modal/warehouse-stock-by-value-stock-modal.component';

import { ProductionOrder } from 'src/app/shared/ERP/ProductionOrder.model';
import { ProductionOrderService } from 'src/app/shared/ERP/ProductionOrder.service';

@Component({
  selector: 'app-warehouse-stock-by-value',
  templateUrl: './warehouse-stock-by-value.component.html',
  styleUrls: ['./warehouse-stock-by-value.component.css'],
})
export class WarehouseStockByValueComponent {
  @ViewChild('WarehouseStockSort') WarehouseStockSort: MatSort;
  @ViewChild('WarehouseStockPaginator') WarehouseStockPaginator: MatPaginator;

  PageSize: number = environment.PageSize;
  IsShowLoading: boolean = false;
  ApiTotalPrice: number = 0;
  OEMOptions: string[] = [];
  SelectedOEMs: string[] = [];
  WarehouseStockByValueFilterColumns: string[] = [
    'FilterNo',
    'FilterID',
    'FilterSupplierName',
    'FilterFileName',
    'FilterCategoryFamilyName',
    'FilterCode',
    'FilterName',
    'FilterQuantitySNP',
    'FilterQuantity00',
    'FilterPrice',
    'FilterTotalPrice',
  ];
  WarehouseStockByValueFilterColumnNames: string[] = ['ID', 'SupplierName', 'FileName', 'CategoryFamilyName', 'Code', 'Name', 'QuantitySNP', 'Quantity00', 'CategoryUnitName', 'Price', 'TotalPrice'];
  WarehouseStockByValueColumnFilters: { [columnName: string]: string[] } = {
    ID: [],
    SupplierName: [],
    FileName: [],
    CategoryFamilyName: [],
    Code: [],
    Name: [],
    QuantitySNP: [],
    Quantity00: [],
    CategoryUnitName: [],
    Price: [],
    TotalPrice: [],
  };
  WarehouseStockByValueFilterOptions: { [columnName: string]: string[] } = {};
  WarehouseStockByValueFilteredFilterOptions: { [columnName: string]: string[] } = {};
  WarehouseStockByValueMaximumVisibleFilterOptions: number = 50;
  WarehouseStockByValueFilterSearchControls: { [columnName: string]: FormControl } = {
    ID: new FormControl(''),
    SupplierName: new FormControl(''),
    FileName: new FormControl(''),
    CategoryFamilyName: new FormControl(''),
    Code: new FormControl(''),
    Name: new FormControl(''),
    QuantitySNP: new FormControl(''),
    Quantity00: new FormControl(''),
    CategoryUnitName: new FormControl(''),
    Price: new FormControl(''),
    TotalPrice: new FormControl(''),
  };
  WarehouseStockByValueColumnSearches: { [columnName: string]: string } = {
    ID: '',
    SupplierName: '',
    FileName: '',
    CategoryFamilyName: '',
    Code: '',
    Name: '',
    QuantitySNP: '',
    Quantity00: '',
    CategoryUnitName: '',
    Price: '',
    TotalPrice: '',
  };
  private WarehouseStockByValueSearchTimeout: any;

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

    private ChangeDetectorRef: ChangeDetectorRef,
  ) {
    this.WarehouseStockService.BaseParameter.Action = 1;
    this.WarehouseStockService.BaseParameter.GeneralID = 0;
    this.WarehouseStockByValueInitializeFilterSearchControls();
    this.CompanySearch();
    this.CategoryFamilySearch();
  }

  ngOnInit(): void {}
  ngAfterViewInit() {}
  FileChange(event, files: FileList) {
    if (files) {
      this.WarehouseStockService.FileToUpload = files;
      this.WarehouseStockService.BaseParameter.Event = event;
    }
  }
  CompanySearch() {
    this.IsShowLoading = true;
    this.CompanyService.BaseParameter.Active = true;
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      (res) => {
        this.CompanyService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        if (this.CompanyService.ListFilter && this.CompanyService.ListFilter.length > 0) {
          this.WarehouseStockService.BaseParameter.CompanyID = this.CompanyService.ListFilter[0].ID;
        }
        this.CompanyChange();
      },
      (err) => {},
      () => {
        this.IsShowLoading = false;
        this.ChangeDetectorRef.detectChanges();
      },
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
    this.IsShowLoading = true;
    this.CategoryDepartmentService.BaseParameter.Active = true;
    this.CategoryDepartmentService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CategoryDepartmentService.BaseParameter.CompanyID = this.WarehouseStockService.BaseParameter.CompanyID;
    this.CategoryDepartmentService.GetByMembershipID_CompanyID_ActiveToListAsync().subscribe(
      (res) => {
        this.CategoryDepartmentService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        if (this.CategoryDepartmentService.ListFilter && this.CategoryDepartmentService.ListFilter.length > 0) {
          if (this.CategoryDepartmentService.BaseParameter.CompanyID == environment.CompanyIDDJG) {
            this.WarehouseStockService.BaseParameter.CategoryDepartmentID = environment.DepartmentID;
          } else {
            this.WarehouseStockService.BaseParameter.CategoryDepartmentID = this.CategoryDepartmentService.ListFilter[0].ID;
          }
        }
      },
      (err) => {},
      () => {
        this.IsShowLoading = false;
        this.ChangeDetectorRef.detectChanges();
      },
    );
  }
  WarehouseStockByValueSearch() {
    if (this.WarehouseStockService.BaseParameter.SearchString) {
      this.WarehouseStockService.BaseParameter.SearchString = this.WarehouseStockService.BaseParameter.SearchString.trim();
    }
    this.IsShowLoading = true;
    this.WarehouseStockService.GetStockByValueRealtimeToListAsync().subscribe(
      (res) => {
        const baseResult = res as BaseResult;
        this.ApiTotalPrice = baseResult.Count01 || 0;
        this.WarehouseStockService.List = baseResult.List;
        this.SelectedOEMs = [];
        this.WarehouseStockByValueBuildOEMOptions(this.WarehouseStockService.List || []);
        this.WarehouseStockService.DataSource = new MatTableDataSource(this.WarehouseStockService.List);
        this.WarehouseStockByValueConfigureFilterPredicate();
        this.WarehouseStockService.DataSource.sort = this.WarehouseStockSort;
        this.WarehouseStockService.DataSource.paginator = this.WarehouseStockPaginator;
        this.WarehouseStockByValueApplyFilters();
        this.ChangeDetectorRef.detectChanges();
      },
      (err) => {},
      () => {
        this.IsShowLoading = false;
        this.ChangeDetectorRef.detectChanges();
      },
    );
  }
  WarehouseStockByValueShowZeroStockChange() {
    this.WarehouseStockByValueSearch();
  }
  WarehouseStockByValueBuildOEMOptions(stockList: WarehouseStock[]) {
    const uniqueOEMs = new Set<string>();
    stockList.forEach((stock) => {
      const fileNameOEMs = (stock.FileName || '').split(',');
      fileNameOEMs.forEach((oem) => {
        const normalizedOEM = oem.trim();
        if (normalizedOEM) {
          uniqueOEMs.add(normalizedOEM);
        }
      });
    });

    this.OEMOptions = Array.from(uniqueOEMs).sort((firstOEM, secondOEM) =>
      firstOEM.localeCompare(secondOEM, undefined, { numeric: true, sensitivity: 'base' }),
    );
  }
  WarehouseStockByValueOEMSelectionChanged(selectedOEMs: string[]) {
    this.SelectedOEMs = selectedOEMs || [];
    this.WarehouseStockByValueApplyFilters();
  }
  WarehouseStockByValueInitializeFilterSearchControls() {
    this.WarehouseStockByValueFilterColumnNames.forEach((columnName) => {
      this.WarehouseStockByValueFilterSearchControls[columnName].valueChanges.subscribe((searchValue) => {
        this.WarehouseStockByValueUpdateFilteredFilterOptions(columnName, searchValue);
      });
    });
  }
  WarehouseStockByValueUpdateFilteredFilterOptions(columnName: string, searchValue: any) {
    const normalizedSearchValue = (searchValue || '').toString().trim().toLowerCase();
    const allOptions = this.WarehouseStockByValueFilterOptions[columnName] || [];
    const matchingOptions = allOptions.filter((option) => option.toLowerCase().includes(normalizedSearchValue));
    const selectedOptions = this.WarehouseStockByValueColumnFilters[columnName] || [];
    const visibleOptions = selectedOptions.concat(matchingOptions.filter((option) => !selectedOptions.includes(option)));

    this.WarehouseStockByValueFilteredFilterOptions[columnName] = visibleOptions.slice(0, this.WarehouseStockByValueMaximumVisibleFilterOptions);
  }
  WarehouseStockByValueBuildFilterOptions() {
    const stockList = this.WarehouseStockService.List || [];

    this.WarehouseStockByValueFilterColumnNames.forEach((columnName) => {
      const uniqueValues = new Set<string>();
      stockList.forEach((element) => {
        const elementValue = element[columnName] == null ? '' : element[columnName].toString().trim();
        if (elementValue) {
          uniqueValues.add(elementValue);
        }
      });

      const sortedOptions = Array.from(uniqueValues).sort((firstValue, secondValue) => firstValue.localeCompare(secondValue, undefined, { numeric: true, sensitivity: 'base' }));
      this.WarehouseStockByValueFilterOptions[columnName] = sortedOptions;
      this.WarehouseStockByValueUpdateFilteredFilterOptions(columnName, this.WarehouseStockByValueFilterSearchControls[columnName].value);
    });
  }
  WarehouseStockByValueGetFilterOptions(columnName: string): string[] {
    return this.WarehouseStockByValueFilteredFilterOptions[columnName] || [];
  }
  WarehouseStockByValuePositionFilterPanel(filterSelect: MatSelect) {
    setTimeout(() => {
      if (!filterSelect.trigger || !filterSelect.panel) {
        return;
      }

      const triggerRectangle = filterSelect.trigger.nativeElement.getBoundingClientRect();
      const panelElement = filterSelect.panel.nativeElement as HTMLElement;
      panelElement.scrollTop = 0;
      const overlayPane = panelElement.closest('.cdk-overlay-pane') as HTMLElement;
      if (!overlayPane) {
        return;
      }

      const viewportWidth = window.innerWidth;
      const viewportHeight = window.innerHeight;
      const panelWidth = Math.min(240, viewportWidth - 16);
      const panelHeight = panelElement.getBoundingClientRect().height;
      let panelLeft = triggerRectangle.left;
      let panelTop = triggerRectangle.bottom + 4;

      if (panelLeft + panelWidth > viewportWidth - 8) {
        panelLeft = viewportWidth - panelWidth - 8;
      }
      if (panelLeft < 8) {
        panelLeft = 8;
      }

      if (panelTop + panelHeight > viewportHeight - 8) {
        panelTop = triggerRectangle.top - panelHeight - 4;
      }
      if (panelTop < 8) {
        panelTop = 8;
      }

      overlayPane.style.width = `${panelWidth}px`;
      overlayPane.style.minWidth = `${panelWidth}px`;
      overlayPane.style.left = `${panelLeft}px`;
      overlayPane.style.top = `${panelTop}px`;
      overlayPane.style.transform = 'none';
      panelElement.classList.add('warehouseStockByValue-filter-panel-positioned');
    }, 0);
  }
  WarehouseStockByValueConfigureFilterPredicate() {
    this.WarehouseStockService.DataSource.filterPredicate = (element, filter) => {
      let searchValues: { [columnName: string]: string } = {};

      try {
        searchValues = JSON.parse(filter || '{}');
      } catch (error) {
        return true;
      }

      const matchesColumnSearches = Object.keys(searchValues).every((columnName) => {
        const searchValue = (searchValues[columnName] || '').toString().trim().toLowerCase();
        if (!searchValue) {
          return true;
        }

        const elementValue = element[columnName] == null ? '' : element[columnName].toString().trim().toLowerCase();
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
        .map((oem) => oem.trim().toLowerCase())
        .filter((oem) => oem.length > 0);
      return this.SelectedOEMs.some((selectedOEM) => rowOEMs.includes(selectedOEM.trim().toLowerCase()));
    };
  }
  WarehouseStockByValueApplyFilters() {
    if (!this.WarehouseStockService.DataSource) {
      return;
    }

    this.WarehouseStockService.DataSource.filter = JSON.stringify(this.WarehouseStockByValueColumnSearches);
    if (this.WarehouseStockPaginator) {
      this.WarehouseStockPaginator.firstPage();
    }
  }
  WarehouseStockByValueSearchValueChanged(columnName: string, searchValue: string) {
    this.WarehouseStockByValueColumnSearches[columnName] = searchValue || '';
    clearTimeout(this.WarehouseStockByValueSearchTimeout);
    this.WarehouseStockByValueSearchTimeout = setTimeout(() => {
      this.WarehouseStockByValueApplyFilters();
    }, 200);
  }
  WarehouseStockByValueResetFilters() {
    clearTimeout(this.WarehouseStockByValueSearchTimeout);
    this.WarehouseStockService.BaseParameter.GeneralID = 0;
    this.WarehouseStockService.BaseParameter.SearchString = environment.InitializationString;
    this.SelectedOEMs = [];
    this.WarehouseStockByValueColumnFilters = {
      ID: [],
      SupplierName: [],
      FileName: [],
      CategoryFamilyName: [],
      Code: [],
      Name: [],
      QuantitySNP: [],
      Quantity00: [],
      CategoryUnitName: [],
      Price: [],
      TotalPrice: [],
    };
    this.WarehouseStockByValueColumnSearches = {
      ID: '',
      SupplierName: '',
      FileName: '',
      CategoryFamilyName: '',
      Code: '',
      Name: '',
      QuantitySNP: '',
      Quantity00: '',
      CategoryUnitName: '',
      Price: '',
      TotalPrice: '',
    };
    this.WarehouseStockByValueFilterColumnNames.forEach((columnName) => {
      this.WarehouseStockByValueFilterSearchControls[columnName].setValue('');
    });
    this.WarehouseStockByValueSearch();
  }
  GetWarehouseStockByValueFilteredItemCount(): number {
    if (this.WarehouseStockService.DataSource) {
      return this.WarehouseStockService.DataSource.filteredData.length;
    }

    return this.WarehouseStockService.List ? this.WarehouseStockService.List.length : 0;
  }
  GetWarehouseStockByValueTotalPrice(): number {
    // Nếu người dùng có thao tác lọc/search trên bảng: tính theo danh sách đang lọc
    if (this.WarehouseStockService.DataSource && this.WarehouseStockService.DataSource.filteredData && this.WarehouseStockService.List && this.WarehouseStockService.DataSource.filteredData.length !== this.WarehouseStockService.List.length) {
      return this.WarehouseStockService.DataSource.filteredData.reduce((sum, item) => sum + (item.TotalPrice || 0), 0);
    }

    // Mặc định: Trả về con số chính thức từ Backend API (tránh sai số làm tròn cent)
    if (this.ApiTotalPrice > 0) {
      return this.ApiTotalPrice;
    }

    if (!this.WarehouseStockService.List) {
      return 0;
    }
    return this.WarehouseStockService.List.reduce((sum, item) => sum + (item.TotalPrice || 0), 0);
  }
  TotalPriceModal(element: WarehouseStock) {
    this.WarehouseStockService.BaseParameter.BaseModel = element;
    const dialogConfig = new MatDialogConfig();
    dialogConfig.disableClose = true;
    dialogConfig.autoFocus = true;
    dialogConfig.width = environment.DialogConfigWidth;
    const dialog = this.Dialog.open(WarehouseStockByValueTotalPriceModalComponent, dialogConfig);
    dialog.afterClosed().subscribe(() => {});
  }
  StockModal(element: WarehouseStock) {
    this.WarehouseStockService.BaseParameter.BaseModel = element;
    const currentZeroStock = this.WarehouseStockService.BaseParameter.IsShowZeroStock;
    const dialogConfig = new MatDialogConfig();
    dialogConfig.disableClose = true;
    dialogConfig.autoFocus = true;
    dialogConfig.width = environment.DialogConfigWidth;
    const dialog = this.Dialog.open(WarehouseStockByValueStockModalComponent, dialogConfig);
    dialog.afterClosed().subscribe(() => {});
  }
  MaterialModal(element: WarehouseStock) {
    this.IsShowLoading = true;
    this.MaterialService.BaseParameter.ID = element.ParentID;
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
        this.IsShowLoading = false;
        this.ChangeDetectorRef.detectChanges();
      },
    );
  }
  WarehouseStockByValueExcel() {
    const filteredData = this.WarehouseStockService.DataSource ? this.WarehouseStockService.DataSource.filteredData : [];
    const worksheetData = [
      ['No', 'Material ID', 'Supplier', 'OEM', 'Type', 'Material Code', 'Material Name', 'SNP', 'Stock', 'Unit', 'Price', 'Total (USD)'],
      ...filteredData.map((element, index) => [
        index + 1,
        element.ID,
        element.SupplierName,
        element.FileName,
        element.CategoryFamilyName,
        element.Code,
        element.Name,
        element.QuantitySNP,
        element.Quantity00,
        element.CategoryUnitName,
        element.Price,
        element.TotalPrice,
      ]),
    ];
    const ws: XLSX.WorkSheet = XLSX.utils.aoa_to_sheet(worksheetData);

    // Tự động điều chỉnh độ rộng cột theo nội dung dài nhất.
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

    let ListCompany = this.CompanyService.ListFilter.filter((o) => o.ID == this.WarehouseStockService.BaseParameter.CompanyID);
    if (ListCompany && ListCompany.length > 0) {
      this.CompanyService.BaseParameter.BaseModel = ListCompany[0];
    }

    let ListCategoryDepartment = this.CategoryDepartmentService.ListFilter.filter((o) => o.ID == this.WarehouseStockService.BaseParameter.CategoryDepartmentID);
    if (ListCategoryDepartment && ListCategoryDepartment.length > 0) {
      this.CategoryDepartmentService.BaseParameter.BaseModel = ListCategoryDepartment[0];
    }
    let DateNow = new Date();
    let DateCode =
      DateNow.getFullYear().toString().substring(2, 4) +
      ('0' + (DateNow.getMonth() + 1)).slice(-2) +
      ('0' + DateNow.getDate()).slice(-2) +
      ('0' + DateNow.getHours()).slice(-2) +
      ('0' + DateNow.getMinutes()).slice(-2) +
      ('0' + DateNow.getSeconds()).slice(-2);
    let filename = this.CompanyService.BaseParameter.BaseModel.Code + '-' + this.CategoryDepartmentService.BaseParameter.BaseModel.Code + '-StockByValue-' + DateCode + '.xlsx';
    XLSX.writeFile(wb, filename);
  }
}
