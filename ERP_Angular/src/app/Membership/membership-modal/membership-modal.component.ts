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

import { MembershipCompany } from 'src/app/shared/ERP/MembershipCompany.model';
import { MembershipCompanyService } from 'src/app/shared/ERP/MembershipCompany.service';

import { MembershipMenu } from 'src/app/shared/ERP/MembershipMenu.model';
import { MembershipMenuService } from 'src/app/shared/ERP/MembershipMenu.service';

import { MembershipDepartment } from 'src/app/shared/ERP/MembershipDepartment.model';
import { MembershipDepartmentService } from 'src/app/shared/ERP/MembershipDepartment.service';

import { MembershipApplication } from 'src/app/shared/ERP/MembershipApplication.model';
import { MembershipApplicationService } from 'src/app/shared/ERP/MembershipApplication.service';

import { CategoryDepartment } from 'src/app/shared/ERP/CategoryDepartment.model';
import { CategoryDepartmentService } from 'src/app/shared/ERP/CategoryDepartment.service';
import { CategoryPosition } from 'src/app/shared/ERP/CategoryPosition.model';
import { CategoryPositionService } from 'src/app/shared/ERP/CategoryPosition.service';
import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { Application } from 'src/app/shared/ERP/Application.model';
import { ApplicationService } from 'src/app/shared/ERP/Application.service';
import { MembershipMenuGroup } from 'src/app/shared/ERP/MembershipMenuGroup.model';
import { MembershipMenuGroupService } from 'src/app/shared/ERP/MembershipMenuGroup.service';
import { MembershipExternalRoleModel } from 'src/app/shared/ERP/MembershipExternalRoleModel.model';


@Component({
  selector: 'app-membership-modal',
  templateUrl: './membership-modal.component.html',
  styleUrls: ['./membership-modal.component.css']
})
export class MembershipModalComponent {

  @ViewChild('MembershipCompanySort') MembershipCompanySort: MatSort;
  @ViewChild('MembershipCompanyPaginator') MembershipCompanyPaginator: MatPaginator;

  @ViewChild('MembershipMenuSort') MembershipMenuSort: MatSort;
  @ViewChild('MembershipMenuPaginator') MembershipMenuPaginator: MatPaginator;

  @ViewChild('MembershipDepartmentSort') MembershipDepartmentSort: MatSort;
  @ViewChild('MembershipDepartmentPaginator') MembershipDepartmentPaginator: MatPaginator;

  @ViewChild('MembershipApplicationSort') MembershipApplicationSort: MatSort;
  @ViewChild('MembershipApplicationPaginator') MembershipApplicationPaginator: MatPaginator;

  IsMembershipMenuActiveAll: boolean = false;

  IsMembershipCompanyActiveAll: boolean = false;

  IsMembershipDepartmentActiveAll: boolean = false;

  IsMembershipApplicationActiveAll: boolean = false;

  PermissionGroupList: MembershipMenuGroup[] = [];

  ExternalRoleList: MembershipExternalRoleModel[] = [];
  ExternalRoleDataSource: MatTableDataSource<MembershipExternalRoleModel> = new MatTableDataSource<MembershipExternalRoleModel>([]);
  ExternalRoleDisplayColumns: string[] = ['RoleCode', 'RoleName', 'Active'];
  IsExternalRoleUpdating: boolean = false;
  @ViewChild('MembershipExternalRoleSort') MembershipExternalRoleSort: MatSort;
  @ViewChild('MembershipExternalRolePaginator') MembershipExternalRolePaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public DialogRef: MatDialogRef<MembershipModalComponent>,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public MembershipService: MembershipService,
    public MembershipCompanyService: MembershipCompanyService,
    public MembershipMenuService: MembershipMenuService,
    public MembershipDepartmentService: MembershipDepartmentService,
    public MembershipApplicationService: MembershipApplicationService,

    public CategoryDepartmentService: CategoryDepartmentService,
    public CategoryPositionService: CategoryPositionService,
    public CompanyService: CompanyService,
    public ApplicationService: ApplicationService,
    public MembershipMenuGroupService: MembershipMenuGroupService,

  ) {
    this.ApplicationSearch();
    this.CompanySearch();
    this.CategoryDepartmentSearch();
    this.CategoryPositionSearch();
    this.MembershipMenuSearch();
    this.MembershipCompanySearch();
    this.MembershipDepartmentSearch();
    this.MembershipApplicationSearch();
    this.PermissionGroupSearch();
  }
  ngOnInit(): void {
  }
  ngAfterViewInit() {
    setTimeout(() => this.GetByIDAsync());
  }
   ApplicationSearch() {
    this.MembershipService.IsShowLoading = true;
    this.ApplicationService.GetAllToListAsync().subscribe(
      (res) => {
        this.ApplicationService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));

        if (this.ApplicationService.ListFilter && this.ApplicationService.ListFilter.length > 0) {
          this.MembershipMenuService.BaseParameter.ApplicationID = this.ApplicationService.ListFilter[0].ID;   
          this.MembershipMenuSearch();       
        }
      },
      (err) => {},
      () => {
        this.MembershipService.IsShowLoading = false;
      },
    );
  }
  GetByIDAsync() {
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.BaseParameter.ID = this.MembershipService.BaseParameter.BaseModel.ID;
    this.MembershipService.GetByIDAsync().subscribe(
      res => {
        this.MembershipService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        if (this.MembershipService.BaseParameter.BaseModel.ID <= 0) {
          this.MembershipService.BaseParameter.BaseModel.Active = true;
        }
        this.PermissionGroupSearch();
        if (this.IsExternalRoleApplication()) {
          this.MembershipMenuSearch();
        }
      },
      err => {
      },
      () => {
        this.MembershipService.IsShowLoading = false;
      }
    );
  }
  PermissionGroupSearch() {
    const currentPermissionGroupID = this.MembershipService.BaseParameter.BaseModel.MembershipMenuGroupID;
    this.MembershipMenuGroupService.GetAllToListAsync().subscribe(
      res => {
        const groupList = ((res as BaseResult).List || []) as MembershipMenuGroup[];
        this.PermissionGroupList = groupList
          .filter(group => group.Active === true || group.ID === currentPermissionGroupID)
          .sort((first, second) => {
            const sortOrderDifference = (first.SortOrder || 0) - (second.SortOrder || 0);
            return sortOrderDifference !== 0
              ? sortOrderDifference
              : (first.Name || '').localeCompare(second.Name || '');
          });
      },
      err => {
        this.PermissionGroupList = [];
      }
    );
  }
  CompanySearch() {
    this.CompanyService.BaseParameter.Active = true;
    this.CompanyService.ComponentGetByActiveToListAsync(this.MembershipService);
  }
  CompanyChange() {
    this.CategoryDepartmentSearch();
  }
  CategoryDepartmentSearch() {
    this.CategoryDepartmentService.BaseParameter.CompanyID = this.MembershipService.BaseParameter.BaseModel.CompanyID;
    this.CategoryDepartmentService.ComponentGetByCompanyIDAndActiveToList(this.MembershipService);
  }
  CategoryPositionSearch() {
    this.CategoryPositionService.BaseParameter.Active = true;
    this.CategoryPositionService.ComponentGetByActiveToListAsync(this.MembershipService);
  }
  Close() {
    this.DialogRef.close();
  }
  Save() {
    const userName = this.MembershipService.BaseParameter.BaseModel?.UserName?.trim();
    if (!userName) {
      this.NotificationService.warn(environment.UserNameRequired);
      return;
    }

    this.MembershipService.BaseParameter.BaseModel.UserName = userName;
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.BaseResult.Message = environment.InitializationString;
    this.MembershipService.IsPasswordValidWithRegex().subscribe(
      res => {
        this.MembershipService.BaseResult = (res as BaseResult);
        let IsCheck = false;
        if (this.MembershipService.BaseResult) {
          if (this.MembershipService.BaseResult.Count > 0) {
            IsCheck = true;
            this.SaveSub();
          }
        }
        if (IsCheck == false) {
          this.MembershipService.BaseResult.Message = environment.IsPasswordValidWithRegex;
          this.NotificationService.warn(this.MembershipService.BaseResult.Message);
        }
      },
      err => {
      },
      () => {
        this.MembershipService.IsShowLoading = false;
      }
    );
  }
  SaveSub() {
    const isNewMembership = !this.MembershipService.BaseParameter.BaseModel?.ID
      || this.MembershipService.BaseParameter.BaseModel.ID <= 0;
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.SaveAsync().subscribe(
      res => {
        const result = res as BaseResult;
        this.MembershipService.BaseResult = result;
        if (result.StatusCode !== 200) {
          this.NotificationService.warn(result.Message || environment.SaveNotSuccess);
          return;
        }

        this.MembershipService.BaseParameter.BaseModel = result.BaseModel;
        this.NotificationService.warn(environment.SaveSuccess);
        if (isNewMembership) {
          this.Close();
          return;
        }

        this.MembershipCompanySearch();
        this.MembershipDepartmentSearch();
        this.MembershipApplicationSearch();
        this.MembershipMenuSearch();
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.MembershipService.IsShowLoading = false;
      }
    );
  }
  SavePasswordReset() {
    this.MembershipService.BaseParameter.IsComplete = true;
    this.SaveSub();
  }
  MembershipMenuCopy() {
    this.MembershipMenuService.CopyBySearchStringAsync().subscribe(
      res => {
        this.MembershipMenuSearch();
        this.MembershipCompanySearch();
        this.MembershipDepartmentSearch();
        this.MembershipApplicationSearch();
      },
      err => {
      },
      () => {
        this.MembershipService.IsShowLoading = false;
      }
    );
  }
  IsExternalRoleApplication(applicationID?: number): boolean {
    if (!applicationID) {
      applicationID = Number(this.MembershipMenuService.BaseParameter.ApplicationID);
    }
    return [14, 16, 18].includes(Number(applicationID));
  }

  MembershipMenuSearch() {
    const appID = Number(this.MembershipMenuService.BaseParameter.ApplicationID);

    // Xử lý nạp nhóm quyền cho 3 hệ thống ngoài (16: R&D, 14: MES DJG, 18: MES DJM)
    if (this.IsExternalRoleApplication(appID)) {
      if (this.MembershipMenuService.BaseParameter.SearchString && this.MembershipMenuService.BaseParameter.SearchString.length > 0) {
        const filterVal = this.MembershipMenuService.BaseParameter.SearchString.trim().toLowerCase();
        this.ExternalRoleDataSource.filter = filterVal;
        return;
      }

      this.MembershipService.IsShowLoading = true;
      this.MembershipMenuService.BaseParameter.ApplicationID = appID;
      this.MembershipMenuService.BaseParameter.UserName = this.MembershipService.BaseParameter.BaseModel?.UserName;

      this.MembershipMenuService.GetExternalRolesAsync().subscribe(
        res => {
          this.ExternalRoleList = ((res as BaseResult).List || []) as MembershipExternalRoleModel[];
          this.ExternalRoleDataSource = new MatTableDataSource(this.ExternalRoleList);
          this.ExternalRoleDataSource.sort = this.MembershipExternalRoleSort;
          this.ExternalRoleDataSource.paginator = this.MembershipExternalRolePaginator;
        },
        err => {
          this.ExternalRoleList = [];
          this.ExternalRoleDataSource = new MatTableDataSource([]);
        },
        () => {
          this.MembershipService.IsShowLoading = false;
        }
      );
      return;
    }

    if (this.MembershipMenuService.BaseParameter.SearchString.length > 0) {
      this.MembershipMenuService.BaseParameter.SearchString = this.MembershipMenuService.BaseParameter.SearchString.trim();
      if (this.MembershipMenuService.DataSource) {
        this.MembershipMenuService.DataSource.filter = this.MembershipMenuService.BaseParameter.SearchString.toLowerCase();
      }
    }
    else {
      this.MembershipService.IsShowLoading = true;
      this.MembershipMenuService.BaseParameter.ParentID = this.MembershipService.BaseParameter.BaseModel.ID;
      this.MembershipMenuService.GetByParentID_ApplicationIDToListAsync().subscribe(
        res => {
          this.MembershipMenuService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));;
          this.MembershipMenuService.DataSource = new MatTableDataSource(this.MembershipMenuService.List);
          this.MembershipMenuService.DataSource.sort = this.MembershipMenuSort;
          this.MembershipMenuService.DataSource.paginator = this.MembershipMenuPaginator;
        },
        err => {
        },
        () => {
          this.MembershipService.IsShowLoading = false;
        }
      );
    }
  }
  MembershipExternalRoleActiveChange(selectedRole: MembershipExternalRoleModel) {
    if (this.IsExternalRoleUpdating || !selectedRole.RoleID) {
      return;
    }

    const previousRole = this.ExternalRoleList.find(role => role.Active);
    if (previousRole?.RoleID === selectedRole.RoleID) {
      return;
    }

    this.ExternalRoleList.forEach(role => {
      role.Active = role.RoleID === selectedRole.RoleID;
    });
    this.ExternalRoleDataSource.data = this.ExternalRoleList;

    const currentApplicationID = Number(this.MembershipMenuService.BaseParameter.ApplicationID);
    const targetUserName = this.MembershipService.BaseParameter.BaseModel?.UserName;
    const targetFullName = this.MembershipService.BaseParameter.BaseModel?.Name;
    const updaterUserName = localStorage.getItem(environment.UserName) || '';
    this.MembershipMenuService.BaseParameter.ApplicationID = currentApplicationID;
    this.MembershipMenuService.BaseParameter.UserName = targetUserName;
    this.MembershipMenuService.BaseParameter.ID = selectedRole.RoleID;
    this.MembershipMenuService.BaseParameter.BaseModel = {
      Name: targetFullName,
      UpdateUserCode: updaterUserName
    };

    this.IsExternalRoleUpdating = true;
    this.MembershipService.IsShowLoading = true;
    this.MembershipMenuService.UpdateExternalRoleAsync().subscribe(
      response => {
        const result = response as BaseResult;
        if (result.StatusCode === 200) {
          this.NotificationService.success(result.Message || environment.SaveSuccess);
          return;
        }

        this.ExternalRoleList.forEach(role => {
          role.Active = role.RoleID === previousRole?.RoleID;
        });
        this.ExternalRoleDataSource.data = this.ExternalRoleList;
        this.NotificationService.warn(result.Message || environment.SaveNotSuccess);
      },
      error => {
        this.ExternalRoleList.forEach(role => {
          role.Active = role.RoleID === previousRole?.RoleID;
        });
        this.ExternalRoleDataSource.data = this.ExternalRoleList;
        this.IsExternalRoleUpdating = false;
        this.MembershipService.IsShowLoading = false;
        this.NotificationService.warn(error?.error?.Message || environment.SaveNotSuccess);
      },
      () => {
        this.IsExternalRoleUpdating = false;
        this.MembershipService.IsShowLoading = false;
      }
    );
  }
  MembershipCompanySearch() {
    if (this.MembershipCompanyService.BaseParameter.SearchString.length > 0) {
      this.MembershipCompanyService.BaseParameter.SearchString = this.MembershipCompanyService.BaseParameter.SearchString.trim();
      if (this.MembershipCompanyService.DataSource) {
        this.MembershipCompanyService.DataSource.filter = this.MembershipCompanyService.BaseParameter.SearchString.toLowerCase();
      }
    }
    else {
      this.MembershipService.IsShowLoading = true;
      this.MembershipCompanyService.BaseParameter.ParentID = this.MembershipService.BaseParameter.BaseModel.ID;
      this.MembershipCompanyService.GetByParentIDToListAsync().subscribe(
        res => {
          this.MembershipCompanyService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));;
          this.MembershipCompanyService.DataSource = new MatTableDataSource(this.MembershipCompanyService.List);
          this.MembershipCompanyService.DataSource.sort = this.MembershipCompanySort;
          this.MembershipCompanyService.DataSource.paginator = this.MembershipCompanyPaginator;
        },
        err => {
        },
        () => {
          this.MembershipService.IsShowLoading = false;
        }
      );
    }
  }
  MembershipDepartmentSearch() {
    if (this.MembershipDepartmentService.BaseParameter.SearchString.length > 0) {
      this.MembershipDepartmentService.BaseParameter.SearchString = this.MembershipDepartmentService.BaseParameter.SearchString.trim();
      if (this.MembershipDepartmentService.DataSource) {
        this.MembershipDepartmentService.DataSource.filter = this.MembershipDepartmentService.BaseParameter.SearchString.toLowerCase();
      }
    }
    else {
      this.MembershipService.IsShowLoading = true;
      this.MembershipDepartmentService.BaseParameter.ParentID = this.MembershipService.BaseParameter.BaseModel.ID;
      this.MembershipDepartmentService.GetByParentIDToListAsync().subscribe(
        res => {
          this.MembershipDepartmentService.List = (res as BaseResult).List.sort((a, b) => (a.CategoryDepartmentName > b.CategoryDepartmentName ? 1 : -1));;
          this.MembershipDepartmentService.DataSource = new MatTableDataSource(this.MembershipDepartmentService.List);
          this.MembershipDepartmentService.DataSource.sort = this.MembershipDepartmentSort;
          this.MembershipDepartmentService.DataSource.paginator = this.MembershipDepartmentPaginator;
        },
        err => {
        },
        () => {
          this.MembershipService.IsShowLoading = false;
        }
      );
    }
  }
  MembershipApplicationSearch() {
    if (this.MembershipApplicationService.BaseParameter.SearchString.length > 0) {
      this.MembershipApplicationService.BaseParameter.SearchString = this.MembershipApplicationService.BaseParameter.SearchString.trim();
      if (this.MembershipApplicationService.DataSource) {
        this.MembershipApplicationService.DataSource.filter = this.MembershipApplicationService.BaseParameter.SearchString.toLowerCase();
      }
    }
    else {
      this.MembershipService.IsShowLoading = true;
      this.MembershipApplicationService.BaseParameter.ParentID = this.MembershipService.BaseParameter.BaseModel.ID;
      this.MembershipApplicationService.GetByParentIDToListAsync().subscribe(
        res => {
          this.MembershipApplicationService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));;
          this.MembershipApplicationService.DataSource = new MatTableDataSource(this.MembershipApplicationService.List);
          this.MembershipApplicationService.DataSource.sort = this.MembershipApplicationSort;
          this.MembershipApplicationService.DataSource.paginator = this.MembershipApplicationPaginator;
        },
        err => {
        },
        () => {
          this.MembershipService.IsShowLoading = false;
        }
      );
    }
  }
  MembershipApplicationActiveChange(element: MembershipApplication) {
    this.MembershipService.IsShowLoading = true;
    this.MembershipApplicationService.BaseParameter.BaseModel = element;
    this.MembershipApplicationService.SaveAsync().subscribe(
      res => {
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.MembershipService.IsShowLoading = false;
      }
    );
  }
  MembershipApplicationActiveAllChange() {
    this.MembershipService.IsShowLoading = true;
    for (let i = 0; i < this.MembershipApplicationService.List.length; i++) {
      this.MembershipApplicationService.List[i].Active = this.IsMembershipApplicationActiveAll;
    }
    this.MembershipApplicationService.BaseParameter.List = this.MembershipApplicationService.List;
    this.MembershipApplicationService.SaveListAsync().subscribe(
      res => {
        //this.MembershipMenuSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.MembershipService.IsShowLoading = false;
      }
    );
  }
  MembershipMenuActiveChange(element: MembershipMenu) {
    this.MembershipService.IsShowLoading = true;
    this.MembershipMenuService.BaseParameter.BaseModel = element;
    this.MembershipMenuService.SaveAsync().subscribe(
      res => {
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.MembershipService.IsShowLoading = false;
      }
    );
  }
  MembershipMenuActiveAllChange() {
    this.MembershipService.IsShowLoading = true;
    for (let i = 0; i < this.MembershipMenuService.List.length; i++) {
      this.MembershipMenuService.List[i].Active = this.IsMembershipMenuActiveAll;
    }
    this.MembershipMenuService.BaseParameter.List = this.MembershipMenuService.List;
    this.MembershipMenuService.SaveListAsync().subscribe(
      res => {
        //this.MembershipMenuSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.MembershipService.IsShowLoading = false;
      }
    );
  }
  MembershipCompanyActiveChange(element: MembershipCompany) {
    this.MembershipService.IsShowLoading = true;
    this.MembershipCompanyService.BaseParameter.BaseModel = element;
    this.MembershipCompanyService.SaveAsync().subscribe(
      res => {
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.MembershipService.IsShowLoading = false;
      }
    );
  }
  MembershipCompanyActiveAllChange() {
    this.MembershipService.IsShowLoading = true;
    for (let i = 0; i < this.MembershipCompanyService.List.length; i++) {
      this.MembershipCompanyService.List[i].Active = this.IsMembershipCompanyActiveAll;
    }
    this.MembershipCompanyService.BaseParameter.List = this.MembershipCompanyService.List;
    this.MembershipCompanyService.SaveListAsync().subscribe(
      res => {
        //this.MembershipCompanySearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.MembershipService.IsShowLoading = false;
      }
    );
  }
  MembershipDepartmentActiveChange(element: MembershipDepartment) {
    this.MembershipService.IsShowLoading = true;
    this.MembershipDepartmentService.BaseParameter.BaseModel = element;
    this.MembershipDepartmentService.SaveAsync().subscribe(
      res => {
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.MembershipService.IsShowLoading = false;
      }
    );
  }
  MembershipDepartmentActiveAllChange() {
    this.MembershipService.IsShowLoading = true;
    for (let i = 0; i < this.MembershipDepartmentService.List.length; i++) {
      this.MembershipDepartmentService.List[i].Active = this.IsMembershipDepartmentActiveAll;
    }
    this.MembershipDepartmentService.BaseParameter.List = this.MembershipDepartmentService.List;
    this.MembershipDepartmentService.SaveListAsync().subscribe(
      res => {
        //this.MembershipCompanySearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.MembershipService.IsShowLoading = false;
      }
    );
  }
}
