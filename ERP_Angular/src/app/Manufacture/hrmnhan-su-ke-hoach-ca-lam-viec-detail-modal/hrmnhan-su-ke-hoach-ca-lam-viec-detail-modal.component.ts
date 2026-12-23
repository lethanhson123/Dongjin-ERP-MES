import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { HRMNhanSuKeHoachCaLamViec } from 'src/app/shared/ERP/HRMNhanSuKeHoachCaLamViec.model';
import { HRMNhanSuKeHoachCaLamViecService } from 'src/app/shared/ERP/HRMNhanSuKeHoachCaLamViec.service';

import { HRMNhanSuKeHoachCaLamViecDetail } from 'src/app/shared/ERP/HRMNhanSuKeHoachCaLamViecDetail.model';
import { HRMNhanSuKeHoachCaLamViecDetailService } from 'src/app/shared/ERP/HRMNhanSuKeHoachCaLamViecDetail.service';

import { CategoryHRMCaLamViec } from 'src/app/shared/ERP/CategoryHRMCaLamViec.model';
import { CategoryHRMCaLamViecService } from 'src/app/shared/ERP/CategoryHRMCaLamViec.service';

@Component({
  selector: 'app-hrmnhan-su-ke-hoach-ca-lam-viec-detail-modal',
  templateUrl: './hrmnhan-su-ke-hoach-ca-lam-viec-detail-modal.component.html',
  styleUrls: ['./hrmnhan-su-ke-hoach-ca-lam-viec-detail-modal.component.css']
})
export class HRMNhanSuKeHoachCaLamViecDetailModalComponent implements OnInit {

  @ViewChild('HRMNhanSuKeHoachCaLamViecDetailSort') HRMNhanSuKeHoachCaLamViecDetailSort: MatSort;
  @ViewChild('HRMNhanSuKeHoachCaLamViecDetailPaginator') HRMNhanSuKeHoachCaLamViecDetailPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public DialogRef: MatDialogRef<HRMNhanSuKeHoachCaLamViecDetailModalComponent>,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public HRMNhanSuKeHoachCaLamViecService: HRMNhanSuKeHoachCaLamViecService,
    public HRMNhanSuKeHoachCaLamViecDetailService: HRMNhanSuKeHoachCaLamViecDetailService,
    public CategoryHRMCaLamViecService: CategoryHRMCaLamViecService,

  ) {
    this.CategoryHRMCaLamViecSearch();
  }
  ngOnInit(): void {

  }
  ngAfterViewInit() {
    this.HRMNhanSuKeHoachCaLamViecDetailSearch();
  }

  Close() {
    this.HRMNhanSuKeHoachCaLamViecDetailSave();
    this.DialogRef.close();
  }
  CategoryHRMCaLamViecSearch() {
    this.CategoryHRMCaLamViecService.BaseParameter.Active = true;
    this.CategoryHRMCaLamViecService.ComponentGetByActiveToListAsync(this.HRMNhanSuKeHoachCaLamViecDetailService);
  }
  HRMNhanSuKeHoachCaLamViecDetailSearch() {
    if (this.HRMNhanSuKeHoachCaLamViecDetailService.BaseParameter.SearchString.length > 0) {
      this.HRMNhanSuKeHoachCaLamViecDetailService.BaseParameter.SearchString = this.HRMNhanSuKeHoachCaLamViecDetailService.BaseParameter.SearchString.trim();
      if (this.HRMNhanSuKeHoachCaLamViecDetailService.DataSource) {
        this.HRMNhanSuKeHoachCaLamViecDetailService.DataSource.filter = this.HRMNhanSuKeHoachCaLamViecDetailService.BaseParameter.SearchString.toLowerCase();
      }
    }
    else {
      this.HRMNhanSuKeHoachCaLamViecDetailService.IsShowLoading = true;
      this.HRMNhanSuKeHoachCaLamViecDetailService.BaseParameter.CompanyID = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.CompanyID;
      this.HRMNhanSuKeHoachCaLamViecDetailService.BaseParameter.ParentID = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.ID;
      this.HRMNhanSuKeHoachCaLamViecDetailService.BaseParameter.CategoryChuyenLapRapID = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.CategoryChuyenLapRapID;
      this.HRMNhanSuKeHoachCaLamViecDetailService.BaseParameter.CategoryProcessID = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.CategoryProcessID;
      this.HRMNhanSuKeHoachCaLamViecDetailService.GetByParentIDAndEmptyToListAsync().subscribe(
        res => {
          this.HRMNhanSuKeHoachCaLamViecDetailService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder < b.SortOrder ? 1 : -1));
          this.HRMNhanSuKeHoachCaLamViecDetailService.DataSource = new MatTableDataSource(this.HRMNhanSuKeHoachCaLamViecDetailService.List);
          this.HRMNhanSuKeHoachCaLamViecDetailService.DataSource.sort = this.HRMNhanSuKeHoachCaLamViecDetailSort;
          this.HRMNhanSuKeHoachCaLamViecDetailService.DataSource.paginator = this.HRMNhanSuKeHoachCaLamViecDetailPaginator;
        },
        err => {
        },
        () => {
          this.HRMNhanSuKeHoachCaLamViecDetailService.IsShowLoading = false;
        }
      );
    }
  }
  HRMNhanSuKeHoachCaLamViecDetailSave() {
    console.log(this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel);
    this.HRMNhanSuKeHoachCaLamViecDetailService.IsShowLoading = true;
    for (let i = 0; i < this.HRMNhanSuKeHoachCaLamViecDetailService.List.length; i++) {
      this.HRMNhanSuKeHoachCaLamViecDetailService.List[i].ParentID = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.ID;
      this.HRMNhanSuKeHoachCaLamViecDetailService.List[i].CategoryDepartmentID = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.CategoryChuyenLapRapID;
      this.HRMNhanSuKeHoachCaLamViecDetailService.List[i].CategoryDepartmentName = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.CategoryChuyenLapRapName;
      this.HRMNhanSuKeHoachCaLamViecDetailService.List[i].CategoryProcessID = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.CategoryProcessID;
      this.HRMNhanSuKeHoachCaLamViecDetailService.List[i].CategoryProcessName = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.CategoryProcessName;
    }
    this.HRMNhanSuKeHoachCaLamViecDetailService.BaseParameter.CompanyID = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.CompanyID;
    this.HRMNhanSuKeHoachCaLamViecDetailService.BaseParameter.ParentID = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.ID;
    this.HRMNhanSuKeHoachCaLamViecDetailService.BaseParameter.CategoryDepartmentID = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.CategoryChuyenLapRapID;
    this.HRMNhanSuKeHoachCaLamViecDetailService.BaseParameter.CategoryProcessID = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.CategoryProcessID;
    this.HRMNhanSuKeHoachCaLamViecDetailService.BaseParameter.List = this.HRMNhanSuKeHoachCaLamViecDetailService.List;
    this.HRMNhanSuKeHoachCaLamViecDetailService.SaveListAsync().subscribe(
      res => {
        this.HRMNhanSuKeHoachCaLamViecDetailSearch();
      },
      err => {
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecDetailService.IsShowLoading = false;
      }
    );
  }
}
