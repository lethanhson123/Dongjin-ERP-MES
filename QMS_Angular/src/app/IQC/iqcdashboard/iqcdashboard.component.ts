import { element } from 'protractor';
import { HttpClient, HttpParams, HttpHeaders } from '@angular/common/http';
import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { Router, NavigationEnd, ActivatedRoute } from '@angular/router';
import { ChartOptions, ChartType, ChartDataSets, Chart, ChartConfiguration, ChartData } from 'chart.js';
import { Color, Label, SingleDataSet, monkeyPatchChartJsLegend, monkeyPatchChartJsTooltip } from 'ng2-charts';

import * as XLSX from 'xlsx';
import * as FileSaver from 'file-saver';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

import { WarehouseInventory } from 'src/app/shared/ERP/WarehouseInventory.model';
import { WarehouseInventoryService } from 'src/app/shared/ERP/WarehouseInventory.service';

@Component({
  selector: 'app-iqcdashboard',
  templateUrl: './iqcdashboard.component.html',
  styleUrls: ['./iqcdashboard.component.css'],
})
export class IQCDashboardComponent implements OnInit {
  @ViewChild('WarehouseInventorySort') WarehouseInventorySort: MatSort;
  @ViewChild('WarehouseInventoryPaginator') WarehouseInventoryPaginator: MatPaginator;

  @ViewChild('WarehouseInventorySort01') WarehouseInventorySort01: MatSort;
  @ViewChild('WarehouseInventoryPaginator01') WarehouseInventoryPaginator01: MatPaginator;

  constructor(
    public ActiveRouter: ActivatedRoute,
    public Router: Router,
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CompanyService: CompanyService,
    public WarehouseInventoryService: WarehouseInventoryService,
  ) {
    this.WarehouseInventoryService.BaseParameter.IsShow = true;
    this.WarehouseInventoryService.BaseResult.BaseModel = {};
    this.CompanySearch();
  }

  ngOnInit(): void {}
  ngAfterViewInit() {
    this.WarehouseInventorySearch();
  }
  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.WarehouseInventoryService);
  }
  DateBegin(value) {
    this.WarehouseInventoryService.BaseParameter.DateBegin = new Date(value);
  }
  DateEnd(value) {
    this.WarehouseInventoryService.BaseParameter.DateEnd = new Date(value);
  }
  WarehouseInventoryCleanChange() {
    this.WarehouseInventoryService.ListParent = this.WarehouseInventoryService.List;
    this.WarehouseInventoryService.DisplayColumns011 = this.WarehouseInventoryService.DisplayColumns013;
    if (this.WarehouseInventoryService.BaseParameter.IsShow == true) {
      if (this.WarehouseInventoryService.List != null && this.WarehouseInventoryService.List.length > 0) {
        this.WarehouseInventoryService.ListParent = [];
        for (let i = 0; i < this.WarehouseInventoryService.List.length; i++) {
          if (this.WarehouseInventoryService.List[i].Quantity00 > 0) {
            this.WarehouseInventoryService.ListParent.push(this.WarehouseInventoryService.List[i]);
          }
        }
        this.WarehouseInventoryService.BaseResult.BaseModel = this.WarehouseInventoryService.List[0];
        this.WarehouseInventoryService.DisplayColumns011 = [
          'No',
          'Description',
          'ParentName',
          'Code',
          'Name',
          'Quantity00',
          'QuantityInput00',
          'QuantityOutput00',
          'QuantityBegin',
          'QuantityEnd',
          'QuantityStock',
        ];
        for (let i = 1; i <= 31; i++) {
          let indexString = i.toString().padStart(2, '0');
          let Quantity = `Quantity${indexString}`;
          let QuantityInput = `QuantityInput${indexString}`;
          let QuantityOutput = `QuantityOutput${indexString}`;
          let QuantityBegin = `QuantityBegin${indexString}`;
          let QuantityEnd = `QuantityEnd${indexString}`;
          let QuantityStock = `QuantityStock${indexString}`;
          if ((this.WarehouseInventoryService.BaseResult.BaseModel as any)[Quantity] > 0) {
            this.WarehouseInventoryService.DisplayColumns011.push(Quantity);
            this.WarehouseInventoryService.DisplayColumns011.push(QuantityInput);
            this.WarehouseInventoryService.DisplayColumns011.push(QuantityOutput);
            this.WarehouseInventoryService.DisplayColumns011.push(QuantityBegin);
            this.WarehouseInventoryService.DisplayColumns011.push(QuantityEnd);
            this.WarehouseInventoryService.DisplayColumns011.push(QuantityStock);
          }
        }
      }
    }
    this.WarehouseInventoryDataSource();
  }
  WarehouseInventorySearch() {
    this.WarehouseInventoryService.IsShowLoading = true;
    this.WarehouseInventoryService.GetIQCByCompanyID_Begin_EndToListAsync().subscribe(
      (res) => {
        this.WarehouseInventoryService.BaseResult = res as BaseResult;
        this.WarehouseInventoryService.List = this.WarehouseInventoryService.BaseResult.List;
        this.WarehouseInventoryCleanChange();
      },
      (err) => {},
      () => {
        this.WarehouseInventoryService.IsShowLoading = false;
      },
    );
  }
  WarehouseInventoryDataSource() {
    this.WarehouseInventoryService.DataSource = new MatTableDataSource(this.WarehouseInventoryService.ListParent);
    this.WarehouseInventoryService.DataSource.sort = this.WarehouseInventorySort;
    this.WarehouseInventoryService.DataSource.paginator = this.WarehouseInventoryPaginator;

    this.WarehouseInventoryService.DataSource01 = new MatTableDataSource(this.WarehouseInventoryService.BaseResult.List01);
    this.WarehouseInventoryService.DataSource01.sort = this.WarehouseInventorySort01;
    this.WarehouseInventoryService.DataSource01.paginator = this.WarehouseInventoryPaginator01;

    this.WarehouseInventoryChart001();
  }
  WarehouseInventoryExcel() {
    this.WarehouseInventoryExcelDay();
    this.WarehouseInventoryExcelWeek();
  }
  WarehouseInventoryExcelDay() {
    const filteredData = this.WarehouseInventoryService.DataSource ? this.WarehouseInventoryService.DataSource.filteredData : [];
    const worksheetData = [
      [
        'No',
        'OEM',
        'Parent',
        'Dongjin',
        'PART NO',
        'Total Package',
        'NG',
        '%',
        'Quantity',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input01,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input02,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input03,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input04,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input05,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input06,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input07,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input08,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input09,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input10,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input11,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input12,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input13,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input14,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input15,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input16,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input17,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input18,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input19,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input20,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input21,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input22,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input23,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input24,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input25,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input26,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input27,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input28,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input29,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input30,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
        this.WarehouseInventoryService.BaseResult.BaseModel.Input31,
        'NG',
        '%',
        'Quantity',
        'NG',
        '%',
      ],
      ...filteredData.map((element, index) => [
        index + 1,
        element.Code,
        element.Name,
        element.Quantity00,
        element.QuantityInput00,
        element.QuantityOutput00,
        element.QuantityBegin,
        element.QuantityEnd,
        element.QuantityStock,
        element.Quantity01,
        element.QuantityInput01,
        element.QuantityOutput01,
        element.QuantityBegin01,
        element.QuantityEnd01,
        element.QuantityStock01,
        element.Quantity02,
        element.QuantityInput02,
        element.QuantityOutput02,
        element.QuantityBegin02,
        element.QuantityEnd02,
        element.QuantityStock02,
        element.Quantity03,
        element.QuantityInput03,
        element.QuantityOutput03,
        element.QuantityBegin03,
        element.QuantityEnd03,
        element.QuantityStock03,
        element.Quantity04,
        element.QuantityInput04,
        element.QuantityOutput04,
        element.QuantityBegin04,
        element.QuantityEnd04,
        element.QuantityStock04,
        element.Quantity05,
        element.QuantityInput05,
        element.QuantityOutput05,
        element.QuantityBegin05,
        element.QuantityEnd05,
        element.QuantityStock05,
        element.Quantity06,
        element.QuantityInput06,
        element.QuantityOutput06,
        element.QuantityBegin06,
        element.QuantityEnd06,
        element.QuantityStock06,
        element.Quantity07,
        element.QuantityInput07,
        element.QuantityOutput07,
        element.QuantityBegin07,
        element.QuantityEnd07,
        element.QuantityStock07,
        element.Quantity08,
        element.QuantityInput08,
        element.QuantityOutput08,
        element.QuantityBegin08,
        element.QuantityEnd08,
        element.QuantityStock08,
        element.Quantity09,
        element.QuantityInput09,
        element.QuantityOutput09,
        element.QuantityBegin09,
        element.QuantityEnd09,
        element.QuantityStock09,
        element.Quantity10,
        element.QuantityInput10,
        element.QuantityOutput10,
        element.QuantityBegin10,
        element.QuantityEnd10,
        element.QuantityStock10,
        element.Quantity11,
        element.QuantityInput11,
        element.QuantityOutput11,
        element.QuantityBegin11,
        element.QuantityEnd11,
        element.QuantityStock11,
        element.Quantity12,
        element.QuantityInput12,
        element.QuantityOutput12,
        element.QuantityBegin12,
        element.QuantityEnd12,
        element.QuantityStock12,
        element.Quantity13,
        element.QuantityInput13,
        element.QuantityOutput13,
        element.QuantityBegin13,
        element.QuantityEnd13,
        element.QuantityStock13,
        element.Quantity14,
        element.QuantityInput14,
        element.QuantityOutput14,
        element.QuantityBegin14,
        element.QuantityEnd14,
        element.QuantityStock14,
        element.Quantity15,
        element.QuantityInput15,
        element.QuantityOutput15,
        element.QuantityBegin15,
        element.QuantityEnd15,
        element.QuantityStock15,
        element.Quantity16,
        element.QuantityInput16,
        element.QuantityOutput16,
        element.QuantityBegin16,
        element.QuantityEnd16,
        element.QuantityStock16,
        element.Quantity17,
        element.QuantityInput17,
        element.QuantityOutput17,
        element.QuantityBegin17,
        element.QuantityEnd17,
        element.QuantityStock17,
        element.Quantity18,
        element.QuantityInput18,
        element.QuantityOutput18,
        element.QuantityBegin18,
        element.QuantityEnd18,
        element.QuantityStock18,
        element.Quantity19,
        element.QuantityInput19,
        element.QuantityOutput19,
        element.QuantityBegin19,
        element.QuantityEnd19,
        element.QuantityStock19,
        element.Quantity20,
        element.QuantityInput20,
        element.QuantityOutput20,
        element.QuantityBegin20,
        element.QuantityEnd20,
        element.QuantityStock20,
        element.Quantity21,
        element.QuantityInput21,
        element.QuantityOutput21,
        element.QuantityBegin21,
        element.QuantityEnd21,
        element.QuantityStock21,
        element.Quantity22,
        element.QuantityInput22,
        element.QuantityOutput22,
        element.QuantityBegin22,
        element.QuantityEnd22,
        element.QuantityStock22,
        element.Quantity23,
        element.QuantityInput23,
        element.QuantityOutput23,
        element.QuantityBegin23,
        element.QuantityEnd23,
        element.QuantityStock23,
        element.Quantity24,
        element.QuantityInput24,
        element.QuantityOutput24,
        element.QuantityBegin24,
        element.QuantityEnd24,
        element.QuantityStock24,
        element.Quantity25,
        element.QuantityInput25,
        element.QuantityOutput25,
        element.QuantityBegin25,
        element.QuantityEnd25,
        element.QuantityStock25,
        element.Quantity26,
        element.QuantityInput26,
        element.QuantityOutput26,
        element.QuantityBegin26,
        element.QuantityEnd26,
        element.QuantityStock26,
        element.Quantity27,
        element.QuantityInput27,
        element.QuantityOutput27,
        element.QuantityBegin27,
        element.QuantityEnd27,
        element.QuantityStock27,
        element.Quantity28,
        element.QuantityInput28,
        element.QuantityOutput28,
        element.QuantityBegin28,
        element.QuantityEnd28,
        element.QuantityStock28,
        element.Quantity29,
        element.QuantityInput29,
        element.QuantityOutput29,
        element.QuantityBegin29,
        element.QuantityEnd29,
        element.QuantityStock29,
        element.Quantity30,
        element.QuantityInput30,
        element.QuantityOutput30,
        element.QuantityBegin30,
        element.QuantityEnd30,
        element.QuantityStock30,
        element.Quantity31,
        element.QuantityInput31,
        element.QuantityOutput31,
        element.QuantityBegin31,
        element.QuantityEnd31,
        element.QuantityStock31,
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
    let filename = 'IQCDashboard-' + DateCode + '.xlsx';
    XLSX.writeFile(wb, filename);
  }
  WarehouseInventoryExcelWeek() {
    const filteredData = this.WarehouseInventoryService.DataSource01 ? this.WarehouseInventoryService.DataSource01.filteredData : [];
    const worksheetData = [
      ['Week', 'Day', 'Total Package', 'NG', '%', 'Quantity', 'Quantity', 'NG', '%'],
      ...filteredData.map((element, index) => [
        element.Code,
        element.Name,
        element.Quantity00,
        element.QuantityInput00,
        element.QuantityOutput00,
        element.QuantityBegin,
        element.QuantityEnd,
        element.QuantityStock,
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
    let filename = 'IQCDashboard-Week-' + DateCode + '.xlsx';
    XLSX.writeFile(wb, filename);
  }

  public Report0001_Option: ChartOptions = {
    responsive: true,
    legend: {
      display: true,
      position: 'bottom',
    },
    scales: {
      xAxes: [
        {
          ticks: { fontSize: 12 },
        },
      ],
      yAxes: [
        {
          id: 'y-axis-bar',
          type: 'linear',
          position: 'left',
          ticks: {
            beginAtZero: true,
            fontSize: 12,
          },
          scaleLabel: {
            display: true,
            labelString: 'Quantity', // Thước đo bên trái cho Bar
          },
        },
        {
          id: 'y-axis-line',
          type: 'linear',
          position: 'right',
          gridLines: {
            drawOnChartArea: false, // Ẩn lưới ngang trùng nhau cho đỡ rối mắt
          },
          ticks: {
            beginAtZero: true,
            fontSize: 12,
            // Nếu thước đo của Line là % thì mở comment dòng dưới:
            // callback: (value) => `${value}%`,
          },
          scaleLabel: {
            display: true,
            labelString: 'Rate / Target', // Thước đo bên phải cho Line
          },
        },
      ],
    },
    tooltips: {
      mode: 'index',
      intersect: false,
      callbacks: {
        label: function (tooltipItem, data) {
          const dataset = data.datasets[tooltipItem.datasetIndex];
          const value = dataset.data[tooltipItem.index];
          const prefix = dataset.label ? `${dataset.label}: ` : '';
          return `${prefix}${value}`;
        },
      },
    },
  };
  public Report0001_Color: Color[] = [];
  public Report0001_Label: Label[] = [];
  public Report0001_Type: ChartType = 'bar';
  public Report0001_Legend = true;
  public Report0001_Plugin = [];
  public Report0001_Data: ChartDataSets[] = [];

  WarehouseInventoryChart001() {
    if (this.WarehouseInventoryService.BaseResult.List02 && this.WarehouseInventoryService.BaseResult.List02.length > 0) {
      let ListReportLabel = [];
      let ListReportData001 = [];
      let ListReportData002 = [];
      for (let i = 0; i < this.WarehouseInventoryService.BaseResult.List02.length; i++) {
        ListReportLabel.push(this.WarehouseInventoryService.BaseResult.List02[i].Name);
        ListReportData001.push(this.WarehouseInventoryService.BaseResult.List02[i].QuantityBegin);
        ListReportData002.push(this.WarehouseInventoryService.BaseResult.List02[i].QuantityEnd);
      }
      this.Report0001_Label = ListReportLabel;
      this.Report0001_Data = [
        { data: ListReportData001, label: 'Quantity', type: 'bar', yAxisID: 'y-axis-bar', stack: 'a1', backgroundColor: '#0c5deb', borderColor: '#0c5deb', borderWidth: 1 },
        {
          data: ListReportData002,
          label: 'NG',
          type: 'line',
          yAxisID: 'y-axis-line',
          fill: false,
          borderColor: '#f70217',
          backgroundColor: '#f70217',
          borderWidth: 2,
          pointRadius: 4,
          pointHoverRadius: 6,
          lineTension: 0.2,
        },
      ];
    }
  }
}
