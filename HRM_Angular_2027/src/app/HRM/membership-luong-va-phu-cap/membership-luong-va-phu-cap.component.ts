import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { CategoryHRMLuongvaPhucap } from 'src/app/shared/ERP/CategoryHRMLuongvaPhucap.model';
import { CategoryHRMLuongvaPhucapService } from 'src/app/shared/ERP/CategoryHRMLuongvaPhucap.service';
import { HRMMembershipLuongVaPhuCap } from 'src/app/shared/ERP/HRMMembershipLuongVaPhuCap.model';
import { HRMMembershipLuongVaPhuCapService } from 'src/app/shared/ERP/HRMMembershipLuongVaPhuCap.service';
import { HRMChamCongTongHopService } from 'src/app/shared/ERP/HRMChamCongTongHop.service';
import { NotificationService } from 'src/app/shared/Notification.service';
import { environment } from 'src/environments/environment';

@Component({
  selector: 'app-membership-luong-va-phu-cap',
  templateUrl: './membership-luong-va-phu-cap.component.html',
  styleUrls: ['./membership-luong-va-phu-cap.component.css'],
})
export class MembershipLuongVaPhuCapComponent implements OnChanges {
  @Input() membershipCode = '';
  @Input() membershipName = '';
  @Input() companyID = 0;
  @Input() isOffice = false;
  selectedMonth = this.toMonthInputValue(new Date());
  searchText = '';
  appliedSearchText = '';
  items: HRMMembershipLuongVaPhuCap[] = [];
  visibleItems: HRMMembershipLuongVaPhuCap[] = [];
  contractItems: HRMMembershipLuongVaPhuCap[] = [];
  actualItems: HRMMembershipLuongVaPhuCap[] = [];
  deductionItems: HRMMembershipLuongVaPhuCap[] = [];
  categories: CategoryHRMLuongvaPhucap[] = [];
  monthlyWorkedDays: number | null = null;
  private savedItems: HRMMembershipLuongVaPhuCap[] = [];
  private requestVersion = 0;
  private categoryRequestVersion = 0;
  private editingAmountInputs = new WeakSet<HTMLInputElement>();
  private readonly amountFormatter = new Intl.NumberFormat('vi-VN', { maximumFractionDigits: 0 });
  private readonly standardMonthlyWorkdays = 24;
  private readonly salaryPerWorkdayCategoryName = 'lương cơ bản';

  constructor(
    public recordService: HRMMembershipLuongVaPhuCapService,
    public categoryService: CategoryHRMLuongvaPhucapService,
    private attendanceService: HRMChamCongTongHopService,
    public notificationService: NotificationService,
  ) { }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['companyID']) this.loadCategories();
    if (changes['membershipCode'] || changes['companyID'] || changes['isOffice']) this.loadItems();
  }

  private loadCategories(): void {
    const version = ++this.categoryRequestVersion;
    this.categories = [];
    this.savedItems = [];
    if (!this.companyID) { this.rebuildItems(); return; }

    this.categoryService.BaseParameter.CompanyID = this.companyID;
    this.categoryService.GetByCompanyIDToListAsync().subscribe((res) => {
      if (version !== this.categoryRequestVersion) return;
      this.categories = (((res as BaseResult).List || []) as CategoryHRMLuongvaPhucap[])
        .filter((category) => category.Active !== false && !!category.ID && !!category.Name);
      this.rebuildItems();
    }, () => {
      if (version === this.categoryRequestVersion) {
        this.categories = [];
        this.rebuildItems();
      }
    });
  }

  private loadItems(): void {
    const version = ++this.requestVersion;
    this.items = [];
    this.savedItems = [];
    this.monthlyWorkedDays = null;
    if (!this.companyID || !this.membershipCode) { this.rebuildItems(); return; }
    const service = this.recordService;
    service.BaseParameter.CompanyID = this.companyID;
    service.BaseParameter.SearchString = this.membershipCode;
    service.BaseParameter.Date = this.monthStartDate(this.selectedMonth);
    service.IsShowLoading = true;
    this.loadMonthlyWorkedDays();
    service.GetByMemberShipCodeAndDate().subscribe({
      next: (res) => {
        if (version !== this.requestVersion) return;
        this.savedItems = (((res as BaseResult).List || []) as HRMMembershipLuongVaPhuCap[])
          .filter((item) => this.sameMembership(item.MembershipCode, this.membershipCode));
        this.recordService.IsShowLoading = false;
        this.rebuildItems();
      },
      error: () => { if (version === this.requestVersion) service.IsShowLoading = false; },
      complete: () => { if (version === this.requestVersion) service.IsShowLoading = false; },
    });
  }

  private loadMonthlyWorkedDays(): void {
    const [year, month] = this.selectedMonth.split('-').map(Number);
    const selectedMonth = this.selectedMonth;
    const membershipCode = this.membershipCode;
    const companyID = this.companyID;
    const parameter = {
      ...this.attendanceService.BaseParameter,
      CompanyID: companyID,
      CategoryHRMPhongBanID: 0,
      SearchString: membershipCode,
      Month: month,
      Year: year,
      BaseModel: { ...(this.attendanceService.BaseParameter.BaseModel || {}), IsOffice: this.isOffice },
    };
    this.attendanceService.GetByCompanyID_CategoryHRMPhongBanID_MonthAsyncToList(parameter).subscribe({
      next: (res: any) => {
        if (this.selectedMonth !== selectedMonth || this.membershipCode !== membershipCode || this.companyID !== companyID) return;
        const list = res?.List || [];
        this.monthlyWorkedDays = new Set(list.filter((row: any) => {
          const status = String(row.Status || '').trim();
          const dateKey = String(row.Date || '').substring(0, 10);
          const [rowYear, rowMonth] = dateKey.split('-').map(Number);
          return rowYear === year && rowMonth === month
            && status !== '' && status !== 'Nghỉ làm' && status !== 'Chưa cập nhật';
        }).map((row: any) => String(row.Date || '').substring(0, 10))).size;
        this.recalculateWorkdaySalary();
      },
      error: () => {
        if (this.selectedMonth === selectedMonth && this.membershipCode === membershipCode && this.companyID === companyID) {
          this.monthlyWorkedDays = null;
        }
      },
    });
  }

  isWorkdayItem(item: HRMMembershipLuongVaPhuCap): boolean {
    return (item.CategoryHRMLuongvaPhucapName || '').trim().toLocaleLowerCase('vi-VN') === 'lương theo ngày công';
  }

  actualQuantity(item: HRMMembershipLuongVaPhuCap): string | number {
    if (item.CategoryHRMLuongvaPhucapQuantity !== null && item.CategoryHRMLuongvaPhucapQuantity !== undefined) {
      return item.CategoryHRMLuongvaPhucapQuantity;
    }
    return this.isWorkdayItem(item) ? this.monthlyWorkedDays ?? '' : '';
  }

  setActualQuantity(item: HRMMembershipLuongVaPhuCap, value: string | number | null): void {
    const parsed = value === '' || value === null ? null : Number(value);
    item.CategoryHRMLuongvaPhucapQuantity = parsed !== null && Number.isFinite(parsed) && parsed >= 0 ? parsed : null;
    if (this.isWorkdayItem(item)) this.recalculateWorkdaySalary();
  }

  private calculateWorkdayAmount(item: HRMMembershipLuongVaPhuCap): number {
    const baseSalary = this.items.find(candidate =>
      (candidate.CategoryHRMLuongvaPhucapName || '').trim().toLocaleLowerCase('vi-VN') === this.salaryPerWorkdayCategoryName);
    const baseAmount = Number(baseSalary?.CategoryHRMLuongvaPhucapPrice || 0);
    const quantity = item.CategoryHRMLuongvaPhucapQuantity ?? this.monthlyWorkedDays ?? 0;
    return Math.round(baseAmount / this.standardMonthlyWorkdays * quantity);
  }

  private recalculateWorkdaySalary(): void {
    const workdayItem = this.items.find(item => this.isWorkdayItem(item));
    if (!workdayItem) return;
    workdayItem.CategoryHRMLuongvaPhucapPrice = this.calculateWorkdayAmount(workdayItem);
    this.rebuildGroupedItems();
  }

  private sameMembership(left?: string, right?: string): boolean {
    return (left || '').trim().toLocaleLowerCase() === (right || '').trim().toLocaleLowerCase();
  }

  private sameCategory(left?: number, right?: number): boolean {
    return Number(left) === Number(right);
  }

  private rebuildItems(): void {
    const categoryRows = this.categories.map((category) => {
      const saved = this.savedItems.find((item) =>
        this.sameCategory(item.CategoryHRMLuongvaPhucapID, category.ID) &&
        (this.monthKey(item.Date) === this.selectedMonth || !item.Date));
      return saved ? {
        ...saved,
        CategoryHRMLuongvaPhucapName: (saved as any).CategoryHRMLuongvaPhucapName || category.Name,
        CategoryHRMLuongvaPhucapPrice: Number((saved as any).CategoryHRMLuongvaPhucapPrice ?? (saved as any).Price) || 0,
        isDefault: false,
      } : {
        ID: 0,
        CategoryHRMLuongvaPhucapQuantity: null,
        MembershipCode: this.membershipCode,
        MembershipName: this.membershipName,
        CompanyID: this.companyID,
        CategoryHRMLuongvaPhucapID: category.ID,
        CategoryHRMLuongvaPhucapName: category.Name,
        CategoryHRMLuongvaPhucapPrice: category.Price || 0,
        Date: this.selectedMonth ? this.monthStartDate(this.selectedMonth) : undefined,
        Active: true,
        isDefault: true,
      } as HRMMembershipLuongVaPhuCap;
    });
    const savedWithoutCategory = this.savedItems.filter((item) =>
      !this.categories.some((category) => this.sameCategory(category.ID, item.CategoryHRMLuongvaPhucapID)) &&
      (this.monthKey(item.Date) === this.selectedMonth || !item.Date));
    this.items = [...categoryRows, ...savedWithoutCategory];
    this.rebuildGroupedItems();
    this.recalculateWorkdaySalary();
  }

  private rebuildGroupedItems(): void {
    const query = (this.appliedSearchText || '').trim().toLocaleLowerCase();
    this.visibleItems = query
      ? this.items.filter((item) => (item.CategoryHRMLuongvaPhucapName || '').toLocaleLowerCase().includes(query))
      : this.items;
    this.contractItems = this.visibleItems.filter((item) => this.groupCodeForItem(item) === 'CONTRACT');
    this.actualItems = this.visibleItems.filter((item) => this.groupCodeForItem(item) === 'ACTUAL');
    this.deductionItems = this.visibleItems.filter((item) => this.groupCodeForItem(item) === 'DEDUCTION');
  }

  search(): void {
    this.appliedSearchText = this.searchText;
    this.rebuildGroupedItems();
  }

  onSelectedMonthChange(value: string): void {
    this.selectedMonth = value;
    this.loadItems();
  }

  groupCodeForItem(item: HRMMembershipLuongVaPhuCap): string {
    const category = this.categories.find((value) => value.ID === item.CategoryHRMLuongvaPhucapID);
    return (category?.Code || '').toUpperCase();
  }

  addItem(group: 'CONTRACT' | 'ACTUAL' | 'DEDUCTION'): void {
    if (!this.membershipCode || !this.companyID) return;
    const category = this.categories.find((value) => (value.Code || '').toUpperCase() === group &&
      !this.items.some((item) => item.CategoryHRMLuongvaPhucapID === value.ID));
    if (!category) return;
    const item: HRMMembershipLuongVaPhuCap = {
      ID: 0,
      CategoryHRMLuongvaPhucapQuantity: null,
      MembershipCode: this.membershipCode,
      MembershipName: this.membershipName,
      CompanyID: this.companyID,
      CategoryHRMLuongvaPhucapID: category.ID,
      CategoryHRMLuongvaPhucapName: category.Name,
      CategoryHRMLuongvaPhucapPrice: category.Price || 0,
      Date: this.selectedMonth ? this.monthStartDate(this.selectedMonth) : undefined,
      Active: true,
      isDefault: true,
    };
    this.items.push(item);
    this.rebuildGroupedItems();
  }

  private monthKey(value?: Date | string): string {
    if (!value) return '';
    const raw = String(value);
    const dateOnly = raw.match(/^(\d{4})-(\d{2})/);
    if (dateOnly) return `${dateOnly[1]}-${dateOnly[2]}`;
    const date = value instanceof Date ? value : new Date(value);
    if (isNaN(date.getTime())) return '';
    return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}`;
  }

  private toMonthInputValue(value: Date): string {
    return `${value.getFullYear()}-${String(value.getMonth() + 1).padStart(2, '0')}`;
  }

  private monthStartDate(month: string): Date {
    const [year, monthNumber] = month.split('-').map(Number);
    return new Date(Date.UTC(year, monthNumber - 1, 1));
  }

  formatAmount(value?: number | null): string {
    if (value === null || value === undefined || !Number.isFinite(Number(value))) return '';
    return this.amountFormatter.format(Number(value));
  }

  amountInputValue(item: HRMMembershipLuongVaPhuCap, input: HTMLInputElement): string {
    return this.editingAmountInputs.has(input)
      ? input.value
      : this.formatAmount(item.CategoryHRMLuongvaPhucapPrice);
  }

  onAmountFocus(input: HTMLInputElement): void {
    this.editingAmountInputs.add(input);
  }

  onAmountInput(item: HRMMembershipLuongVaPhuCap, input: HTMLInputElement): void {
    const caret = input.selectionStart ?? input.value.length;
    const digitsBeforeCaret = input.value.slice(0, caret).replace(/[^0-9]/g, '').length;
    const digits = input.value.replace(/[^0-9]/g, '');
    const formatted = digits ? this.amountFormatter.format(Number(digits)) : '';
    input.value = formatted;
    item.CategoryHRMLuongvaPhucapPrice = digits ? Number(digits) : 0;

    let nextCaret = 0;
    let countedDigits = 0;
    while (nextCaret < formatted.length && countedDigits < digitsBeforeCaret) {
      if (/\d/.test(formatted[nextCaret])) countedDigits++;
      nextCaret++;
    }
    input.setSelectionRange(nextCaret, nextCaret);
    if ((item.CategoryHRMLuongvaPhucapName || '').trim().toLocaleLowerCase('vi-VN') === this.salaryPerWorkdayCategoryName) {
      this.recalculateWorkdaySalary();
    }
  }

  onAmountBlur(item: HRMMembershipLuongVaPhuCap, input: HTMLInputElement): void {
    this.editingAmountInputs.delete(input);
    input.value = this.formatAmount(item.CategoryHRMLuongvaPhucapPrice);
    if ((item.CategoryHRMLuongvaPhucapName || '').trim().toLocaleLowerCase('vi-VN') === this.salaryPerWorkdayCategoryName) {
      this.recalculateWorkdaySalary();
    }
  }

  categoryChange(item: HRMMembershipLuongVaPhuCap, categoryID: number): void {
    const category = this.categories.find((value) => value.ID === Number(categoryID));
    item.CategoryHRMLuongvaPhucapID = category?.ID;
    item.CategoryHRMLuongvaPhucapName = category?.Name;
    item.CategoryHRMLuongvaPhucapPrice = category?.Price || 0;
  }

  save(item: HRMMembershipLuongVaPhuCap): void {
    if (!item.CategoryHRMLuongvaPhucapID || !this.selectedMonth || item.isSaving) return;
    item.Date = this.monthStartDate(this.selectedMonth);
    item.isSaving = true;
    item.MembershipCode = this.membershipCode;
    item.MembershipName = this.membershipName;
    item.CompanyID = this.companyID;
    this.recordService.BaseParameter.BaseModel = item;
    this.recordService.SaveAsync().subscribe({
      next: (response) => {
        const result = response as BaseResult;
        const saved = result.BaseModel as HRMMembershipLuongVaPhuCap;
        if ((!result.StatusCode || result.StatusCode === 200) && saved) {
          item.ID = saved.ID;
          item.CategoryHRMLuongvaPhucapQuantity = saved.CategoryHRMLuongvaPhucapQuantity ?? item.CategoryHRMLuongvaPhucapQuantity;
          item.isDefault = false;
          item.ID = saved.ID;
          this.rebuildGroupedItems();
          const index = this.savedItems.findIndex((entry) => entry.CategoryHRMLuongvaPhucapID === item.CategoryHRMLuongvaPhucapID && this.monthKey(entry.Date) === this.selectedMonth);
          if (index >= 0) this.savedItems[index] = item;
          else this.savedItems.push(item);
          this.notificationService.success(environment.SaveSuccess);
        } else {
          this.notificationService.warn(result.Message || environment.SaveNotSuccess);
        }
        item.isSaving = false;
      },
      error: () => {
        item.isSaving = false;
        this.notificationService.warn(environment.SaveNotSuccess);
      },
      complete: () => { item.isSaving = false; },
    });
  }

  remove(item: HRMMembershipLuongVaPhuCap): void {
    if (!confirm(environment.DeleteConfirm)) return;

    if (!item.ID) {
      const category = this.categories.find((entry) => entry.ID === item.CategoryHRMLuongvaPhucapID);
      if (category) {
        item.CategoryHRMLuongvaPhucapPrice = category.Price || 0;
        item.Date = this.monthStartDate(this.selectedMonth);
        item.isDefault = true;
        this.notificationService.success(environment.DeleteSuccess);
      }
      return;
    }
    this.recordService.BaseParameter.ID = item.ID;
    this.recordService.RemoveAsync().subscribe({
      next: () => {
        this.savedItems = this.savedItems.filter((entry) => entry.ID !== item.ID);
        this.rebuildItems();
        this.notificationService.success(environment.DeleteSuccess);
      },
      error: () => this.notificationService.warn(environment.DeleteNotSuccess),
    });
  }
}
