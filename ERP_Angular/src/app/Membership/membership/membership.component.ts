import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { Membership } from 'src/app/shared/ERP/Membership.model';
import { MembershipService } from 'src/app/shared/ERP/Membership.service';

import { MembershipApplication } from 'src/app/shared/ERP/MembershipApplication.model';
import { MembershipApplicationService } from 'src/app/shared/ERP/MembershipApplication.service';

import { MembershipMenu } from 'src/app/shared/ERP/MembershipMenu.model';
import { MembershipMenuService } from 'src/app/shared/ERP/MembershipMenu.service';

import { MembershipCompany } from 'src/app/shared/ERP/MembershipCompany.model';
import { MembershipCompanyService } from 'src/app/shared/ERP/MembershipCompany.service';

import { MembershipDepartment } from 'src/app/shared/ERP/MembershipDepartment.model';
import { MembershipDepartmentService } from 'src/app/shared/ERP/MembershipDepartment.service';

import { MembershipModalComponent } from '../membership-modal/membership-modal.component';

@Component({
  selector: 'app-membership',
  templateUrl: './membership.component.html',
  styleUrls: ['./membership.component.css'],
})
export class MembershipComponent {
  @ViewChild('MembershipSort') MembershipSort: MatSort;
  @ViewChild('MembershipPaginator') MembershipPaginator: MatPaginator;

  URLTemplate: string;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public MembershipService: MembershipService,
    public MembershipApplicationService: MembershipApplicationService,
    public MembershipMenuService: MembershipMenuService,
    public MembershipDepartmentService: MembershipDepartmentService,
    public MembershipCompanyService: MembershipCompanyService,
  ) {
    this.URLTemplate = this.MembershipService.APIRootURL + 'Download/Membership2026.xlsx';
  }

  ngOnInit(): void {}
  ngAfterViewInit() {
    setTimeout(() => this.MembershipSearch());
  }
  ngOnDestroy(): void {}

  MembershipChange(event, files: FileList) {
    if (files) {
      this.MembershipService.FileToUpload = files;
      this.MembershipService.BaseParameter.Event = event;
    }
  }

  Save20260721() {
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.SaveAndUploadFile20260721Async().subscribe(
      (res) => {
        this.NotificationService.warn(environment.SaveSuccess);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.MembershipService.IsShowLoading = false;
      },
    );
  }

  MembershipSearch() {
    this.MembershipService.Search(this.MembershipSort, this.MembershipPaginator);
  }
  Add() {
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.BaseParameter.ID = environment.InitializationNumber;
    this.MembershipService.GetByIDAsync().subscribe(
      (res) => {
        this.MembershipService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.MembershipService.BaseParameter.BaseModel.Active = true;
        this.MembershipModal(this.MembershipService.BaseParameter.BaseModel);
      },
      (err) => {},
      () => {
        this.MembershipService.IsShowLoading = false;
      },
    );
  }
  MembershipModal(element: Membership) {
    this.MembershipService.BaseParameter.BaseModel = element;
    const dialogConfig = new MatDialogConfig();
    dialogConfig.disableClose = true;
    dialogConfig.autoFocus = true;
    dialogConfig.width = environment.DialogConfigWidth;
    const dialog = this.Dialog.open(MembershipModalComponent, dialogConfig);
    dialog.afterClosed().subscribe(() => {
      this.MembershipSearch();
    });
  }

  CreateAutoAsync() {
    this.MembershipCompanyCreateAutoAsync();
    this.MembershipDepartmentCreateAutoAsync();
    this.MembershipMenuCreateAutoAsync();
    this.MembershipApplicationCreateAutoAsync();
  }
  MembershipMenuCreateAutoAsync() {
    this.MembershipService.IsShowLoading = true;
    this.MembershipMenuService.CreateAutoAsync().subscribe(
      (res) => {},
      (err) => {},
      () => {
        this.MembershipService.IsShowLoading = false;
      },
    );
  }
  MembershipApplicationCreateAutoAsync() {
    this.MembershipService.IsShowLoading = true;
    this.MembershipApplicationService.CreateAutoAsync().subscribe(
      (res) => {},
      (err) => {},
      () => {
        this.MembershipService.IsShowLoading = false;
      },
    );
  }
  MembershipDepartmentCreateAutoAsync() {
    this.MembershipService.IsShowLoading = true;
    this.MembershipDepartmentService.CreateAutoAsync().subscribe(
      (res) => {},
      (err) => {},
      () => {
        this.MembershipService.IsShowLoading = false;
      },
    );
  }
  MembershipCompanyCreateAutoAsync() {
    this.MembershipService.IsShowLoading = true;
    this.MembershipCompanyService.CreateAutoAsync().subscribe(
      (res) => {},
      (err) => {},
      () => {
        this.MembershipService.IsShowLoading = false;
      },
    );
  }
}
