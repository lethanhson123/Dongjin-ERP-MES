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

import { Material } from 'src/app/shared/ERP/Material.model';
import { MaterialService } from 'src/app/shared/ERP/Material.service';

import { WarehouseInventory } from 'src/app/shared/ERP/WarehouseInventory.model';
import { WarehouseInventoryService } from 'src/app/shared/ERP/WarehouseInventory.service';

import { WarehouseInputDetailBarcode } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.model';
import { WarehouseInputDetailBarcodeService } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.service';

import { MaterialModalComponent } from '../PC/material-modal/material-modal.component';

@Component({
  selector: 'app-stock',
  templateUrl: './stock.component.html',
  styleUrls: ['./stock.component.css'],
})
export class StockComponent implements OnInit {
  @ViewChild('WarehouseInventorySort') WarehouseInventorySort: MatSort;
  @ViewChild('WarehouseInventoryPaginator') WarehouseInventoryPaginator: MatPaginator;

  constructor(
    public ActiveRouter: ActivatedRoute,
    public Router: Router,
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CompanyService: CompanyService,
    public MaterialService: MaterialService,
    public WarehouseInventoryService: WarehouseInventoryService,
    public WarehouseInputDetailBarcodeService: WarehouseInputDetailBarcodeService,
  ) {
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
  WarehouseInventorySearch() {
    this.WarehouseInventoryService.IsShowLoading = true;
    this.WarehouseInventoryService.GetWIP20261206ByCompanyID_Begin_End_SearchStringToListAsync().subscribe(
      (res) => {
        this.WarehouseInventoryService.List = (res as BaseResult).List;

        this.WarehouseInventoryService.DataSource = new MatTableDataSource(this.WarehouseInventoryService.List);
        this.WarehouseInventoryService.DataSource.sort = this.WarehouseInventorySort;
        this.WarehouseInventoryService.DataSource.paginator = this.WarehouseInventoryPaginator;
      },
      (err) => {},
      () => {
        this.WarehouseInventoryService.IsShowLoading = false;
      },
    );
  }
  WarehouseInputDetailBarcodeSearch() {
    this.WarehouseInventoryService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeService.BaseParameter.CompanyID = this.WarehouseInventoryService.BaseParameter.CompanyID;
    this.WarehouseInputDetailBarcodeService.AutoSyncAsync().subscribe(
      (res) => {},
      (err) => {},
      () => {
        this.WarehouseInventoryService.IsShowLoading = false;
      },
    );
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
  MaterialModal(ID: number) {
    this.WarehouseInventoryService.IsShowLoading = true;
    this.MaterialService.BaseParameter.ID = ID;
    this.MaterialService.GetByIDAsync().subscribe(
      (res) => {
        this.MaterialService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.MaterialModalOpen(this.MaterialService.BaseParameter.BaseModel);
      },
      (err) => {},
      () => {
        this.WarehouseInventoryService.IsShowLoading = false;
      },
    );
  }
}
