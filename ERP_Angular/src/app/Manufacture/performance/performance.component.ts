import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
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

import { CategoryHRMKyNang } from 'src/app/shared/ERP/CategoryHRMKyNang.model';
import { CategoryHRMKyNangService } from 'src/app/shared/ERP/CategoryHRMKyNang.service';

import { Membership } from 'src/app/shared/ERP/Membership.model';
import { MembershipService } from 'src/app/shared/ERP/Membership.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

import { CategoryChuyenLapRap } from 'src/app/shared/ERP/CategoryChuyenLapRap.model';
import { CategoryChuyenLapRapService } from 'src/app/shared/ERP/CategoryChuyenLapRap.service';

import { CategoryDepartment } from 'src/app/shared/ERP/CategoryDepartment.model';
import { CategoryDepartmentService } from 'src/app/shared/ERP/CategoryDepartment.service';

import { CategoryProcess } from 'src/app/shared/ERP/CategoryProcess.model';
import { CategoryProcessService } from 'src/app/shared/ERP/CategoryProcess.service';

import { CategoryProcedure } from 'src/app/shared/ERP/CategoryProcedure.model';
import { CategoryProcedureService } from 'src/app/shared/ERP/CategoryProcedure.service';

import { CategorySUB } from 'src/app/shared/ERP/CategorySUB.model';
import { CategorySUBService } from 'src/app/shared/ERP/CategorySUB.service';

import { HRMKyNang } from 'src/app/shared/ERP/HRMKyNang.model';
import { HRMKyNangService } from 'src/app/shared/ERP/HRMKyNang.service';
import { HRMNhanSuKeHoachCaLamViecDetailModalComponent } from '../hrmnhan-su-ke-hoach-ca-lam-viec-detail-modal/hrmnhan-su-ke-hoach-ca-lam-viec-detail-modal.component';
import { CategoryDepartmentModalComponent } from 'src/app/Category/category-department-modal/category-department-modal.component';
import { CategoryProcessModalComponent } from 'src/app/Category/category-process-modal/category-process-modal.component';
import { CategorySUBModalComponent } from 'src/app/Category/category-submodal/category-submodal.component';
import { CategoryChuyenLapRapModalComponent } from 'src/app/Category/category-chuyen-lap-rap-modal/category-chuyen-lap-rap-modal.component';
import { PerformanceListTagComponent } from '../performance-list-tag/performance-list-tag.component';


@Component({
  selector: 'app-performance',
  templateUrl: './performance.component.html',
  styleUrls: ['./performance.component.css']
})
export class PerformanceComponent implements OnInit {

  @ViewChild('HRMKyNangSort') HRMKyNangSort: MatSort;
  @ViewChild('HRMKyNangPaginator') HRMKyNangPaginator: MatPaginator;

  @ViewChild('MembershipSort') MembershipSort: MatSort;
  @ViewChild('MembershipPaginator') MembershipPaginator: MatPaginator;

  @ViewChild('CategoryHRMKyNangSort') CategoryHRMKyNangSort: MatSort;
  @ViewChild('CategoryHRMKyNangPaginator') CategoryHRMKyNangPaginator: MatPaginator;

  @ViewChild('HRMNhanSuKeHoachCaLamViecSort') HRMNhanSuKeHoachCaLamViecSort: MatSort;
  @ViewChild('HRMNhanSuKeHoachCaLamViecPaginator') HRMNhanSuKeHoachCaLamViecPaginator: MatPaginator;

  @ViewChild('HRMNhanSuKeHoachCaLamViecSortFilter') HRMNhanSuKeHoachCaLamViecSortFilter: MatSort;
  @ViewChild('HRMNhanSuKeHoachCaLamViecPaginatorFilter') HRMNhanSuKeHoachCaLamViecPaginatorFilter: MatPaginator;

  @ViewChild('HRMNhanSuKeHoachCaLamViecSort01') HRMNhanSuKeHoachCaLamViecSort01: MatSort;
  @ViewChild('HRMNhanSuKeHoachCaLamViecPaginator01') HRMNhanSuKeHoachCaLamViecPaginator01: MatPaginator;

  @ViewChild('HRMNhanSuKeHoachCaLamViecSort02') HRMNhanSuKeHoachCaLamViecSort02: MatSort;
  @ViewChild('HRMNhanSuKeHoachCaLamViecPaginator02') HRMNhanSuKeHoachCaLamViecPaginator02: MatPaginator;

  @ViewChild('HRMNhanSuKeHoachCaLamViecSort03') HRMNhanSuKeHoachCaLamViecSort03: MatSort;
  @ViewChild('HRMNhanSuKeHoachCaLamViecPaginator03') HRMNhanSuKeHoachCaLamViecPaginator03: MatPaginator;

  @ViewChild('HRMNhanSuKeHoachCaLamViecSort04') HRMNhanSuKeHoachCaLamViecSort04: MatSort;
  @ViewChild('HRMNhanSuKeHoachCaLamViecPaginator04') HRMNhanSuKeHoachCaLamViecPaginator04: MatPaginator;

  @ViewChild('HRMNhanSuKeHoachCaLamViecSort05') HRMNhanSuKeHoachCaLamViecSort05: MatSort;
  @ViewChild('HRMNhanSuKeHoachCaLamViecPaginator05') HRMNhanSuKeHoachCaLamViecPaginator05: MatPaginator;

  PerformanceListTagName: string = "PerformanceListTag";
  PerformanceQuantity01Name: string = "PerformanceQuantity01Name";
  PerformanceQuantity02Name: string = "PerformanceQuantity02Name";
  PerformanceQuantity03Name: string = "PerformanceQuantity03Name";
  PerformanceQuantity04Name: string = "PerformanceQuantity04Name";
  PerformanceQuantity05Name: string = "PerformanceQuantity05Name";
  PerformanceQuantity06Name: string = "PerformanceQuantity06Name";

  URLTemplate001: string;
  URLTemplate002: string;
  URLTemplate003: string;
  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public HRMNhanSuKeHoachCaLamViecDetailService: HRMNhanSuKeHoachCaLamViecDetailService,
    public HRMNhanSuKeHoachCaLamViecService: HRMNhanSuKeHoachCaLamViecService,
    public HRMKyNangService: HRMKyNangService,
    public CategoryHRMKyNangService: CategoryHRMKyNangService,
    public MembershipService: MembershipService,
    public CompanyService: CompanyService,
    public CategoryChuyenLapRapService: CategoryChuyenLapRapService,
    public CategoryDepartmentService: CategoryDepartmentService,
    public CategoryProcessService: CategoryProcessService,
    public CategoryProcedureService: CategoryProcedureService,
    public CategorySUBService: CategorySUBService,

  ) {
    this.URLTemplate001 = this.HRMNhanSuKeHoachCaLamViecService.APIRootURL + "Download/HRMNhanSuKeHoachCaLamViec001.xlsx";
    this.URLTemplate002 = this.HRMNhanSuKeHoachCaLamViecService.APIRootURL + "Download/HRMNhanSuKeHoachCaLamViec002.xlsx";
    this.URLTemplate003 = this.HRMNhanSuKeHoachCaLamViecService.APIRootURL + "Download/HRMNhanSuKeHoachCaLamViec003.xlsx";
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Count = 10;

    let PerformanceQuantity01 = localStorage.getItem(this.PerformanceQuantity01Name);
    if (PerformanceQuantity01 && PerformanceQuantity01.length > 0) {
      this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity01 = Number(PerformanceQuantity01);
    }
    if (this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity01 == null || this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity01 == 0) {
      this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity01 = 1000;
      localStorage.setItem(this.PerformanceQuantity01Name, this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity01.toString());
    }

    let PerformanceQuantity02 = localStorage.getItem(this.PerformanceQuantity02Name);
    if (PerformanceQuantity02 && PerformanceQuantity02.length > 0) {
      this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity02 = Number(PerformanceQuantity02);
    }
    if (this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity02 == null || this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity02 == 0) {
      this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity02 = 8;
      localStorage.setItem(this.PerformanceQuantity02Name, this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity02.toString());
    }

    let PerformanceQuantity03 = localStorage.getItem(this.PerformanceQuantity03Name);
    if (PerformanceQuantity03 && PerformanceQuantity03.length > 0) {
      this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity03 = Number(PerformanceQuantity03);
    }
    if (this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity03 == null || this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity03 == 0) {
      this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity03 = 1000;
      localStorage.setItem(this.PerformanceQuantity03Name, this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity03.toString());
    }

    let PerformanceQuantity04 = localStorage.getItem(this.PerformanceQuantity04Name);
    if (PerformanceQuantity04 && PerformanceQuantity04.length > 0) {
      this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity04 = Number(PerformanceQuantity04);
    }
    if (this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity04 == null || this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity04 == 0) {
      this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity04 = 8;
      localStorage.setItem(this.PerformanceQuantity04Name, this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity04.toString());
    }

    let PerformanceQuantity05 = localStorage.getItem(this.PerformanceQuantity05Name);
    if (PerformanceQuantity05 && PerformanceQuantity05.length > 0) {
      this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity05 = Number(PerformanceQuantity05);
    }
    if (this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity05 == null || this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity05 == 0) {
      this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity05 = 1000;
      localStorage.setItem(this.PerformanceQuantity05Name, this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity05.toString());
    }

    let PerformanceQuantity06 = localStorage.getItem(this.PerformanceQuantity06Name);
    if (PerformanceQuantity06 && PerformanceQuantity06.length > 0) {
      this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity06 = Number(PerformanceQuantity06);
    }
    if (this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity06 == null || this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity06 == 0) {
      this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity06 = 8;
      localStorage.setItem(this.PerformanceQuantity06Name, this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity06.toString());
    }

    // this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity01 = 1000;
    // this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity02 = 8;
    // this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity03 = 1000;
    // this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity04 = 8;
    // this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity05 = 1000;
    // this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity06 = 8;

    this.MembershipInitializationListTag();
    this.DashboardClick();
    this.CategoryProcedureSearch();
  }

  ngOnInit(): void {

  }
  ngAfterViewInit() {

  }
  HRMNhanSuKeHoachCaLamViecDownload(Action: number) {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Action = Action;
    this.HRMNhanSuKeHoachCaLamViecService.GetByID_ActionToExcelAsync().subscribe(
      res => {
        this.HRMNhanSuKeHoachCaLamViecService.BaseResult = (res as BaseResult);
        window.open(this.HRMNhanSuKeHoachCaLamViecService.BaseResult.Message, "_blank");
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  HRMNhanSuKeHoachCaLamViecChange(event, files: FileList) {
    if (files) {
      this.HRMNhanSuKeHoachCaLamViecService.FileToUpload = files;
      this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Active = false;
      this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Event = event;
    }
  }
  SaveAndUploadFile001() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Action = 1;
    this.HRMNhanSuKeHoachCaLamViecService.SaveAndUploadFileAsync().subscribe(
      res => {
        this.HRMNhanSuKeHoachCaLamViecSearch01();
        this.HRMNhanSuKeHoachCaLamViecService.FileToUpload = null;
        this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Event = null;
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  SaveAndUploadFile002() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Action = 2;
    this.HRMNhanSuKeHoachCaLamViecService.SaveAndUploadFile002Async().subscribe(
      res => {
        this.HRMNhanSuKeHoachCaLamViecSearch02();
        this.HRMNhanSuKeHoachCaLamViecService.FileToUpload = null;
        this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Event = null;
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  SaveAndUploadFile003() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Action = 3;
    this.HRMNhanSuKeHoachCaLamViecService.SaveAndUploadFile003Async().subscribe(
      res => {
        this.HRMNhanSuKeHoachCaLamViecSearch03();
        this.HRMNhanSuKeHoachCaLamViecService.FileToUpload = null;
        this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Event = null;
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }

  MembershipInitializationListTag() {
    let PerformanceListTag = localStorage.getItem(this.PerformanceListTagName);
    if (PerformanceListTag && PerformanceListTag.length > 0) {
      this.MembershipService.ListFilter01 = JSON.parse(PerformanceListTag);
    }
    if (this.MembershipService.ListFilter01 == null || this.MembershipService.ListFilter01.length == 0) {
      this.MembershipService.ListFilter01 = [
        { ID: 101, Code: 'Tag101', Name: '조립라인 운영현황', Display: 'Hiện trạng chuyền lắp ráp', Active: true },
        { ID: 102, Code: 'Tag102', Name: '가공라인 운영현황', Display: 'Hiện trạng chuyền gia công', Active: true },
        { ID: 103, Code: 'Tag103', Name: 'SUB 라인 운영현황', Display: 'Hiện trạng chuyền SUB', Active: true },
        { ID: 104, Code: 'Tag104', Name: '실시간 인원배치 시트', Display: 'Sơ đồ bố trí nhân sự realtime', Active: true },
        { ID: 2, Code: 'Tag002', Name: '📊 숙련도 분석 리포트', Display: 'Báo cáo phân tích tay nghề', Active: true },
        { ID: 4, Code: 'Tag004', Name: '📋 숙련도 기준표', Display: 'Bảng tiêu chuẩn tay nghề', Active: true },
        { ID: 1, Code: 'Tag001', Name: '📅 일·월별 인원 분석 시트', Display: 'Báo cáo nhân sự ngày/tháng', Active: true },
        { ID: 3, Code: 'Tag003', Name: `📁 공장 전용 마스터 DB`, Display: `DB nhân viên riêng nhà máy`, Active: true }
      ];
      localStorage.setItem(this.PerformanceListTagName, JSON.stringify(this.MembershipService.ListFilter01));
    }
  }
  ButtonCloseClick(Action: number) {
    let MembershipTag = this.MembershipService.ListFilter01.find(o => o.ID == Action);
    if (MembershipTag) {
      MembershipTag.Active = false;
    }
  }
  CategoryChuyenLapRapSearch() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.CategoryChuyenLapRapService.BaseParameter.CompanyID = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.CompanyID;
    this.CategoryChuyenLapRapService.BaseParameter.Active = true;
    this.CategoryChuyenLapRapService.GetByCompanyIDAndActiveToListAsync().subscribe(
      res => {
        this.CategoryChuyenLapRapService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        if (this.CategoryChuyenLapRapService.ListFilter && this.CategoryChuyenLapRapService.ListFilter.length > 0) {
          this.CategoryChuyenLapRapClick(this.CategoryChuyenLapRapService.ListFilter[0].ID);
        }
        else {
          this.CategoryChuyenLapRapClick(0);
        }
      },
      err => {
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  CategoryChuyenLapRapClick(ID: number) {
    this.CategoryChuyenLapRapService.BaseParameter.BaseModel = this.CategoryChuyenLapRapService.ListFilter.find(o => o.ID == ID);
    if (this.CategoryChuyenLapRapService.BaseParameter.BaseModel == null) {
      this.CategoryChuyenLapRapService.BaseParameter.BaseModel = {
        ID: 0
      }
    }
    for (let i = 0; i < this.CategoryChuyenLapRapService.ListFilter.length; i++) {
      this.CategoryChuyenLapRapService.ListFilter[i].Active = true;
      if (this.CategoryChuyenLapRapService.ListFilter[i].ID == ID) {
        this.CategoryChuyenLapRapService.ListFilter[i].Active = false;
      }
    }
    console.log(this.CategoryChuyenLapRapService.BaseParameter.BaseModel);
    this.HRMNhanSuKeHoachCaLamViecSearch01();
    this.HRMNhanSuKeHoachCaLamViecSearch02();
  }
  CategoryChuyenLapRapAdd() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.CategoryChuyenLapRapService.BaseParameter.ID = 0;
    this.CategoryChuyenLapRapService.GetByIDAsync().subscribe(
      res => {
        this.CategoryChuyenLapRapService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        const dialogConfig = new MatDialogConfig();
        dialogConfig.disableClose = true;
        dialogConfig.autoFocus = true;
        dialogConfig.width = environment.DialogConfigWidth;
        const dialog = this.Dialog.open(CategoryChuyenLapRapModalComponent, dialogConfig);
        dialog.afterClosed().subscribe(() => {
          this.CategoryChuyenLapRapSearch();
        });
      },
      err => {
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  CategoryChuyenLapRapRemove() {
    if (this.CategoryChuyenLapRapService.BaseParameter.BaseModel) {
      if (this.CategoryChuyenLapRapService.BaseParameter.BaseModel.ID > 0) {
        let DeleteConfirm = "[" + this.CategoryChuyenLapRapService.BaseParameter.BaseModel.Name + "]를 삭제하고 싶습니다.| Bạn muốn xoá [" + this.CategoryChuyenLapRapService.BaseParameter.BaseModel.Name + "]";
        if (confirm(DeleteConfirm)) {
          this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
          this.CategoryChuyenLapRapService.BaseParameter.ID = this.CategoryChuyenLapRapService.BaseParameter.BaseModel.ID;
          this.CategoryChuyenLapRapService.RemoveAsync().subscribe(
            res => {
              this.NotificationService.warn(environment.DeleteSuccess);
              this.CategoryChuyenLapRapSearch();
            },
            err => {
              this.NotificationService.warn(environment.DeleteNotSuccess);
            },
            () => {
              this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
            }
          );
        }
      }
    }
  }
  CategorySUBSearch() {
    this.CategorySUBService.BaseParameter.CompanyID = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.CompanyID;
    this.CategorySUBService.BaseParameter.Active = true;
    this.CategorySUBService.GetByCompanyIDAndActiveToListAsync().subscribe(
      res => {
        this.CategorySUBService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        if (this.CategorySUBService.ListFilter && this.CategorySUBService.ListFilter.length > 0) {
          this.CategorySUBClick(this.CategorySUBService.ListFilter[0].ID);
        }
        else {
          this.CategorySUBClick(0);
        }
      },
      err => {
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  CategorySUBClick(ID: number) {
    this.CategorySUBService.BaseParameter.BaseModel = this.CategorySUBService.ListFilter.find(o => o.ID == ID);
    if (this.CategorySUBService.BaseParameter.BaseModel == null) {
      this.CategorySUBService.BaseParameter.BaseModel = {
        ID: 0
      }
    }
    for (let i = 0; i < this.CategorySUBService.ListFilter.length; i++) {
      this.CategorySUBService.ListFilter[i].Active = true;
      if (this.CategorySUBService.ListFilter[i].ID == ID) {
        this.CategorySUBService.ListFilter[i].Active = false;
      }
    }
    this.HRMNhanSuKeHoachCaLamViecSearch03();
  }
  CategorySUBAdd() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.CategorySUBService.BaseParameter.ID = 0;
    this.CategorySUBService.GetByIDAsync().subscribe(
      res => {
        this.CategorySUBService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        const dialogConfig = new MatDialogConfig();
        dialogConfig.disableClose = true;
        dialogConfig.autoFocus = true;
        dialogConfig.width = environment.DialogConfigWidth;
        const dialog = this.Dialog.open(CategorySUBModalComponent, dialogConfig);
        dialog.afterClosed().subscribe(() => {
          this.CategorySUBSearch();
        });
      },
      err => {
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  CategorySUBRemove() {
    if (this.CategorySUBService.BaseParameter.BaseModel) {
      if (this.CategorySUBService.BaseParameter.BaseModel.ID > 0) {
        let DeleteConfirm = "[" + this.CategorySUBService.BaseParameter.BaseModel.Name + "]를 삭제하고 싶습니다.| Bạn muốn xoá [" + this.CategorySUBService.BaseParameter.BaseModel.Name + "]";
        if (confirm(DeleteConfirm)) {
          this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
          this.CategorySUBService.BaseParameter.ID = this.CategorySUBService.BaseParameter.BaseModel.ID;
          this.CategorySUBService.RemoveAsync().subscribe(
            res => {
              this.NotificationService.warn(environment.DeleteSuccess);
              this.CategorySUBSearch();
            },
            err => {
              this.NotificationService.warn(environment.DeleteNotSuccess);
            },
            () => {
              this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
            }
          );
        }
      }
    }
  }
  CategoryProcessSearch() {
    this.CategoryProcessService.BaseParameter.CompanyID = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.CompanyID;
    this.CategoryProcessService.BaseParameter.Active = true;
    this.CategoryProcessService.GetByActiveToListAsync().subscribe(
      res => {
        this.CategoryProcessService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
      },
      err => {
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  CategoryProcessClick(ID: number) {
    this.CategoryProcessService.BaseParameter.BaseModel = this.CategoryProcessService.ListFilter.find(o => o.ID == ID);
    if (this.CategoryProcessService.BaseParameter.BaseModel == null) {
      this.CategoryProcessService.BaseParameter.BaseModel = {
        ID: 0
      }
    }
    for (let i = 0; i < this.CategoryProcessService.ListFilter.length; i++) {
      this.CategoryProcessService.ListFilter[i].Active = true;
      if (this.CategoryProcessService.ListFilter[i].ID == ID) {
        this.CategoryProcessService.ListFilter[i].Active = false;
      }
    }
  }
  CategoryProcessAdd() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.CategoryProcessService.BaseParameter.ID = 0;
    this.CategoryProcessService.GetByIDAsync().subscribe(
      res => {
        this.CategoryProcessService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        const dialogConfig = new MatDialogConfig();
        dialogConfig.disableClose = true;
        dialogConfig.autoFocus = true;
        dialogConfig.width = environment.DialogConfigWidth;
        const dialog = this.Dialog.open(CategoryProcessModalComponent, dialogConfig);
        dialog.afterClosed().subscribe(() => {
          this.CategoryProcessSearch();
        });
      },
      err => {
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  CategoryProcessRemove() {
    if (this.CategoryProcessService.BaseParameter.BaseModel) {
      if (this.CategoryProcessService.BaseParameter.BaseModel.ID > 0) {
        let DeleteConfirm = "[" + this.CategoryProcessService.BaseParameter.BaseModel.Name + "]를 삭제하고 싶습니다.| Bạn muốn xoá [" + this.CategoryProcessService.BaseParameter.BaseModel.Name + "]";
        if (confirm(DeleteConfirm)) {
          this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
          this.CategoryProcessService.BaseParameter.ID = this.CategoryProcessService.BaseParameter.BaseModel.ID;
          this.CategoryProcessService.RemoveAsync().subscribe(
            res => {
              this.NotificationService.warn(environment.DeleteSuccess);
              this.CategoryProcessSearch();
            },
            err => {
              this.NotificationService.warn(environment.DeleteNotSuccess);
            },
            () => {
              this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
            }
          );
        }
      }
    }
  }
  CategoryDepartmentSearch() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.CategoryDepartmentService.BaseParameter.CompanyID = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.CompanyID;
    this.CategoryDepartmentService.BaseParameter.Active = true;
    this.CategoryDepartmentService.BaseParameter.ParentID = 26;
    if (this.CategoryDepartmentService.BaseParameter.CompanyID == 17) {
      this.CategoryDepartmentService.BaseParameter.ParentID = 196;
    }
    this.CategoryDepartmentService.GetByParentIDAndActiveToListAsync().subscribe(
      res => {
        this.CategoryDepartmentService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        if (this.CategoryDepartmentService.ListFilter && this.CategoryDepartmentService.ListFilter.length > 0) {
          this.CategoryDepartmentClick(this.CategoryDepartmentService.ListFilter[0].ID);
        }
      },
      err => {
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  CategoryDepartmentClick(ID: number) {
    this.CategoryDepartmentService.BaseParameter.BaseModel = this.CategoryDepartmentService.ListFilter.find(o => o.ID == ID);
    for (let i = 0; i < this.CategoryDepartmentService.ListFilter.length; i++) {
      this.CategoryDepartmentService.ListFilter[i].Active = true;
      if (this.CategoryDepartmentService.ListFilter[i].ID == ID) {
        this.CategoryDepartmentService.ListFilter[i].Active = false;
      }
    }
    this.HRMKyNangSearch();
    this.HRMNhanSuKeHoachCaLamViecSearch01();
    this.HRMNhanSuKeHoachCaLamViecSearch02();
  }
  CategoryDepartmentAdd() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.CategoryDepartmentService.BaseParameter.ID = 0;
    this.CategoryDepartmentService.GetByIDAsync().subscribe(
      res => {
        this.CategoryDepartmentService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        const dialogConfig = new MatDialogConfig();
        dialogConfig.disableClose = true;
        dialogConfig.autoFocus = true;
        dialogConfig.width = environment.DialogConfigWidth;
        const dialog = this.Dialog.open(CategoryDepartmentModalComponent, dialogConfig);
        dialog.afterClosed().subscribe(() => {
          this.CategoryDepartmentSearch();
        });
      },
      err => {
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  CategoryDepartmentRemove() {
    if (this.CategoryDepartmentService.BaseParameter.BaseModel) {
      if (this.CategoryDepartmentService.BaseParameter.BaseModel.ID > 0) {
        let DeleteConfirm = "[" + this.CategoryDepartmentService.BaseParameter.BaseModel.Name + "]를 삭제하고 싶습니다.| Bạn muốn xoá [" + this.CategoryDepartmentService.BaseParameter.BaseModel.Name + "]";
        if (confirm(DeleteConfirm)) {
          this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
          this.CategoryDepartmentService.BaseParameter.ID = this.CategoryDepartmentService.BaseParameter.BaseModel.ID;
          this.CategoryDepartmentService.RemoveAsync().subscribe(
            res => {
              this.NotificationService.warn(environment.DeleteSuccess);
              this.CategoryDepartmentSearch();
            },
            err => {
              this.NotificationService.warn(environment.DeleteNotSuccess);
            },
            () => {
              this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
            }
          );
        }
      }
    }
  }
  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.HRMNhanSuKeHoachCaLamViecService);
  }
  CategoryProcedureSearch() {
    this.CategoryProcedureService.ComponentGetByActiveToListAsync(this.HRMNhanSuKeHoachCaLamViecService);
  }
  DashboardClick() {
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Active = false;
    this.HRMNhanSuKeHoachCaLamViecSearch04();
    this.HRMNhanSuKeHoachCaLamViecSearch05();
  }
  CompanyClick(CompanyID: number) {
    if (CompanyID > 0) {
      this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Active = true;
      this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.CompanyID = CompanyID;
      this.HRMNhanSuKeHoachCaLamViecSearch();
      this.MembershipSearch();
      this.CategoryDepartmentSearch();
      this.CategoryChuyenLapRapSearch();
      this.CategorySUBSearch();
      this.CategoryHRMKyNangSearch();
      if (this.CompanyService.ListFilter) {
        if (this.CompanyService.ListFilter.length == 0) {
          this.CompanyService.BaseParameter.Active = true;
          this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
          this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
            res => {
              this.CompanyService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
              this.CompanyService.BaseParameter.BaseModel = this.CompanyService.ListFilter.find(o => o.ID == CompanyID);
            },
            err => {
            },
            () => {
            }
          );
        }
        else {
          this.CompanyService.BaseParameter.BaseModel = this.CompanyService.ListFilter.find(o => o.ID == CompanyID);
        }
      }
    }
    else {
      const dialogConfig = new MatDialogConfig();
      dialogConfig.disableClose = true;
      dialogConfig.autoFocus = true;
      dialogConfig.width = environment.DialogConfigWidth;
      const dialog = this.Dialog.open(PerformanceListTagComponent, dialogConfig);
      dialog.afterClosed().subscribe(() => {
        localStorage.setItem(this.PerformanceListTagName, JSON.stringify(this.MembershipService.ListFilter01));
      });
    }
  }
  HRMNhanSuKeHoachCaLamViecDate(value) {
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Date = new Date(value);
  }
  MembershipDate(value) {
    this.MembershipService.BaseParameter.Date = new Date(value);
  }
  CategoryHRMKyNangSearch() {
    this.CategoryHRMKyNangService.SearchAll(this.CategoryHRMKyNangSort, this.CategoryHRMKyNangPaginator);
  }
  CategoryHRMKyNangSave(element: CategoryHRMKyNang) {
    this.CategoryHRMKyNangService.BaseParameter.BaseModel = element;
    this.NotificationService.warn(this.CategoryHRMKyNangService.ComponentSaveAll(this.CategoryHRMKyNangSort, this.CategoryHRMKyNangPaginator));
  }
  CategoryHRMKyNangDelete(element: CategoryHRMKyNang) {
    this.CategoryHRMKyNangService.BaseParameter.ID = element.ID;
    this.NotificationService.warn(this.CategoryHRMKyNangService.ComponentDeleteAll(this.CategoryHRMKyNangSort, this.CategoryHRMKyNangPaginator));
  }

  MembershipSearch() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.MembershipService.BaseParameter.CompanyID = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.CompanyID;
    this.MembershipService.GetByCompanyID_SearchString_DateToListAsync().subscribe(
      res => {
        this.MembershipService.List = (res as BaseResult).List;
        this.MembershipService.DataSource = new MatTableDataSource(this.MembershipService.List);
        this.MembershipService.DataSource.sort = this.MembershipSort;
        this.MembershipService.DataSource.paginator = this.MembershipPaginator;
      },
      err => {
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  HRMKyNangSearch() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.HRMKyNangService.BaseParameter.CategoryDepartmentID = this.CategoryDepartmentService.BaseParameter.BaseModel.ID;
    this.HRMKyNangService.GetByCategoryDepartmentIDToListAsync().subscribe(
      res => {
        this.HRMKyNangService.List = (res as BaseResult).List;
        this.HRMKyNangService.DataSource = new MatTableDataSource(this.HRMKyNangService.List);
        this.HRMKyNangService.DataSource.sort = this.HRMKyNangSort;
        this.HRMKyNangService.DataSource.paginator = this.HRMKyNangPaginator;
      },
      err => {
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  HRMNhanSuKeHoachCaLamViecSearch() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.CompanyID = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.CompanyID;
    this.HRMNhanSuKeHoachCaLamViecService.GetByCompanyID_DateToListAsync().subscribe(
      res => {
        this.HRMNhanSuKeHoachCaLamViecService.List = (res as BaseResult).List;
        this.HRMNhanSuKeHoachCaLamViecService.DataSource = new MatTableDataSource(this.HRMNhanSuKeHoachCaLamViecService.List);
        this.HRMNhanSuKeHoachCaLamViecService.DataSource.sort = this.HRMNhanSuKeHoachCaLamViecSort;
        this.HRMNhanSuKeHoachCaLamViecService.DataSource.paginator = this.HRMNhanSuKeHoachCaLamViecPaginator;
      },
      err => {
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  HRMNhanSuKeHoachCaLamViecSearch01Add() {
    let SortOrder = 0;
    if (this.HRMNhanSuKeHoachCaLamViecService.List01 && this.HRMNhanSuKeHoachCaLamViecService.List01.length > 0) {
      this.HRMNhanSuKeHoachCaLamViecService.List01 = this.HRMNhanSuKeHoachCaLamViecService.List01.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
      SortOrder = this.HRMNhanSuKeHoachCaLamViecService.List01[0].SortOrder - 10;
    }
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel = {
      ID: 0,
      SortOrder: SortOrder,
      Action: 1,
      CompanyID: this.CompanyService.BaseParameter.BaseModel.ID,
      CategoryChuyenLapRapID: this.CategoryChuyenLapRapService.BaseParameter.BaseModel.ID,
      CategoryChuyenLapRapName: this.CategoryChuyenLapRapService.BaseParameter.BaseModel.Name,
      Quantity01: 60,
      Quantity02: 10,
      Quantity14: this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity01,
      Quantity15: this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity02,
    }
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity02 = (this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity01 * this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity14) / (this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity15 * 3600);
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity02 = Math.ceil(this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity02);
    this.HRMNhanSuKeHoachCaLamViecService.List01.push(this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel);
    this.HRMNhanSuKeHoachCaLamViecService.List01 = this.HRMNhanSuKeHoachCaLamViecService.List01.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
    this.HRMNhanSuKeHoachCaLamViecService.DataSource01 = new MatTableDataSource(this.HRMNhanSuKeHoachCaLamViecService.List01);
    this.HRMNhanSuKeHoachCaLamViecService.DataSource01.sort = this.HRMNhanSuKeHoachCaLamViecSort01;
    this.HRMNhanSuKeHoachCaLamViecService.DataSource01.paginator = this.HRMNhanSuKeHoachCaLamViecPaginator01;
  }
  HRMNhanSuKeHoachCaLamViecSearch01Sync() {

  }
  HRMNhanSuKeHoachCaLamViecSearch01SaveBuffer() {
    for (let i = 0; i < this.HRMNhanSuKeHoachCaLamViecService.List01.length; i++) {
      this.HRMNhanSuKeHoachCaLamViecService.List01[i].Quantity09 = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Count;
      this.HRMNhanSuKeHoachCaLamViecService.List01[i].Quantity14 = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity01;
      this.HRMNhanSuKeHoachCaLamViecService.List01[i].Quantity15 = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity02;
      this.HRMNhanSuKeHoachCaLamViecService.List01[i].Quantity02 = (this.HRMNhanSuKeHoachCaLamViecService.List01[i].Quantity01 * this.HRMNhanSuKeHoachCaLamViecService.List01[i].Quantity14) / (this.HRMNhanSuKeHoachCaLamViecService.List01[i].Quantity15 * 3600);
      this.HRMNhanSuKeHoachCaLamViecService.List01[i].Quantity02 = Math.ceil(this.HRMNhanSuKeHoachCaLamViecService.List01[i].Quantity02);
    }

    this.HRMNhanSuKeHoachCaLamViecSearch01SaveList();
  }
  HRMNhanSuKeHoachCaLamViecSearch01SaveList() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;

    localStorage.setItem(this.PerformanceQuantity01Name, this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity01.toString());
    localStorage.setItem(this.PerformanceQuantity02Name, this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity02.toString());
    for (let i = 0; i < this.HRMNhanSuKeHoachCaLamViecService.List01.length; i++) {
      this.HRMNhanSuKeHoachCaLamViecService.List01[i].Quantity14 = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity01;
      this.HRMNhanSuKeHoachCaLamViecService.List01[i].Quantity15 = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity02;
      this.HRMNhanSuKeHoachCaLamViecService.List01[i].Quantity02 = (this.HRMNhanSuKeHoachCaLamViecService.List01[i].Quantity01 * this.HRMNhanSuKeHoachCaLamViecService.List01[i].Quantity14) / (this.HRMNhanSuKeHoachCaLamViecService.List01[i].Quantity15 * 3600);
      this.HRMNhanSuKeHoachCaLamViecService.List01[i].Quantity02 = Math.ceil(this.HRMNhanSuKeHoachCaLamViecService.List01[i].Quantity02);
    }
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.List = this.HRMNhanSuKeHoachCaLamViecService.List01;
    this.HRMNhanSuKeHoachCaLamViecService.SaveListAsync().subscribe(
      res => {
        this.HRMNhanSuKeHoachCaLamViecSearch01();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  HRMNhanSuKeHoachCaLamViecSearch01Save(element: HRMNhanSuKeHoachCaLamViec) {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel = element;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity14 = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity01;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity15 = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity02;

    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity02 = (this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity01 * this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity14) / (this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity15 * 3600);
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity02 = Math.ceil(this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity02);
    this.HRMNhanSuKeHoachCaLamViecService.SaveAsync().subscribe(
      res => {
        this.HRMNhanSuKeHoachCaLamViecSearch01();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  HRMNhanSuKeHoachCaLamViecSearch01Delete(element: HRMNhanSuKeHoachCaLamViec) {
    let index = this.HRMNhanSuKeHoachCaLamViecService.List01.indexOf(element);
    if (index !== -1) {
      this.HRMNhanSuKeHoachCaLamViecService.List01.splice(index, 1);
    }
    this.NotificationService.warn(environment.DeleteSuccess);
    if (element.ID > 0) {
      this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.ID = element.ID;
      this.HRMNhanSuKeHoachCaLamViecService.RemoveAsync().subscribe(
        res => {
          this.HRMNhanSuKeHoachCaLamViecSearch01();
        },
        err => {
        },
        () => {
          this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
        }
      );
    }
  }
  HRMNhanSuKeHoachCaLamViecSearch01() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.ID = this.CategoryChuyenLapRapService.BaseParameter.BaseModel.ID;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Action = 1;
    this.HRMNhanSuKeHoachCaLamViecService.GetByID_ActionToListAsync().subscribe(
      res => {
        this.HRMNhanSuKeHoachCaLamViecService.List01 = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        this.HRMNhanSuKeHoachCaLamViecService.DataSource01 = new MatTableDataSource(this.HRMNhanSuKeHoachCaLamViecService.List01);
        this.HRMNhanSuKeHoachCaLamViecService.DataSource01.sort = this.HRMNhanSuKeHoachCaLamViecSort01;
        this.HRMNhanSuKeHoachCaLamViecService.DataSource01.paginator = this.HRMNhanSuKeHoachCaLamViecPaginator01;
      },
      err => {
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  HRMNhanSuKeHoachCaLamViecSearch02Add() {
    let SortOrder = 0;
    if (this.HRMNhanSuKeHoachCaLamViecService.List02 && this.HRMNhanSuKeHoachCaLamViecService.List02.length > 0) {
      this.HRMNhanSuKeHoachCaLamViecService.List02 = this.HRMNhanSuKeHoachCaLamViecService.List02.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
      SortOrder = this.HRMNhanSuKeHoachCaLamViecService.List02[0].SortOrder - 10;
    }
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel = {
      ID: 0,
      SortOrder: SortOrder,
      Action: 2,
      CompanyID: this.CompanyService.BaseParameter.BaseModel.ID,
      CategoryChuyenLapRapID: this.CategoryChuyenLapRapService.BaseParameter.BaseModel.ID,
      CategoryChuyenLapRapName: this.CategoryChuyenLapRapService.BaseParameter.BaseModel.Name,
      Quantity11: 10,
      Quantity12: 10,
      Quantity14: this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity05,
      Quantity15: this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity06,
    }
    this.HRMNhanSuKeHoachCaLamViecService.List02.push(this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel);
    this.HRMNhanSuKeHoachCaLamViecService.List02 = this.HRMNhanSuKeHoachCaLamViecService.List02.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
    this.HRMNhanSuKeHoachCaLamViecService.DataSource02 = new MatTableDataSource(this.HRMNhanSuKeHoachCaLamViecService.List02);
    this.HRMNhanSuKeHoachCaLamViecService.DataSource02.sort = this.HRMNhanSuKeHoachCaLamViecSort02;
    this.HRMNhanSuKeHoachCaLamViecService.DataSource02.paginator = this.HRMNhanSuKeHoachCaLamViecPaginator02;
  }
  HRMNhanSuKeHoachCaLamViecSearch02Delete(element: HRMNhanSuKeHoachCaLamViec) {
    let index = this.HRMNhanSuKeHoachCaLamViecService.List02.indexOf(element);
    if (index !== -1) {
      this.HRMNhanSuKeHoachCaLamViecService.List02.splice(index, 1);
    }
    this.NotificationService.warn(environment.DeleteSuccess);
    if (element.ID > 0) {
      this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.ID = element.ID;
      this.HRMNhanSuKeHoachCaLamViecService.RemoveAsync().subscribe(
        res => {
          this.HRMNhanSuKeHoachCaLamViecSearch02();
        },
        err => {
        },
        () => {
          this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
        }
      );
    }
  }
  HRMNhanSuKeHoachCaLamViecSearch02SaveList() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    localStorage.setItem(this.PerformanceQuantity05Name, this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity05.toString());
    localStorage.setItem(this.PerformanceQuantity06Name, this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity06.toString());
    for (let i = 0; i < this.HRMNhanSuKeHoachCaLamViecService.List02.length; i++) {
      this.HRMNhanSuKeHoachCaLamViecService.List02[i].Quantity14 = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity05;
      this.HRMNhanSuKeHoachCaLamViecService.List02[i].Quantity15 = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity06;
      this.HRMNhanSuKeHoachCaLamViecService.List02[i].Quantity02 = (this.HRMNhanSuKeHoachCaLamViecService.List02[i].Quantity01 * this.HRMNhanSuKeHoachCaLamViecService.List02[i].Quantity14) / (this.HRMNhanSuKeHoachCaLamViecService.List02[i].Quantity15 * 3600);
      this.HRMNhanSuKeHoachCaLamViecService.List02[i].Quantity02 = Math.ceil(this.HRMNhanSuKeHoachCaLamViecService.List02[i].Quantity02);
    }
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.List = this.HRMNhanSuKeHoachCaLamViecService.List02;
    this.HRMNhanSuKeHoachCaLamViecService.SaveListAsync().subscribe(
      res => {
        this.HRMNhanSuKeHoachCaLamViecSearch02();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  HRMNhanSuKeHoachCaLamViecSearch02Save(element: HRMNhanSuKeHoachCaLamViec) {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel = element;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity13 = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity05;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity02 = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity06;

    this.HRMNhanSuKeHoachCaLamViecService.SaveAsync().subscribe(
      res => {
        this.HRMNhanSuKeHoachCaLamViecSearch02();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  HRMNhanSuKeHoachCaLamViecSearch02() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.ID = this.CategoryChuyenLapRapService.BaseParameter.BaseModel.ID;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Action = 2;
    this.HRMNhanSuKeHoachCaLamViecService.GetByID_ActionToListAsync().subscribe(
      res => {
        this.HRMNhanSuKeHoachCaLamViecService.List02 = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        this.HRMNhanSuKeHoachCaLamViecService.DataSource02 = new MatTableDataSource(this.HRMNhanSuKeHoachCaLamViecService.List02);
        this.HRMNhanSuKeHoachCaLamViecService.DataSource02.sort = this.HRMNhanSuKeHoachCaLamViecSort02;
        this.HRMNhanSuKeHoachCaLamViecService.DataSource02.paginator = this.HRMNhanSuKeHoachCaLamViecPaginator02;
      },
      err => {
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  HRMNhanSuKeHoachCaLamViecSearch03Add() {
    let SortOrder = 0;
    if (this.HRMNhanSuKeHoachCaLamViecService.List03 && this.HRMNhanSuKeHoachCaLamViecService.List03.length > 0) {
      this.HRMNhanSuKeHoachCaLamViecService.List03 = this.HRMNhanSuKeHoachCaLamViecService.List03.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
      SortOrder = this.HRMNhanSuKeHoachCaLamViecService.List03[0].SortOrder - 10;
    }
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel = {
      ID: 0,
      SortOrder: SortOrder,
      Action: 2,
      CompanyID: this.CompanyService.BaseParameter.BaseModel.ID,
      CategorySUBID: this.CategorySUBService.BaseParameter.BaseModel.ID,
      CategorySUBName: this.CategorySUBService.BaseParameter.BaseModel.Name,
      Quantity01: 10,
      Quantity02: 10,
      Quantity14: this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity03,
      Quantity15: this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity04,
    }
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity02 = (this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity01 * this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity14) / (this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity15 * 3600);
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity02 = Math.ceil(this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity02);
    this.HRMNhanSuKeHoachCaLamViecService.List03.push(this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel);
    this.HRMNhanSuKeHoachCaLamViecService.List03 = this.HRMNhanSuKeHoachCaLamViecService.List03.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
    this.HRMNhanSuKeHoachCaLamViecService.DataSource03 = new MatTableDataSource(this.HRMNhanSuKeHoachCaLamViecService.List03);
    this.HRMNhanSuKeHoachCaLamViecService.DataSource03.sort = this.HRMNhanSuKeHoachCaLamViecSort03;
    this.HRMNhanSuKeHoachCaLamViecService.DataSource03.paginator = this.HRMNhanSuKeHoachCaLamViecPaginator03;
  }
  HRMNhanSuKeHoachCaLamViecSearch03Delete(element: HRMNhanSuKeHoachCaLamViec) {
    let index = this.HRMNhanSuKeHoachCaLamViecService.List03.indexOf(element);
    if (index !== -1) {
      this.HRMNhanSuKeHoachCaLamViecService.List03.splice(index, 1);
    }
    this.NotificationService.warn(environment.DeleteSuccess);
    if (element.ID > 0) {
      this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.ID = element.ID;
      this.HRMNhanSuKeHoachCaLamViecService.RemoveAsync().subscribe(
        res => {
          this.HRMNhanSuKeHoachCaLamViecSearch03();
        },
        err => {
        },
        () => {
          this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
        }
      );
    }
  }
  HRMNhanSuKeHoachCaLamViecSearch03SaveList() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    localStorage.setItem(this.PerformanceQuantity03Name, this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity03.toString());
    localStorage.setItem(this.PerformanceQuantity04Name, this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity04.toString());
    for (let i = 0; i < this.HRMNhanSuKeHoachCaLamViecService.List03.length; i++) {
      this.HRMNhanSuKeHoachCaLamViecService.List03[i].Quantity14 = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity03;
      this.HRMNhanSuKeHoachCaLamViecService.List03[i].Quantity15 = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity04;
      this.HRMNhanSuKeHoachCaLamViecService.List03[i].Quantity02 = (this.HRMNhanSuKeHoachCaLamViecService.List03[i].Quantity01 * this.HRMNhanSuKeHoachCaLamViecService.List03[i].Quantity14) / (this.HRMNhanSuKeHoachCaLamViecService.List03[i].Quantity15 * 3600);
      this.HRMNhanSuKeHoachCaLamViecService.List03[i].Quantity02 = Math.ceil(this.HRMNhanSuKeHoachCaLamViecService.List03[i].Quantity02);
    }
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.List = this.HRMNhanSuKeHoachCaLamViecService.List03;
    this.HRMNhanSuKeHoachCaLamViecService.SaveListAsync().subscribe(
      res => {
        this.HRMNhanSuKeHoachCaLamViecSearch03();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  HRMNhanSuKeHoachCaLamViecSearch03Save(element: HRMNhanSuKeHoachCaLamViec) {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel = element;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity14 = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity03;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity15 = this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Quantity04;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity02 = (this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity01 * this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity14) / (this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity15 * 3600);
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity02 = Math.ceil(this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel.Quantity02);
    this.HRMNhanSuKeHoachCaLamViecService.SaveAsync().subscribe(
      res => {
        this.HRMNhanSuKeHoachCaLamViecSearch03();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  HRMNhanSuKeHoachCaLamViecSearch03() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.ID = this.CategorySUBService.BaseParameter.BaseModel.ID;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.Action = 3;
    this.HRMNhanSuKeHoachCaLamViecService.GetByID_ActionToListAsync().subscribe(
      res => {
        this.HRMNhanSuKeHoachCaLamViecService.List03 = (res as BaseResult).List;
        this.HRMNhanSuKeHoachCaLamViecService.DataSource03 = new MatTableDataSource(this.HRMNhanSuKeHoachCaLamViecService.List03);
        this.HRMNhanSuKeHoachCaLamViecService.DataSource03.sort = this.HRMNhanSuKeHoachCaLamViecSort03;
        this.HRMNhanSuKeHoachCaLamViecService.DataSource03.paginator = this.HRMNhanSuKeHoachCaLamViecPaginator03;
      },
      err => {
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  HRMNhanSuKeHoachCaLamViecSearch04() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.ID = this.CategorySUBService.BaseParameter.BaseModel.ID;
    this.HRMNhanSuKeHoachCaLamViecService.GetByTEST04ToListAsync().subscribe(
      res => {
        this.HRMNhanSuKeHoachCaLamViecService.List04 = (res as BaseResult).List;
        this.HRMNhanSuKeHoachCaLamViecService.DataSource04 = new MatTableDataSource(this.HRMNhanSuKeHoachCaLamViecService.List04);
        this.HRMNhanSuKeHoachCaLamViecService.DataSource04.sort = this.HRMNhanSuKeHoachCaLamViecSort04;
        this.HRMNhanSuKeHoachCaLamViecService.DataSource04.paginator = this.HRMNhanSuKeHoachCaLamViecPaginator04;
      },
      err => {
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  HRMNhanSuKeHoachCaLamViecSearch05() {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.ID = this.CategorySUBService.BaseParameter.BaseModel.ID;
    this.HRMNhanSuKeHoachCaLamViecService.GetByTEST05ToListAsync().subscribe(
      res => {
        this.HRMNhanSuKeHoachCaLamViecService.List05 = (res as BaseResult).List;
        this.HRMNhanSuKeHoachCaLamViecService.DataSource05 = new MatTableDataSource(this.HRMNhanSuKeHoachCaLamViecService.List05);
        this.HRMNhanSuKeHoachCaLamViecService.DataSource05.sort = this.HRMNhanSuKeHoachCaLamViecSort05;
        this.HRMNhanSuKeHoachCaLamViecService.DataSource05.paginator = this.HRMNhanSuKeHoachCaLamViecPaginator05;
      },
      err => {
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  HRMNhanSuKeHoachCaLamViecSave(element: HRMNhanSuKeHoachCaLamViec) {
    this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = true;
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel = element;
    this.HRMNhanSuKeHoachCaLamViecService.SaveAsync().subscribe(
      res => {
        this.HRMNhanSuKeHoachCaLamViecSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.HRMNhanSuKeHoachCaLamViecService.IsShowLoading = false;
      }
    );
  }
  HRMNhanSuKeHoachCaLamViecDetailModal(element: HRMNhanSuKeHoachCaLamViec) {
    this.HRMNhanSuKeHoachCaLamViecService.BaseParameter.BaseModel = element;
    this.HRMNhanSuKeHoachCaLamViecDetailService.BaseParameter.ParentID = element.ID;
    const dialogConfig = new MatDialogConfig();
    dialogConfig.disableClose = true;
    dialogConfig.autoFocus = true;
    dialogConfig.width = environment.DialogConfigWidth;
    const dialog = this.Dialog.open(HRMNhanSuKeHoachCaLamViecDetailModalComponent, dialogConfig);
    dialog.afterClosed().subscribe(() => {
      this.HRMNhanSuKeHoachCaLamViecSearch01();
    });
  }
}