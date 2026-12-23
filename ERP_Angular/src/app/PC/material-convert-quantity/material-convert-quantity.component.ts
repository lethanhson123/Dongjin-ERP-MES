import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

import { MaterialConvertQuantity } from 'src/app/shared/ERP/MaterialConvertQuantity.model';
import { MaterialConvertQuantityService } from 'src/app/shared/ERP/MaterialConvertQuantity.service';

import { MaterialConvertQuantityBarcode } from 'src/app/shared/ERP/MaterialConvertQuantityBarcode.model';
import { MaterialConvertQuantityBarcodeService } from 'src/app/shared/ERP/MaterialConvertQuantityBarcode.service';

@Component({
  selector: 'app-material-convert-quantity',
  templateUrl: './material-convert-quantity.component.html',
  styleUrls: ['./material-convert-quantity.component.css'],
})
export class MaterialConvertQuantityComponent implements OnInit {
  @ViewChild('MaterialConvertQuantitySort') MaterialConvertQuantitySort: MatSort;
  @ViewChild('MaterialConvertQuantityPaginator') MaterialConvertQuantityPaginator: MatPaginator;

  @ViewChild('MaterialConvertQuantityBarcodeSort') MaterialConvertQuantityBarcodeSort: MatSort;
  @ViewChild('MaterialConvertQuantityBarcodePaginator') MaterialConvertQuantityBarcodePaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CompanyService: CompanyService,

    public MaterialConvertQuantityService: MaterialConvertQuantityService,
    public MaterialConvertQuantityBarcodeService: MaterialConvertQuantityBarcodeService,
  ) {
    this.CompanySearch();
  }

  ngOnInit(): void {}
  ngAfterViewInit() {}
  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.MaterialConvertQuantityService);
  }
  Date(value) {
    this.MaterialConvertQuantityService.BaseParameter.Date = new Date(value);
  }
  MaterialConvertQuantitySearch() {
    if (this.MaterialConvertQuantityService.BaseParameter.SearchString.length > 0) {
      this.MaterialConvertQuantityService.BaseParameter.SearchString = this.MaterialConvertQuantityService.BaseParameter.SearchString.trim();
      if (this.MaterialConvertQuantityService.DataSource) {
        this.MaterialConvertQuantityService.DataSource.filter = this.MaterialConvertQuantityService.BaseParameter.SearchString.toLowerCase();
      }
    } else {
      this.MaterialConvertQuantityService.IsShowLoading = true;
      this.MaterialConvertQuantityService.GetByCompanyID_Date_EmptyToListAsync().subscribe(
        (res) => {
          this.MaterialConvertQuantityService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
          this.MaterialConvertQuantityService.DataSource = new MatTableDataSource(this.MaterialConvertQuantityService.List);
          this.MaterialConvertQuantityService.DataSource.sort = this.MaterialConvertQuantitySort;
          this.MaterialConvertQuantityService.DataSource.paginator = this.MaterialConvertQuantityPaginator;
        },
        (err) => {},
        () => {
          this.MaterialConvertQuantityService.IsShowLoading = false;
        },
      );
    }
  }
  MaterialConvertQuantitySave(element: MaterialConvertQuantity) {
    this.MaterialConvertQuantityService.IsShowLoading = true;
    this.MaterialConvertQuantityService.BaseParameter.BaseModel = element;
    this.MaterialConvertQuantityService.SaveAsync().subscribe(
      (res) => {
        this.MaterialConvertQuantitySearch();
        this.MaterialConvertQuantityBarcodeSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.MaterialConvertQuantityService.IsShowLoading = false;
      },
    );
  }
  MaterialConvertQuantitySync(element: MaterialConvertQuantity) {
    this.MaterialConvertQuantityService.IsShowLoading = true;
    this.MaterialConvertQuantityService.BaseParameter.Code = element.Code;
    this.MaterialConvertQuantityService.SyncToWarehouseInputDetailBarcodeByCodeAsync().subscribe(
      (res) => {
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.MaterialConvertQuantityService.IsShowLoading = false;
      },
    );
  }
  MaterialConvertQuantityBarcodeSearch() {
    this.MaterialConvertQuantityBarcodeService.BaseParameter.SearchString = this.MaterialConvertQuantityService.BaseParameter.SearchString;
    if (this.MaterialConvertQuantityBarcodeService.BaseParameter.SearchString.length > 0) {
      this.MaterialConvertQuantityBarcodeService.BaseParameter.SearchString = this.MaterialConvertQuantityBarcodeService.BaseParameter.SearchString.trim();
      if (this.MaterialConvertQuantityBarcodeService.DataSource) {
        this.MaterialConvertQuantityBarcodeService.DataSource.filter = this.MaterialConvertQuantityBarcodeService.BaseParameter.SearchString.toLowerCase();
      }
    } else {
      this.MaterialConvertQuantityService.IsShowLoading = true;
      this.MaterialConvertQuantityBarcodeService.BaseParameter.Code = this.MaterialConvertQuantityService.BaseParameter.BaseModel.Code;
      this.MaterialConvertQuantityBarcodeService.GetByCodeToListAsync().subscribe(
        (res) => {
          this.MaterialConvertQuantityBarcodeService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
          this.MaterialConvertQuantityBarcodeService.DataSource = new MatTableDataSource(this.MaterialConvertQuantityBarcodeService.List);
          this.MaterialConvertQuantityBarcodeService.DataSource.sort = this.MaterialConvertQuantityBarcodeSort;
          this.MaterialConvertQuantityBarcodeService.DataSource.paginator = this.MaterialConvertQuantityBarcodePaginator;
        },
        (err) => {},
        () => {
          this.MaterialConvertQuantityService.IsShowLoading = false;
        },
      );
    }
  }
}
