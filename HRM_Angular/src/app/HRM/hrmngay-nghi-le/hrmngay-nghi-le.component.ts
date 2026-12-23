import { Component, OnInit, ViewChild, AfterViewInit } from '@angular/core';
import { NotificationService } from 'src/app/shared/Notification.service';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { environment } from 'src/environments/environment';
import { HRMNgayNghiLe } from 'src/app/shared/ERP/HRMNgayNghiLe.model';
import { HRMNgayNghiLeService } from 'src/app/shared/ERP/HRMNgayNghiLe.service';

@Component({
  selector: 'app-hrmngay-nghi-le',
  templateUrl: './hrmngay-nghi-le.component.html',
  styleUrls: ['./hrmngay-nghi-le.component.css']
})
export class HRMNgayNghiLeComponent implements OnInit, AfterViewInit {
  @ViewChild('HRMNgayNghiLeSort') HRMNgayNghiLeSort!: MatSort;
  @ViewChild('HRMNgayNghiLePaginator') HRMNgayNghiLePaginator!: MatPaginator;

  DisplayColumns = ['No', 'ID', 'Name', 'DateBegin', 'DateEnd', 'Year', 'Description', 'Active', 'Actions'];
  CompanyID = Number(localStorage.getItem(environment.CompanyID));
  SearchString = '';
  Year = new Date().getFullYear();
  YearOptions = Array.from({ length: 11 }, (_, i) => new Date().getFullYear() - 5 + i);

  constructor(
    public NotificationService: NotificationService,
    public CompanyService: CompanyService,
    public Service: HRMNgayNghiLeService,
  ) {}

  ngOnInit(): void {
    this.CompanyService.ListFilter = [];
    this.CompanyService.ComponentGetByActiveToListAsync(this.Service);
  }

  ngAfterViewInit(): void {
    this.Load();
  }

  CompanyChange(): void {
    this.Service.BaseParameter.CompanyID = this.CompanyID;
    this.HRMNgayNghiLeSearch();
  }

  HRMNgayNghiLeSearch(): void {
    this.Service.BaseParameter.CompanyID = this.CompanyID;
    this.Load();
  }

  ApplyNameFilter(): void {
    const value = this.SearchString.trim().toLowerCase();
    this.Service.DataSource.filter = value;
  }

  Load(): void {
    this.Service.BaseParameter.CompanyID = this.CompanyID;
    this.Service.BaseParameter.Year = this.Year;
    this.Service.IsShowLoading = true;
    this.Service.GetByCompanyIDAndYear(this.CompanyID, this.Year).subscribe({
      next: response => {
        const value = this.SearchString.trim().toLowerCase();
        this.Service.List = (response.List || []) as HRMNgayNghiLe[];
        const emptyRow = this.Service.List.find(item => item.ID === 0);
        this.Service.List = [
          ...(emptyRow ? [emptyRow] : []),
          ...this.Service.List.filter(item => item.ID !== 0),
        ];
        this.Service.DataSource = new MatTableDataSource(this.Service.List);
        this.Service.DataSource.filterPredicate = (item, filter) =>
          [item.Name, item.Code, item.Description].some(field => String(field || '').toLowerCase().includes(filter));
        this.Service.DataSource.filter = value;
        this.Service.DataSource.sort = this.HRMNgayNghiLeSort;
        this.Service.DataSource.paginator = this.HRMNgayNghiLePaginator;
      },
      error: () => {
        this.Service.List = [];
        this.Service.DataSource.data = [];
        this.Service.IsShowLoading = false;
      },
      complete: () => this.Service.IsShowLoading = false,
    });
  }

  HRMNgayNghiLeSave(element: HRMNgayNghiLe): void {
    if (!element.Name?.trim() || !element.DateBegin || !element.DateEnd) return;
    const begin = new Date(element.DateBegin);
    const end = new Date(element.DateEnd);
    if (!element.Name?.trim() || !begin || !end || Number.isNaN(begin.getTime()) || Number.isNaN(end.getTime()) || begin > end) return;

    this.Service.BaseParameter.CompanyID = this.CompanyID;
    this.Service.BaseParameter.BaseModel = {
      ...element,
      Name: element.Name.trim(),
      CompanyID: this.CompanyID,
      DateBegin: begin,
      DateEnd: end,
      Year: begin.getFullYear(),
    };
    this.Service.BaseParameter.ID = element.ID || 0;
    this.Service.IsShowLoading = true;
    this.Service.SaveAsync().subscribe(
      () => this.HRMNgayNghiLeSearch(),
      () => this.Service.IsShowLoading = false,
      () => this.Service.IsShowLoading = false,
    );
  }

  HRMNgayNghiLeDelete(element: HRMNgayNghiLe): void {
    if (!confirm(environment.DeleteConfirm)) return;
    this.Service.BaseParameter.ID = element.ID;
    this.Service.IsShowLoading = true;
    this.Service.RemoveAsync().subscribe(
      () => this.HRMNgayNghiLeSearch(),
      () => this.Service.IsShowLoading = false,
      () => this.Service.IsShowLoading = false,
    );
  }

  DateInput(value: Date | string | undefined): string {
    if (!value) return '';
    const date = value instanceof Date ? value : new Date(value);
    if (Number.isNaN(date.getTime())) return '';
    return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
  }

  DateAtStartOfDay(value: string): Date {
    const [year, month, day] = value.split('-').map(Number);
    return new Date(year, month - 1, day, 0, 0, 0);
  }

  DateAtEndOfDay(value: string): Date {
    const [year, month, day] = value.split('-').map(Number);
    return new Date(year, month - 1, day, 23, 59, 59);
  }
}
