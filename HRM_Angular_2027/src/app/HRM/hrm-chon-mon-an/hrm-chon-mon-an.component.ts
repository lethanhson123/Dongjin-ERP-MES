import { Component, OnInit, Input, Output, EventEmitter } from '@angular/core';
import { Router } from '@angular/router';
import { HttpHeaders } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { MembershipService } from 'src/app/shared/ERP/Membership.service';
import { CategoryHRMSuatAn } from 'src/app/shared/ERP/CategoryHRMSuatAn.model';
import { CategoryHRMSuatAnService } from 'src/app/shared/ERP/CategoryHRMSuatAn.service';
import { HRMChamCongNhaAnService } from 'src/app/shared/ERP/HRMChamCongNhaAn.service';

@Component({
  selector: 'app-hrm-chon-mon-an',
  templateUrl: './hrm-chon-mon-an.component.html',
  styleUrls: ['./hrm-chon-mon-an.component.css'],
})
export class HRMChonMonAnComponent implements OnInit {
  @Input() Initialize = true;
  @Input() ShowHistoryButton = false;
  @Output() Saved = new EventEmitter<void>();
  private HasInitialized = false;
  SelectedCategoryHRMSuatAn: CategoryHRMSuatAn;
  IsSaving = false;

  constructor(
    public NotificationService: NotificationService,
    public MembershipService: MembershipService,
    public CategoryHRMSuatAnService: CategoryHRMSuatAnService,
    public HRMChamCongNhaAnService: HRMChamCongNhaAnService,
    private Router: Router,
  ) {}

  ngOnInit(): void {
    if (this.Initialize) {
      this.InitializeSelection();
    }
  }

  InitializeSelection() {
    if (this.HasInitialized) return;
    this.HasInitialized = true;
    const token = localStorage.getItem(environment.Token);
    this.MembershipService.Headers = new HttpHeaders();
    this.MembershipService.Headers = this.MembershipService.Headers.append('Authorization', 'Bearer ' + token);
    this.CategoryHRMSuatAnSearch();
  }

  CategoryHRMSuatAnSearch() {
    this.CategoryHRMSuatAnService.BaseParameter.Active = true;
    this.CategoryHRMSuatAnService.GetByActiveToListAsync().subscribe(
      (res) => {
        this.CategoryHRMSuatAnService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        if (this.CategoryHRMSuatAnService.ListFilter && this.CategoryHRMSuatAnService.ListFilter.length > 0) {
          const savedCategoryID = this.HRMChamCongNhaAnService.BaseParameter.BaseModel
            ? this.HRMChamCongNhaAnService.BaseParameter.BaseModel.ID
            : 0;
          this.SelectedCategoryHRMSuatAn =
            this.CategoryHRMSuatAnService.ListFilter.find((item) => item.ID === savedCategoryID) ||
            this.CategoryHRMSuatAnService.ListFilter[0];
        }
      },
      (err) => {},
    );
  }

  CategoryHRMSuatAnChange(categoryHRMSuatAn: CategoryHRMSuatAn) {
    this.SelectedCategoryHRMSuatAn = categoryHRMSuatAn;
  }

  ViewHistory(): void {
    this.Router.navigate(['/HRMChonMonAn']);
  }

  SaveSelection() {
    const user = this.MembershipService.BaseParameter.BaseModel;
    if (!this.SelectedCategoryHRMSuatAn || !user || !user.UserName || this.IsSaving) return;

    this.HRMChamCongNhaAnService.BaseParameter.UserName = user.UserName;
    this.HRMChamCongNhaAnService.BaseParameter.ID = this.SelectedCategoryHRMSuatAn.ID;
    this.HRMChamCongNhaAnService.BaseParameter.Active = false;
    this.IsSaving = true;
    this.HRMChamCongNhaAnService.SaveByUserName20261116Async().subscribe(
      (res) => {
        this.HRMChamCongNhaAnService.BaseResult = res as BaseResult;
        this.HRMChamCongNhaAnService.BaseParameter.BaseModel = this.HRMChamCongNhaAnService.BaseResult.BaseModel;
        this.NotificationService.warn(environment.SaveSuccess);
        this.Saved.emit();
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.IsSaving = false;
        this.HRMChamCongNhaAnService.IsShowLoading = false;
      },
    );
  }
}
