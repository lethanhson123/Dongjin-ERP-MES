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

import * as XLSX from 'xlsx';
import * as FileSaver from 'file-saver';

import { WarehouseInventory } from 'src/app/shared/ERP/WarehouseInventory.model';
import { WarehouseInventoryService } from 'src/app/shared/ERP/WarehouseInventory.service';

import { WarehouseInputDetailBarcode } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.model';
import { WarehouseInputDetailBarcodeService } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.service';

import { InvoiceInputDetail } from 'src/app/shared/ERP/InvoiceInputDetail.model';
import { InvoiceInputDetailService } from 'src/app/shared/ERP/InvoiceInputDetail.service';

import { TraceabilityHistory } from 'src/app/shared/ERP/TraceabilityHistory.model';
import { TraceabilityHistoryService } from 'src/app/shared/ERP/TraceabilityHistory.service';

@Component({
  selector: 'app-wipinfo',
  templateUrl: './wipinfo.component.html',
  styleUrls: ['./wipinfo.component.css'],
})
export class WIPInfoComponent implements OnInit {
  @ViewChild('WarehouseInventorySortFilter') WarehouseInventorySortFilter: MatSort;
  @ViewChild('WarehouseInventoryPaginatorFilter') WarehouseInventoryPaginatorFilter: MatPaginator;

  @ViewChild('WarehouseInputDetailBarcodeSort') WarehouseInputDetailBarcodeSort: MatSort;
  @ViewChild('WarehouseInputDetailBarcodePaginator') WarehouseInputDetailBarcodePaginator: MatPaginator;

  @ViewChild('WarehouseInputDetailBarcodeSortFilter') WarehouseInputDetailBarcodeSortFilter: MatSort;
  @ViewChild('WarehouseInputDetailBarcodePaginatorFilter') WarehouseInputDetailBarcodePaginatorFilter: MatPaginator;

  @ViewChild('InvoiceInputDetailSort') InvoiceInputDetailSort: MatSort;
  @ViewChild('InvoiceInputDetailPaginator') InvoiceInputDetailPaginator: MatPaginator;

  @ViewChild('InvoiceInputDetailSortFilter') InvoiceInputDetailSortFilter: MatSort;
  @ViewChild('InvoiceInputDetailPaginatorFilter') InvoiceInputDetailPaginatorFilter: MatPaginator;

  @ViewChild('TraceabilityHistorySort') TraceabilityHistorySort: MatSort;
  @ViewChild('TraceabilityHistoryPaginator') TraceabilityHistoryPaginator: MatPaginator;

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

    public WarehouseInventoryService: WarehouseInventoryService,
    public WarehouseInputDetailBarcodeService: WarehouseInputDetailBarcodeService,
    public InvoiceInputDetailService: InvoiceInputDetailService,
    public TraceabilityHistoryService: TraceabilityHistoryService,
  ) {
    this.Router.events.forEach((event) => {
      if (event instanceof NavigationEnd) {
        this.WarehouseInventoryService.BaseParameter.ID = Number(this.ActiveRouter.snapshot.params.ID);
        this.WarehouseInventorySearch();
      }
    });
  }

  ngOnInit(): void {}
  ngAfterViewInit() {}
  WarehouseInventorySearch() {
    this.WarehouseInventoryService.IsShowLoading = true;
    this.WarehouseInventoryService.GetByIDToListAsync().subscribe(
      (res) => {
        this.WarehouseInventoryService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.Quantity00 < b.Quantity00 ? 1 : -1));
        this.WarehouseInventoryService.DataSourceFilter = new MatTableDataSource(this.WarehouseInventoryService.ListFilter);
        this.WarehouseInventoryService.DataSourceFilter.sort = this.WarehouseInventorySortFilter;
        this.WarehouseInventoryService.DataSourceFilter.paginator = this.WarehouseInventoryPaginatorFilter;

        if (this.WarehouseInventoryService.ListFilter && this.WarehouseInventoryService.ListFilter.length > 0) {
          this.WarehouseInventoryService.BaseParameter.BaseModel = this.WarehouseInventoryService.ListFilter[0];

          this.WarehouseInputDetailBarcodeSearch();
          this.InvoiceInputDetailSearch();
          this.TraceabilityHistorySearch();
        }
      },
      (err) => {},
      () => {
        this.WarehouseInventoryService.IsShowLoading = false;
      },
    );
  }
  WarehouseInputDetailBarcodeSearch() {
    if (this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString.length > 0) {
      this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString = this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString.trim();
      if (this.WarehouseInputDetailBarcodeService.DataSource) {
        this.WarehouseInputDetailBarcodeService.DataSource.filter = this.WarehouseInputDetailBarcodeService.BaseParameter.SearchString.toLowerCase();
      }
    } else {
      this.WarehouseInventoryService.IsShowLoading = true;
      this.WarehouseInputDetailBarcodeService.BaseParameter.CompanyID = this.WarehouseInventoryService.BaseParameter.BaseModel.CompanyID;
      this.WarehouseInputDetailBarcodeService.BaseParameter.MaterialID = this.WarehouseInventoryService.BaseParameter.BaseModel.MaterialID;
      this.WarehouseInputDetailBarcodeService.GetStockByCompanyID_MaterialIDToListAsync().subscribe(
        (res) => {
          this.WarehouseInputDetailBarcodeService.ListFilter = (res as BaseResult).ListFilter.sort((a, b) => (a.QuantityInventory < b.QuantityInventory ? 1 : -1));
          this.WarehouseInputDetailBarcodeService.DataSourceFilter = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.ListFilter);
          this.WarehouseInputDetailBarcodeService.DataSourceFilter.sort = this.WarehouseInputDetailBarcodeSortFilter;
          this.WarehouseInputDetailBarcodeService.DataSourceFilter.paginator = this.WarehouseInputDetailBarcodePaginatorFilter;

          this.WarehouseInputDetailBarcodeService.BaseParameter.Sum = this.WarehouseInputDetailBarcodeService.ListFilter.reduce((sum, o) => sum + (o.QuantityInventory || 0), 0);

          this.WarehouseInputDetailBarcodeService.List = (res as BaseResult).List.sort((a, b) => (a.DateScan < b.DateScan ? 1 : -1));
          this.WarehouseInputDetailBarcodeService.DataSource = new MatTableDataSource(this.WarehouseInputDetailBarcodeService.List);
          this.WarehouseInputDetailBarcodeService.DataSource.sort = this.WarehouseInputDetailBarcodeSort;
          this.WarehouseInputDetailBarcodeService.DataSource.paginator = this.WarehouseInputDetailBarcodePaginator;
        },
        (err) => {},
        () => {
          this.WarehouseInventoryService.IsShowLoading = false;
        },
      );
    }
  }
  InvoiceInputDetailSearch() {
    if (this.InvoiceInputDetailService.BaseParameter.SearchString.length > 0) {
      this.InvoiceInputDetailService.BaseParameter.SearchString = this.InvoiceInputDetailService.BaseParameter.SearchString.trim();
      if (this.InvoiceInputDetailService.DataSource) {
        this.InvoiceInputDetailService.DataSource.filter = this.InvoiceInputDetailService.BaseParameter.SearchString.toLowerCase();
      }
    } else {
      this.WarehouseInventoryService.IsShowLoading = true;
      this.InvoiceInputDetailService.BaseParameter.CompanyID = this.WarehouseInventoryService.BaseParameter.BaseModel.CompanyID;
      this.InvoiceInputDetailService.BaseParameter.MaterialID = this.WarehouseInventoryService.BaseParameter.BaseModel.MaterialID;
      this.InvoiceInputDetailService.GetStockByCompanyID_MaterialIDToListAsync().subscribe(
        (res) => {
          this.InvoiceInputDetailService.ListFilter = (res as BaseResult).ListFilter.sort((a, b) => (a.Quantity < b.Quantity ? 1 : -1));
          this.InvoiceInputDetailService.DataSourceFilter = new MatTableDataSource(this.InvoiceInputDetailService.ListFilter);
          this.InvoiceInputDetailService.DataSourceFilter.sort = this.InvoiceInputDetailSortFilter;
          this.InvoiceInputDetailService.DataSourceFilter.paginator = this.InvoiceInputDetailPaginatorFilter;

          this.InvoiceInputDetailService.BaseParameter.Sum = this.InvoiceInputDetailService.ListFilter.reduce((sum, o) => sum + (o.Quantity || 0), 0);

          this.InvoiceInputDetailService.List = (res as BaseResult).List.sort((a, b) => (a.UpdateDate < b.UpdateDate ? 1 : -1));
          this.InvoiceInputDetailService.DataSource = new MatTableDataSource(this.InvoiceInputDetailService.List);
          this.InvoiceInputDetailService.DataSource.sort = this.InvoiceInputDetailSort;
          this.InvoiceInputDetailService.DataSource.paginator = this.InvoiceInputDetailPaginator;
        },
        (err) => {},
        () => {
          this.WarehouseInventoryService.IsShowLoading = false;
        },
      );
    }
  }
  TraceabilityHistorySearch() {
    if (this.TraceabilityHistoryService.BaseParameter.SearchString.length > 0) {
      this.TraceabilityHistoryService.BaseParameter.SearchString = this.TraceabilityHistoryService.BaseParameter.SearchString.trim();
      if (this.TraceabilityHistoryService.DataSource) {
        this.TraceabilityHistoryService.DataSource.filter = this.TraceabilityHistoryService.BaseParameter.SearchString.toLowerCase();
      }
    } else {
      this.WarehouseInventoryService.IsShowLoading = true;
      this.TraceabilityHistoryService.BaseParameter.CompanyID = this.WarehouseInventoryService.BaseParameter.BaseModel.CompanyID;
      this.TraceabilityHistoryService.BaseParameter.MaterialID = this.WarehouseInventoryService.BaseParameter.BaseModel.MaterialID;
      this.TraceabilityHistoryService.GetStockByCompanyID_MaterialIDToListAsync().subscribe(
        (res) => {
          this.TraceabilityHistoryService.ListFilter = (res as BaseResult).ListFilter.sort((a, b) => (a.QuantityGAP < b.QuantityGAP ? 1 : -1));
          this.TraceabilityHistoryService.DataSourceFilter = new MatTableDataSource(this.TraceabilityHistoryService.ListFilter);
          this.TraceabilityHistoryService.DataSourceFilter.sort = this.TraceabilityHistorySortFilter;
          this.TraceabilityHistoryService.DataSourceFilter.paginator = this.TraceabilityHistoryPaginatorFilter;

          this.TraceabilityHistoryService.BaseParameter.Sum = this.TraceabilityHistoryService.ListFilter.reduce((sum, o) => sum + (o.QuantityGAP || 0), 0);

          this.TraceabilityHistoryService.List = (res as BaseResult).List.sort((a, b) => (a.Date < b.Date ? 1 : -1));
          this.TraceabilityHistoryService.DataSource = new MatTableDataSource(this.TraceabilityHistoryService.List);
          this.TraceabilityHistoryService.DataSource.sort = this.TraceabilityHistorySort;
          this.TraceabilityHistoryService.DataSource.paginator = this.TraceabilityHistoryPaginator;
        },
        (err) => {},
        () => {
          this.WarehouseInventoryService.IsShowLoading = false;
        },
      );
    }
  }
}
