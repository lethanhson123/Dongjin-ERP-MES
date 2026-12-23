import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { MembershipMenuGroup } from 'src/app/shared/ERP/MembershipMenuGroup.model';
import { MembershipMenuGroupService } from 'src/app/shared/ERP/MembershipMenuGroup.service';

import { MembershipMenuGroupModalComponent } from '../membership-menu-group-modal/membership-menu-group-modal.component';

@Component({
  selector: 'app-membership-menu-group',
  templateUrl: './membership-menu-group.component.html',
  styleUrls: ['./membership-menu-group.component.css']
})
export class MembershipMenuGroupComponent implements OnInit {

  @ViewChild('MembershipMenuGroupSort') MembershipMenuGroupSort: MatSort;
  @ViewChild('MembershipMenuGroupPaginator') MembershipMenuGroupPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public MembershipMenuGroupService: MembershipMenuGroupService,

  ) {
  }

  ngOnInit(): void {

  }
  ngAfterViewInit() {
    setTimeout(() => this.MembershipSearch());
  }
  ngOnDestroy(): void {

  }

  MembershipSearch() {
    this.MembershipMenuGroupService.SearchGetAllToListAsync(this.MembershipMenuGroupSort, this.MembershipMenuGroupPaginator);
  }
  Add() {
    const element = new MembershipMenuGroup();
    element.ID = environment.InitializationNumber;
    element.Active = true;
    this.MembershipMenuGroupService.BaseParameter.BaseModel = element;
    this.MembershipModal(element);
  }
  MembershipModal(element: MembershipMenuGroup) {
    this.MembershipMenuGroupService.BaseParameter.BaseModel = element;
    const dialogConfig = new MatDialogConfig();
    dialogConfig.disableClose = true;
    dialogConfig.autoFocus = true;
    dialogConfig.width = environment.DialogConfigWidth;
    const dialog = this.Dialog.open(MembershipMenuGroupModalComponent, dialogConfig);
    dialog.afterClosed().subscribe(() => {
      this.MembershipSearch();
    });
  }
  MembershipMenuGroupRowClick(element: MembershipMenuGroup, event: MouseEvent) {
    const clickedElement = event.target as HTMLElement;
    if (clickedElement.closest('a, button, input, label')) {
      return;
    }

    this.MembershipModal(element);
  }
  MembershipMenuGroupCopy(element: MembershipMenuGroup, event: MouseEvent) {
    event.stopPropagation();
    if (this.MembershipMenuGroupService.IsShowLoading) {
      return;
    }

    this.MembershipMenuGroupService.BaseParameter.BaseModel = element;
    this.MembershipMenuGroupService.Initialization();
    this.MembershipMenuGroupService.BaseParameter.UpdateUserCode = localStorage.getItem(environment.UserName);
    this.MembershipMenuGroupService.BaseParameter.UpdateUserName = localStorage.getItem(environment.FullName);
    this.MembershipMenuGroupService.IsShowLoading = true;

    let shouldRefreshGroupList = false;
    this.MembershipMenuGroupService.CopyGroupAsync().subscribe(
      res => {
        const result = res as BaseResult;
        if (result.StatusCode !== 200 || !result.BaseModel || (result.Count || 0) <= 0) {
          this.NotificationService.warn(result.Message || environment.SaveNotSuccess);
          return;
        }

        shouldRefreshGroupList = true;
        this.NotificationService.warn(result.Message || environment.SaveSuccess);
      },
      error => {
        this.MembershipMenuGroupService.IsShowLoading = false;
        const errorMessage = error?.error?.Message || error?.error?.message || environment.SaveNotSuccess;
        this.NotificationService.warn(errorMessage);
      },
      () => {
        this.MembershipMenuGroupService.IsShowLoading = false;
        if (shouldRefreshGroupList) {
          this.MembershipSearch();
        }
      }
    );
  }
  MembershipMenuGroupActiveChange(element: MembershipMenuGroup, event?: any) {
    const previousActive = element.Active;
    if (event) {
      element.Active = event.target.checked;
    }

    this.MembershipMenuGroupService.BaseParameter.BaseModel = element;
    this.MembershipMenuGroupService.IsShowLoading = true;
    this.MembershipMenuGroupService.SaveAsync().subscribe(
      res => {
        const result = res as BaseResult;
        if (result.StatusCode !== 200 || !result.BaseModel || (result.Count || 0) <= 0) {
          element.Active = previousActive;
          this.NotificationService.warn(result.Message || environment.SaveNotSuccess);
          return;
        }

        Object.assign(element, result.BaseModel);
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        element.Active = previousActive;
        const errorMessage = err?.error?.Message || err?.error?.message || environment.SaveNotSuccess;
        this.NotificationService.warn(errorMessage);
      },
      () => {
        this.MembershipMenuGroupService.IsShowLoading = false;
      }
    );
  }

}
