import { Component, OnInit } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MembershipLuongVaPhuCapModalComponent } from '../membership-luong-va-phu-cap-modal/membership-luong-va-phu-cap-modal.component';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { Membership } from 'src/app/shared/ERP/Membership.model';
import { MembershipService } from 'src/app/shared/ERP/Membership.service';
import { NotificationService } from 'src/app/shared/Notification.service';
import { environment } from 'src/environments/environment';

@Component(
  {
    selector: 'app-hrmquan-ly-cong-nhan',
    templateUrl: './hrmquan-ly-cong-nhan.component.html',
    styleUrls: ['./hrmquan-ly-cong-nhan.component.css'],
    providers: [MembershipService]
  })
export class HRMQuanLyCongNhanComponent implements OnInit {
  activeTab: 'profile' | 'compensation' = 'profile';
  constructor(
    public MembershipService: MembershipService,
    public CompanyService: CompanyService,
    public NotificationService: NotificationService,
    public Dialog: MatDialog) {
    this.MembershipService.BaseParameter.Action = 2;
    this.MembershipService.BaseParameter.BaseModel = new Membership();
  }
  ngOnInit(): void {
    this.CompanySearch();
  }
  CompanySearch(): void {
    this.MembershipService.IsShowLoading = true;
    this.CompanyService.BaseParameter.Active = true;
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      (res) => {
        this.CompanyService.ListFilter = (res as BaseResult).List || [];
        if (this.CompanyService.ListFilter.length) {
          this.MembershipService.BaseParameter.CompanyID = this.CompanyService.ListFilter[0].ID;
          this.MembershipSearch();
        }
        else {
          this.MembershipService.List = [];
          this.MembershipService.BaseParameter.BaseModel = new Membership();
          this.MembershipService.IsShowLoading = false;
        }
      },
      () => {
        this.MembershipService.IsShowLoading = false;
      });
  }
  MembershipSearch(): void {
    this.MembershipService.BaseParameter.Action = 2;
    this.MembershipService.BaseParameter.BaseModel = new Membership();
    this.MembershipService.BaseParameter.SearchString = (this.MembershipService.BaseParameter.SearchString || '').trim();
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.GetByCompanyIDToListAsync().subscribe(
      (res) => {
        this.MembershipService.BaseResult = res as BaseResult;
        this.MembershipService.ListFilter = this.MembershipService.BaseResult.List || [];
        const query = this.MembershipService.BaseParameter.SearchString.toLowerCase();
        const active = this.MembershipService.BaseParameter.Active;
        this.MembershipService.List = this.MembershipService.ListFilter.filter(
          employee => (!query || [employee.UserName, employee.Name, employee.Display, employee.CategoryHRMPhongBanName].some(value => (value || '').toLowerCase().includes(query))) && (active == null || employee.Active === active)); const firstEmployee = this.MembershipService.List[0]; if (firstEmployee) { this.selectEmployee(firstEmployee); }
        else { this.MembershipService.BaseParameter.BaseModel = new Membership(); }
      }, () => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => { this.MembershipService.IsShowLoading = false; });
  }
  selectEmployee(employee: Membership): void {
    this.MembershipService.BaseParameter.BaseModel = employee;
  }

  openCompensationExcelModal(): void {
    const dialogConfig = new MatDialogConfig();
    dialogConfig.width = environment.DialogConfigWidth;
    dialogConfig.maxWidth = '95vw';
    dialogConfig.maxHeight = '95vh';
    dialogConfig.panelClass = 'salary-import-dialog-panel';
    this.Dialog.open(MembershipLuongVaPhuCapModalComponent, dialogConfig);
  }
  MembershipAdd(): void {
    this.MembershipService.BaseParameter.ID = 0;
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.GetByIDAsync().subscribe((res) => {
      this.MembershipService.BaseParameter.BaseModel = (res as BaseResult).BaseModel || new Membership();
      this.MembershipService.BaseParameter.BaseModel.CompanyID = this.MembershipService.BaseParameter.CompanyID;
      this.MembershipService.BaseParameter.BaseModel.IsOffice = false;
      this.MembershipService.BaseParameter.BaseModel.Active = false;
    },
      () => { },
      () => { this.MembershipService.IsShowLoading = false; });
  }
  MembershipSave(): void {
    this.MembershipService.BaseParameter.Action = 2;
    this.MembershipService.BaseParameter.BaseModel.CompanyID = this.MembershipService.BaseParameter.CompanyID;
    this.MembershipService.BaseParameter.BaseModel.IsOffice = false;
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.Save2026Async().subscribe((res) => {
      this.MembershipService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
      this.NotificationService.warn(environment.SaveSuccess); this.MembershipSearch();
    },
      () => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => { this.MembershipService.IsShowLoading = false; });
  }
  MembershipDelete(): void {
    const employee = this.MembershipService.BaseParameter.BaseModel;
    if (!employee || !employee.ID) { return; }
    this.MembershipService.BaseParameter.ID = employee.ID;
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.RemoveAsync().subscribe(() => {
      this.NotificationService.warn(environment.DeleteSuccess);
      this.MembershipService.BaseParameter.BaseModel = new Membership();
      this.MembershipSearch();
    },
      () => { this.NotificationService.warn(environment.DeleteNotSuccess); },
      () => { this.MembershipService.IsShowLoading = false; });
  }
}
