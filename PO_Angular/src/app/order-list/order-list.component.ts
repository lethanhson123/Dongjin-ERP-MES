import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { TORDERLIST } from 'src/app/shared/MES/TORDERLIST.model';
import { TORDERLISTService } from 'src/app/shared/MES/TORDERLIST.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

@Component({
  selector: 'app-order-list',
  templateUrl: './order-list.component.html',
  styleUrls: ['./order-list.component.css'],
})
export class OrderListComponent implements OnInit {
  @ViewChild('TORDERLISTSort') TORDERLISTSort: MatSort;
  @ViewChild('TORDERLISTPaginator') TORDERLISTPaginator: MatPaginator;

  TraceabilityURL: string = environment.TraceabilityURL;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public TORDERLISTService: TORDERLISTService,
    public CompanyService: CompanyService,
  ) {
    this.TORDERLISTService.BaseParameter.Action = 0;
    this.CompanySearch();
  }

  ngOnInit(): void {}
  ngAfterViewInit() {}
  DateBegin(value) {
    this.TORDERLISTService.BaseParameter.DateBegin = new Date(value);
  }
  DateEnd(value) {
    this.TORDERLISTService.BaseParameter.DateEnd = new Date(value);
  }
  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.TORDERLISTService);
  }
  TORDERLISTSearch() {
    this.TORDERLISTService.BaseParameter.Active = true;
    if (this.TORDERLISTService.BaseParameter.SearchString.length > 0) {
      this.TORDERLISTService.BaseParameter.SearchString = this.TORDERLISTService.BaseParameter.SearchString.trim();
      if (this.TORDERLISTService.BaseParameter.SearchString.includes('$$')) {
      } else {
        if (!isNaN(Number(this.TORDERLISTService.BaseParameter.SearchString))) {
          this.TORDERLISTService.BaseParameter.ID = Number(this.TORDERLISTService.BaseParameter.SearchString);
        } else {
          this.TORDERLISTService.BaseParameter.Active = false;
        }
      }
    }    
    if (this.TORDERLISTService.BaseParameter.Active == true) {
      this.TORDERLISTService.IsShowLoading = true;
      this.TORDERLISTService.GetByCompanyID_Begin_End_SearchStringToListAsync().subscribe(
        (res) => {
          this.TORDERLISTService.List = (res as BaseResult).List.sort((a, b) => (a.UPDATE_DTM < b.UPDATE_DTM ? 1 : -1));
          this.TORDERLISTService.DataSource = new MatTableDataSource(this.TORDERLISTService.List);
          this.TORDERLISTService.DataSource.sort = this.TORDERLISTSort;
          this.TORDERLISTService.DataSource.paginator = this.TORDERLISTPaginator;
        },
        (err) => {},
        () => {
          this.TORDERLISTService.IsShowLoading = false;
        },
      );
    } else {
      if (this.TORDERLISTService.DataSource) {
        this.TORDERLISTService.DataSource.filter = this.TORDERLISTService.BaseParameter.SearchString.toLowerCase();
      }
    }
  }
}
