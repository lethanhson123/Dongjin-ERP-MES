import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { Traceability } from 'src/app/shared/ERP/Traceability.model';
import { TraceabilityService } from 'src/app/shared/ERP/Traceability.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

@Component({
  selector: 'app-traceability',
  templateUrl: './traceability.component.html',
  styleUrls: ['./traceability.component.css']
})
export class TraceabilityComponent implements OnInit {

  @ViewChild('TraceabilitySort') TraceabilitySort: MatSort;
  @ViewChild('TraceabilityPaginator') TraceabilityPaginator: MatPaginator;

  TraceabilityURL: string = environment.TraceabilityURL + "Barcode/";

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public TraceabilityService: TraceabilityService,
    public CompanyService: CompanyService,

  ) { }

  ngOnInit(): void {
    this.CompanySearch();
  }
  ngAfterViewInit() {
  }
  DateBegin(value) {
    this.TraceabilityService.BaseParameter.DateBegin = new Date(value);
  }
  DateEnd(value) {
    this.TraceabilityService.BaseParameter.DateEnd = new Date(value);
  }
  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.TraceabilityService);
  }
  TraceabilitySearch() {
    this.TraceabilityService.IsShowLoading = true;
    this.TraceabilityService.GetByCompanyID_Begin_End_SearchStringToListAsync().subscribe(
      res => {
        this.TraceabilityService.List = (res as BaseResult).List.sort((a, b) => (a.Date < b.Date ? 1 : -1));
        this.TraceabilityService.DataSource = new MatTableDataSource(this.TraceabilityService.List);
        this.TraceabilityService.DataSource.sort = this.TraceabilitySort;
        this.TraceabilityService.DataSource.paginator = this.TraceabilityPaginator;
      },
      err => {
      },
      () => {
        this.TraceabilityService.IsShowLoading = false;
      }
    );
  }
}