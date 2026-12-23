import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
import { Router, NavigationEnd, ActivatedRoute } from '@angular/router';
import { MatDialog, MatDialogConfig, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { Title } from '@angular/platform-browser';

import * as XLSX from 'xlsx';
import * as FileSaver from 'file-saver';

import { BOMDetail } from 'src/app/shared/ERP/BOMDetail.model';
import { BOMDetailService } from 'src/app/shared/ERP/BOMDetail.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

@Component({
  selector: 'app-bomdetail-compare',
  templateUrl: './bomdetail-compare.component.html',
  styleUrls: ['./bomdetail-compare.component.css']
})
export class BOMDetailCompareComponent implements OnInit {

  @ViewChild('BOMDetailSortFilter') BOMDetailSortFilter: MatSort;
  @ViewChild('BOMDetailPaginatorFilter') BOMDetailPaginatorFilter: MatPaginator;

  @ViewChild('BOMDetailSort01') BOMDetailSort01: MatSort;
  @ViewChild('BOMDetailPaginator01') BOMDetailPaginator01: MatPaginator;

  constructor(
    public ActiveRouter: ActivatedRoute,
    public Router: Router,
    public Dialog: MatDialog,
    public TitleService: Title,

    public NotificationService: NotificationService,
    public DownloadService: DownloadService,
    public BOMDetailService: BOMDetailService,
    public CompanyService: CompanyService,
  ) {
    this.BOMDetailService.BaseParameter.SearchString = environment.InitializationString;
    this.CompanySearch();

  }

  ngOnInit(): void {
  }


  ngAfterViewInit() {

  }
  CompanySearch() {
    this.CompanyService.BaseParameter.Active = true;
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      res => {
        this.CompanyService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        if (this.CompanyService.ListFilter && this.CompanyService.ListFilter.length > 0) {
          this.BOMDetailService.BaseParameter.CompanyID = this.CompanyService.ListFilter[0].ID;
          this.BOMDetailSearch01();
          this.BOMDetailSearchFilter();
        }
      },
      err => {
      },
      () => {
      }
    );
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.BOMDetailService);
  }

  BOMDetailSearch01() {
    this.BOMDetailService.IsShowLoading = true;
    this.BOMDetailService.GetCompareByCompanyIDToListAsync().subscribe(
      res => {
        this.BOMDetailService.ListFilter01 = (res as BaseResult).List;
        this.BOMDetailService.DataSource01 = new MatTableDataSource(this.BOMDetailService.ListFilter01);
        this.BOMDetailService.DataSource01.sort = this.BOMDetailSort01;
        this.BOMDetailService.DataSource01.paginator = this.BOMDetailPaginator01;
      },
      err => {
      },
      () => {
        this.BOMDetailService.IsShowLoading = false;
      }
    );
  }
  BOMDetailSearchFilter() {
    this.BOMDetailService.IsShowLoading = true;
    this.BOMDetailService.GetCompareByCompanyIDAndSearchStringToListAsync().subscribe(
      res => {
        this.BOMDetailService.ListFilter = (res as BaseResult).List;
        this.BOMDetailService.DataSourceFilter = new MatTableDataSource(this.BOMDetailService.ListFilter);
        this.BOMDetailService.DataSourceFilter.sort = this.BOMDetailSortFilter;
        this.BOMDetailService.DataSourceFilter.paginator = this.BOMDetailPaginatorFilter;
      },
      err => {
      },
      () => {
        this.BOMDetailService.IsShowLoading = false;
      }
    );
  }

  @ViewChild("TABLE") table: ElementRef;
  BOMDetailDownload() {
    const ws: XLSX.WorkSheet = XLSX.utils.table_to_sheet(this.table.nativeElement);
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, "Sheet1");
    let filename = "RawMaterialSearch.xlsx";
    XLSX.writeFile(wb, filename);
  }

}
