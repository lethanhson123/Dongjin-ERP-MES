import { Component, OnInit, ViewChild, ChangeDetectorRef } from '@angular/core';
import { FormControl } from '@angular/forms';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { MatSelect } from '@angular/material/select';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { ChartOptions, ChartType, ChartDataSets } from 'chart.js';
import { Label, Color } from 'ng2-charts';

import * as XLSX from 'xlsx';
import * as FileSaver from 'file-saver';

import { WarehouseStock } from 'src/app/shared/ERP/WarehouseStock.model';
import { WarehouseStockService } from 'src/app/shared/ERP/WarehouseStock.service';
import { WarehouseStockByQuantityDetailModalComponent } from 'src/app/Warehouse/warehouse-stock-by-quantity-detail-modal/warehouse-stock-by-quantity-detail-modal.component';

import { CategoryDepartment } from 'src/app/shared/ERP/CategoryDepartment.model';
import { CategoryDepartmentService } from 'src/app/shared/ERP/CategoryDepartment.service';


import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

export interface WarehouseStockByQuantityItem extends WarehouseStock {
  PeriodKey?: string;
  PeriodName?: string;
  DateRange?: string;
  StartDate?: Date;
  EndDate?: Date;
  BeginningStockValue?: number;
  InputValue?: number;
  OutputValue?: number;
  GapValue?: number;
  EndingStockValue?: number;
  TotalInputBarcodes?: number;
  TotalOutputBarcodes?: number;
  TotalInputQuantity?: number;
  TotalOutputQuantity?: number;

  // 3 trường số lượng lũy kế mới từ Backend cho màn hình Stock By Quantity
  BeginningStockQuantity?: number;
  GapQuantity?: number;
  EndingStockQuantity?: number;
}

@Component({
  selector: 'app-warehouse-stock-by-quantity',
  templateUrl: './warehouse-stock-by-quantity.component.html',
  styleUrls: ['./warehouse-stock-by-quantity.component.css'],
})
export class WarehouseStockByQuantityComponent {
  @ViewChild('WarehouseStockSort') WarehouseStockSort: MatSort;
  @ViewChild('WarehouseStockPaginator') WarehouseStockPaginator: MatPaginator;

  displayedColumns: string[] = [
    'No',
    'PeriodName',
    'DateRange',
    'BeginningStockQuantity',
    'TotalInputQuantity',
    'TotalOutputQuantity',
    'GapQuantity',
    'EndingStockQuantity',
  ];

  PageSize: number = 20;
  IsShowLoading: boolean = false;
  SelectedPeriod: string = 'week';

  // Mốc khởi tạo hệ thống: hardcode ĐẦU NĂM 2025 (hệ thống go-live từ 2025) — không gọi API mỗi lần đổi Department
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

  ChartMode: 'all' | 'stock' | 'flow' = 'all';

  public ChartLabels: Label[] = [];
  public ChartType: ChartType = 'line';
  public ChartLegend: boolean = true;
  public ChartData: ChartDataSets[] = [
    {
      data: [],
      label: 'End Stock',
      type: 'line',
      fill: true,
      backgroundColor: 'rgba(25, 118, 210, 0.15)',
      borderColor: '#1976d2',
      pointBackgroundColor: '#1976d2',
      pointBorderColor: '#ffffff',
      pointHoverBackgroundColor: '#ffffff',
      pointHoverBorderColor: '#1976d2',
      pointRadius: 4,
      pointHoverRadius: 6,
      borderWidth: 2.5,
      yAxisID: 'yAxisStock',
    },
    {
      data: [],
      label: 'In',
      type: 'line',
      fill: false,
      borderColor: '#4caf50',
      backgroundColor: 'transparent',
      pointBackgroundColor: '#4caf50',
      pointBorderColor: '#ffffff',
      pointHoverBackgroundColor: '#ffffff',
      pointHoverBorderColor: '#4caf50',
      pointRadius: 4,
      pointHoverRadius: 6,
      borderWidth: 2,
      yAxisID: 'yAxisFlow',
    },
    {
      data: [],
      label: 'Out',
      type: 'line',
      fill: false,
      borderColor: '#f44336',
      backgroundColor: 'transparent',
      pointBackgroundColor: '#f44336',
      pointBorderColor: '#ffffff',
      pointHoverBackgroundColor: '#ffffff',
      pointHoverBorderColor: '#f44336',
      pointRadius: 4,
      pointHoverRadius: 6,
      borderWidth: 2,
      yAxisID: 'yAxisFlow',
    },
  ];

  public ChartOptions: ChartOptions = {
    responsive: true,
    maintainAspectRatio: false,
    legend: {
      display: true,
      position: 'top',
    },
    tooltips: {
      mode: 'index',
      intersect: false,
      callbacks: {
        label: function (tooltipItem, data) {
          const dataset = data.datasets ? data.datasets[tooltipItem.datasetIndex] : null;
          const label = dataset && dataset.label ? dataset.label : '';
          const rawValue = typeof tooltipItem.yLabel === 'number' ? tooltipItem.yLabel : Number(tooltipItem.yLabel || 0);
          const formatted = rawValue.toLocaleString('en-US', { minimumFractionDigits: 0, maximumFractionDigits: 2 });
          return `${label}: ${formatted} Qty`;
        },
      },
    },
    scales: {
      xAxes: [
        {
          gridLines: {
            display: false,
          },
        },
      ],
      yAxes: [
        {
          id: 'yAxisFlow',
          position: 'left',
          gridLines: {
            drawBorder: false,
          },
          scaleLabel: {
            display: true,
            labelString: 'In / Out (Qty)',
          },
          ticks: {
            beginAtZero: true,
            callback: function (value) {
              const numericValue = typeof value === 'number' ? value : Number(value);
              return numericValue.toLocaleString('en-US');
            },
          },
        },
        {
          id: 'yAxisStock',
          position: 'right',
          gridLines: {
            display: false,
          },
          scaleLabel: {
            display: true,
            labelString: 'End Stock (Qty)',
          },
          ticks: {
            beginAtZero: true,
            callback: function (value) {
              const numericValue = typeof value === 'number' ? value : Number(value);
              return numericValue.toLocaleString('en-US');
            },
          },
        },
      ],
    },
  };

  constructor(
    public NotificationService: NotificationService,
    public Dialog: MatDialog,
    public WarehouseStockService: WarehouseStockService,
    public CompanyService: CompanyService,
    public CategoryDepartmentService: CategoryDepartmentService,

    private ChangeDetectorRef: ChangeDetectorRef,
  ) {
    this.InitDynamicRanges();
    this.WarehouseStockService.BaseParameter.Action = 1;
    this.WarehouseStockService.BaseParameter.GeneralID = 0;
    this.CompanySearch();
  }

  InitDynamicRanges() {
    const today = new Date();
    const currentYear = today.getFullYear();
    const currentMonth = today.getMonth() + 1;
    const minStartYear = Number(this.MinSystemYear);

    // 1. NGÀY: Range trong tháng hiện tại (Từ ngày 01 đến hôm nay), không trước MinSystemDate
    const firstDayOfMonth = new Date(currentYear, today.getMonth(), 1);
    const defaultDateFrom = this.FormatDate(firstDayOfMonth);
    this.DateFrom = defaultDateFrom < this.MinSystemDate ? this.MinSystemDate : defaultDateFrom;
    this.DateTo = this.FormatDate(today);

    // 2. TUẦN (ISO 8601): Range trong năm hiện tại, không trước MinSystemWeek
    const currentWeekNumber = this.GetIsoWeekNumber(today);
    const defaultWeekFrom = `${currentYear}-W01`;
    this.WeekFrom = defaultWeekFrom < this.MinSystemWeek ? this.MinSystemWeek : defaultWeekFrom;
    this.WeekTo = `${currentYear}-W${('0' + currentWeekNumber).slice(-2)}`;

    // 3. THÁNG: Range trong năm hiện tại, không trước MinSystemMonth
    const defaultMonthFrom = `${currentYear}-01`;
    this.MonthFrom = defaultMonthFrom < this.MinSystemMonth ? this.MinSystemMonth : defaultMonthFrom;
    this.MonthTo = `${currentYear}-${('0' + currentMonth).slice(-2)}`;

    // 4. QUÝ: Bắt đầu tối thiểu từ đầu năm 2025 (Q1) tính đến quý hiện tại
    const currentQuarter = Math.floor(today.getMonth() / 3) + 1;
    this.QuarterFrom = this.MinSystemQuarter;
    this.QuarterTo = `${currentYear}-Q${currentQuarter}`;

    // Sinh động danh sách Quý (từ đầu năm 2025 đến currentYear)
    this.ListQuarters = [];
    for (let year = minStartYear; year <= currentYear; year++) {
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

    // 5. NĂM: Bắt đầu từ minStartYear (2025) tính đến năm hiện tại
    this.YearFrom = `${minStartYear}`;
    this.YearTo = `${currentYear}`;

    // Sinh động danh sách Năm (chỉ từ 2025 trở đi)
    this.ListYears = [];
    for (let year = minStartYear; year <= currentYear; year++) {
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
    const dayNr = (date.getDay() + 6) % 7;
    target.setDate(target.getDate() - dayNr + 3);
    const firstThursday = target.valueOf();
    target.setMonth(0, 1);
    if (target.getDay() !== 4) {
      target.setMonth(0, 1 + ((4 - target.getDay() + 7) % 7));
    }
    return 1 + Math.ceil((firstThursday - target.valueOf()) / 604800000);
  }

  GetIsoWeekYear(date: Date): number {
    const target = new Date(date.valueOf());
    const dayNr = (date.getDay() + 6) % 7;
    target.setDate(target.getDate() - dayNr + 3);
    return target.getFullYear();
  }

  ngOnInit(): void {}
  ngAfterViewInit() {}
  CompanySearch() {
    this.IsShowLoading = true;
    this.CompanyService.BaseParameter.Active = true;
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      (res) => {
        this.CompanyService.ListFilter = ((res as BaseResult).List || []).sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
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
  CategoryDepartmentSearch() {
    this.IsShowLoading = true;
    this.CategoryDepartmentService.BaseParameter.Active = true;
    this.CategoryDepartmentService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CategoryDepartmentService.BaseParameter.CompanyID = this.WarehouseStockService.BaseParameter.CompanyID;
    this.CategoryDepartmentService.GetByMembershipID_CompanyID_ActiveToListAsync().subscribe(
      (res) => {
        this.CategoryDepartmentService.ListFilter = ((res as BaseResult).List || []).sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        if (this.CategoryDepartmentService.ListFilter && this.CategoryDepartmentService.ListFilter.length > 0) {
          if (this.CategoryDepartmentService.BaseParameter.CompanyID == environment.CompanyIDDJG) {
            this.WarehouseStockService.BaseParameter.CategoryDepartmentID = environment.DepartmentID;
          } else {
            this.WarehouseStockService.BaseParameter.CategoryDepartmentID = this.CategoryDepartmentService.ListFilter[0].ID;
          }
          this.DepartmentChange();
        }
      },
      (err) => {},
      () => {
        this.IsShowLoading = false;
        this.ChangeDetectorRef.detectChanges();
      },
    );
  }
  DepartmentChange() {
    if (!this.WarehouseStockService.BaseParameter.CategoryDepartmentID) {
      return;
    }
    // Đổi department trực tiếp trên toolbar KHÔNG tự gọi API — dữ liệu chỉ tải khi nhấn nút Search
  }
  WarehouseStockByValueSearch() {
    // 1. Tự động kéo giá trị về MinSystem* nếu người dùng nhập ngày trong quá khứ xa (ví dụ: năm 2000)
    if (this.SelectedPeriod === 'day') {
      if (this.DateFrom && this.DateFrom < this.MinSystemDate) {
        this.DateFrom = this.MinSystemDate;
      }
    } else if (this.SelectedPeriod === 'week') {
      if (this.WeekFrom && this.WeekFrom < this.MinSystemWeek) {
        this.WeekFrom = this.MinSystemWeek;
      }
    } else if (this.SelectedPeriod === 'month') {
      if (this.MonthFrom && this.MonthFrom < this.MinSystemMonth) {
        this.MonthFrom = this.MinSystemMonth;
      }
    } else if (this.SelectedPeriod === 'quarter') {
      if (this.QuarterFrom && this.QuarterFrom < this.MinSystemQuarter) {
        this.QuarterFrom = this.MinSystemQuarter;
      }
    } else if (this.SelectedPeriod === 'year') {
      if (this.YearFrom && this.YearFrom < this.MinSystemYear) {
        this.YearFrom = this.MinSystemYear;
      }
    }

    const { dateBegin, dateEnd } = this.CalculateFilterDates();
    if (dateBegin > dateEnd) {
      this.NotificationService.warn('To Date must be greater than or equal to From Date.');
      return;
    }

    this.IsShowLoading = true;

    // Thiết lập PeriodType (qua SearchStringFilter02), ReportMode = 'quantity' (qua SearchStringFilter01) và DateBegin / DateEnd
    this.WarehouseStockService.BaseParameter.SearchStringFilter02 = this.SelectedPeriod;
    this.WarehouseStockService.BaseParameter.SearchStringFilter01 = 'quantity';
    this.WarehouseStockService.BaseParameter.DateBegin = dateBegin;
    this.WarehouseStockService.BaseParameter.DateEnd = dateEnd;

    this.WarehouseStockService.GetStockByTimeToListAsync().subscribe(
      (res) => {
        this.WarehouseStockService.List = (res as BaseResult).List || [];
        this.WarehouseStockService.DataSource = new MatTableDataSource(this.WarehouseStockService.List);
        this.WarehouseStockService.DataSource.sort = this.WarehouseStockSort;
        this.WarehouseStockService.DataSource.paginator = this.WarehouseStockPaginator;
        this.UpdateChartData();
        this.ChangeDetectorRef.detectChanges();
      },
      (err) => {},
      () => {
        this.IsShowLoading = false;
        this.ChangeDetectorRef.detectChanges();
      },
    );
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
          const [yearFrom, mFrom] = this.MonthFrom.split('-').map(Number);
          dateBegin = new Date(yearFrom, mFrom - 1, 1, 0, 0, 0);
        }
        if (this.MonthTo) {
          const [yearTo, mTo] = this.MonthTo.split('-').map(Number);
          dateEnd = new Date(yearTo, mTo, 0, 23, 59, 59);
        }
        break;

      case 'quarter':
        if (this.QuarterFrom) {
          const [yearFrom, qFromStr] = this.QuarterFrom.split('-Q');
          const qFrom = Number(qFromStr);
          const startMonth = (qFrom - 1) * 3;
          dateBegin = new Date(Number(yearFrom), startMonth, 1, 0, 0, 0);
        }
        if (this.QuarterTo) {
          const [yearTo, qToStr] = this.QuarterTo.split('-Q');
          const qTo = Number(qToStr);
          const endMonth = qTo * 3;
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

  GetDateFromIsoWeek(weekStr: string, isStartOfWeek: boolean): Date {
    const [yearStr, weekNumStr] = weekStr.split('-W');
    const year = Number(yearStr);
    const week = Number(weekNumStr);

    const fourthOfJan = new Date(year, 0, 4);
    const dayOfFourth = fourthOfJan.getDay() || 7;
    const firstMonday = new Date(fourthOfJan.getTime() - (dayOfFourth - 1) * 24 * 60 * 60 * 1000);

    const targetMonday = new Date(firstMonday.getTime() + (week - 1) * 7 * 24 * 60 * 60 * 1000);

    if (isStartOfWeek) {
      // Đặt 12:00 trưa để triệt tiêu hoàn toàn độ lệch múi giờ (Timezone UTC offset)
      // tránh việc 00:00:00 bị lùi 7 tiếng thành Chủ Nhật của tuần trước khi gửi qua API
      targetMonday.setHours(12, 0, 0, 0);
      return targetMonday;
    } else {
      const targetSunday = new Date(targetMonday.getTime() + 6 * 24 * 60 * 60 * 1000);
      targetSunday.setHours(23, 59, 59, 999);
      return targetSunday;
    }
  }

  UpdateChartData() {
    const dataList: WarehouseStockByQuantityItem[] = (this.WarehouseStockService.List || []) as WarehouseStockByQuantityItem[];
    // Đảo ngược mảng để biểu đồ luôn vẽ xuôi dòng thời gian từ quá khứ đến hiện tại
    const chronologicalList = [...dataList].reverse();

    this.ChartLabels = chronologicalList.map((item) => item.PeriodName || '');

    const endingValues: number[] = chronologicalList.map((item) => Number(item.EndingStockQuantity || 0));
    const inputValues: number[] = chronologicalList.map((item) => Number(item.TotalInputQuantity || 0));
    const outputValues: number[] = chronologicalList.map((item) => Number(item.TotalOutputQuantity || 0));

    const isStockVisible = this.ChartMode === 'all' || this.ChartMode === 'stock';
    const isFlowVisible = this.ChartMode === 'all' || this.ChartMode === 'flow';

    const endStockDataset: ChartDataSets = {
      data: endingValues,
      label: 'End Stock (Qty)',
      type: 'line',
      fill: true,
      backgroundColor: 'rgba(25, 118, 210, 0.15)',
      borderColor: '#1976d2',
      pointBackgroundColor: '#1976d2',
      pointBorderColor: '#ffffff',
      pointHoverBackgroundColor: '#ffffff',
      pointHoverBorderColor: '#1976d2',
      pointRadius: 4,
      pointHoverRadius: 6,
      borderWidth: 2.5,
      yAxisID: 'yAxisStock',
      hidden: !isStockVisible,
    };

    const inputDataset: ChartDataSets = {
      data: inputValues,
      label: 'In (Qty)',
      type: 'line',
      fill: false,
      borderColor: '#4caf50',
      backgroundColor: 'transparent',
      pointBackgroundColor: '#4caf50',
      pointBorderColor: '#ffffff',
      pointHoverBackgroundColor: '#ffffff',
      pointHoverBorderColor: '#4caf50',
      pointRadius: 4,
      pointHoverRadius: 6,
      borderWidth: 2,
      yAxisID: 'yAxisFlow',
      hidden: !isFlowVisible,
    };

    const outputDataset: ChartDataSets = {
      data: outputValues,
      label: 'Out (Qty)',
      type: 'line',
      fill: false,
      borderColor: '#f44336',
      backgroundColor: 'transparent',
      pointBackgroundColor: '#f44336',
      pointBorderColor: '#ffffff',
      pointHoverBackgroundColor: '#ffffff',
      pointHoverBorderColor: '#f44336',
      pointRadius: 4,
      pointHoverRadius: 6,
      borderWidth: 2,
      yAxisID: 'yAxisFlow',
      hidden: !isFlowVisible,
    };

    this.ChartData = [endStockDataset, inputDataset, outputDataset];

    this.UpdateChartAxes();
  }

  UpdateChartAxes() {
    if (!this.ChartOptions || !this.ChartOptions.scales || !this.ChartOptions.scales.yAxes) {
      return;
    }

    const flowAxis = this.ChartOptions.scales.yAxes.find((axis) => axis.id === 'yAxisFlow');
    const stockAxis = this.ChartOptions.scales.yAxes.find((axis) => axis.id === 'yAxisStock');

    const isStockVisible = this.ChartMode === 'all' || this.ChartMode === 'stock';
    const isFlowVisible = this.ChartMode === 'all' || this.ChartMode === 'flow';

    if (flowAxis) {
      flowAxis.display = isFlowVisible;
    }
    if (stockAxis) {
      stockAxis.display = isStockVisible;
    }

    this.ChangeDetectorRef.detectChanges();
  }

  OnChartModeChange() {
    this.UpdateChartData();
  }
  WarehouseStockByValueResetFilters() {
    this.WarehouseStockService.BaseParameter.GeneralID = 0;
    this.SelectedPeriod = 'week';
    this.InitDynamicRanges();
    // Reset KHÔNG tự gọi API — chờ nhấn nút Search
  }
  OnPeriodChange(period: string) {
    if (this.SelectedPeriod === period) {
      return;
    }
    this.SelectedPeriod = period;
    // Đổi period KHÔNG tự gọi API — chỉ đổi chế độ xem, dữ liệu tải khi nhấn nút Search
  }
  OnRangeChange() {
    this.WarehouseStockByValueSearch();
  }
  GetWarehouseStockByValueFilteredItemCount(): number {
    if (this.WarehouseStockService.DataSource) {
      return this.WarehouseStockService.DataSource.filteredData.length;
    }

    return this.WarehouseStockService.List ? this.WarehouseStockService.List.length : 0;
  }
  WarehouseStockByValueExcel() {
    const filteredData: WarehouseStockByQuantityItem[] = (this.WarehouseStockService.DataSource ? this.WarehouseStockService.DataSource.filteredData : []) as WarehouseStockByQuantityItem[];
    const worksheetData = [
      ['No', 'Period', 'Date Range', 'Begin Stock (Qty)', 'In (Qty)', 'Out (Qty)', 'GAP (Qty)', 'End Stock (Qty)'],
      ...filteredData.map((element, index) => [
        index + 1,
        element.PeriodName || '',
        element.DateRange || '',
        element.BeginningStockQuantity || 0,
        element.TotalInputQuantity || 0,
        element.TotalOutputQuantity || 0,
        element.GapQuantity || 0,
        element.EndingStockQuantity || 0,
      ]),
    ];
    const ws: XLSX.WorkSheet = XLSX.utils.aoa_to_sheet(worksheetData);

    // Auto width cho các cột
    const colWidths = worksheetData[0].map((_, colIndex) => {
      const maxLength = worksheetData.reduce((max, row) => {
        const val = row[colIndex] != null ? row[colIndex].toString() : '';
        return Math.max(max, val.length);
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
    let filename = this.CompanyService.BaseParameter.BaseModel.Code + '-' + this.CategoryDepartmentService.BaseParameter.BaseModel.Code + '-StockByQuantity-' + DateCode + '.xlsx';
    XLSX.writeFile(wb, filename);
  }

  InputDetailModal(element: WarehouseStockByQuantityItem) {
    if (!element || !element.StartDate || !element.EndDate) {
      return;
    }
    const dialogConfig = new MatDialogConfig();
    dialogConfig.disableClose = false;
    dialogConfig.autoFocus = true;
    dialogConfig.width = environment.DialogConfigWidth || '90%';
    dialogConfig.data = {
      ActionType: 'In',
      PeriodName: element.PeriodName,
      DateRange: element.DateRange,
      CategoryDepartmentID: this.WarehouseStockService.BaseParameter.CategoryDepartmentID,
      SearchString: this.WarehouseStockService.BaseParameter.SearchString,
      DateBegin: element.StartDate,
      DateEnd: element.EndDate,
      TotalQuantity: element.TotalInputQuantity || 0
    };
    this.Dialog.open(WarehouseStockByQuantityDetailModalComponent, dialogConfig);
  }

  OutputDetailModal(element: WarehouseStockByQuantityItem) {
    if (!element || !element.StartDate || !element.EndDate) {
      return;
    }
    const dialogConfig = new MatDialogConfig();
    dialogConfig.disableClose = false;
    dialogConfig.autoFocus = true;
    dialogConfig.width = environment.DialogConfigWidth || '90%';
    dialogConfig.data = {
      ActionType: 'Out',
      PeriodName: element.PeriodName,
      DateRange: element.DateRange,
      CategoryDepartmentID: this.WarehouseStockService.BaseParameter.CategoryDepartmentID,
      SearchString: this.WarehouseStockService.BaseParameter.SearchString,
      DateBegin: element.StartDate,
      DateEnd: element.EndDate,
      TotalQuantity: element.TotalOutputQuantity || 0
    };
    this.Dialog.open(WarehouseStockByQuantityDetailModalComponent, dialogConfig);
  }
}
