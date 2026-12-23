import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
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

import { ProductionOrderOutputSchedule } from 'src/app/shared/ERP/ProductionOrderOutputSchedule.model';
import { ProductionOrderOutputScheduleService } from 'src/app/shared/ERP/ProductionOrderOutputSchedule.service';

import { WarehouseOutput } from 'src/app/shared/ERP/WarehouseOutput.model';
import { WarehouseOutputService } from 'src/app/shared/ERP/WarehouseOutput.service';

import { WarehouseOutputDetailBarcode } from 'src/app/shared/ERP/WarehouseOutputDetailBarcode.model';
import { WarehouseOutputDetailBarcodeService } from 'src/app/shared/ERP/WarehouseOutputDetailBarcode.service';

import { TraceabilityHistory } from 'src/app/shared/ERP/TraceabilityHistory.model';
import { TraceabilityHistoryService } from 'src/app/shared/ERP/TraceabilityHistory.service';

@Component({
  selector: 'app-wiphistory',
  templateUrl: './wiphistory.component.html',
  styleUrls: ['./wiphistory.component.css'],
})
export class WIPHistoryComponent implements OnInit {
  @ViewChild('ProductionOrderOutputScheduleSort') ProductionOrderOutputScheduleSort: MatSort;
  @ViewChild('ProductionOrderOutputSchedulePaginator') ProductionOrderOutputSchedulePaginator: MatPaginator;

  @ViewChild('WarehouseOutputSort01') WarehouseOutputSort01: MatSort;
  @ViewChild('WarehouseOutputPaginator01') WarehouseOutputPaginator01: MatPaginator;

  @ViewChild('WarehouseOutputSort02') WarehouseOutputSort02: MatSort;
  @ViewChild('WarehouseOutputPaginator02') WarehouseOutputPaginator02: MatPaginator;

  @ViewChild('WarehouseOutputDetailBarcodeSort01') WarehouseOutputDetailBarcodeSort01: MatSort;
  @ViewChild('WarehouseOutputDetailBarcodePaginator01') WarehouseOutputDetailBarcodePaginator01: MatPaginator;

  @ViewChild('WarehouseOutputDetailBarcodeSort02') WarehouseOutputDetailBarcodeSort02: MatSort;
  @ViewChild('WarehouseOutputDetailBarcodePaginator02') WarehouseOutputDetailBarcodePaginator02: MatPaginator;

  @ViewChild('SearchString') SearchString!: ElementRef;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CompanyService: CompanyService,
    public ProductionOrderOutputScheduleService: ProductionOrderOutputScheduleService,
    public WarehouseOutputService: WarehouseOutputService,
    public WarehouseOutputDetailBarcodeService: WarehouseOutputDetailBarcodeService,
    public TraceabilityHistoryService: TraceabilityHistoryService,
  ) {}

  ngOnInit(): void {
    this.CompanySearch();
  }
  ngAfterViewInit() {
    this.SearchString.nativeElement.focus();
    this.ProductionOrderOutputScheduleSearch();
  }
  Date(value) {
    this.ProductionOrderOutputScheduleService.BaseParameter.Date = new Date(value);
  }
  CompanySearch() {
    this.CompanyService.BaseParameter.Active = true;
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
        this.ProductionOrderOutputScheduleService.List = (res as BaseResult).List.sort((a, b) => (a.Code > b.Code ? 1 : -1));
        this.ProductionOrderOutputScheduleService.ListFilter = (res as BaseResult).ListFilter.sort((a, b) => (a.MaterialCode > b.MaterialCode ? 1 : -1));

        this.ProductionOrderOutputScheduleService.ListFilter01 = this.ProductionOrderOutputScheduleService.List;
        this.ProductionOrderOutputScheduleService.ListFilter02 = this.ProductionOrderOutputScheduleService.ListFilter;
        if (this.ProductionOrderOutputScheduleService.ListFilter02 && this.ProductionOrderOutputScheduleService.ListFilter02.length > 0) {
          this.ProductionOrderOutputScheduleService.BaseParameter.Code = this.ProductionOrderOutputScheduleService.ListFilter02[0].MaterialCode;
          this.WarehouseOutputSearch(2);
        }
      },
      (err) => {},
      () => {
        this.ProductionOrderOutputScheduleService.IsShowLoading = false;
      },
    );
  }
  ProductionOrderOutputScheduleFilter(SearchString: string) {
    if (this.ProductionOrderOutputScheduleService.BaseParameter.SearchString.length > 0) {
      this.ProductionOrderOutputScheduleService.ListFilter01 = this.ProductionOrderOutputScheduleService.List.filter(
        (o) => o.Code && o.Code.toLowerCase().includes(this.ProductionOrderOutputScheduleService.BaseParameter.SearchString.toLowerCase()),
      );
    }
  }
  ProductionOrderOutputScheduleFilter001(SearchString: string) {
    if (this.ProductionOrderOutputScheduleService.BaseParameter.SearchStringFilter.length > 0) {
      this.ProductionOrderOutputScheduleService.ListFilter02 = this.ProductionOrderOutputScheduleService.ListFilter.filter(
        (o) => o.MaterialCode && o.MaterialCode.toLowerCase().includes(this.ProductionOrderOutputScheduleService.BaseParameter.SearchStringFilter.toLowerCase()),
      );
    }
  }
  WarehouseOutputSearch(Action: number) {
    this.ProductionOrderOutputScheduleService.IsShowLoading = true;
    this.WarehouseOutputService.BaseParameter.CompanyID = this.ProductionOrderOutputScheduleService.BaseParameter.CompanyID;
    this.WarehouseOutputService.BaseParameter.Date = this.ProductionOrderOutputScheduleService.BaseParameter.Date;
    this.WarehouseOutputService.BaseParameter.Code = this.ProductionOrderOutputScheduleService.BaseParameter.Code;
    this.WarehouseOutputService.BaseParameter.ID = this.ProductionOrderOutputScheduleService.BaseParameter.ID;
    this.WarehouseOutputService.BaseParameter.Action = Action;
    this.WarehouseOutputService.GetWorkOrderByCompanyID_ID_Code_DateToListAsync().subscribe(
      (res) => {
        this.WarehouseOutputService.List = (res as BaseResult).List.sort((a, b) => (a.Code > b.Code ? 1 : -1));

        this.WarehouseOutputService.ListFilter01 = [];
        this.WarehouseOutputService.ListFilter02 = [];

        if (this.WarehouseOutputService.List && this.WarehouseOutputService.List.length > 0) {
          this.WarehouseOutputService.ListFilter01 = this.WarehouseOutputService.List.filter((o) => o.Code && o.Code.trim().endsWith('-FA'));
          this.WarehouseOutputService.ListFilter02 = this.WarehouseOutputService.List.filter((o) => o.Code && o.Code.trim().endsWith('-CUT'));
        }

        this.WarehouseOutputService.DataSource01 = new MatTableDataSource(this.WarehouseOutputService.ListFilter01);
        this.WarehouseOutputService.DataSource01.sort = this.WarehouseOutputSort01;
        this.WarehouseOutputService.DataSource01.paginator = this.WarehouseOutputPaginator01;

        this.WarehouseOutputService.DataSource02 = new MatTableDataSource(this.WarehouseOutputService.ListFilter02);
        this.WarehouseOutputService.DataSource02.sort = this.WarehouseOutputSort02;
        this.WarehouseOutputService.DataSource02.paginator = this.WarehouseOutputPaginator02;

        this.WarehouseOutputDetailBarcodeService.List = [];
        this.WarehouseOutputDetailBarcodeService.DataSource01 = new MatTableDataSource(this.WarehouseOutputDetailBarcodeService.List);
        this.WarehouseOutputDetailBarcodeService.DataSource01.sort = this.WarehouseOutputDetailBarcodeSort01;
        this.WarehouseOutputDetailBarcodeService.DataSource01.paginator = this.WarehouseOutputDetailBarcodePaginator01;

        this.WarehouseOutputDetailBarcodeService.DataSource02 = new MatTableDataSource(this.WarehouseOutputDetailBarcodeService.List);
        this.WarehouseOutputDetailBarcodeService.DataSource02.sort = this.WarehouseOutputDetailBarcodeSort02;
        this.WarehouseOutputDetailBarcodeService.DataSource02.paginator = this.WarehouseOutputDetailBarcodePaginator02;

        if (this.WarehouseOutputService.ListFilter01 && this.WarehouseOutputService.ListFilter01.length > 0) {
          this.WarehouseOutputDetailBarcodeService.BaseParameter.ParentID = this.WarehouseOutputService.ListFilter01[0].ID;
          this.WarehouseOutputDetailBarcodeSearch();
        }
      },
      (err) => {},
      () => {
        this.ProductionOrderOutputScheduleService.IsShowLoading = false;
      },
    );
  }
  WarehouseOutputChange(element: WarehouseOutputDetailBarcode) {
    this.SearchString.nativeElement.focus();
    this.WarehouseOutputDetailBarcodeService.BaseParameter.ParentID = element.ID;
    this.WarehouseOutputDetailBarcodeSearch();
  }
  WarehouseOutputDetailBarcodeSearch() {
    this.ProductionOrderOutputScheduleService.IsShowLoading = true;
    this.WarehouseOutputDetailBarcodeService.GetByParentIDToListAsync().subscribe(
      (res) => {
        this.WarehouseOutputDetailBarcodeService.List = (res as BaseResult).List.sort((a, b) => (a.UpdateDate > b.UpdateDate ? 1 : -1));
        this.WarehouseOutputDetailBarcodeService.List.forEach((item) => (item.IsScan = false));
        this.WarehouseOutputDetailBarcodeService.DataSource01 = new MatTableDataSource(this.WarehouseOutputDetailBarcodeService.List);
        this.WarehouseOutputDetailBarcodeService.DataSource01.sort = this.WarehouseOutputDetailBarcodeSort01;
        this.WarehouseOutputDetailBarcodeService.DataSource01.paginator = this.WarehouseOutputDetailBarcodePaginator01;

        this.WarehouseOutputDetailBarcodeService.DataSource02 = new MatTableDataSource(this.WarehouseOutputDetailBarcodeService.List);
        this.WarehouseOutputDetailBarcodeService.DataSource02.sort = this.WarehouseOutputDetailBarcodeSort02;
        this.WarehouseOutputDetailBarcodeService.DataSource02.paginator = this.WarehouseOutputDetailBarcodePaginator02;
      },
      (err) => {},
      () => {
        this.ProductionOrderOutputScheduleService.IsShowLoading = false;
      },
    );
  }
  WarehouseOutputDetailBarcodeSearch001() {
    let Active = false;
    if (this.WarehouseOutputDetailBarcodeService.BaseParameter.SearchString && this.WarehouseOutputDetailBarcodeService.BaseParameter.SearchString.length > 0) {
      for (let i = 0; i <= this.WarehouseOutputDetailBarcodeService.List.length; i++) {
        if (this.WarehouseOutputDetailBarcodeService.List[i].Barcode && this.WarehouseOutputDetailBarcodeService.List[i].Barcode.length > 0) {
          if (this.WarehouseOutputDetailBarcodeService.List[i].Barcode.toLowerCase() == this.WarehouseOutputDetailBarcodeService.BaseParameter.SearchString.toLowerCase()) {
            Active = true;
            this.WarehouseOutputDetailBarcodeService.List[i].IsScan = Active;
            this.WarehouseOutputDetailBarcodeService.List[i].UpdateDate = new Date();
            this.WarehouseOutputDetailBarcodeService.BaseParameter.BaseModel = this.WarehouseOutputDetailBarcodeService.List[i];
          }
        }
      }
    }
    if (Active == false) {
      let audio = new Audio('/Media/SuccessNot.wav');
      audio.play();
    }
    if (Active == true) {
      let audio = new Audio('/Media/Success.wav');
      audio.play();

      this.WarehouseOutputDetailBarcodeService.DataSource01 = new MatTableDataSource(this.WarehouseOutputDetailBarcodeService.List);
      this.WarehouseOutputDetailBarcodeService.DataSource01.sort = this.WarehouseOutputDetailBarcodeSort01;
      this.WarehouseOutputDetailBarcodeService.DataSource01.paginator = this.WarehouseOutputDetailBarcodePaginator01;

      this.WarehouseOutputDetailBarcodeService.DataSource02 = new MatTableDataSource(this.WarehouseOutputDetailBarcodeService.List);
      this.WarehouseOutputDetailBarcodeService.DataSource02.sort = this.WarehouseOutputDetailBarcodeSort02;
      this.WarehouseOutputDetailBarcodeService.DataSource02.paginator = this.WarehouseOutputDetailBarcodePaginator02;

      this.WarehouseOutputDetailBarcodeService.UpdateAsync().subscribe(
        (res) => {},
        (err) => {},
        () => {
          this.ProductionOrderOutputScheduleService.IsShowLoading = false;
        },
      );
      this.TraceabilityHistorySave();
    }
    this.WarehouseOutputDetailBarcodeService.BaseParameter.SearchString = environment.InitializationString;
    this.SearchString.nativeElement.focus();
  }
  TraceabilityHistorySave() {
    this.TraceabilityHistoryService.BaseParameter.CompanyID = this.ProductionOrderOutputScheduleService.BaseParameter.CompanyID;
    this.TraceabilityHistoryService.BaseParameter.Barcode = this.WarehouseOutputDetailBarcodeService.BaseParameter.BaseModel.Barcode;
    this.TraceabilityHistoryService.BaseParameter.Code = 'Material';
    this.TraceabilityHistoryService.BaseParameter.ParentID = this.WarehouseOutputDetailBarcodeService.BaseParameter.BaseModel.ParentID;
    this.TraceabilityHistoryService.BaseParameter.ID = this.WarehouseOutputDetailBarcodeService.BaseParameter.BaseModel.ID;
    this.TraceabilityHistoryService.SaveWorkOrderFromERPAsync().subscribe(
      (res) => {},
      (err) => {},
      () => {
        this.ProductionOrderOutputScheduleService.IsShowLoading = false;
      },
    );
  }
}
