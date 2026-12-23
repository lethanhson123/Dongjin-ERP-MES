import { Component, OnDestroy, OnInit, TemplateRef, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig, MatDialogRef } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { BOMConvertToMaterial } from 'src/app/shared/ERP/BOMConvertToMaterial.model';
import { BOMConvertToMaterialService } from 'src/app/shared/ERP/BOMConvertToMaterial.service';

@Component({
  selector: 'app-bomconvert-to-material-history',
  templateUrl: './bomconvert-to-material-history.component.html',
  styleUrls: ['./bomconvert-to-material-history.component.css'],
})
export class BOMConvertToMaterialHistoryComponent implements OnInit {
  @ViewChild('BOMConvertToMaterialSort') BOMConvertToMaterialSort: MatSort;
  @ViewChild('BOMConvertToMaterialPaginator') BOMConvertToMaterialPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public BOMConvertToMaterialService: BOMConvertToMaterialService,
  ) {}

  ngOnInit(): void {}
  ngOnDestroy(): void {}
  ngAfterViewInit() {
    this.BOMConvertToMaterialSearch();
  }
  DateBegin(value) {
    this.BOMConvertToMaterialService.BaseParameter.DateBegin = new Date(value);
  }
  DateEnd(value) {
    this.BOMConvertToMaterialService.BaseParameter.DateEnd = new Date(value);
  }
  BOMConvertToMaterialSearch() {
    if (this.BOMConvertToMaterialService.BaseParameter.SearchString.length > 0) {
      this.BOMConvertToMaterialService.BaseParameter.SearchString = this.BOMConvertToMaterialService.BaseParameter.SearchString.trim();
      if (this.BOMConvertToMaterialService.DataSource) {
        this.BOMConvertToMaterialService.DataSource.filter = this.BOMConvertToMaterialService.BaseParameter.SearchString.toLowerCase();
      }
    } else {
      this.BOMConvertToMaterialService.IsShowLoading = true;
      this.BOMConvertToMaterialService.GetByBegin_EndToListAsync().subscribe(
        (res) => {
          this.BOMConvertToMaterialService.List = (res as BaseResult).List.sort((a, b) => (a.Date < b.Date ? 1 : -1));
          this.BOMConvertToMaterialService.DataSource = new MatTableDataSource(this.BOMConvertToMaterialService.List);
          this.BOMConvertToMaterialService.DataSource.sort = this.BOMConvertToMaterialSort;
          this.BOMConvertToMaterialService.DataSource.paginator = this.BOMConvertToMaterialPaginator;
        },
        (err) => {},
        () => {
          this.BOMConvertToMaterialService.IsShowLoading = false;
        },
      );
    }
  }
}
