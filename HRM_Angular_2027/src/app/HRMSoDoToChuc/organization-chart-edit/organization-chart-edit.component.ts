import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { TableColumnFilterComponent } from 'src/app/table-column-filter/table-column-filter.component';
import { ColumnFilterOption, ColumnFilterValue } from 'src/app/table-column-filter/column-filter-option.model';
import { PageEvent } from '@angular/material/paginator';
import { Sort } from '@angular/material/sort';
import { Subject, Subscription } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { CategoryHRMCapDoToChuc } from 'src/app/shared/ERP/CategoryHRMCapDoToChuc.model';
import { CategoryHRMCapDoToChucService } from 'src/app/shared/ERP/CategoryHRMCapDoToChuc.service';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { Membership } from 'src/app/shared/ERP/Membership.model';
import { OrganizationChartMember } from 'src/app/shared/ERP/OrganizationChartMember.model';
import { MembershipService } from 'src/app/shared/ERP/Membership.service';
import { LanguageService } from 'src/app/shared/Language.service';
import { environment } from 'src/environments/environment';

@Component({
  selector: 'app-organization-chart-edit',
  templateUrl: './organization-chart-edit.component.html',
  styleUrls: ['./organization-chart-edit.component.css']
})
export class OrganizationChartEditComponent implements OnInit, OnDestroy {
  @ViewChild('DepartmentTableColumnFilter') DepartmentFilterComponent?: TableColumnFilterComponent;

  displayedColumns = ['No', 'UserName', 'Name', 'Department', 'Level', 'Manager', 'Status'];
  employees: OrganizationChartMember[] = [];
  managerCandidatesByID = new Map<number, Membership>();
  directManagerMembershipIDs = new Set<number>();
  levels: CategoryHRMCapDoToChuc[] = [];
  allLevels: CategoryHRMCapDoToChuc[] = [];
  searchText = '';
  sortField = 'UserName';
  sortDirection: 'asc' | 'desc' = 'asc';
  private readonly searchChanges = new Subject<string>();
  pageIndex = 0;
  pageSize = 20;
  totalCount = 0;
  errorMessage = '';
  warningMessage = '';
  hasLoaded = false;
  savingMembershipIDs = new Set<number>();
  departmentFilterOptions: ColumnFilterOption[] = [];
  departmentFilterSelection: ColumnFilterOption[] = [];
  departmentFilterLoading = false;
  departmentFilterError = '';
  statusFilter: 'all' | 'unassigned' | 'assigned' = 'all';
  private departmentOptionsRequestID = 0;
  private languageSubscription?: Subscription;

  constructor(
    public CompanyService: CompanyService,
    public MembershipService: MembershipService,
    public CategoryHRMCapDoToChucService: CategoryHRMCapDoToChucService,
    public LanguageService: LanguageService
  ) {}

  ngOnInit(): void {
    this.searchChanges.pipe(
      debounceTime(300),
      distinctUntilChanged()
    ).subscribe(() => {
      this.pageIndex = 0;
      this.statusFilter = 'all';
      this.errorMessage = '';
      this.loadEmployees();
    });
    this.languageSubscription = this.LanguageService.OnLanguageChange.subscribe(() => {
      if (!this.companyID) return;
      this.loadDepartmentOptions();
      this.loadEmployees();
    });
    this.loadCompanies();
  }

  ngOnDestroy(): void {
    this.languageSubscription?.unsubscribe();
  }

  get companyID(): number {
    return Number(this.MembershipService.BaseParameter.CompanyID || 0);
  }

  get pageCount(): number {
    return Math.max(1, Math.ceil(this.totalCount / this.pageSize));
  }

  loadCompanies(): void {
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      (res) => {
        const result = res as BaseResult;
        this.errorMessage = '';
        this.CompanyService.ListFilter = ((result.List || []) as any[])
          .sort((a, b) => (a.SortOrder || 0) - (b.SortOrder || 0));
        const companies = this.CompanyService.ListFilter;
        if (!companies.length) {
          this.errorMessage = 'Không tìm thấy công ty được phân quyền.';
          this.hasLoaded = true;
          return;
        }
        this.MembershipService.BaseParameter.CompanyID = companies[0].ID;
        this.loadDepartmentOptions();
        this.loadLevelsAndEmployees();
      },
      () => {
        this.errorMessage = 'Không tải được danh sách công ty.';
        this.hasLoaded = true;
      }
    );
  }

  onCompanyChange(): void {
    this.pageIndex = 0;
    this.errorMessage = '';
    this.warningMessage = '';
    this.departmentFilterSelection = [];
    this.DepartmentFilterComponent?.ClosePanel();
    this.loadDepartmentOptions();
    this.loadLevelsAndEmployees();
  }

  onSearchChange(): void {
    this.searchChanges.next(this.searchText);
  }

  onStatusFilterChange(): void {
    this.pageIndex = 0;
    this.errorMessage = '';
    this.loadEmployees();
  }

  resetFilters(): void {
    const defaultCompanyID = this.CompanyService.ListFilter?.[0]?.ID;
    const companyChanged = defaultCompanyID && this.companyID !== defaultCompanyID;
    this.searchText = '';
    this.statusFilter = 'all';
    this.departmentFilterSelection = [];
    this.DepartmentFilterComponent?.ClosePanel();
    this.pageIndex = 0;
    this.errorMessage = '';
    this.warningMessage = '';
    if (defaultCompanyID) {
      this.MembershipService.BaseParameter.CompanyID = defaultCompanyID;
    }
    if (companyChanged) {
      this.loadDepartmentOptions();
      this.loadLevelsAndEmployees();
      return;
    }
    this.loadEmployees();
  }

  loadLevelsAndEmployees(): void {
    this.loadLevels();
    this.loadManagerCandidates();
    this.loadEmployees();
  }

  loadManagerCandidates(): void {
    this.errorMessage = '';
    this.MembershipService.BaseParameter.CompanyID = this.companyID;
    this.MembershipService.BaseParameter.BaseModel = {} as Membership;
    this.MembershipService.GetOrganizationManagerCandidatesAsync().subscribe(
      (res) => {
        const candidates = ((res as BaseResult).List || []) as Membership[];
        this.managerCandidatesByID = new Map(candidates.map(candidate => [candidate.ID, candidate]));
        this.loadDirectReports();
      },
      () => this.errorMessage = 'Không tải được danh sách quản lý.'
    );
  }

  loadDirectReports(): void {
    this.MembershipService.BaseParameter.CompanyID = this.companyID;
    this.MembershipService.BaseParameter.BaseModel = {} as Membership;
    this.MembershipService.GetOrganizationDirectManagerIDsAsync().subscribe(
      (res) => {
        const result = res as BaseResult;
        this.directManagerMembershipIDs = new Set(result.ListID || []);
      },
      () => this.errorMessage = 'Không tải được liên kết quản lý trực tiếp.'
    );
  }

  loadLevels(): void {
    this.CategoryHRMCapDoToChucService.BaseParameter.CompanyID = this.companyID;
    this.CategoryHRMCapDoToChucService.GetByCompanyIDToListAsync().subscribe(
      (res) => {
        const allLevels = (((res as BaseResult).List || []) as CategoryHRMCapDoToChuc[])
          .sort((a, b) => (a.SortOrder || 0) - (b.SortOrder || 0));
        this.allLevels = allLevels;
        this.levels = allLevels.filter(level => level.Active === true);
      },
      () => this.errorMessage = 'Không tải được danh mục cấp độ tổ chức.'
    );
  }

  loadDepartmentOptions(): void {
    this.departmentFilterError = '';
    if (!this.companyID) {
      this.departmentFilterOptions = [];
      this.departmentFilterLoading = false;
      return;
    }

    const requestID = ++this.departmentOptionsRequestID;
    this.departmentFilterLoading = true;
    this.MembershipService.BaseParameter.CompanyID = this.companyID;
    this.MembershipService.BaseParameter.Language = this.LanguageService.Language;
    this.MembershipService.GetOrganizationDepartmentOptionsAsync().subscribe(
      (options) => {
        if (requestID !== this.departmentOptionsRequestID) return;
        this.departmentFilterOptions = (options || [])
          .filter(option => option.Id > 0)
          .map(option => ({ value: option.Id, label: option.LocalizedName || option.Name, keywords: option.Name }));
        this.departmentFilterLoading = false;
      },
      () => {
        if (requestID !== this.departmentOptionsRequestID) return;
        this.departmentFilterOptions = [];
        this.departmentFilterError = 'Không tải được danh sách bộ phận.';
        this.departmentFilterLoading = false;
      }
    );
  }

  applyDepartmentFilter(values: ColumnFilterValue[]): void {
    const optionsByID = new Map(this.departmentFilterOptions.map(option => [String(option.value), option]));
    this.departmentFilterSelection = values.map(value =>
      optionsByID.get(String(value)) || { value, label: String(value) }
    );
    this.pageIndex = 0;
    this.errorMessage = '';
    this.loadEmployees();
  }

  loadEmployees(): void {
    if (!this.companyID) return;
    this.MembershipService.BaseParameter.CompanyID = this.companyID;
    this.MembershipService.BaseParameter.PageIndex = this.pageIndex;
    this.MembershipService.BaseParameter.PageSize = this.pageSize;
    this.MembershipService.BaseParameter.SortField = this.sortField;
    this.MembershipService.BaseParameter.SortDirection = this.sortDirection;
    this.MembershipService.BaseParameter.Language = this.LanguageService.Language;
    this.MembershipService.BaseParameter.ListID = this.departmentFilterSelection
      .map(option => Number(option.value))
      .filter(id => Number.isInteger(id) && id > 0);
    this.MembershipService.BaseParameter.Action = this.statusFilter === 'assigned'
      ? 1
      : this.statusFilter === 'unassigned' ? 2 : null;
    this.MembershipService.BaseParameter.SearchString = this.searchText;
    this.MembershipService.BaseParameter.BaseModel = {} as Membership;
    this.MembershipService.GetOrganizationMembersPagedAsync().subscribe(
      (res) => {
        const result = res as BaseResult;
        this.employees = (result.List || []) as OrganizationChartMember[];
        this.totalCount = result.TotalCount || 0;
        this.hasLoaded = true;
      },
      (err) => {
        this.errorMessage = err?.error?.Message || 'Không tải được danh sách nhân sự.';
        this.hasLoaded = true;
      }
    );
  }

  levelFor(employee: Membership): CategoryHRMCapDoToChuc | undefined {
    return this.allLevels.find(level => level.ID === employee.CategoryHRMCapDoToChucID);
  }

  levelName(level: CategoryHRMCapDoToChuc): string {
    return level.Display || level.Name || level.Code || String(level.ID);
  }

  levelOptionLabel(level: CategoryHRMCapDoToChuc): string {
    return [level.ID, level.Code, this.levelName(level)]
      .filter(part => part !== null && part !== undefined && String(part).trim() !== '')
      .join('-');
  }

  hiddenLevelFor(employee: Membership): CategoryHRMCapDoToChuc | undefined {
    const level = this.levelFor(employee);
    return level && level.Active !== true ? level : undefined;
  }

  isManagement(employee: Membership): boolean {
    return this.levelFor(employee)?.IsManagement === true;
  }

  hasLevel(employee: Membership): boolean {
    return !!employee.CategoryHRMCapDoToChucID;
  }

  managerCandidates(employee: Membership): Membership[] {
    return Array.from(this.managerCandidatesByID.values())
      .filter(candidate => candidate.ID !== employee.ID);
  }

  onLevelChange(employee: Membership, previousValue: number | null, nextValue: number | null): void {
    if (previousValue === nextValue) return;
    employee.CategoryHRMCapDoToChucID = nextValue;
    this.warningMessage = '';
    const previousManager = employee.DirectManagerMembershipID ?? null;
    const nextLevel = this.levelFor(employee);
    if (nextLevel?.IsManagement !== true && this.isDirectManager(employee.ID)) {
      this.warningMessage = `${employee.Name || employee.UserName || employee.ID} đang được chọn làm quản lý trực tiếp. Hệ thống giữ nguyên các liên kết hiện có.`;
    }
    this.saveAssignment(employee, previousValue, previousManager);
  }

  private isDirectManager(membershipID: number): boolean {
    return this.directManagerMembershipIDs.has(membershipID)
      || this.employees.some(employee => employee.DirectManagerMembershipID === membershipID);
  }

  onManagerChange(employee: Membership, previousValue: number | null, nextValue: number | null): void {
    if (previousValue === nextValue) return;
    employee.DirectManagerMembershipID = nextValue;
    if (this.wouldCreateCycle(employee.ID, nextValue)) {
      employee.DirectManagerMembershipID = previousValue;
      this.errorMessage = 'Không thể chọn quản lý vì sẽ tạo vòng lặp trong sơ đồ.';
      return;
    }
    this.saveAssignment(employee, employee.CategoryHRMCapDoToChucID, previousValue);
  }

  private wouldCreateCycle(employeeID: number, managerID: number | null | undefined): boolean {
    let currentID = managerID;
    const seen = new Set<number>([employeeID]);
    const members = this.employees;
    while (currentID) {
      if (seen.has(currentID)) return true;
      seen.add(currentID);
      currentID = members.find(item => item.ID === currentID)?.DirectManagerMembershipID;
    }
    return false;
  }

  private saveAssignment(employee: Membership, previousLevel: number | null, previousManager: number | null): void {
    this.errorMessage = '';
    this.MembershipService.BaseParameter.BaseModel = {
      ID: employee.ID,
      CategoryHRMCapDoToChucID: employee.CategoryHRMCapDoToChucID,
      DirectManagerMembershipID: employee.DirectManagerMembershipID
    } as Membership;
    this.savingMembershipIDs.add(employee.ID);
    this.MembershipService.UpdateOrganizationAssignmentAsync().subscribe(
      (res) => {
        const result = res as BaseResult;
        if ((result.StatusCode || 200) >= 400) {
          employee.CategoryHRMCapDoToChucID = previousLevel;
          employee.DirectManagerMembershipID = previousManager;
          this.warningMessage = '';
          this.errorMessage = result.Message || 'Không lưu được thay đổi. Giá trị cũ đã được khôi phục.';
          return;
        }
        this.loadManagerCandidates();
        this.loadEmployees();
      },
      (err) => {
        employee.CategoryHRMCapDoToChucID = previousLevel;
        employee.DirectManagerMembershipID = previousManager;
        this.warningMessage = '';
        this.errorMessage = err?.error?.Message || 'Không lưu được thay đổi. Giá trị cũ đã được khôi phục.';
      },
      () => this.savingMembershipIDs.delete(employee.ID)
    );
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.loadEmployees();
  }

  onSortChange(sort: Sort): void {
    if (!sort.direction) {
      this.sortField = 'UserName';
      this.sortDirection = 'asc';
    } else {
      this.sortField = sort.active;
      this.sortDirection = sort.direction;
    }
    this.pageIndex = 0;
    this.loadEmployees();
  }
}
