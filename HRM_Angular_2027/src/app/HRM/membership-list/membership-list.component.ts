import { Component, OnInit, ViewChild } from '@angular/core';
import { Router } from '@angular/router';
import { MatDialog } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { ChartDataSets, ChartOptions, ChartType } from 'chart.js';
import { Label } from 'ng2-charts';
import { environment } from 'src/environments/environment';
import { LanguageService } from 'src/app/shared/Language.service';
import { NotificationService } from 'src/app/shared/Notification.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { Membership } from 'src/app/shared/ERP/Membership.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { MembershipListService } from 'src/app/shared/ERP/MembershipList.service';
import { MemberShipListModalComponent } from '../member-ship-list-modal/member-ship-list-modal.component';
import { MemberShipListModal01Component } from '../member-ship-list-modal01/member-ship-list-modal01.component';
import { MemberShipListModal02Component } from '../member-ship-list-modal02/member-ship-list-modal02.component';


import { CategoryHRMPhongBanService } from 'src/app/shared/ERP/CategoryHRMPhongBan.service';
import { CategoryPositionService } from 'src/app/shared/ERP/CategoryPosition.service';
import { CategoryHRMChucDanhService } from 'src/app/shared/ERP/CategoryHRMChucDanh.service';
import { CategoryHRMTrinhDoService } from 'src/app/shared/ERP/CategoryHRMTrinhDo.service';
import { CategoryHRMChuyenNganhService } from 'src/app/shared/ERP/CategoryHRMChuyenNganh.service';
import { CategoryHRMDanTocService } from 'src/app/shared/ERP/CategoryHRMDanToc.service';
import { CategoryHRMQuocGiaService } from 'src/app/shared/ERP/CategoryHRMQuocGia.service';
import { CategoryHRMGioiTinhService } from 'src/app/shared/ERP/CategoryHRMGioiTinh.service';
import { CategoryHRMTinhTrangLamViecService } from 'src/app/shared/ERP/CategoryHRMTinhTrangLamViec.service';

@Component({
  selector: 'app-membership-list',
  templateUrl: './membership-list.component.html',
  styleUrls: ['./membership-list.component.css']
})
export class MembershipListComponent implements OnInit {
  @ViewChild('MembershipSort') MembershipSort: MatSort;
  @ViewChild('MembershipPaginator') MembershipPaginator: MatPaginator;
  @ViewChild('columnFilterMenuTrigger') ColumnFilterMenuTrigger: any;

  URLTemplate: string;
  EmployeeTypeFilter = 'all';
  EmploymentStatusFilter = 'working';
  NationalityFilter: number | null = null;
  ColumnSearch: { [key: string]: string } = {};
  ActiveColumnFilter = '';
  DepartmentChartLabels: Label[] = [];
  DepartmentChartData: ChartDataSets[] = [{ data: [], backgroundColor: [] }];
  StatusChartLabels: Label[] = ['Đang làm việc', 'Nghỉ việc'];
  StatusChartData: ChartDataSets[] = [{ data: [0, 0], backgroundColor: ['#4caf50', '#ef5350'] }];
  DepartmentChartType: ChartType = 'doughnut';
  StatusChartType: ChartType = 'bar';
  DepartmentChartOptions: ChartOptions = {
    responsive: true,
    maintainAspectRatio: false,
    legend: {
      position: 'right',
      fullWidth: false,
      labels: {
        boxWidth: 14,
        padding: 10
      }
    }
  };
  StatusChartOptions: ChartOptions = { responsive: true, maintainAspectRatio: false, legend: { display: false }, scales: { yAxes: [{ ticks: { beginAtZero: true, stepSize: 1 } }] } };

  constructor(
    public Router: Router,
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public LanguageService: LanguageService,
    public MembershipService: MembershipListService,
    public CompanyService: CompanyService,

    public CategoryHRMPhongBanService: CategoryHRMPhongBanService,
    public CategoryPositionService: CategoryPositionService,
    public CategoryHRMChucDanhService: CategoryHRMChucDanhService,
    public CategoryHRMTrinhDoService: CategoryHRMTrinhDoService,
    public CategoryHRMChuyenNganhService: CategoryHRMChuyenNganhService,
    public CategoryHRMDanTocService: CategoryHRMDanTocService,
    public CategoryHRMQuocGiaService: CategoryHRMQuocGiaService,
    public CategoryHRMGioiTinhService: CategoryHRMGioiTinhService,
    public CategoryHRMTinhTrangLamViecService: CategoryHRMTinhTrangLamViecService,
  ) {

    this.MembershipService.BaseParameter.Active = false;
    this.MembershipService.BaseParameter.Active001 = true;
    this.MembershipService.BaseParameter.Active003 = undefined;

    this.URLTemplate = this.MembershipService.APIRootURL + 'Download/Employee.xlsx';
    this.MembershipService.BaseParameter.Action = 0;
    this.CompanySearch();

    this.CategoryHRMPhongBanService.ComponentGetByActiveToListAsync(this.MembershipService);
    this.CategoryPositionService.ComponentGetByActiveToListAsync(this.MembershipService);
    this.CategoryHRMChucDanhService.ComponentGetByActiveToListAsync(this.MembershipService);
    this.CategoryHRMTrinhDoService.ComponentGetByActiveToListAsync(this.MembershipService);
    this.CategoryHRMChuyenNganhService.ComponentGetByActiveToListAsync(this.MembershipService);
    this.CategoryHRMDanTocService.ComponentGetByActiveToListAsync(this.MembershipService);
    this.CategoryHRMQuocGiaService.GetByActiveToListAsync().subscribe(
      (res) => {
        this.CategoryHRMQuocGiaService.ListFilter = ((res as BaseResult).List || [])
          .sort((a, b) => a.SortOrder > b.SortOrder ? 1 : -1);
        const vietnam = this.CategoryHRMQuocGiaService.ListFilter.find(item =>
          [item.Name, item.Display, item.Code]
            .some(value => ['việt nam', 'vietnam'].includes(value?.trim().toLowerCase()))
        );
        if (vietnam && this.NationalityFilter === null) {
          this.NationalityFilter = vietnam.ID;
          this.MembershipFilterChange();
        }
      },
      () => {},
    );
    this.CategoryHRMGioiTinhService.ComponentGetByActiveToListAsync(this.MembershipService);
    this.CategoryHRMTinhTrangLamViecService.ComponentGetByActiveToListAsync(this.MembershipService);

  }
  ngOnInit(): void {

  }

  ngAfterViewInit() {
    setTimeout(() => {
      this.MembershipSearch();
    });
  }

  CompanySearch() {
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      (res) => {
        this.CompanyService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        if (this.CompanyService.ListFilter && this.CompanyService.ListFilter.length > 0) {
          this.MembershipService.BaseParameter.CompanyID = this.CompanyService.ListFilter[0].ID;
          this.MembershipActionChange(0);
        }
      },
      (err) => { },
      () => { },
    );
  }

  MembershipActionChange(Action: number) {
    this.MembershipService.BaseParameter.Action = Action;
    this.MembershipService.BaseParameter.SearchString = '';
    this.MembershipSearch();
  }

  MembershipFilterChange() {
    const parameter = this.MembershipService.BaseParameter;
    parameter.Action = 0;
    parameter.Active001 = this.EmploymentStatusFilter === 'all'
      ? null
      : this.EmploymentStatusFilter === 'working';
    parameter.Active003 = this.EmployeeTypeFilter === 'all'
      ? null
      : this.EmployeeTypeFilter === 'office';
    parameter.Active002 = null;
    parameter.Active004 = null;
    parameter.SearchString = '';
    this.MembershipSearch();
  }

  GetMembershipsByContractConditionName(list: Membership[], searchString: string): Membership[] {
    const normalizedSearch = searchString.trim().toLowerCase();
    return list.filter((item) => item.CategoryHRMDieuKienHopDongName
      && item.CategoryHRMDieuKienHopDongName.toLowerCase().includes(normalizedSearch));
  }

  GetMembershipsByNationality(list: Membership[]): Membership[] {
    if (this.NationalityFilter === null || this.NationalityFilter === undefined) {
      return list;
    }
    return list.filter(item => item.CategoryHRMQuocGiaID != null && Number(item.CategoryHRMQuocGiaID) === Number(this.NationalityFilter));
  }

  GetMembershipsByEmployeeType(list: Membership[]): Membership[] {
    if (this.EmployeeTypeFilter === 'office') {
      return list.filter(item => item.IsOffice === true);
    }
    if (this.EmployeeTypeFilter === 'worker') {
      return list.filter(item => item.IsOffice !== true);
    }
    return list;
  }

  MembershipPrint() {
    this.MembershipService.BaseParameter.List = this.MembershipService.List.filter(o => o.IsEdit == true);
    if (this.MembershipService.BaseParameter.List.length == 0) {
      this.NotificationService.warn('Vui lòng chọn dòng cần in  (Edit)');
      return;
    }
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.PrintByListAsync().subscribe(
      (res) => {
        this.MembershipService.BaseResult = res as BaseResult;
        if (this.MembershipService.BaseResult.Message && this.MembershipService.BaseResult.Message.length > 0) {
          this.NotificationService.OpenWindowByURL(this.MembershipService.BaseResult.Message, 200, 400);
        }
      },
      (err) => { },
      () => {
        this.MembershipService.IsShowLoading = false;
      },
    );
    this.MembershipService.BaseParameter.List = [];
  }


  ColumnFilterValue = '';
  ColumnFilterPosition = { top: '0px', left: '0px' };
  DepartmentFilterValue = '';

  OpenColumnFilter(column: string, event?: MouseEvent) {
    event?.stopPropagation();
    if (this.ActiveColumnFilter === column) {
      this.ActiveColumnFilter = '';
      return;
    }

    this.ActiveColumnFilter = column;
    this.ColumnFilterValue = this.ColumnSearch[column] || '';
    if (column === 'CategoryHRMPhongBanName') {
      this.DepartmentFilterValue = this.ColumnSearch[column] || '';
    }

    if (event) {
      const button = event.currentTarget as HTMLElement;
      const rect = button.getBoundingClientRect();
      const menuWidth = 240;
      const left = Math.min(rect.left, window.innerWidth - menuWidth - 8);
      this.ColumnFilterPosition = {
        top: `${rect.bottom + 4}px`,
        left: `${Math.max(8, left)}px`
      };
    }
  }

  CloseColumnFilter() {
    this.ActiveColumnFilter = '';
  }

  ApplyDepartmentFilter(value: string) {
    this.DepartmentFilterValue = value;
    this.ColumnSearch['CategoryHRMPhongBanName'] = value;
    this.MembershipColumnSearch();
  }

  ApplyColumnFilter() {
    const value = this.ActiveColumnFilter === 'CategoryHRMPhongBanName'
      ? this.DepartmentFilterValue
      : this.ColumnFilterValue;
    this.ColumnSearch[this.ActiveColumnFilter] = value;
    this.MembershipColumnSearch();
    this.ActiveColumnFilter = '';
  }

  ClearColumnFilter() {
    this.ColumnFilterValue = '';
    this.DepartmentFilterValue = '';
    this.ColumnSearch[this.ActiveColumnFilter] = '';
    this.MembershipColumnSearch();
    this.ActiveColumnFilter = '';
  }

  MembershipColumnSearch(event?: Event) {
    if (event) {
      const input = event.target as HTMLInputElement;
      const headerCell = input.closest('th');
      const columnClass = Array.from(headerCell?.classList || []).find((name) => name.startsWith('mat-column-') && name.endsWith('Search'));
      if (columnClass) {
        const column = columnClass.substring('mat-column-'.length, columnClass.length - 'Search'.length);
        this.ColumnSearch[column] = input.value;
      }
    }
    const filters = Object.entries(this.ColumnSearch)
      .filter(([, value]) => value && value.trim())
      .map(([key, value]) => [key, value.trim().toLowerCase()] as [string, string]);
    const source = this.MembershipService.ListFilter || [];
    this.MembershipService.List = source.filter((item) => filters.every(([key, value]) => {
      const fieldValue = key === 'DepartmentKorean'
        ? this.GetDepartmentKoreanDisplay(item)
        : key === 'PositionKorean'
          ? this.GetPositionDisplay(item)
          : (item as any)[key];
      return fieldValue !== null && fieldValue !== undefined && String(fieldValue).toLowerCase().includes(value);
    }));
    this.MembershipService.DataSource = new MatTableDataSource(this.MembershipService.List);
    this.MembershipService.DataSource.sort = this.MembershipSort;
    this.MembershipService.DataSource.paginator = this.MembershipPaginator;
  }

  MembershipSearch() {
    if (this.MembershipService.BaseParameter.SearchString.length > 0) {
      const SearchString = this.MembershipService.BaseParameter.SearchString.trim().toLowerCase();
      this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.UserName && o.UserName.toLowerCase().includes(SearchString));
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.Name && o.Name.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.Display && o.Display.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.FileName && o.FileName.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.CategoryHRMKhoiName && o.CategoryHRMKhoiName.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.CategoryHRMPhongBanName && o.CategoryHRMPhongBanName.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => this.GetDepartmentKoreanDisplay(o) && this.GetDepartmentKoreanDisplay(o).toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.CategoryHRMChucDanhName && o.CategoryHRMChucDanhName.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => this.GetPositionDisplay(o) && this.GetPositionDisplay(o).toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.Rank && o.Rank.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.RankKorean && o.RankKorean.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.CategoryHRMGioiTinhName && o.CategoryHRMGioiTinhName.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.CategoryHRMTrinhDoName && o.CategoryHRMTrinhDoName.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.CategoryHRMChuyenNganhName && o.CategoryHRMChuyenNganhName.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.EmploymentType && o.EmploymentType.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.CCCDNoiSinh && o.CCCDNoiSinh.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.NguyenQuanName && o.NguyenQuanName.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.CategoryHRMQuocGiaName && o.CategoryHRMQuocGiaName.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.CategoryHRMDanTocName && o.CategoryHRMDanTocName.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.CCCD && o.CCCD.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.CCCDNoiCap && o.CCCDNoiCap.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.CCCDiaChi && o.CCCDiaChi.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.DiaChi && o.DiaChi.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.Phone && o.Phone.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.Email && o.Email.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.CategoryHRMTinhTrangLamViecName && o.CategoryHRMTinhTrangLamViecName.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.LyDoNghiViec && o.LyDoNghiViec.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.Certificate && o.Certificate.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.OverseasExperience && o.OverseasExperience.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.ForeignLanguageLevel && o.ForeignLanguageLevel.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.GetMembershipsByContractConditionName(this.MembershipService.ListFilter, SearchString);
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.RewardsDiscipline && o.RewardsDiscipline.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.PromotionHistory && o.PromotionHistory.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.Other && o.Other.toLowerCase().includes(SearchString));
      }
      if (this.MembershipService.List.length == 0) {
        this.MembershipService.List = this.MembershipService.ListFilter.filter((o) => o.Note && o.Note.toLowerCase().includes(SearchString));
      }
      this.MembershipService.List = this.GetMembershipsByNationality(this.GetMembershipsByEmployeeType(this.MembershipService.List));
      this.UpdateReportCharts(this.MembershipService.List);
      this.MembershipService.DataSource = new MatTableDataSource(this.MembershipService.List);
      this.MembershipService.DataSource.sort = this.MembershipSort;
      this.MembershipService.DataSource.paginator = this.MembershipPaginator;
    } else {
      this.MembershipService.IsShowLoading = true;
      this.MembershipService.GetByCompanyIDToList20260915Async().subscribe(
        (res) => {
          this.MembershipService.BaseResult = res as BaseResult;
          this.MembershipService.ListFilter = (this.MembershipService.BaseResult.List || []).sort((a, b) => (a.UserName > b.UserName ? 1 : -1));
          this.MembershipService.List = this.GetMembershipsByNationality(this.GetMembershipsByEmployeeType(this.MembershipService.ListFilter));
          this.UpdateReportCharts(this.MembershipService.List);
          this.MembershipService.DataSource = new MatTableDataSource(this.MembershipService.List);
          this.MembershipService.DataSource.sort = this.MembershipSort;
          this.MembershipService.DataSource.paginator = this.MembershipPaginator;
        },
        (err) => { },
        () => {
          this.MembershipService.IsShowLoading = false;
        },
      );
    }
  }

  UpdateReportCharts(list: Membership[] = []) {
    const groups: { [key: string]: number } = {};
    list.forEach(item => {
      const rawDepartment = this.GetDepartmentDisplay(item)?.trim();
      const department = !rawDepartment || rawDepartment === '0'
        ? this.GetUnassignedDepartmentLabel()
        : rawDepartment;
      groups[department] = (groups[department] || 0) + 1;
    });
    const departmentNames = Object.keys(groups);
    this.DepartmentChartLabels = departmentNames;
    const departmentColors = departmentNames.map((_, index) => {
      const hue = Math.round((index * 137.508) % 360);
      const saturation = index % 2 === 0 ? 78 : 68;
      const lightness = index % 3 === 0 ? 42 : 50;
      return `hsl(${hue}, ${saturation}%, ${lightness}%)`;
    });
    this.DepartmentChartData = [{
      data: departmentNames.map(name => groups[name]),
      backgroundColor: departmentColors
    }];
    const working = list.filter(item => item.Active === true).length;
    this.StatusChartData = [{ data: [working, list.length - working], backgroundColor: ['#4caf50', '#ef5350'] }];
  }

  MembershipExcel() {
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.GetByCompanyIDToExcel20260905Async().subscribe(
      (res) => {
        let url = (res as BaseResult).Message;
        window.open(url, '_blank');
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.MembershipService.IsShowLoading = false;
      },
    );
  }

  MembershipTranslate() {
    if (!confirm('Dịch tiếng Hàn cho toàn bộ nhân viên ? | 한국어로 번역하시겠습니까?')) {
      return;
    }
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.TranslateKoreanAsync().subscribe(
      (res) => {
        this.MembershipSearch();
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




  SyncFileName() {
    if (!confirm('Dịch tiếng Hàn cho toàn bộ nhân viên ? | 한국어로 번역하시겠습니까?')) {
      return;
    }
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.SyncFileName().subscribe(
      (res) => {
        this.MembershipSearch();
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

  MembershipListSave() {
    this.MembershipService.BaseParameter.List = this.MembershipService.List.filter(o => o.IsEdit == true);
    if (this.MembershipService.BaseParameter.List.length == 0) {
      this.NotificationService.warn('Vui lòng chọn dòng cần lưu  (Edit)');
      return;
    }
    this.MembershipService.BaseParameter.BaseModel = null;
    this.MembershipService.BaseParameter.Event = null;
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.SaveList2026Async().subscribe(
      (res) => {
        this.MembershipService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.MembershipService.List.filter(o => o.IsEdit == true).forEach(o => o.IsEdit = false);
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

  MembershipListModal(element: Membership) {
    this.Dialog.open(MemberShipListModalComponent, {
      data: element,
    }).afterClosed().subscribe(result => {
      this.MembershipSearch();
    });
  }

  MembershipListModalAdd() {
    this.Dialog.open(MemberShipListModalComponent, {
    }).afterClosed().subscribe(result => {
      this.MembershipSearch();
    });
  }

  MembershipListModal01() {
    this.Dialog.open(MemberShipListModal01Component, {
      width: '90vw',
      maxWidth: '95vw',
      panelClass: 'membership-excel-dialog',
    }).afterClosed().subscribe(result => {
      this.MembershipSearch();
    });
  }

  MembershipListModal02() {
    this.Dialog.open(MemberShipListModal02Component, {
      width: '700px',
    }).afterClosed().subscribe(result => {
      this.MembershipSearch();
    });
  }

  GetDepartmentKoreanDisplay(element: Membership): string {
    if (element.CategoryHRMPhongBanID && this.CategoryHRMPhongBanService.ListFilter) {
      const department = this.CategoryHRMPhongBanService.ListFilter.find(o => o.ID == element.CategoryHRMPhongBanID);
      if (department) {
        return department.Display || element.DepartmentKorean;
      }
    }
    return element.DepartmentKorean;
  }

  GetUnassignedDepartmentLabel(): string {
    switch (Number(localStorage.getItem(environment.LanguageID)) || this.LanguageService.LanguageID) {
      case 2:
        return 'Chưa phân phòng ban';
      case 3:
        return '미지정 부서';
      default:
        return 'Unassigned department';
    }
  }

  GetDepartmentDisplay(element: Membership): string {
    const departments = this.CategoryHRMPhongBanService.ListFilter || [];
    const languageID = Number(localStorage.getItem(environment.LanguageID)) || this.LanguageService.LanguageID;
    const department = departments.find(item =>
      (element.CategoryHRMPhongBanID && item.ID == element.CategoryHRMPhongBanID) ||
      item.Name === element.CategoryHRMPhongBanName ||
      item.Display === element.CategoryHRMPhongBanName ||
      item.Description === element.CategoryHRMPhongBanName
    );

    if (department) {
      switch (languageID) {
        case 2:
          return department.Description || department.Name || element.CategoryHRMPhongBanName;
        case 3:
          return department.Display || department.Name || element.CategoryHRMPhongBanName;
        default:
          return department.Name || element.CategoryHRMPhongBanName;
      }
    }
    return element.CategoryHRMPhongBanName;
  }

  GetPositionDisplay(element: Membership): string {
    if (element.CategoryPositionID && this.CategoryPositionService.ListFilter) {
      if (this.CategoryPositionService.ListFilter.find(o => o.ID == element.CategoryPositionID)) {
        return this.CategoryPositionService.ListFilter.find(o => o.ID == element.CategoryPositionID).Display;
      }
    }
    return element.RankKorean;
  }

  MembershipChange(event, files: FileList) {
    if (files) {
      this.MembershipService.FileToUpload = files;
      this.MembershipService.BaseParameter.Event = event;
    }
  }

  MembershipUpload() {
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.SaveAndUploadFileAsync().subscribe(
      (res) => {
        this.MembershipSearch();
        this.MembershipService.FileToUpload = null;
        this.MembershipService.BaseParameter.Event = null;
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
}
