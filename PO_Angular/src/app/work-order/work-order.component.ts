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

import { ReportDetail } from 'src/app/shared/ERP/ReportDetail.model';
import { ReportDetailService } from 'src/app/shared/ERP/ReportDetail.service';

@Component({
  selector: 'app-work-order',
  templateUrl: './work-order.component.html',
  styleUrls: ['./work-order.component.css'],
})
export class WorkOrderComponent implements OnInit {
  @ViewChild('ProductionOrderOutputScheduleSort') ProductionOrderOutputScheduleSort: MatSort;
  @ViewChild('ProductionOrderOutputSchedulePaginator') ProductionOrderOutputSchedulePaginator: MatPaginator;

  @ViewChild('ReportDetailSort01') ReportDetailSort01: MatSort;
  @ViewChild('ReportDetailPaginator01') ReportDetailPaginator01: MatPaginator;

  @ViewChild('ReportDetailSort02') ReportDetailSort02: MatSort;
  @ViewChild('ReportDetailPaginator02') ReportDetailPaginator02: MatPaginator;

  @ViewChild('ReportDetailSort03') ReportDetailSort03: MatSort;
  @ViewChild('ReportDetailPaginator03') ReportDetailPaginator03: MatPaginator;

  TraceabilityURL: string = environment.TraceabilityURL;
  ERPURL: string = environment.ERPURL;

  constructor(
    public ActiveRouter: ActivatedRoute,
    public Router: Router,
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CompanyService: CompanyService,
    public ProductionOrderOutputScheduleService: ProductionOrderOutputScheduleService,
    public ReportDetailService: ReportDetailService,
  ) {
    this.CompanySearch();
  }

  ngOnInit(): void {}
  ngAfterViewInit() {
    this.ProductionOrderOutputScheduleSearch();
  }
  EncodeURIComponent(value: string): string {
    return encodeURIComponent(value).replace(/\(/g, '%28').replace(/\)/g, '%29');
  }
  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.ProductionOrderOutputScheduleService);
  }
  DateBegin(value) {
    this.ProductionOrderOutputScheduleService.BaseParameter.DateBegin = new Date(value);
  }
  DateEnd(value) {
    this.ProductionOrderOutputScheduleService.BaseParameter.DateEnd = new Date(value);
  }
  ProductionOrderOutputScheduleSearch() {
    this.ProductionOrderOutputScheduleService.IsShowLoading = true;
    this.ProductionOrderOutputScheduleService.GetByCompanyID_Begin_End_SearchStringToListAsync().subscribe(
      (res) => {
        this.ProductionOrderOutputScheduleService.List = (res as BaseResult).List.sort((a, b) => (a.Code < b.Code ? 1 : -1));;

        this.ProductionOrderOutputScheduleService.DataSource = new MatTableDataSource(this.ProductionOrderOutputScheduleService.List);
        this.ProductionOrderOutputScheduleService.DataSource.sort = this.ProductionOrderOutputScheduleSort;
        this.ProductionOrderOutputScheduleService.DataSource.paginator = this.ProductionOrderOutputSchedulePaginator;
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

    this.ProductionOrderOutputScheduleService.IsShowLoading = true;
    this.ProductionOrderOutputScheduleService.BaseParameter.BaseModel = element;
    this.ReportDetailService.BaseParameter.ID = this.ProductionOrderOutputScheduleService.BaseParameter.BaseModel.ID;
    this.ReportDetailService.BaseParameter.CompanyID = this.ProductionOrderOutputScheduleService.BaseParameter.CompanyID;
    this.ReportDetailService.WorkOrderGetByCompanyID_IDToListAsync().subscribe(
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
          this.ReportDetailService.BaseResult.List03 = this.ReportDetailService.BaseResult.List03.sort((a, b) => (a.Date01 < b.Date01 ? 1 : -1));
          this.ReportDetailService.DataSource03 = new MatTableDataSource(this.ReportDetailService.BaseResult.List03);
          this.ReportDetailService.DataSource03.sort = this.ReportDetailSort03;
          this.ReportDetailService.DataSource03.paginator = this.ReportDetailPaginator03;
        }
      },
      (err) => {},
      () => {
        this.ProductionOrderOutputScheduleService.IsShowLoading = false;
      },
    );
  }
}
