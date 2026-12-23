import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { Router, NavigationEnd, ActivatedRoute } from '@angular/router';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { TORDERLIST } from 'src/app/shared/MES/TORDERLIST.model';
import { TORDERLISTService } from 'src/app/shared/MES/TORDERLIST.service';

import { torder_barcode } from 'src/app/shared/MES/torder_barcode.model';
import { torder_barcodeService } from 'src/app/shared/MES/torder_barcode.service';

import { ScrapCutting } from 'src/app/shared/MES/ScrapCutting.model';
import { ScrapCuttingService } from 'src/app/shared/MES/ScrapCutting.service';

import { TraceabilityHistory } from 'src/app/shared/ERP/TraceabilityHistory.model';
import { TraceabilityHistoryService } from 'src/app/shared/ERP/TraceabilityHistory.service';

@Component({
  selector: 'app-order-list-info',
  templateUrl: './order-list-info.component.html',
  styleUrls: ['./order-list-info.component.css'],
})
export class OrderListInfoComponent implements OnInit {
  @ViewChild('TORDERLISTSortFilter') TORDERLISTSortFilter: MatSort;
  @ViewChild('TORDERLISTPaginatorFilter') TORDERLISTPaginatorFilter: MatPaginator;

  @ViewChild('torder_barcodeSortFilter') torder_barcodeSortFilter: MatSort;
  @ViewChild('torder_barcodePaginatorFilter') torder_barcodePaginatorFilter: MatPaginator;

  @ViewChild('ScrapCuttingSortFilter') ScrapCuttingSortFilter: MatSort;
  @ViewChild('ScrapCuttingPaginatorFilter') ScrapCuttingPaginatorFilter: MatPaginator;

  @ViewChild('TraceabilityHistorySortFilter') TraceabilityHistorySortFilter: MatSort;
  @ViewChild('TraceabilityHistoryPaginatorFilter') TraceabilityHistoryPaginatorFilter: MatPaginator;

  TraceabilityURL: string = environment.TraceabilityURL;
  ERPURL: string = environment.ERPURL;

  constructor(
    public ActiveRouter: ActivatedRoute,
    public Router: Router,
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public TORDERLISTService: TORDERLISTService,
    public torder_barcodeService: torder_barcodeService,
    public ScrapCuttingService: ScrapCuttingService,
    public TraceabilityHistoryService: TraceabilityHistoryService,
  ) {
    this.Router.events.forEach((event) => {
      if (event instanceof NavigationEnd) {
        this.TORDERLISTService.BaseParameter.ID = Number(this.ActiveRouter.snapshot.params.ID);
        this.TORDERLISTService.BaseParameter.CompanyID = Number(this.ActiveRouter.snapshot.params.CompanyID);
        this.TORDERLISTSearch();
      }
    });
  }

  ngOnInit(): void {}
  ngAfterViewInit() {}

  TORDERLISTSearch() {
    this.TORDERLISTService.IsShowLoading = true;
    this.TORDERLISTService.GetByCompanyID_IDToListAsync().subscribe(
      (res) => {
        this.TORDERLISTService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.UPDATE_DTM < b.UPDATE_DTM ? 1 : -1));
        this.TORDERLISTService.DataSourceFilter = new MatTableDataSource(this.TORDERLISTService.ListFilter);
        this.TORDERLISTService.DataSourceFilter.sort = this.TORDERLISTSortFilter;
        this.TORDERLISTService.DataSourceFilter.paginator = this.TORDERLISTPaginatorFilter;

        this.torder_barcodeSearch();
        this.ScrapCuttingSearch();
        this.TraceabilityHistorySearch();
      },
      (err) => {},
      () => {
        this.TORDERLISTService.IsShowLoading = false;
      },
    );
  }
  torder_barcodeSearch() {
    if (this.torder_barcodeService.BaseParameter.SearchString.length > 0) {
      this.torder_barcodeService.BaseParameter.SearchString = this.torder_barcodeService.BaseParameter.SearchString.trim();
      if (this.torder_barcodeService.DataSourceFilter) {
        this.torder_barcodeService.DataSourceFilter.filter = this.torder_barcodeService.BaseParameter.SearchString.toLowerCase();
      }
    } else {
      this.TORDERLISTService.IsShowLoading = true;
      this.torder_barcodeService.BaseParameter.ParentID = this.TORDERLISTService.BaseParameter.ID;
      this.torder_barcodeService.BaseParameter.CompanyID = this.TORDERLISTService.BaseParameter.CompanyID;
      this.torder_barcodeService.GetByParentIDToListAsync().subscribe(
        (res) => {
          this.torder_barcodeService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.UPDATE_DTM < b.UPDATE_DTM ? 1 : -1));
          this.torder_barcodeService.DataSourceFilter = new MatTableDataSource(this.torder_barcodeService.ListFilter);
          this.torder_barcodeService.DataSourceFilter.sort = this.torder_barcodeSortFilter;
          this.torder_barcodeService.DataSourceFilter.paginator = this.torder_barcodePaginatorFilter;
        },
        (err) => {},
        () => {
          this.TORDERLISTService.IsShowLoading = false;
        },
      );
    }
  }
  ScrapCuttingSearch() {
    if (this.ScrapCuttingService.BaseParameter.SearchString.length > 0) {
      this.ScrapCuttingService.BaseParameter.SearchString = this.ScrapCuttingService.BaseParameter.SearchString.trim();
      if (this.ScrapCuttingService.DataSourceFilter) {
        this.ScrapCuttingService.DataSourceFilter.filter = this.ScrapCuttingService.BaseParameter.SearchString.toLowerCase();
      }
    } else {
      this.TORDERLISTService.IsShowLoading = true;
      this.ScrapCuttingService.BaseParameter.ParentID = this.TORDERLISTService.BaseParameter.ID;
      this.ScrapCuttingService.BaseParameter.CompanyID = this.TORDERLISTService.BaseParameter.CompanyID;
      this.ScrapCuttingService.GetByParentIDToListAsync().subscribe(
        (res) => {
          this.ScrapCuttingService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.UPDATE_DTM < b.UPDATE_DTM ? 1 : -1));
          this.ScrapCuttingService.DataSourceFilter = new MatTableDataSource(this.ScrapCuttingService.ListFilter);
          this.ScrapCuttingService.DataSourceFilter.sort = this.ScrapCuttingSortFilter;
          this.ScrapCuttingService.DataSourceFilter.paginator = this.ScrapCuttingPaginatorFilter;
        },
        (err) => {},
        () => {
          this.TORDERLISTService.IsShowLoading = false;
        },
      );
    }
  }
  TraceabilityHistorySearch() {
    if (this.TraceabilityHistoryService.BaseParameter.SearchString.length > 0) {
      this.TraceabilityHistoryService.BaseParameter.SearchString = this.TraceabilityHistoryService.BaseParameter.SearchString.trim();
      if (this.TraceabilityHistoryService.DataSourceFilter) {
        this.TraceabilityHistoryService.DataSourceFilter.filter = this.TraceabilityHistoryService.BaseParameter.SearchString.toLowerCase();
      }
    } else {
      this.TORDERLISTService.IsShowLoading = true;
      this.TraceabilityHistoryService.BaseParameter.ParentID = this.TORDERLISTService.BaseParameter.ID;
      this.TraceabilityHistoryService.BaseParameter.CompanyID = this.TORDERLISTService.BaseParameter.CompanyID;
      this.TraceabilityHistoryService.GetByParentIDToListAsync().subscribe(
        (res) => {
          this.TraceabilityHistoryService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.ID < b.ID ? 1 : -1));
          this.TraceabilityHistoryService.DataSourceFilter = new MatTableDataSource(this.TraceabilityHistoryService.ListFilter);
          this.TraceabilityHistoryService.DataSourceFilter.sort = this.TraceabilityHistorySortFilter;
          this.TraceabilityHistoryService.DataSourceFilter.paginator = this.TraceabilityHistoryPaginatorFilter;
        },
        (err) => {},
        () => {
          this.TORDERLISTService.IsShowLoading = false;
        },
      );
    }
  }
}
