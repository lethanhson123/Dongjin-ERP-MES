import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { MembershipMenuGroup } from 'src/app/shared/ERP/MembershipMenuGroup.model';
import { MembershipMenuGroupService } from 'src/app/shared/ERP/MembershipMenuGroup.service';
import { MembershipMenuGroupDetailService } from 'src/app/shared/ERP/MembershipMenuGroupDetail.service';
import { MembershipMenuGroupDetail } from 'src/app/shared/ERP/MembershipMenuGroupDetail.model';
import { MembershipMenuService } from 'src/app/shared/ERP/MembershipMenu.service';
import { MembershipExternalRoleModel } from 'src/app/shared/ERP/MembershipExternalRoleModel.model';
import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { CategoryDepartment } from 'src/app/shared/ERP/CategoryDepartment.model';
import { CategoryDepartmentService } from 'src/app/shared/ERP/CategoryDepartment.service';
import { Application } from 'src/app/shared/ERP/Application.model';
import { ApplicationService } from 'src/app/shared/ERP/Application.service';
import { CategoryMenu } from 'src/app/shared/ERP/CategoryMenu.model';
import { CategoryMenuService } from 'src/app/shared/ERP/CategoryMenu.service';

@Component({
  selector: 'app-membership-menu-group-modal',
  templateUrl: './membership-menu-group-modal.component.html',
  styleUrls: ['./membership-menu-group-modal.component.css']
})
export class MembershipMenuGroupModalComponent implements OnInit {
  @ViewChild('MembershipCompanySort') MembershipCompanySort: MatSort;
  @ViewChild('MembershipCompanyPaginator') MembershipCompanyPaginator: MatPaginator;
  @ViewChild('MembershipDepartmentSort') MembershipDepartmentSort: MatSort;
  @ViewChild('MembershipDepartmentPaginator') MembershipDepartmentPaginator: MatPaginator;
  @ViewChild('MembershipApplicationSort') MembershipApplicationSort: MatSort;
  @ViewChild('MembershipApplicationPaginator') MembershipApplicationPaginator: MatPaginator;
  @ViewChild('MembershipMenuSort') MembershipMenuSort: MatSort;
  @ViewChild('MembershipMenuPaginator') MembershipMenuPaginator: MatPaginator;
  @ViewChild('MembershipExternalRoleSort') MembershipExternalRoleSort: MatSort;
  @ViewChild('MembershipExternalRolePaginator') MembershipExternalRolePaginator: MatPaginator;

  GroupModel: MembershipMenuGroup = new MembershipMenuGroup();
  MenuApplicationID = environment.InitializationNumber;
  IsLoading = false;
  IsExternalRolePermissionsLoaded = false;
  // Đếm số request đang chạy để chỉ tắt loading khi tất cả hoàn tất.
  private pendingRequestCount = 0;

  IsMembershipCompanyActiveAll = false;
  IsMembershipDepartmentActiveAll = false;
  IsMembershipApplicationActiveAll = false;
  IsMembershipMenuActiveAll = false;

  CompanyList: Company[] = [];
  CompanyPermissionActiveIDs = new Set<number>();
  DepartmentList: CategoryDepartment[] = [];
  DepartmentPermissionActiveIDs = new Set<number>();
  ApplicationList: Application[] = [];
  ApplicationPermissionActiveIDs = new Set<number>();
  // Danh sách riêng cho dropdown Menu: lấy tất cả Application (không lọc Active)
  // giống màn hình Membership, để xem/cấp quyền Menu cho mọi ứng dụng.
  MenuApplicationList: Application[] = [];
  MenuList: CategoryMenu[] = [];
  MenuPermissionActiveIDs = new Set<number>();

  CompanyDataSource = new MatTableDataSource<Company>([]);
  DepartmentDataSource = new MatTableDataSource<CategoryDepartment>([]);
  ApplicationDataSource = new MatTableDataSource<Application>([]);
  MenuDataSource = new MatTableDataSource<CategoryMenu>([]);

  CompanyColumns = ['Name', 'Active'];
  DepartmentColumns = ['Name', 'Active'];
  ApplicationColumns = ['Name', 'Active'];
  MenuColumns = ['Display', 'Name', 'Active'];
  ExternalRoleList: MembershipExternalRoleModel[] = [];
  ExternalRoleDataSource = new MatTableDataSource<MembershipExternalRoleModel>([]);
  ExternalRoleColumns = ['RoleCode', 'RoleName', 'Active'];
  ExternalRoleByApplication = new Map<number, MembershipExternalRoleModel>();

  constructor(
    public Dialog: MatDialog,
    public DialogRef: MatDialogRef<MembershipMenuGroupModalComponent>,
    public NotificationService: NotificationService,
    public MembershipMenuGroupService: MembershipMenuGroupService,
    public MembershipMenuGroupDetailService: MembershipMenuGroupDetailService,
    public MembershipMenuService: MembershipMenuService,
    public CompanyService: CompanyService,
    public CategoryDepartmentService: CategoryDepartmentService,
    public ApplicationService: ApplicationService,
    public CategoryMenuService: CategoryMenuService,
  ) {
  }

  ngOnInit() {
    this.GroupModel = this.MembershipMenuGroupService.BaseParameter.BaseModel as MembershipMenuGroup || new MembershipMenuGroup();
    this.loadCatalogs();
  }

  ngAfterViewInit() {
    this.bindCompany();
    this.bindDepartment();
    this.bindApplication();
    this.bindMenu();
  }

  beginRequest() {
    this.pendingRequestCount++;
    this.IsLoading = true;
  }

  endRequest() {
    this.pendingRequestCount = Math.max(0, this.pendingRequestCount - 1);
    if (this.pendingRequestCount === 0) {
      this.IsLoading = false;
    }
  }

  loadCatalogs() {
    this.CompanyService.BaseParameter.Active = true;
    this.CategoryDepartmentService.BaseParameter.Active = true;
    this.ApplicationService.BaseParameter.Active = true;

    this.loadCompanyPermissions();
    this.loadDepartmentPermissions();
    this.loadApplicationPermissions();
    this.loadMenuPermissions();
    this.loadExternalRolePermissions();

    this.beginRequest();
    this.CompanyService.GetByActiveToListAsync().subscribe(res => {
      this.CompanyList = this.prepareCatalog((res as BaseResult).List || [], this.CompanyPermissionActiveIDs);
      this.bindCompany();
    }).add(() => this.endRequest());
    this.beginRequest();
    this.CategoryDepartmentService.GetByActiveToListAsync().subscribe(res => {
      this.DepartmentList = this.prepareCatalog((res as BaseResult).List || [], this.DepartmentPermissionActiveIDs);
      this.sortDepartmentListByDisplayName();
      this.bindDepartment();
    }).add(() => this.endRequest());
    this.beginRequest();
    this.ApplicationService.GetByActiveToListAsync().subscribe(res => {
      this.ApplicationList = this.prepareCatalog((res as BaseResult).List || [], this.ApplicationPermissionActiveIDs);
      this.bindApplication();
    }).add(() => this.endRequest());
    // Dropdown Menu lấy tất cả Application (không lọc Active) giống màn hình Membership.
    this.beginRequest();
    this.ApplicationService.GetAllToListAsync().subscribe(res => {
      const applicationList = ((res as BaseResult).List || [])
        .sort((first, second) => (first.SortOrder || 0) - (second.SortOrder || 0));
      this.MenuApplicationList = applicationList;
      if (this.MenuApplicationList.length > 0) {
        this.MenuApplicationID = this.MenuApplicationList[0].ID;
        this.loadMenus();
      }
    }).add(() => this.endRequest());
  }

  loadCompanyPermissions() {
    this.CompanyPermissionActiveIDs = new Set<number>();

    if (!this.GroupModel.ID || this.GroupModel.ID <= 0) {
      return;
    }

    this.MembershipMenuGroupDetailService.BaseParameter.BaseModel.ParentID = this.GroupModel.ID;
    this.beginRequest();
    this.MembershipMenuGroupDetailService.GetCompanyPermissionByParentIDToListAsync().subscribe(res => {
      const companyPermissionList = (res as BaseResult).List || [];
      this.CompanyPermissionActiveIDs = new Set(
        companyPermissionList
          .filter(detail => detail.Active === true && detail.CompanyID != null)
          .map(detail => detail.CompanyID as number)
      );
      this.CompanyList.forEach(company => {
        company.Active = this.CompanyPermissionActiveIDs.has(company.ID as number);
      });
      this.bindCompany();
    }).add(() => this.endRequest());
  }

  loadDepartmentPermissions() {
    this.DepartmentPermissionActiveIDs = new Set<number>();

    if (!this.GroupModel.ID || this.GroupModel.ID <= 0) {
      return;
    }

    this.MembershipMenuGroupDetailService.BaseParameter.BaseModel.ParentID = this.GroupModel.ID;
    this.beginRequest();
    this.MembershipMenuGroupDetailService.GetDepartmentPermissionByParentIDToListAsync().subscribe(res => {
      const departmentPermissionList = (res as BaseResult).List || [];
      this.DepartmentPermissionActiveIDs = new Set(
        departmentPermissionList
          .filter(detail => detail.Active === true && detail.CategoryDepartmentID != null)
          .map(detail => detail.CategoryDepartmentID as number)
      );
      this.DepartmentList.forEach(department => {
        department.Active = this.DepartmentPermissionActiveIDs.has(department.ID as number);
      });
      this.bindDepartment();
    }).add(() => this.endRequest());
  }

  loadApplicationPermissions() {
    this.ApplicationPermissionActiveIDs = new Set<number>();

    if (!this.GroupModel.ID || this.GroupModel.ID <= 0) {
      return;
    }

    this.MembershipMenuGroupDetailService.BaseParameter.BaseModel.ParentID = this.GroupModel.ID;
    this.beginRequest();
    this.MembershipMenuGroupDetailService.GetApplicationPermissionByParentIDToListAsync().subscribe(res => {
      const applicationPermissionList = (res as BaseResult).List || [];
      this.ApplicationPermissionActiveIDs = new Set(
        applicationPermissionList
          .filter(detail => detail.Active === true && detail.ApplicationID != null)
          .map(detail => detail.ApplicationID as number)
      );
      this.ApplicationList.forEach(application => {
        application.Active = this.ApplicationPermissionActiveIDs.has(application.ID as number);
      });
      this.bindApplication();
    }).add(() => this.endRequest());
  }

  loadMenuPermissions() {
    this.MenuPermissionActiveIDs = new Set<number>();

    if (!this.GroupModel.ID || this.GroupModel.ID <= 0) {
      return;
    }

    this.MembershipMenuGroupDetailService.BaseParameter.BaseModel.ParentID = this.GroupModel.ID;
    this.beginRequest();
    this.MembershipMenuGroupDetailService.GetMenuPermissionByParentIDToListAsync().subscribe(res => {
      const menuPermissionList = (res as BaseResult).List || [];
      this.MenuPermissionActiveIDs = new Set(
        menuPermissionList
          .filter(detail => detail.Active === true && detail.CategoryMenuID != null)
          .map(detail => detail.CategoryMenuID as number)
      );
      this.MenuList.forEach(menu => {
        menu.Active = this.MenuPermissionActiveIDs.has(menu.ID as number);
      });
      this.bindMenu();
    }).add(() => this.endRequest());
  }

  loadExternalRolePermissions() {
    if (!this.GroupModel.ID || this.GroupModel.ID <= 0) {
      this.IsExternalRolePermissionsLoaded = true;
      return;
    }

    this.IsExternalRolePermissionsLoaded = false;
    this.MembershipMenuGroupDetailService.BaseParameter.BaseModel.ParentID = this.GroupModel.ID;
    this.beginRequest();
    this.MembershipMenuGroupDetailService.GetExternalRolePermissionByParentIDToListAsync().subscribe(res => {
      const result = res as BaseResult;
      if (result.StatusCode !== 200) {
        this.NotificationService.warn(result.Message || environment.SaveNotSuccess);
        return;
      }

      this.ExternalRoleByApplication.clear();
      const externalRolePermissionList = (result.List || []) as MembershipMenuGroupDetail[];
      externalRolePermissionList.forEach(detail => {
        if (detail.ApplicationID == null || detail.RoleID == null) {
          return;
        }

        this.ExternalRoleByApplication.set(Number(detail.ApplicationID), {
          RoleID: Number(detail.RoleID),
          RoleCode: detail.Code,
          RoleName: detail.RoleName,
          Active: true
        });
      });
      this.IsExternalRolePermissionsLoaded = true;
      this.applyExternalRoleSelectionToList();
    }, error => {
      this.NotificationService.warn(error?.error?.Message || error?.error?.message || environment.SaveNotSuccess);
    }).add(() => this.endRequest());
  }

  // Ghi trạng thái tick hiện tại của MenuList vào set chung, để chuyển dropdown
  // Application khác không làm mất các Menu đã chọn trước đó.
  applyMenuListToPermissionSet() {
    this.MenuList.forEach(menu => {
      if (menu.ID == null) {
        return;
      }
      if (menu.Active === true) {
        this.MenuPermissionActiveIDs.add(menu.ID as number);
      } else {
        this.MenuPermissionActiveIDs.delete(menu.ID as number);
      }
    });
  }

  loadMenus() {
    this.applyMenuListToPermissionSet();

    if (!this.MenuApplicationID) {
      this.MenuList = [];
      this.bindMenu();
      return;
    }

    if (this.IsExternalRoleApplication(this.MenuApplicationID)) {
      this.loadExternalRoles();
      return;
    }

    this.CategoryMenuService.BaseParameter.ApplicationID = this.MenuApplicationID;
    this.CategoryMenuService.GetByApplicationIDToListAsync().subscribe(res => {
      this.MenuList = this.prepareCatalog((res as BaseResult).List || [], this.MenuPermissionActiveIDs);
      this.bindMenu();
    });
  }

  IsExternalRoleApplication(applicationID: number): boolean {
    return [14, 16, 18].includes(Number(applicationID));
  }

  loadExternalRoles() {
    this.MembershipMenuService.BaseParameter.ApplicationID = Number(this.MenuApplicationID);
    this.MembershipMenuService.BaseParameter.UserName = undefined;
    this.beginRequest();
    this.MembershipMenuService.GetExternalRolesAsync().subscribe(res => {
      const result = res as BaseResult;
      if (result.StatusCode !== 200) {
        this.ExternalRoleList = [];
        this.NotificationService.warn(result.Message || environment.SaveNotSuccess);
        return;
      }

      this.ExternalRoleList = (result.List || []) as MembershipExternalRoleModel[];
      const selectedRole = this.ExternalRoleByApplication.get(Number(this.MenuApplicationID));
      this.ExternalRoleList.forEach(role => {
        role.Active = role.RoleID === selectedRole?.RoleID;
      });
      this.ExternalRoleDataSource = new MatTableDataSource(this.ExternalRoleList);
      this.ExternalRoleDataSource.sort = this.MembershipExternalRoleSort;
      this.ExternalRoleDataSource.paginator = this.MembershipExternalRolePaginator;
      this.updateAllStates();
    }, error => {
      this.ExternalRoleList = [];
      this.ExternalRoleDataSource = new MatTableDataSource([]);
      this.NotificationService.warn(error?.error?.Message || error?.error?.message || environment.SaveNotSuccess);
    }).add(() => this.endRequest());
  }

  ExternalRoleActiveChange(selectedRole: MembershipExternalRoleModel) {
    const applicationID = Number(this.MenuApplicationID);
    if (selectedRole.RoleID == null) {
      return;
    }

    this.ExternalRoleList.forEach(role => {
      role.Active = role.RoleID === selectedRole.RoleID;
    });
    this.ExternalRoleByApplication.set(applicationID, selectedRole);
  }

  private applyExternalRoleSelectionToList() {
    const selectedRole = this.ExternalRoleByApplication.get(Number(this.MenuApplicationID));
    this.ExternalRoleList.forEach(role => {
      role.Active = role.RoleID === selectedRole?.RoleID;
    });
  }

  sortCatalog<T extends { SortOrder?: number }>(items: T[]): T[] {
    return items.sort((first, second) => (first.SortOrder || 0) - (second.SortOrder || 0));
  }

  // Tên Department hiển thị đồng bộ với Membership và tên lưu trong quyền:
  // CompanyName - ParentName - Name (bỏ phần rỗng).
  getDepartmentDisplayName(department: CategoryDepartment): string {
    const nameParts = [department.CompanyName, department.ParentName, department.Name];
    return nameParts.filter(part => part && part.trim().length > 0).join('-');
  }

  // Membership sắp Department theo tên đầy đủ, không theo SortOrder.
  sortDepartmentListByDisplayName() {
    this.DepartmentList = this.DepartmentList.sort((first, second) =>
      this.getDepartmentDisplayName(first) > this.getDepartmentDisplayName(second) ? 1 : -1);
  }

  prepareCatalog<T extends { ID?: number; Active?: boolean; SortOrder?: number }>(items: T[], activeIDs?: Set<number>): T[] {
    return this.sortCatalog(items.filter(item => item.Active !== false).map(item => {
      item.Active = activeIDs?.has(item.ID as number) ?? false;
      return item;
    }));
  }

  bindCompany() { this.CompanyDataSource = new MatTableDataSource(this.CompanyList); this.CompanyDataSource.sort = this.MembershipCompanySort; this.CompanyDataSource.paginator = this.MembershipCompanyPaginator; this.updateAllStates(); }
  bindDepartment() { this.DepartmentDataSource = new MatTableDataSource(this.DepartmentList); this.DepartmentDataSource.sort = this.MembershipDepartmentSort; this.DepartmentDataSource.paginator = this.MembershipDepartmentPaginator; this.updateAllStates(); }
  bindApplication() { this.ApplicationDataSource = new MatTableDataSource(this.ApplicationList); this.ApplicationDataSource.sort = this.MembershipApplicationSort; this.ApplicationDataSource.paginator = this.MembershipApplicationPaginator; this.updateAllStates(); }
  bindMenu() { this.MenuDataSource = new MatTableDataSource(this.MenuList); this.MenuDataSource.sort = this.MembershipMenuSort; this.MenuDataSource.paginator = this.MembershipMenuPaginator; this.updateAllStates(); }

  toggleAll(items: Array<{ Active?: boolean }>, active: boolean) {
    items.forEach(item => item.Active = active);
    this.updateAllStates();
  }

  updateAllStates() {
    this.IsMembershipCompanyActiveAll = this.isEveryItemActive(this.CompanyList);
    this.IsMembershipDepartmentActiveAll = this.isEveryItemActive(this.DepartmentList);
    this.IsMembershipApplicationActiveAll = this.isEveryItemActive(this.ApplicationList);
    this.IsMembershipMenuActiveAll = this.isEveryItemActive(this.MenuList);
  }

  private isEveryItemActive(items: Array<{ Active?: boolean }>): boolean {
    return items.length > 0 && items.every(item => item.Active === true);
  }

  save() {
    if (!this.IsExternalRolePermissionsLoaded) {
      this.NotificationService.warn('Chưa tải được nhóm quyền đã lưu. Vui lòng thử lại trước khi lưu.');
      return;
    }

    const groupName = (this.GroupModel.Name || '').trim();
    this.GroupModel.Name = groupName;

    if (!groupName) {
      this.NotificationService.warn('Tên group là bắt buộc.');
      return;
    }

    this.MembershipMenuGroupService.BaseParameter.BaseModel = this.GroupModel;
    this.MembershipMenuGroupService.BaseParameter.ListID = this.CompanyList
      .filter(company => company.Active === true && company.ID != null)
      .map(company => company.ID as number);
    this.MembershipMenuGroupService.BaseParameter.ListID01 = this.DepartmentList
      .filter(department => department.Active === true && department.ID != null)
      .map(department => department.ID as number);
    this.MembershipMenuGroupService.BaseParameter.ListID02 = this.ApplicationList
      .filter(application => application.Active === true && application.ID != null)
      .map(application => application.ID as number);
    this.applyMenuListToPermissionSet();
    this.MembershipMenuGroupService.BaseParameter.ListID03 = Array.from(this.MenuPermissionActiveIDs);
    this.MembershipMenuGroupService.Initialization();
    const externalRolePermissions = Array.from(this.ExternalRoleByApplication.entries())
      .map(([applicationID, role]) => {
        const application = this.MenuApplicationList.find(item => Number(item.ID) === applicationID);
        return Object.assign(new MembershipMenuGroupDetail(), {
          ApplicationID: applicationID,
          ApplicationName: application?.Name,
          RoleID: role.RoleID,
          RoleName: role.RoleName,
          Code: role.RoleCode,
          Active: true
        });
      });

    this.beginRequest();
    this.MembershipMenuGroupService.SaveWithPermissionsAsync(externalRolePermissions).subscribe(
      res => {
        const result = res as BaseResult;
        if (result.StatusCode !== 200 || !result.BaseModel || (result.Count || 0) <= 0) {
          this.NotificationService.warn(result.Message || environment.SaveNotSuccess);
          return;
        }

        this.GroupModel = result.BaseModel as MembershipMenuGroup;
        this.MembershipMenuGroupService.BaseParameter.BaseModel = this.GroupModel;
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        const errorMessage = err?.error?.Message || err?.error?.message || environment.SaveNotSuccess;
        this.NotificationService.warn(errorMessage);
      }
    ).add(() => this.endRequest());
  }

  close() { this.DialogRef.close(); }
}
