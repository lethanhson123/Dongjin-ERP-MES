import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialogRef } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { HRMCaLamViecKeHoach } from 'src/app/shared/ERP/HRMCaLamViecKeHoach.model';
import { HRMCaLamViecKeHoachService } from 'src/app/shared/ERP/HRMCaLamViecKeHoach.service';
import { CategoryHRMCaLamViecService } from 'src/app/shared/ERP/CategoryHRMCaLamViec.service';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

@Component({
  selector: 'app-hrm-ca-lam-viec-ke-hoach-modal02',
  templateUrl: './hrm-ca-lam-viec-ke-hoach-modal02.component.html',
  styleUrls: ['./hrm-ca-lam-viec-ke-hoach-modal02.component.css']
})
export class HrmCaLamViecKeHoachModal02Component implements OnInit {

  @ViewChild('HRMCaLamViecKeHoachModal02Sort') HRMCaLamViecKeHoachModal02Sort: MatSort;
  @ViewChild('HRMCaLamViecKeHoachModal02Paginator') HRMCaLamViecKeHoachModal02Paginator: MatPaginator;

  previewList: HRMCaLamViecKeHoach[] = [];

  get List(): HRMCaLamViecKeHoach[] {
    return this.previewList;
  }

  readonly previewDataSource = new MatTableDataSource<HRMCaLamViecKeHoach>([]);
  constructor(
    public DialogRef: MatDialogRef<HrmCaLamViecKeHoachModal02Component>,
    public NotificationService: NotificationService,
    public HRMCaLamViecKeHoachService: HRMCaLamViecKeHoachService,
    public CategoryHRMCaLamViecService: CategoryHRMCaLamViecService,
    public CompanyService: CompanyService,
  ) {
    this.previewDataSource.sort = this.HRMCaLamViecKeHoachModal02Sort;
  }

  ngOnInit(): void {
    this.CompanySearch();
  }

  CompanySearch() {
    if (this.HRMCaLamViecKeHoachService.BaseParameter.CompanyID > 0) {
      return;
    }
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      (res) => {
        this.CompanyService.ListFilter = ((res as BaseResult).List || []).sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        if ((!this.HRMCaLamViecKeHoachService.BaseParameter.CompanyID || this.HRMCaLamViecKeHoachService.BaseParameter.CompanyID == 0) && this.CompanyService.ListFilter && this.CompanyService.ListFilter.length > 0) {
          this.HRMCaLamViecKeHoachService.BaseParameter.CompanyID = this.CompanyService.ListFilter[0].ID;
        }
      },
      (err) => { },
      () => { },
    );
  }

  DateChange(value) {
    this.HRMCaLamViecKeHoachService.BaseParameter.Date = value ? new Date(value) : null;
  }

  HRMCaLamViecKeHoachChange(event, files: FileList) {
    if (files && files.length > 0) {
      this.HRMCaLamViecKeHoachService.FileToUpload = files;
      this.HRMCaLamViecKeHoachService.BaseParameter.Event = event;
      this.HRMCaLamViecKeHoachService.FileName = files[0].name;
      this.HRMCaLamViecKeHoachRead();
    }
  }

  HRMCaLamViecKeHoachReset(fileInput: HTMLInputElement): void {
    fileInput.value = '';
    this.HRMCaLamViecKeHoachService.FileToUpload = undefined;
    this.HRMCaLamViecKeHoachService.FileName = environment.InitializationString;
    this.previewList = [];
    this.previewDataSource.data = [];
    this.HRMCaLamViecKeHoachService.BaseResult = new BaseResult();
  }

  HRMCaLamViecKeHoachRead() {
    if (!this.HRMCaLamViecKeHoachService.FileToUpload || this.HRMCaLamViecKeHoachService.FileToUpload.length == 0) {
      this.NotificationService.warn('Vui lòng chọn file Excel | 엑셀 파일을 선택하세요');
      return;
    }
    this.HRMCaLamViecKeHoachService.IsShowLoading = true;
    this.HRMCaLamViecKeHoachService.ReadExcelToListAsync().subscribe(
      (res) => {
        const readResult = res as BaseResult;
        this.previewList = (readResult.List || []) as HRMCaLamViecKeHoach[];
        this.previewDataSource.data = this.previewList;
        this.previewDataSource.sort = this.HRMCaLamViecKeHoachModal02Sort;
        this.previewDataSource.paginator = this.HRMCaLamViecKeHoachModal02Paginator;
        if (!this.List || this.List.length == 0) {
          this.NotificationService.warn('Không có dữ liệu | 데이터가 없습니다');
        }
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.HRMCaLamViecKeHoachService.IsShowLoading = false;
      },
    );
  }

  NormalizeName(value: string | null | undefined): string {
    return (value || '').replace(/\s+/g, ' ').trim().toLowerCase();
  }

  HRMCaLamViecKeHoachSave() {
    const list = this.previewList;
    if (!list || list.length == 0) {
      this.NotificationService.warn('Vui lòng đọc file Excel trước | 먼저 엑셀 파일을 읽어주세요');
      return;
    }
    if (!this.HRMCaLamViecKeHoachService.BaseParameter.CompanyID || this.HRMCaLamViecKeHoachService.BaseParameter.CompanyID == 0) {
      this.NotificationService.warn('Vui lòng chọn công ty | 회사를 선택하세요');
      return;
    }
    const validList = list.filter(item => item.Active === true);
    const invalidCount = list.length - validList.length;
    if (validList.length === 0) {
      this.NotificationService.warn('Không có dòng hợp lệ để lưu. Vui lòng kiểm tra cột Trạng thái | 상태');
      return;
    }
    const now = new Date();
    const userID = Number(localStorage.getItem(environment.UserID));
    const userCode = localStorage.getItem(environment.UserName);
    const fullName = localStorage.getItem(environment.FullName);
    const companyID = this.HRMCaLamViecKeHoachService.BaseParameter.CompanyID;
    for (const item of validList) {
      item.CompanyID = companyID;
      if (!item.ID || item.ID == 0) {
        item.CreateDate = now;
        item.CreateUserID = userID;
        item.CreateUserCode = userCode;
        item.CreateUserName = fullName;
      }
      item.UpdateDate = now;
      item.UpdateUserID = userID;
      item.UpdateUserCode = userCode;
      item.UpdateUserName = fullName;
    }
    this.HRMCaLamViecKeHoachService.IsShowLoading = true;
    this.HRMCaLamViecKeHoachService.SaveManyAsync(validList).subscribe(
      (res) => {
        const message = (res as BaseResult).Message || environment.SaveSuccess;
        this.NotificationService.warn(invalidCount > 0 ? `${message} Bỏ qua ${invalidCount} dòng không hợp lệ.` : message);
        this.DialogRef.close(true);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.HRMCaLamViecKeHoachService.IsShowLoading = false;
      },
    );
  }

  HRMCaLamViecKeHoachClose() {
    this.DialogRef.close();
  }

}
