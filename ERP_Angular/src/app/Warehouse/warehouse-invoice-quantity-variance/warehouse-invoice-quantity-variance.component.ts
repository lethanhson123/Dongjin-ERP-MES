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
  selector: 'app-warehouse-invoice-quantity-variance',
  templateUrl: './warehouse-invoice-quantity-variance.component.html',
  styleUrls: ['./warehouse-invoice-quantity-variance.component.css'],
})
export class WarehouseInvoiceQuantityVarianceComponent {
  @ViewChild('WarehouseStockSort') WarehouseStockSort: MatSort;
  @ViewChild('WarehouseStockPaginator') WarehouseStockPaginator: MatPaginator;

  PageSize: number = environment.PageSize;
  IsShowLoading: boolean = false;
  SelectedPeriod: string = 'week';
  readonly MinSystemDate: string = '2025-01-01';
  readonly MinSystemWeek: string = '2025-W01';
  readonly MinSystemMonth: string = '2025-01';
  readonly MinSystemQuarter: string = '2025-Q1';
  readonly MinSystemYear: string = '2025';
  DateFrom: string = '';
  DateTo: string = '';
  WeekFrom: string = '';
  WeekTo: string = '';
  MonthFrom: string = '';
  MonthTo: string = '';
  QuarterFrom: string = '';
  QuarterTo: string = '';
  ListQuarters: { value: string; label: string }[] = [];
  YearFrom: string = '';
  YearTo: string = '';
  ListYears: string[] = [];
  ApiTotalPrice: number = 0;
  OEMOptions: string[] = [];
  SelectedOEMs: string[] = [];
  // Bộ lọc dấu của cột GAP: giá trị hardcode, không lấy từ từ điển.
  readonly GAPFilterAll: string = 'All';
  readonly GAPFilterNegative: string = 'Negative (-)';
  readonly GAPFilterPositive: string = 'Positive (+)';
  readonly GAPOptions: string[] = [this.GAPFilterAll, this.GAPFilterNegative, this.GAPFilterPositive];
  SelectedGAP: string = this.GAPFilterAll;
  WarehouseInvoiceQuantityVarianceDisplayColumns: string[] = [
    'No',
    'WarehouseInputID',
    'WarehouseInputCode',
    'Code',
    'SupplierName',
    'FileName',
    'CategoryFamilyName',
    'QuantityActual',
    'QuantityInvoice',
    'QuantityGAP',
    'Price',
    'TotalPrice',
  ];
  WarehouseStockByValueFilterColumns: string[] = [
    'FilterNo',
    'FilterWarehouseInputID',
    'FilterWarehouseInputCode',
    'FilterCode',
    'FilterSupplierName',
    'FilterFileName',
    'FilterCategoryFamilyName',
    'FilterQuantityActual',
    'FilterQuantityInvoice',
    'FilterQuantityGAP',
    'FilterPrice',
    'FilterTotalPrice',
  ];
  WarehouseStockByValueFilterColumnNames: string[] = ['SupplierName', 'FileName', 'CategoryFamilyName', 'Code', 'CategoryUnitName', 'Price', 'TotalPrice'];
  WarehouseStockByValueColumnFilters: { [columnName: string]: string[] } = {
    SupplierName: [],
    FileName: [],
    CategoryFamilyName: [],
    Code: [],
    CategoryUnitName: [],
    Price: [],
    TotalPrice: [],
  };
  WarehouseStockByValueFilterOptions: { [columnName: string]: string[] } = {};
  WarehouseStockByValueFilteredFilterOptions: { [columnName: string]: string[] } = {};
  WarehouseStockByValueMaximumVisibleFilterOptions: number = 50;
  WarehouseStockByValueFilterSearchControls: { [columnName: string]: FormControl } = {
    SupplierName: new FormControl(''),
    FileName: new FormControl(''),
    CategoryFamilyName: new FormControl(''),
    Code: new FormControl(''),
    CategoryUnitName: new FormControl(''),
    Price: new FormControl(''),
    TotalPrice: new FormControl(''),
  };
  WarehouseStockByValueColumnSearches: { [columnName: string]: string } = {
    WarehouseInputID: '',
    WarehouseInputCode: '',
    SupplierName: '',
    FileName: '',
    CategoryFamilyName: '',
    Code: '',
    QuantityActual: '',
    QuantityInvoice: '',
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
    public CategoryFamilyService: CategoryFamilyService,

    public ProductionOrderService: ProductionOrderService,

    private ChangeDetectorRef: ChangeDetectorRef,
  ) {
    this.InitDynamicRanges();
    this.WarehouseStockService.BaseParameter.Action = 1;
    this.WarehouseStockService.BaseParameter.GeneralID = 0;
    this.WarehouseStockByValueInitializeFilterSearchControls();
    this.CompanySearch();
    this.CategoryFamilySearch();
  }

  InitDynamicRanges() {
    const today = new Date();
    const currentYear = today.getFullYear();
    const currentMonth = today.getMonth() + 1;
    const minimumStartYear = Number(this.MinSystemYear);

    const firstDayOfMonth = new Date(currentYear, today.getMonth(), 1);
    const defaultDateFrom = this.FormatDate(firstDayOfMonth);
    this.DateFrom = defaultDateFrom < this.MinSystemDate ? this.MinSystemDate : defaultDateFrom;
    this.DateTo = this.FormatDate(today);

    // Mặc định kỳ Week: From và To đều là tuần hiện tại.
    const currentWeekNumber = this.GetIsoWeekNumber(today);
    const currentWeekValue = `${currentYear}-W${('0' + currentWeekNumber).slice(-2)}`;
    this.WeekFrom = currentWeekValue < this.MinSystemWeek ? this.MinSystemWeek : currentWeekValue;
    this.WeekTo = currentWeekValue;

    const defaultMonthFrom = `${currentYear}-01`;
    this.MonthFrom = defaultMonthFrom < this.MinSystemMonth ? this.MinSystemMonth : defaultMonthFrom;
    this.MonthTo = `${currentYear}-${('0' + currentMonth).slice(-2)}`;

    const currentQuarter = Math.floor(today.getMonth() / 3) + 1;
    this.QuarterFrom = this.MinSystemQuarter;
    this.QuarterTo = `${currentYear}-Q${currentQuarter}`;

    this.ListQuarters = [];
    for (let year = minimumStartYear; year <= currentYear; year++) {
      for (let quarter = 1; quarter <= 4; quarter++) {
        if (year === currentYear && quarter > currentQuarter) {
          break;
        }

        this.ListQuarters.push({
          value: `${year}-Q${quarter}`,
          label: `Q${quarter}/${year}`,
        });
      }
    }

    this.YearFrom = `${minimumStartYear}`;
    this.YearTo = `${currentYear}`;
    this.ListYears = [];
    for (let year = minimumStartYear; year <= currentYear; year++) {
      this.ListYears.push(`${year}`);
    }
  }

  FormatDate(date: Date): string {
    const year = date.getFullYear();
    const month = ('0' + (date.getMonth() + 1)).slice(-2);
    const day = ('0' + date.getDate()).slice(-2);
    return `${year}-${month}-${day}`;
  }

  GetIsoWeekNumber(date: Date): number {
    const target = new Date(date.valueOf());
    const dayNumber = (date.getDay() + 6) % 7;
    target.setDate(target.getDate() - dayNumber + 3);
    const firstThursday = target.valueOf();
    target.setMonth(0, 1);
    if (target.getDay() !== 4) {
      target.setMonth(0, 1 + ((4 - target.getDay() + 7) % 7));
    }
    return 1 + Math.ceil((firstThursday - target.valueOf()) / 604800000);
  }

  CalculateFilterDates(): { dateBegin: Date; dateEnd: Date } {
    let dateBegin = new Date();
    let dateEnd = new Date();

    switch (this.SelectedPeriod) {
      case 'day':
        if (this.DateFrom) {
          dateBegin = new Date(this.DateFrom + 'T00:00:00');
        }
        if (this.DateTo) {
          dateEnd = new Date(this.DateTo + 'T23:59:59');
        }
        break;
      case 'month':
        if (this.MonthFrom) {
          const [yearFrom, monthFrom] = this.MonthFrom.split('-').map(Number);
          dateBegin = new Date(yearFrom, monthFrom - 1, 1, 0, 0, 0);
        }
        if (this.MonthTo) {
          const [yearTo, monthTo] = this.MonthTo.split('-').map(Number);
          dateEnd = new Date(yearTo, monthTo, 0, 23, 59, 59);
        }
        break;
      case 'quarter':
        if (this.QuarterFrom) {
          const [yearFrom, quarterFromText] = this.QuarterFrom.split('-Q');
          const quarterFrom = Number(quarterFromText);
          const startMonth = (quarterFrom - 1) * 3;
          dateBegin = new Date(Number(yearFrom), startMonth, 1, 0, 0, 0);
        }
        if (this.QuarterTo) {
          const [yearTo, quarterToText] = this.QuarterTo.split('-Q');
          const quarterTo = Number(quarterToText);
          const endMonth = quarterTo * 3;
          dateEnd = new Date(Number(yearTo), endMonth, 0, 23, 59, 59);
        }
        break;
      case 'year':
        if (this.YearFrom) {
          dateBegin = new Date(Number(this.YearFrom), 0, 1, 0, 0, 0);
        }
        if (this.YearTo) {
          dateEnd = new Date(Number(this.YearTo), 11, 31, 23, 59, 59);
        }
        break;
      case 'week':
      default:
        if (this.WeekFrom) {
          dateBegin = this.GetDateFromIsoWeek(this.WeekFrom, true);
        }
        if (this.WeekTo) {
          dateEnd = this.GetDateFromIsoWeek(this.WeekTo, false);
        }
        break;
    }

    return { dateBegin, dateEnd };
  }

  GetDateFromIsoWeek(weekValue: string, isStartOfWeek: boolean): Date {
    const [yearText, weekNumberText] = weekValue.split('-W');
    const year = Number(yearText);
    const weekNumber = Number(weekNumberText);

    const fourthOfJanuary = new Date(year, 0, 4);
    const dayOfFourth = fourthOfJanuary.getDay() || 7;
    const firstMonday = new Date(fourthOfJanuary.getTime() - (dayOfFourth - 1) * 24 * 60 * 60 * 1000);
    const targetMonday = new Date(firstMonday.getTime() + (weekNumber - 1) * 7 * 24 * 60 * 60 * 1000);

    if (isStartOfWeek) {
      targetMonday.setHours(12, 0, 0, 0);
      return targetMonday;
    }

    const targetSunday = new Date(targetMonday.getTime() + 6 * 24 * 60 * 60 * 1000);
    targetSunday.setHours(23, 59, 59, 999);
    return targetSunday;
  }

  ValidateFilterDateRange(dateBegin: Date, dateEnd: Date): boolean {
    if (dateBegin > dateEnd) {
      this.NotificationService.warn('To Date must be greater than or equal to From Date.');
      return false;
    }

    return true;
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
      },
      (err) => {},
      () => {
        this.IsShowLoading = false;
        this.ChangeDetectorRef.detectChanges();
      },
    );
  }
  CategoryFamilySearch() {
    this.CategoryFamilyService.BaseParameter.Active = true;
    this.CategoryFamilyService.ComponentGetByActiveToListAsync(this.WarehouseStockService);
  }
  OnPeriodChange(period: string) {
    if (this.SelectedPeriod === period) {
      return;
    }
    this.SelectedPeriod = period;
  }
  WarehouseStockByValueSearch() {
    if (this.WarehouseStockService.BaseParameter.SearchString) {
      this.WarehouseStockService.BaseParameter.SearchString = this.WarehouseStockService.BaseParameter.SearchString.trim();
    }

    if (this.SelectedPeriod === 'day' && this.DateFrom && this.DateFrom < this.MinSystemDate) {
      this.DateFrom = this.MinSystemDate;
    } else if (this.SelectedPeriod === 'week' && this.WeekFrom && this.WeekFrom < this.MinSystemWeek) {
      this.WeekFrom = this.MinSystemWeek;
    } else if (this.SelectedPeriod === 'month' && this.MonthFrom && this.MonthFrom < this.MinSystemMonth) {
      this.MonthFrom = this.MinSystemMonth;
    } else if (this.SelectedPeriod === 'quarter' && this.QuarterFrom && this.QuarterFrom < this.MinSystemQuarter) {
      this.QuarterFrom = this.MinSystemQuarter;
    } else if (this.SelectedPeriod === 'year' && this.YearFrom && this.YearFrom < this.MinSystemYear) {
      this.YearFrom = this.MinSystemYear;
    }

    const { dateBegin, dateEnd } = this.CalculateFilterDates();
    if (!this.ValidateFilterDateRange(dateBegin, dateEnd)) {
      return;
    }

    this.WarehouseStockService.BaseParameter.DateBegin = dateBegin;
    this.WarehouseStockService.BaseParameter.DateEnd = dateEnd;
    this.IsShowLoading = true;
    this.WarehouseStockService.GetInvoiceQuantityVarianceToListAsync().subscribe(
      (res) => {
        const baseResult = res as BaseResult;
        this.ApiTotalPrice = baseResult.Count01 || 0;
        this.WarehouseStockService.List = baseResult.List;
        this.SelectedOEMs = [];
        this.WarehouseStockByValueBuildOEMOptions(this.WarehouseStockService.List || []);
        this.WarehouseStockService.DataSource = new MatTableDataSource(this.WarehouseStockService.List);
        this.WarehouseStockService.DataSource.sortingDataAccessor = (element, property) => {
          if (property === 'QuantityGAP') {
            return (element.QuantityActual || 0) - (element.QuantityInvoice || 0);
          }

          return element[property];
        };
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

      const matchesColumnSearches = Object.keys(searchValues)
        .filter((columnName) => columnName !== 'QuantityGAPSign')
        .every((columnName) => {
          const searchValue = (searchValues[columnName] || '').toString().trim().toLowerCase();
          if (!searchValue) {
            return true;
          }

          const columnValue = element[columnName];
          const elementValue = columnValue == null ? '' : columnValue.toString().trim().toLowerCase();
          return elementValue.includes(searchValue);
        });

      if (!matchesColumnSearches) {
        return false;
      }

      // Lọc theo dấu GAP: Negative chỉ giữ GAP < 0, Positive chỉ giữ GAP > 0.
      const quantityGAPSign = searchValues['QuantityGAPSign'] || '';
      if (quantityGAPSign) {
        const quantityGAP = (element.QuantityActual || 0) - (element.QuantityInvoice || 0);
        if (quantityGAPSign === this.GAPFilterNegative && quantityGAP >= 0) {
          return false;
        }

        if (quantityGAPSign === this.GAPFilterPositive && quantityGAP <= 0) {
          return false;
        }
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

    // Gộp bộ lọc dấu GAP vào payload filter để MatTableDataSource tính lại khi giá trị đổi.
    const filterValues: { [columnName: string]: string } = { ...this.WarehouseStockByValueColumnSearches };
    filterValues['QuantityGAPSign'] = this.SelectedGAP === this.GAPFilterAll ? '' : this.SelectedGAP;
    this.WarehouseStockService.DataSource.filter = JSON.stringify(filterValues);
    if (this.WarehouseStockPaginator) {
      this.WarehouseStockPaginator.firstPage();
    }
  }
  WarehouseStockByValueGAPSelectionChanged(selectedGAP: string) {
    this.SelectedGAP = selectedGAP || this.GAPFilterAll;
    this.WarehouseStockByValueApplyFilters();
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
    this.SelectedPeriod = 'week';
    this.InitDynamicRanges();
    this.SelectedOEMs = [];
    this.SelectedGAP = this.GAPFilterAll;
    this.WarehouseStockByValueColumnFilters = {
      SupplierName: [],
      FileName: [],
      CategoryFamilyName: [],
      Code: [],
      CategoryUnitName: [],
      Price: [],
      TotalPrice: [],
    };
    this.WarehouseStockByValueColumnSearches = {
      WarehouseInputID: '',
      WarehouseInputCode: '',
      SupplierName: '',
      FileName: '',
      CategoryFamilyName: '',
      Code: '',
      QuantityActual: '',
      QuantityInvoice: '',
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
    this.MaterialService.BaseParameter.ID = element.ID;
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
      ['No', 'Input ID', 'Input Code', 'Material Code', 'Supplier', 'OEM', 'Type', 'Actual', 'Invoice', 'GAP', 'Price', 'Total (USD)'],
      ...filteredData.map((element, index) => [
        index + 1,
        element.WarehouseInputID,
        element.WarehouseInputCode,
        element.Code,
        element.SupplierName,
        element.FileName,
        element.CategoryFamilyName,
        element.QuantityActual,
        element.QuantityInvoice,
        (element.QuantityActual || 0) - (element.QuantityInvoice || 0),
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

    let DateNow = new Date();
    let DateCode =
      DateNow.getFullYear().toString().substring(2, 4) +
      ('0' + (DateNow.getMonth() + 1)).slice(-2) +
      ('0' + DateNow.getDate()).slice(-2) +
      ('0' + DateNow.getHours()).slice(-2) +
      ('0' + DateNow.getMinutes()).slice(-2) +
      ('0' + DateNow.getSeconds()).slice(-2);
    let filename = this.CompanyService.BaseParameter.BaseModel.Code + '-WarehouseInvoiceQuantityVariance-' + DateCode + '.xlsx';
    XLSX.writeFile(wb, filename);
  }
}
