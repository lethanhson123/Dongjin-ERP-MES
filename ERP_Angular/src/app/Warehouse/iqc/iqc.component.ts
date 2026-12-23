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

import { WarehouseInputDetailBarcode } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.model';
import { WarehouseInputDetailBarcodeService } from 'src/app/shared/ERP/WarehouseInputDetailBarcode.service';

import { IQC_NG } from 'src/app/shared/MES/IQC_NG.model';
import { IQC_NGService } from 'src/app/shared/MES/IQC_NG.service';

@Component({
  selector: 'app-iqc',
  templateUrl: './iqc.component.html',
  styleUrls: ['./iqc.component.css'],
})
export class IQCComponent implements OnInit {
  @ViewChild('IQC_NGSort') IQC_NGSort: MatSort;
  @ViewChild('IQC_NGPaginator') IQC_NGPaginator: MatPaginator;

  @ViewChild('IQC_NGSort01') IQC_NGSort01: MatSort;
  @ViewChild('IQC_NGPaginator01') IQC_NGPaginator01: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public IQC_NGService: IQC_NGService,
    public CompanyService: CompanyService,
    public WarehouseInputDetailBarcodeService: WarehouseInputDetailBarcodeService,
  ) {}

  ngOnInit(): void {
    this.CompanySearch();
  }
  ngAfterViewInit() {
    this.IQC_NGSearch();
  }
  DateBegin(value) {
    this.IQC_NGService.BaseParameter.DateBegin = new Date(value);
  }
  DateEnd(value) {
    this.IQC_NGService.BaseParameter.DateEnd = new Date(value);
  }
  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.IQC_NGService);
  }
  IQC_NGSearch() {
    this.IQC_NGService.IsShowLoading = true;
    this.IQC_NGService.GetByCompanyID_Begin_End_SearchStringToListAsync().subscribe(
      (res) => {
        this.IQC_NGService.List = (res as BaseResult).List.sort((a, b) => (a.CreateDate < b.CreateDate ? 1 : -1));
        this.IQC_NGService.DataSource = new MatTableDataSource(this.IQC_NGService.List);
        this.IQC_NGService.DataSource.sort = this.IQC_NGSort;
        this.IQC_NGService.DataSource.paginator = this.IQC_NGPaginator;

        this.IQC_NGService.ListFilter = (res as BaseResult).List01;
        this.IQC_NGService.DataSource01 = new MatTableDataSource(this.IQC_NGService.ListFilter);
        this.IQC_NGService.DataSource01.sort = this.IQC_NGSort01;
        this.IQC_NGService.DataSource01.paginator = this.IQC_NGPaginator01;
      },
      (err) => {},
      () => {
        this.IQC_NGService.IsShowLoading = false;
      },
    );
  }
  WarehouseInputDetailBarcodePrint() {
    this.IQC_NGService.IsShowLoading = true;
    this.WarehouseInputDetailBarcodeService.BaseParameter.CompanyID = this.IQC_NGService.BaseParameter.CompanyID;
    this.WarehouseInputDetailBarcodeService.BaseParameter.ListID = this.IQC_NGService.List.map((item) => item.WarehouseInputDetailBarcodeID);
    this.WarehouseInputDetailBarcodeService.PrintIQCByListIDAsync().subscribe(
      (res) => {
        this.WarehouseInputDetailBarcodeService.BaseResult = res as BaseResult;
        this.NotificationService.OpenWindowByURL(this.WarehouseInputDetailBarcodeService.BaseResult.Message);
      },
      (err) => {},
      () => {
        this.IQC_NGService.IsShowLoading = false;
      },
    );
  }
}
