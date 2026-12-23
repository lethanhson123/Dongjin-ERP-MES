import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { BaseService } from './Base.service';
import { BaseResult } from './BaseResult.model';
import { CategoryHRMDieuKienHopDong } from './CategoryHRMDieuKienHopDong.model';
import { LanguageService } from 'src/app/shared/Language.service';

@Injectable({ providedIn: 'root' })
export class CategoryHRMDieuKienHopDongService extends BaseService {
  DisplayColumns001: string[] = ['No', 'ID', 'Code', 'Name', 'Display', 'Description', 'SortOrder', 'Active', 'Save'];
  List: CategoryHRMDieuKienHopDong[] = [];
  ListFilter: CategoryHRMDieuKienHopDong[] = [];
  ListCategoryHRMDieuKienHopDongFiltered: CategoryHRMDieuKienHopDong[] = [];
  DataSource: MatTableDataSource<CategoryHRMDieuKienHopDong> = new MatTableDataSource<CategoryHRMDieuKienHopDong>([]);
  SearchString = '';

  constructor(public httpClient: HttpClient, private languageService: LanguageService) {
    super(httpClient);
    this.Controller = 'CategoryHRMDieuKienHopDong';
  }

  ComponentGetByActiveToListAsync(): void {
    this.BaseParameter.Active = true;
    this.GetByActiveToListAsync().subscribe(
      res => {
        this.List = (((res as BaseResult).List || []) as CategoryHRMDieuKienHopDong[])
          .sort((a, b) => (a.SortOrder || 0) - (b.SortOrder || 0));
        this.ListFilter = this.List;
        this.ListCategoryHRMDieuKienHopDongFiltered = this.List;
      },
      () => {
        this.List = [];
        this.ListFilter = [];
        this.ListCategoryHRMDieuKienHopDongFiltered = [];
      }
    );
  }

  CategoryHRMDieuKienHopDongFilter(): void {
    const filter = (this.SearchString || '').trim().toLocaleLowerCase();
    this.ListCategoryHRMDieuKienHopDongFiltered = !filter
      ? this.List
      : this.List.filter(item => [item.Code, item.Name, item.Display, item.Description]
        .some(value => (value || '').toLocaleLowerCase().includes(filter)));
  }

  getLocalizedName(item: CategoryHRMDieuKienHopDong): string {
    const language = this.languageService.Language;
    if (language === 'kr') return item.Description || item.Display || item.Name || item.Code || '';
    if (language === 'vi') return item.Display || item.Name || item.Code || '';
    return item.Name || item.Display || item.Code || '';
  }
}
