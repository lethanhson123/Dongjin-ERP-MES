import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { TraceabilityHistory } from 'src/app/shared/ERP/TraceabilityHistory.model';
import { TraceabilityHistoryService } from 'src/app/shared/ERP/TraceabilityHistory.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

@Component({
  selector: 'app-traceability-history',
  templateUrl: './traceability-history.component.html',
  styleUrls: ['./traceability-history.component.css']
})
export class TraceabilityHistoryComponent implements OnInit {

  @ViewChild('TraceabilityHistorySort') TraceabilityHistorySort: MatSort;
  @ViewChild('TraceabilityHistoryPaginator') TraceabilityHistoryPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public TraceabilityHistoryService: TraceabilityHistoryService,
    public CompanyService: CompanyService,

  ) { }

  ngOnInit(): void {
    this.CompanySearch();    
  }
  ngAfterViewInit() {    
  }
  DateBegin(value) {
    this.TraceabilityHistoryService.BaseParameter.DateBegin = new Date(value);
  }
  DateEnd(value) {
    this.TraceabilityHistoryService.BaseParameter.DateEnd = new Date(value);
  }  
  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.TraceabilityHistoryService);
  }
  TraceabilityHistorySearch() {
    this.TraceabilityHistoryService.IsShowLoading = true;    
    this.TraceabilityHistoryService.GetByCompanyID_Begin_End_SearchStringToListAsync().subscribe(
      res => {
        this.TraceabilityHistoryService.List = (res as BaseResult).List.sort((a, b) => (a.Date < b.Date ? 1 : -1));
        this.TraceabilityHistoryService.DataSource = new MatTableDataSource(this.TraceabilityHistoryService.List);
        this.TraceabilityHistoryService.DataSource.sort = this.TraceabilityHistorySort;
        this.TraceabilityHistoryService.DataSource.paginator = this.TraceabilityHistoryPaginator;
      },
      err => {
      },
      () => {
        this.TraceabilityHistoryService.IsShowLoading = false;
      }
    );
  } 
}