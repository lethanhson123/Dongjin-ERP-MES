import { Component, OnInit } from '@angular/core';
import { environment } from 'src/environments/environment';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { CategoryHRMLuongvaPhucapService } from 'src/app/shared/ERP/CategoryHRMLuongvaPhucap.service';
import { CategoryHRMLuongvaPhucap } from 'src/app/shared/ERP/CategoryHRMLuongvaPhucap.model';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

type SalaryGroup = 'CONTRACT' | 'ACTUAL' | 'DEDUCTION';

interface SalaryItem {
  id?: number;
  code: string;
  description: string;
  name: string;
  amount: number;
  isSaving?: boolean;
}

@Component({
  selector: 'app-category-luong-va-phu-cap',
  templateUrl: './category-luong-va-phu-cap.component.html',
  styleUrls: ['./category-luong-va-phu-cap.component.css']
})
export class CategoryLuongVaPhuCapComponent implements OnInit {
  contractItems: SalaryItem[] = [];
  actualItems: SalaryItem[] = [];
  deductionItems: SalaryItem[] = [];
  private readonly groupCodes: Record<SalaryGroup, string> = {
    CONTRACT: 'CONTRACT',
    ACTUAL: 'ACTUAL',
    DEDUCTION: 'DEDUCTION',
  };
  private readonly groupDescriptions: Record<SalaryGroup, string> = {
    CONTRACT: 'Lương trên HĐLĐ',
    ACTUAL: 'Lương thực tế phát sinh',
    DEDUCTION: 'Khấu trừ',
  };


  constructor(
    public CompanyService: CompanyService,
    public CategoryHRMLuongvaPhucapService: CategoryHRMLuongvaPhucapService,
  ) {
  }

  ngOnInit(): void {
    this.loadCompanies();
  }

  private loadCompanies(): void {
    const userID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.BaseParameter.Active = true;
    this.CompanyService.BaseParameter.MembershipID = userID;
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      (res) => {
        const list = (res as any)?.List || [];
        this.CompanyService.ListFilter = list.sort((a: any, b: any) => (a.SortOrder || 0) - (b.SortOrder || 0));
        if (this.CompanyService.ListFilter.length) {
          const currentCompanyID = this.CategoryHRMLuongvaPhucapService.BaseParameter.CompanyID;
          const selectedCompany = this.CompanyService.ListFilter.find((company: any) => company.ID === currentCompanyID);
          this.CategoryHRMLuongvaPhucapService.BaseParameter.CompanyID = selectedCompany?.ID ?? this.CompanyService.ListFilter[0].ID;
          this.loadSalaryItems();
        }
      },
    );
  }

  companyChange(): void {
    this.loadSalaryItems();
  }

  private mapItems(group: SalaryGroup, items: CategoryHRMLuongvaPhucap[] = []): SalaryItem[] {
    return items.map((item) => ({
      id: item.ID,
      code: item.Code || '',
      description: item.Description || this.groupDescriptions[group],
      name: item.Name || '',
      amount: Number(item.Price) || 0,
    }));
  }

  private loadSalaryItems(): void {
    const service = this.CategoryHRMLuongvaPhucapService;
    service.IsShowLoading = true;
    service.GetByCompanyIDToListAsync().subscribe((res) => {
      const list = ((res as BaseResult).List || []) as CategoryHRMLuongvaPhucap[];
      const groupForCode = (code?: string): SalaryGroup | undefined => {
        const normalized = (code || '').toUpperCase();
        return (Object.keys(this.groupCodes) as SalaryGroup[])
          .find((group) => normalized === this.groupCodes[group]);
      };
      service.List = list;
      const search = (service.BaseParameter.SearchString || '').trim().toLocaleLowerCase();
      service.ListFilter = search
        ? list.filter((item) => `${item.Name || ''} ${item.Code || ''} ${item.Description || ''}`.toLocaleLowerCase().includes(search))
        : list;
      this.contractItems = this.mapItems('CONTRACT', service.ListFilter.filter((item) => groupForCode(item.Code) === 'CONTRACT'));
      this.actualItems = this.mapItems('ACTUAL', service.ListFilter.filter((item) => groupForCode(item.Code) === 'ACTUAL'));
      this.deductionItems = this.mapItems('DEDUCTION', service.ListFilter.filter((item) => groupForCode(item.Code) === 'DEDUCTION'));
      service.IsShowLoading = false;
    }, () => {
      service.IsShowLoading = false;
    });
  }

  addItem(group: SalaryGroup): void {
    const item: SalaryItem = {
      code: this.groupCodes[group],
      description: this.groupDescriptions[group],
      name: '',
      amount: 0,
    };
    this.itemsForGroup(group).push(item);
  }

  saveItem(item: SalaryItem, group: SalaryGroup): void {
    const companyID = this.CategoryHRMLuongvaPhucapService.BaseParameter.CompanyID;
    if (!companyID || !item.name.trim() || item.isSaving) return;
    item.isSaving = true;
    const model = new CategoryHRMLuongvaPhucap();
    model.ID = item.id || 0;
    model.Code = this.groupCodes[group];
    model.Description = this.groupDescriptions[group];
    model.Name = item.name.trim();
    model.Price = Number(item.amount) || 0;
    model.CompanyID = Number(companyID);
    model.Active = true;
    const service = this.CategoryHRMLuongvaPhucapService;
    service.BaseParameter.CompanyID = model.CompanyID;
    service.BaseParameter.BaseModel = model;
    service.SaveAsync().subscribe({
      next: (res) => {
        const result = res as BaseResult;
        const saved = result.BaseModel as CategoryHRMLuongvaPhucap;
        if ((!result.StatusCode || result.StatusCode === 200) && saved?.ID) {
          item.id = saved.ID;
        } else {
          console.error('Lưu khoản lương thất bại:', result.Message || result);
        }
        item.isSaving = false;
      },
      error: (error) => {
        item.isSaving = false;
        console.error('Lỗi gọi API lưu khoản lương:', error);
      },
    });
  }

  deleteItem(item: SalaryItem, group: SalaryGroup): void {
    const items = this.itemsForGroup(group);
    const removeFromList = () => {
      const index = items.indexOf(item);
      if (index >= 0) items.splice(index, 1);
    };

    if (!item.id) {
      removeFromList();
      return;
    }

    const service = this.CategoryHRMLuongvaPhucapService;
    service.BaseParameter.BaseModel = { ID: item.id } as CategoryHRMLuongvaPhucap;
    service.RemoveAsync().subscribe(() => removeFromList());
  }

  private itemsForGroup(group: SalaryGroup): SalaryItem[] {
    if (group === 'CONTRACT') return this.contractItems;
    if (group === 'ACTUAL') return this.actualItems;
    return this.deductionItems;
  }
}
