import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { Membership } from 'src/app/shared/ERP/Membership.model';
import { MembershipService } from 'src/app/shared/ERP/Membership.service';

@Component({
  selector: 'app-performance-list-tag',
  templateUrl: './performance-list-tag.component.html',
  styleUrls: ['./performance-list-tag.component.css']
})
export class PerformanceListTagComponent implements OnInit {

  @ViewChild('MembershipSort') MembershipSort: MatSort;
  @ViewChild('MembershipPaginator') MembershipPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public DialogRef: MatDialogRef<PerformanceListTagComponent>,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public MembershipService: MembershipService,

  ) {
    this.MembershipService.DataSourceFilter = new MatTableDataSource(this.MembershipService.ListFilter01);
    this.MembershipService.DataSourceFilter.sort = this.MembershipSort;
    this.MembershipService.DataSourceFilter.paginator = this.MembershipPaginator;
  }
  ngOnInit(): void {
  }
  ngAfterViewInit() {

  }
  Close() {
    this.DialogRef.close();
  }
}
