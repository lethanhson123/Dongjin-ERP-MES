import { Component, OnInit, ViewChild } from '@angular/core';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { CategoryHRMDieuKienHopDong } from 'src/app/shared/ERP/CategoryHRMDieuKienHopDong.model';
import { CategoryHRMDieuKienHopDongService } from 'src/app/shared/ERP/CategoryHRMDieuKienHopDong.service';

@Component({
  selector: 'app-category-hrm-dieu-kien-hop-dong',
  templateUrl: './category-hrm-dieu-kien-hop-dong.component.html',
  styleUrls: ['./category-hrm-dieu-kien-hop-dong.component.css']
})
export class CategoryHRMDieuKienHopDongComponent implements OnInit {
  @ViewChild('CategoryHRMDieuKienHopDongSort') sort: MatSort;
  @ViewChild('CategoryHRMDieuKienHopDongPaginator') paginator: MatPaginator;

  constructor(
    public NotificationService: NotificationService,
    public CategoryHRMDieuKienHopDongService: CategoryHRMDieuKienHopDongService,
  ) { }

  ngOnInit(): void { }

  ngAfterViewInit(): void {
    setTimeout(() => this.CategoryHRMDieuKienHopDongSearch());
  }

  CategoryHRMDieuKienHopDongSearch(): void {
    this.CategoryHRMDieuKienHopDongService.IsShowLoading = true;
    this.CategoryHRMDieuKienHopDongService.GetAllAndEmptyToListAsync().subscribe(
      res => {
        const list = (((res as BaseResult).List || []) as CategoryHRMDieuKienHopDong[])
          .sort((a, b) => (!a.ID ? -1 : !b.ID ? 1 : (a.SortOrder || 0) - (b.SortOrder || 0)));
        this.CategoryHRMDieuKienHopDongService.List = list;
        this.CategoryHRMDieuKienHopDongService.DataSource = new MatTableDataSource(list);
        this.CategoryHRMDieuKienHopDongService.DataSource.filterPredicate = (item, filter) =>
          [item.Code, item.Name, item.Display, item.Description].some(value => (value || '').toLocaleLowerCase().includes(filter));
        this.CategoryHRMDieuKienHopDongService.DataSource.sort = this.sort;
        this.CategoryHRMDieuKienHopDongService.DataSource.paginator = this.paginator;
      },
      () => { },
      () => { this.CategoryHRMDieuKienHopDongService.IsShowLoading = false; }
    );
  }

  CategoryHRMDieuKienHopDongAdd(): void {
    const nextSort = (this.CategoryHRMDieuKienHopDongService.List || [])
      .reduce((max, item) => Math.max(max, item.SortOrder || 0), 0) + 10;
    const item = new CategoryHRMDieuKienHopDong();
    item.Active = true;
    item.SortOrder = nextSort;
    this.CategoryHRMDieuKienHopDongService.List.unshift(item);
    this.CategoryHRMDieuKienHopDongService.DataSource.data = this.CategoryHRMDieuKienHopDongService.List;
  }

  CategoryHRMDieuKienHopDongSearchFilter(): void {
    this.CategoryHRMDieuKienHopDongService.DataSource.filter =
      (this.CategoryHRMDieuKienHopDongService.BaseParameter.SearchString || '').trim().toLocaleLowerCase();
  }

  CategoryHRMDieuKienHopDongSave(element: CategoryHRMDieuKienHopDong): void {
    this.CategoryHRMDieuKienHopDongService.BaseParameter.BaseModel = { ...element };
    this.CategoryHRMDieuKienHopDongService.IsShowLoading = true;
    this.CategoryHRMDieuKienHopDongService.SaveAsync().subscribe(
      res => {
        if ((res as BaseResult).StatusCode === 200) {
          this.NotificationService.warn(environment.SaveSuccess);
          this.CategoryHRMDieuKienHopDongSearch();
        } else {
          this.NotificationService.warn((res as BaseResult).Message || environment.SaveNotSuccess);
        }
      },
      () => { this.NotificationService.warn(environment.SaveNotSuccess); },
      () => { this.CategoryHRMDieuKienHopDongService.IsShowLoading = false; }
    );
  }

  CategoryHRMDieuKienHopDongDelete(element: CategoryHRMDieuKienHopDong): void {
    if (!confirm(environment.DeleteConfirm)) return;
    this.CategoryHRMDieuKienHopDongService.BaseParameter.ID = element.ID;
    this.CategoryHRMDieuKienHopDongService.IsShowLoading = true;
    this.CategoryHRMDieuKienHopDongService.RemoveAsync().subscribe(
      () => { this.NotificationService.warn(environment.DeleteSuccess); this.CategoryHRMDieuKienHopDongSearch(); },
      () => { this.NotificationService.warn(environment.DeleteNotSuccess); },
      () => { this.CategoryHRMDieuKienHopDongService.IsShowLoading = false; }
    );
  }
}
