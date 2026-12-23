import { Component, OnInit } from '@angular/core';
import { NotificationService } from 'src/app/shared/Notification.service';
import { BOMCuttingListConvertDirection } from 'src/app/shared/ERP/BOMCuttingListConvertDirection.model';
import { BOMCuttingListConvertDirectionService } from 'src/app/shared/ERP/BOMCuttingListConvertDirection.service';

@Component({
  selector: 'app-bom-cutting-list-convert-direction',
  templateUrl: './bom-cutting-list-convert-direction.component.html',
  styleUrls: ['./bom-cutting-list-convert-direction.component.css']
})
export class BOMCuttingListConvertDirectionComponent implements OnInit {
  SelectedDirection: 'A' | 'B' | 'Both' = 'A';
  SymbolInput: string = '';
  DescriptionInput: string = '';

  ListGroupA: BOMCuttingListConvertDirection[] = [];
  ListGroupB: BOMCuttingListConvertDirection[] = [];
  ListGroupBoth: BOMCuttingListConvertDirection[] = [];
  IsLoading: boolean = false;

  constructor(
    public NotificationService: NotificationService,
    public BOMCuttingListConvertDirectionService: BOMCuttingListConvertDirectionService
  ) {}

  ngOnInit(): void {
    this.LoadData();
  }

  LoadData(): void {
    this.IsLoading = true;
    this.BOMCuttingListConvertDirectionService.GetAllToListAsync().subscribe(
      (response: any) => {
        this.IsLoading = false;
        const list: BOMCuttingListConvertDirection[] = Array.isArray(response)
          ? response
          : (response?.List || response?.BaseModel || []);

        this.CategorizeGroups(list);
      },
      (error: any) => {
        this.IsLoading = false;
        this.NotificationService.warn(error?.error?.Message || 'Không thể tải danh mục Direction.');
      }
    );
  }

  CategorizeGroups(list: BOMCuttingListConvertDirection[]): void {
    this.ListGroupA = list.filter(item => (item.Name || '').trim().toUpperCase() === 'A');
    this.ListGroupB = list.filter(item => (item.Name || '').trim().toUpperCase() === 'B');
    this.ListGroupBoth = list.filter(item => {
      const name = (item.Name || '').trim().toUpperCase();
      return name === 'BOTH' || name === 'AB' || name === 'ALL';
    });
  }

  SaveSymbol(): void {
    const rawSymbol = (this.SymbolInput || '').trim();
    if (!rawSymbol) {
      this.NotificationService.warn('Vui lòng nhập ký hiệu (Symbol)!');
      return;
    }

    // Kiểm tra trùng lặp trên cả 3 nhóm A, B và Both (đã trim 2 đầu)
    const existingInA = this.ListGroupA.find(item => (item.Code || '').trim() === rawSymbol);
    if (existingInA) {
      this.NotificationService.warn(`Ký hiệu "${rawSymbol}" đã tồn tại trong Nhóm A!`);
      return;
    }

    const existingInB = this.ListGroupB.find(item => (item.Code || '').trim() === rawSymbol);
    if (existingInB) {
      this.NotificationService.warn(`Ký hiệu "${rawSymbol}" đã tồn tại trong Nhóm B!`);
      return;
    }

    const existingInBoth = this.ListGroupBoth.find(item => (item.Code || '').trim() === rawSymbol);
    if (existingInBoth) {
      this.NotificationService.warn(`Ký hiệu "${rawSymbol}" đã tồn tại trong Nhóm Cả hai (A/B)!`);
      return;
    }

    const newDirection = new BOMCuttingListConvertDirection();
    newDirection.Code = rawSymbol;
    newDirection.Name = this.SelectedDirection;
    newDirection.Description = (this.DescriptionInput || '').trim();
    newDirection.Active = true;

    this.BOMCuttingListConvertDirectionService.BaseParameter.BaseModel = newDirection;
    this.BOMCuttingListConvertDirectionService.SaveAsync().subscribe(
      (response: any) => {
        const groupLabel = this.SelectedDirection === 'Both' ? 'Cả hai (A/B)' : this.SelectedDirection;
        this.NotificationService.success(`Đã thêm ký hiệu vào Nhóm ${groupLabel} thành công!`);
        this.SymbolInput = '';
        this.DescriptionInput = '';
        this.LoadData();
      },
      (error: any) => {
        this.NotificationService.warn(error?.error?.Message || 'Lưu ký hiệu thất bại.');
      }
    );
  }

  CycleDirection(item: BOMCuttingListConvertDirection): void {
    const currentGroup = (item.Name || '').trim().toUpperCase();
    let targetGroup = 'A';
    if (currentGroup === 'A') {
      targetGroup = 'B';
    } else if (currentGroup === 'B') {
      targetGroup = 'Both';
    } else {
      targetGroup = 'A';
    }

    item.Name = targetGroup;
    this.BOMCuttingListConvertDirectionService.BaseParameter.BaseModel = item;
    this.BOMCuttingListConvertDirectionService.SaveAsync().subscribe(
      () => {
        const label = targetGroup === 'Both' ? 'Cả hai (A/B)' : targetGroup;
        this.NotificationService.success(`Đã chuyển ký hiệu "${item.Code}" sang Nhóm ${label}.`);
        this.LoadData();
      },
      (error: any) => {
        this.NotificationService.warn(error?.error?.Message || 'Chuyển nhóm thất bại.');
        this.LoadData();
      }
    );
  }

  MoveToGroup(item: BOMCuttingListConvertDirection, targetGroup: 'A' | 'B' | 'Both'): void {
    if (item.Name === targetGroup) {
      return;
    }

    item.Name = targetGroup;
    this.BOMCuttingListConvertDirectionService.BaseParameter.BaseModel = item;
    this.BOMCuttingListConvertDirectionService.SaveAsync().subscribe(
      () => {
        const label = targetGroup === 'Both' ? 'Cả hai (A/B)' : targetGroup;
        this.NotificationService.success(`Đã chuyển ký hiệu "${item.Code}" sang Nhóm ${label}.`);
        this.LoadData();
      },
      (error: any) => {
        this.NotificationService.warn(error?.error?.Message || 'Chuyển nhóm thất bại.');
        this.LoadData();
      }
    );
  }

  DeleteItem(item: BOMCuttingListConvertDirection): void {
    const label = item.Name === 'Both' ? 'Cả hai (A/B)' : item.Name;
    if (!confirm(`Bạn có chắc chắn muốn xóa ký hiệu "${item.Code}" khỏi Nhóm ${label}?`)) {
      return;
    }

    this.BOMCuttingListConvertDirectionService.BaseParameter.BaseModel = item;
    this.BOMCuttingListConvertDirectionService.RemoveAsync().subscribe(
      () => {
        this.NotificationService.success(`Đã xóa ký hiệu "${item.Code}".`);
        this.LoadData();
      },
      (error: any) => {
        this.NotificationService.warn(error?.error?.Message || 'Xóa ký hiệu thất bại.');
      }
    );
  }
}
