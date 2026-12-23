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

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

import { ProductionOrderOutputSchedule } from 'src/app/shared/ERP/ProductionOrderOutputSchedule.model';
import { ProductionOrderOutputScheduleService } from 'src/app/shared/ERP/ProductionOrderOutputSchedule.service';

import { Report } from 'src/app/shared/ERP/Report.model';
import { ReportService } from 'src/app/shared/ERP/Report.service';

import { ReportDetail } from 'src/app/shared/ERP/ReportDetail.model';
import { ReportDetailService } from 'src/app/shared/ERP/ReportDetail.service';

@Component({
  selector: 'app-homepage',
  templateUrl: './homepage.component.html',
  styleUrls: ['./homepage.component.css'],
})
export class HomepageComponent implements OnInit {
  @ViewChild('ProductionOrderOutputScheduleSort') ProductionOrderOutputScheduleSort: MatSort;
  @ViewChild('ProductionOrderOutputSchedulePaginator') ProductionOrderOutputSchedulePaginator: MatPaginator;

  @ViewChild('ReportDetailSort01') ReportDetailSort01: MatSort;
  @ViewChild('ReportDetailPaginator01') ReportDetailPaginator01: MatPaginator;

  @ViewChild('ReportDetailSort02') ReportDetailSort02: MatSort;
  @ViewChild('ReportDetailPaginator02') ReportDetailPaginator02: MatPaginator;

  @ViewChild('ReportDetailSort03') ReportDetailSort03: MatSort;
  @ViewChild('ReportDetailPaginator03') ReportDetailPaginator03: MatPaginator;

  @ViewChild('ReportDetailSort04') ReportDetailSort04: MatSort;
  @ViewChild('ReportDetailPaginator04') ReportDetailPaginator04: MatPaginator;

  @ViewChild('ReportDetailSort05') ReportDetailSort05: MatSort;
  @ViewChild('ReportDetailPaginator05') ReportDetailPaginator05: MatPaginator;

  @ViewChild('ReportDetailSort06') ReportDetailSort06: MatSort;
  @ViewChild('ReportDetailPaginator06') ReportDetailPaginator06: MatPaginator;

  @ViewChild('ReportDetailSort07') ReportDetailSort07: MatSort;
  @ViewChild('ReportDetailPaginator07') ReportDetailPaginator07: MatPaginator;

  @ViewChild('ReportDetailSort08') ReportDetailSort08: MatSort;
  @ViewChild('ReportDetailPaginator08') ReportDetailPaginator08: MatPaginator;

  @ViewChild('ReportDetailSort09') ReportDetailSort09: MatSort;
  @ViewChild('ReportDetailPaginator09') ReportDetailPaginator09: MatPaginator;

  TraceabilityURL: string = environment.TraceabilityURL;

  IsShow01: boolean = false;
  IsShow02: boolean = false;
  IsShow03: boolean = false;
  IsShow04: boolean = false;
  IsShow05: boolean = false;
  IsShow06: boolean = false;
  IsShow07: boolean = false;
  IsShow08: boolean = false;
  IsShow09: boolean = false;

  constructor(
    public ActiveRouter: ActivatedRoute,
    public Router: Router,
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CompanyService: CompanyService,
    public ProductionOrderOutputScheduleService: ProductionOrderOutputScheduleService,
    public ReportService: ReportService,
    public ReportDetailService: ReportDetailService,
  ) {
    this.CompanySearch();
  }

  ngOnInit(): void {}
  ngAfterViewInit() {}
  ngOnDestroy(): void {}
  Date(value) {
    this.ProductionOrderOutputScheduleService.BaseParameter.Date = new Date(value);
  }
  EncodeURIComponent(value: string): string {
    return encodeURIComponent(value).replace(/\(/g, '%28').replace(/\)/g, '%29');
  }
  Show(Action: number) {
    this.IsShow01 = false;
    this.IsShow02 = false;
    this.IsShow03 = false;
    this.IsShow04 = false;
    this.IsShow05 = false;
    this.IsShow06 = false;
    this.IsShow07 = false;
    this.IsShow08 = false;
    this.IsShow09 = false;
    switch (Action) {
      case 1:
        this.IsShow01 = true;
        break;
      case 2:
        this.IsShow02 = true;
        break;
      case 3:
        this.IsShow03 = true;
        break;
      case 4:
        this.IsShow04 = true;
        break;
      case 5:
        this.IsShow05 = true;
        break;
      case 6:
        this.IsShow06 = true;
        break;
      case 7:
        this.IsShow07 = true;
        break;
      case 8:
        this.IsShow08 = true;
        break;
      case 9:
        this.IsShow09 = true;
        break;
    }
  }
  CompanySearch() {
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      (res) => {
        this.CompanyService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        if (this.CompanyService.ListFilter && this.CompanyService.ListFilter.length > 0) {
          this.ProductionOrderOutputScheduleService.BaseParameter.CompanyID = this.CompanyService.ListFilter[0].ID;
          this.ProductionOrderOutputScheduleSearch();
        }
      },
      (err) => {},
      () => {},
    );
  }
  ProductionOrderOutputScheduleSearch() {
    this.ProductionOrderOutputScheduleService.IsShowLoading = true;
    this.ProductionOrderOutputScheduleService.GetByCompanyID_Date_SearchStringToListAsync().subscribe(
      (res) => {
        this.ProductionOrderOutputScheduleService.List = (res as BaseResult).List;

        this.ProductionOrderOutputScheduleService.DataSource = new MatTableDataSource(this.ProductionOrderOutputScheduleService.List);
        this.ProductionOrderOutputScheduleService.DataSource.sort = this.ProductionOrderOutputScheduleSort;
        this.ProductionOrderOutputScheduleService.DataSource.paginator = this.ProductionOrderOutputSchedulePaginator;

        if (this.ProductionOrderOutputScheduleService.List.length > 0) {
          this.ProductionOrderOutputScheduleService.BaseParameter.BaseModel = this.ProductionOrderOutputScheduleService.List[0];
        }
      },
      (err) => {},
      () => {
        this.ProductionOrderOutputScheduleService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderOutputScheduleChange(element: ProductionOrderOutputSchedule) {
    this.ReportDetailService.BaseResult.List01 = [];
    this.ReportDetailService.DataSource01 = new MatTableDataSource(this.ReportDetailService.BaseResult.List01);
    this.ReportDetailService.DataSource01.sort = this.ReportDetailSort01;
    this.ReportDetailService.DataSource01.paginator = this.ReportDetailPaginator01;

    this.ReportDetailService.BaseResult.List02 = [];
    this.ReportDetailService.DataSource02 = new MatTableDataSource(this.ReportDetailService.BaseResult.List02);
    this.ReportDetailService.DataSource02.sort = this.ReportDetailSort02;
    this.ReportDetailService.DataSource02.paginator = this.ReportDetailPaginator02;

    this.ReportDetailService.BaseResult.List03 = [];
    this.ReportDetailService.DataSource03 = new MatTableDataSource(this.ReportDetailService.BaseResult.List03);
    this.ReportDetailService.DataSource03.sort = this.ReportDetailSort03;
    this.ReportDetailService.DataSource03.paginator = this.ReportDetailPaginator03;

    this.ReportDetailService.BaseResult.List04 = [];
    this.ReportDetailService.DataSource04 = new MatTableDataSource(this.ReportDetailService.BaseResult.List04);
    this.ReportDetailService.DataSource04.sort = this.ReportDetailSort04;
    this.ReportDetailService.DataSource04.paginator = this.ReportDetailPaginator04;

    this.ReportDetailService.BaseResult.List05 = [];
    this.ReportDetailService.DataSource05 = new MatTableDataSource(this.ReportDetailService.BaseResult.List05);
    this.ReportDetailService.DataSource05.sort = this.ReportDetailSort05;
    this.ReportDetailService.DataSource05.paginator = this.ReportDetailPaginator05;

    this.ReportDetailService.BaseResult.List06 = [];
    this.ReportDetailService.DataSource06 = new MatTableDataSource(this.ReportDetailService.BaseResult.List06);
    this.ReportDetailService.DataSource06.sort = this.ReportDetailSort06;
    this.ReportDetailService.DataSource06.paginator = this.ReportDetailPaginator06;

    this.ReportDetailService.BaseResult.List07 = [];
    this.ReportDetailService.DataSource07 = new MatTableDataSource(this.ReportDetailService.BaseResult.List07);
    this.ReportDetailService.DataSource07.sort = this.ReportDetailSort07;
    this.ReportDetailService.DataSource07.paginator = this.ReportDetailPaginator07;

    this.ReportDetailService.BaseResult.List08 = [];
    this.ReportDetailService.DataSource08 = new MatTableDataSource(this.ReportDetailService.BaseResult.List08);
    this.ReportDetailService.DataSource08.sort = this.ReportDetailSort08;
    this.ReportDetailService.DataSource08.paginator = this.ReportDetailPaginator08;

    this.ReportDetailService.BaseResult.List09 = [];
    this.ReportDetailService.DataSource09 = new MatTableDataSource(this.ReportDetailService.BaseResult.List09);
    this.ReportDetailService.DataSource09.sort = this.ReportDetailSort09;
    this.ReportDetailService.DataSource09.paginator = this.ReportDetailPaginator09;

    this.ProductionOrderOutputScheduleService.IsShowLoading = true;
    this.ProductionOrderOutputScheduleService.BaseParameter.BaseModel = element;
    this.ReportDetailService.BaseParameter.ID = this.ProductionOrderOutputScheduleService.BaseParameter.BaseModel.ID;
    this.ReportDetailService.BaseParameter.CompanyID = this.ProductionOrderOutputScheduleService.BaseParameter.CompanyID;
    this.ReportDetailService.WorkOrderDashboardGetByCompanyID_IDToListAsync().subscribe(
      (res) => {
        this.ReportDetailService.BaseResult = res as BaseResult;

        if (this.ReportDetailService.BaseResult.List01 && this.ReportDetailService.BaseResult.List01.length > 0) {
          this.ReportDetailService.BaseResult.List01 = this.ReportDetailService.BaseResult.List01.sort((a, b) => (a.Date01 < b.Date01 ? 1 : -1));
          this.ReportDetailService.DataSource01 = new MatTableDataSource(this.ReportDetailService.BaseResult.List01);
          this.ReportDetailService.DataSource01.sort = this.ReportDetailSort01;
          this.ReportDetailService.DataSource01.paginator = this.ReportDetailPaginator01;
        }

        if (this.ReportDetailService.BaseResult.List02 && this.ReportDetailService.BaseResult.List02.length > 0) {
          this.ReportDetailService.BaseResult.List02 = this.ReportDetailService.BaseResult.List02.sort((a, b) => (a.Date01 < b.Date01 ? 1 : -1));
          this.ReportDetailService.DataSource02 = new MatTableDataSource(this.ReportDetailService.BaseResult.List02);
          this.ReportDetailService.DataSource02.sort = this.ReportDetailSort02;
          this.ReportDetailService.DataSource02.paginator = this.ReportDetailPaginator02;
        }

        if (this.ReportDetailService.BaseResult.List03 && this.ReportDetailService.BaseResult.List03.length > 0) {
          this.ReportDetailService.BaseResult.List03 = this.ReportDetailService.BaseResult.List03.sort((a, b) => (a.Code > b.Code ? 1 : -1));
          this.ReportDetailService.DataSource03 = new MatTableDataSource(this.ReportDetailService.BaseResult.List03);
          this.ReportDetailService.DataSource03.sort = this.ReportDetailSort03;
          this.ReportDetailService.DataSource03.paginator = this.ReportDetailPaginator03;
        }

        if (this.ReportDetailService.BaseResult.List04 && this.ReportDetailService.BaseResult.List04.length > 0) {
          this.ReportDetailService.BaseResult.List04 = this.ReportDetailService.BaseResult.List04.sort((a, b) => (a.Code > b.Code ? 1 : -1));
          this.ReportDetailService.DataSource04 = new MatTableDataSource(this.ReportDetailService.BaseResult.List04);
          this.ReportDetailService.DataSource04.sort = this.ReportDetailSort04;
          this.ReportDetailService.DataSource04.paginator = this.ReportDetailPaginator04;
        }

        if (this.ReportDetailService.BaseResult.List05 && this.ReportDetailService.BaseResult.List05.length > 0) {
          this.ReportDetailService.BaseResult.List05 = this.ReportDetailService.BaseResult.List05.sort((a, b) => (a.Quantity01 > b.Quantity01 ? 1 : -1));
          this.ReportDetailService.DataSource05 = new MatTableDataSource(this.ReportDetailService.BaseResult.List05);
          this.ReportDetailService.DataSource05.sort = this.ReportDetailSort05;
          this.ReportDetailService.DataSource05.paginator = this.ReportDetailPaginator05;
        }

        if (this.ReportDetailService.BaseResult.List06 && this.ReportDetailService.BaseResult.List06.length > 0) {
          this.ReportDetailService.BaseResult.List06 = this.ReportDetailService.BaseResult.List06.sort((a, b) => (a.Quantity06 > b.Quantity06 ? 1 : -1));
          this.ReportDetailService.DataSource06 = new MatTableDataSource(this.ReportDetailService.BaseResult.List06);
          this.ReportDetailService.DataSource06.sort = this.ReportDetailSort06;
          this.ReportDetailService.DataSource06.paginator = this.ReportDetailPaginator06;
        }

        if (this.ReportDetailService.BaseResult.List07 && this.ReportDetailService.BaseResult.List07.length > 0) {
          this.ReportDetailService.BaseResult.List07 = this.ReportDetailService.BaseResult.List07.sort((a, b) => (a.Quantity05 > b.Quantity05 ? 1 : -1));
          this.ReportDetailService.DataSource07 = new MatTableDataSource(this.ReportDetailService.BaseResult.List07);
          this.ReportDetailService.DataSource07.sort = this.ReportDetailSort07;
          this.ReportDetailService.DataSource07.paginator = this.ReportDetailPaginator07;
        }

        if (this.ReportDetailService.BaseResult.List08 && this.ReportDetailService.BaseResult.List08.length > 0) {
          this.ReportDetailService.BaseResult.List08 = this.ReportDetailService.BaseResult.List08.sort((a, b) => (a.Quantity01 > b.Quantity01 ? 1 : -1));
          this.ReportDetailService.DataSource08 = new MatTableDataSource(this.ReportDetailService.BaseResult.List08);
          this.ReportDetailService.DataSource08.sort = this.ReportDetailSort08;
          this.ReportDetailService.DataSource08.paginator = this.ReportDetailPaginator08;
        }

        if (this.ReportDetailService.BaseResult.List09 && this.ReportDetailService.BaseResult.List09.length > 0) {
          this.ReportDetailService.BaseResult.List09 = this.ReportDetailService.BaseResult.List09.sort((a, b) => (a.Quantity01 > b.Quantity01 ? 1 : -1));
          this.ReportDetailService.DataSource09 = new MatTableDataSource(this.ReportDetailService.BaseResult.List09);
          this.ReportDetailService.DataSource09.sort = this.ReportDetailSort09;
          this.ReportDetailService.DataSource09.paginator = this.ReportDetailPaginator09;
        }

        this.Show(4);
      },
      (err) => {},
      () => {
        this.ProductionOrderOutputScheduleService.IsShowLoading = false;
      },
    );
  }
  ReportDetailSearch() {}
}
