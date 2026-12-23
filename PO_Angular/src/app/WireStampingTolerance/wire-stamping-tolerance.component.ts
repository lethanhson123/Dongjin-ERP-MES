import { AfterViewInit, Component, OnInit, ViewChild } from '@angular/core';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { Base } from 'src/app/shared/ERP/Base.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { CategoryTolerance } from 'src/app/shared/ERP/CategoryTolerance.model';
import { CategoryToleranceService } from 'src/app/shared/ERP/CategoryTolerance.service';
import { NotificationService } from 'src/app/shared/Notification.service';

@Component({
  selector: 'app-wire-stamping-tolerance',
  templateUrl: './wire-stamping-tolerance.component.html',
  styleUrls: ['./wire-stamping-tolerance.component.css']
})
export class WireStampingToleranceComponent implements OnInit, AfterViewInit {
  StatusFilter: string = 'active';
  SearchString: string = '';
  IsLoading: boolean = false;
  ErrorMessage: string = '';
  ToleranceList: CategoryTolerance[] = [];
  ToleranceListFilter: CategoryTolerance[] = [];
  DisplayColumns: string[] = ['No', 'DiameterBound', 'Diameter', 'CCH1', 'CCW1', 'ICH1', 'ICW1', 'Active', 'Save'];
  DataSource: MatTableDataSource<CategoryTolerance> = new MatTableDataSource<CategoryTolerance>([]);

  @ViewChild(MatSort) Sort: MatSort;
  @ViewChild(MatPaginator) Paginator: MatPaginator;

  constructor(
    public CompanyService: CompanyService,
    public CategoryToleranceService: CategoryToleranceService,
    public NotificationService: NotificationService
  ) {}

  ngOnInit(): void {
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.BaseParameter.Active = true;
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      res => {
        this.CompanyService.ListFilter = (res as BaseResult).List || [];
        this.CompanyService.ListFilter.sort((a, b) => Number(a.SortOrder || 0) - Number(b.SortOrder || 0));
        if (this.CompanyService.ListFilter.length > 0) {
          this.CategoryToleranceService.BaseParameter.CompanyID = Number(this.CompanyService.ListFilter[0].ID);
          this.CategoryToleranceSearch();
        }
      },
      err => {
        this.ErrorMessage = err?.error?.Message || 'Không tải được danh sách công ty.';
      }
    );
  }

  ngAfterViewInit(): void {
    this.UpdateDataSourceView();
  }

  CompanyChange(): void {
    this.CategoryToleranceSearch();
  }

  CategoryToleranceSearch(): void {
    if (!this.CategoryToleranceService.BaseParameter.CompanyID) {
      this.ToleranceList = [];
      this.ApplyFilter();
      return;
    }

    this.IsLoading = true;
    this.ErrorMessage = '';
    this.CategoryToleranceService.GetByCompanyIDAndEmptyToListAsync().subscribe(
      res => {
        const Result = res as BaseResult;
        this.ToleranceList = ((Result.List || []) as unknown as CategoryTolerance[])
          .sort((a, b) => {
            if (Number(a.ID) === 0) {
              return -1;
            }
            if (Number(b.ID) === 0) {
              return 1;
            }
            return Number(a.Diameter || 0) - Number(b.Diameter || 0);
          });
        this.ApplyFilter();
        this.UpdateDataSourceView();
      },
      err => {
        this.ErrorMessage = err?.error?.Message || 'Không tải được danh sách dung sai.';
      },
      () => this.IsLoading = false
    );
  }

  GetDiameterBound(element: CategoryTolerance): string {
    return '≤';
  }

  ApplyFilter(): void {
    const Search = this.SearchString.trim().toLowerCase();
    this.ToleranceListFilter = this.ToleranceList.filter(item => {
      const IsNewRow = Number(item.ID) === 0;
      const MatchesStatus = IsNewRow
        || this.StatusFilter === 'all'
        || (this.StatusFilter === 'active' && item.Active === true)
        || (this.StatusFilter === 'inactive' && item.Active !== true);
      const MatchesSearch = !Search || [item.Diameter, item.CCH1, item.CCW1, item.ICH1, item.ICW1]
        .some(value => value !== null && value !== undefined && String(value).toLowerCase().includes(Search));
      return MatchesStatus && MatchesSearch;
    });
    this.DataSource.data = this.ToleranceListFilter;
  }

  Save(element: CategoryTolerance, PreviousActive?: boolean): void {
    this.ErrorMessage = '';
    if (element.Diameter === null || element.Diameter === undefined || element.Diameter <= 0) {
      this.ErrorMessage = 'Vui lòng nhập Diameter lớn hơn 0.';
      if (PreviousActive !== undefined) {
        element.Active = PreviousActive;
      }
      return;
    }

    const HasInvalidTolerance = [element.CCH1, element.CCW1, element.ICH1, element.ICW1]
      .some(value => value === null || value === undefined || value < 0);
    if (HasInvalidTolerance) {
      this.ErrorMessage = 'Vui lòng nhập dung sai CCH, CCW, ICH và ICW lớn hơn hoặc bằng 0.';
      if (PreviousActive !== undefined) {
        element.Active = PreviousActive;
      }
      return;
    }

    const HasDuplicateDiameter = this.ToleranceList.some(item =>
      Number(item.ID) !== Number(element.ID)
      && Number(item.CompanyID) === Number(this.CategoryToleranceService.BaseParameter.CompanyID)
      && item.Diameter !== null && item.Diameter !== undefined
      && Number(item.Diameter) === Number(element.Diameter)
    );
    if (HasDuplicateDiameter) {
      this.ErrorMessage = 'Diameter này đã tồn tại trong công ty đang chọn.';
      if (PreviousActive !== undefined) {
        element.Active = PreviousActive;
      }
      return;
    }

    const SelectedCompany = (this.CompanyService.ListFilter || []).find(o => Number(o.ID) === Number(this.CategoryToleranceService.BaseParameter.CompanyID));
    element.CompanyID = Number(this.CategoryToleranceService.BaseParameter.CompanyID);
    element.CompanyName = SelectedCompany ? SelectedCompany.Name : '';
    this.CategoryToleranceService.BaseParameter.BaseModel = element as unknown as Base;
    this.IsLoading = true;
    this.CategoryToleranceService.SaveAsync().subscribe(
      res => {
        this.CategoryToleranceSearch();
        this.NotificationService.warn(environment.SaveSuccess);
      },
      err => {
        this.ErrorMessage = err?.error?.Message || 'Lưu dung sai không thành công.';
        if (PreviousActive !== undefined) {
          element.Active = PreviousActive;
        }
      },
      () => this.IsLoading = false
    );
  }

  UpdateDataSourceView(): void {
    if (this.Sort) {
      this.DataSource.sort = this.Sort;
    }
    if (this.Paginator) {
      this.DataSource.paginator = this.Paginator;
    }
  }

  ToggleActive(element: CategoryTolerance): void {
    const PreviousActive = element.Active === true;
    element.Active = !PreviousActive;
    this.Save(element, PreviousActive);
  }
}
