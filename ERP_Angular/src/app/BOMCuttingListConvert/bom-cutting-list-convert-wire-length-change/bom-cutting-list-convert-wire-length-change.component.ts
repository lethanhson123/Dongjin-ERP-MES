import { AfterViewInit, Component, ViewChild } from '@angular/core';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { NotificationService } from 'src/app/shared/Notification.service';
import { BOMCuttingListConvertWireLengthChange } from 'src/app/shared/ERP/BOMCuttingListConvertWireLengthChange.model';
import { BOMCuttingListConvertWireLengthChangeService } from 'src/app/shared/ERP/BOMCuttingListConvertWireLengthChange.service';

@Component({
  selector: 'app-bom-cutting-list-convert-wire-length-change',
  templateUrl: './bom-cutting-list-convert-wire-length-change.component.html'
})
export class BOMCuttingListConvertWireLengthChangeComponent implements AfterViewInit {
  @ViewChild('WireLengthChangeSort') WireLengthChangeSort: MatSort;
  @ViewChild('WireLengthChangePaginator') WireLengthChangePaginator: MatPaginator;

  ErrorMessage: string = '';
  private readonly EmptyCirNoMessage = 'Nhập Wire Name để tự tính Cir_no.';

  constructor(
    public NotificationService: NotificationService,
    public BOMCuttingListConvertWireLengthChangeService: BOMCuttingListConvertWireLengthChangeService
  ) {}

  ngAfterViewInit(): void {
    setTimeout(() => {
      this.WireLengthChangeSearch();
    });
  }

  WireLengthChangeSearch(): void {
    const searchString = this.BOMCuttingListConvertWireLengthChangeService.BaseParameter.SearchString?.trim() || '';

    if (searchString && this.BOMCuttingListConvertWireLengthChangeService.List) {
      this.BOMCuttingListConvertWireLengthChangeService.DataSource.filter = searchString.toLocaleLowerCase();
      return;
    }

    this.BOMCuttingListConvertWireLengthChangeService.SearchAll(
      this.WireLengthChangeSort,
      this.WireLengthChangePaginator
    );
  }

  WireLengthChangeLeadNoChange(element: BOMCuttingListConvertWireLengthChange): void {
    const leadNo = (element.LeadNo || '').trim();
    const dotIndex = leadNo.indexOf('.');
    const circuitNo = dotIndex >= 0 ? leadNo.substring(0, dotIndex).trim() : leadNo;
    element.Cir_no = circuitNo.replace(/-\d+$/, '');
    this.ErrorMessage = '';
  }

  WireLengthChangeSave(element: BOMCuttingListConvertWireLengthChange): void {
    const leadNo = (element.LeadNo || '').trim();
    const cirNo = (element.Cir_no || '').trim();

    if (!leadNo) {
      this.ErrorMessage = 'Wire Name không được để trống.';
      return;
    }
    if (!cirNo) {
      this.ErrorMessage = this.EmptyCirNoMessage;
      return;
    }
    if (element.OriginalLength === null || element.OriginalLength === undefined || element.OriginalLength <= 0
      || element.ChangedLength === null || element.ChangedLength === undefined || element.ChangedLength <= 0) {
      this.ErrorMessage = 'Original Length và Changed Length phải lớn hơn 0.';
      return;
    }
    if (element.OriginalLength >= 1000000000000000 || element.ChangedLength >= 1000000000000000) {
      this.ErrorMessage = 'Chiều dài không được vượt quá giới hạn decimal(18,3).';
      return;
    }
    if (element.OriginalLength === element.ChangedLength) {
      this.ErrorMessage = 'Original Length và Changed Length không được bằng nhau.';
      return;
    }

    element.LeadNo = leadNo;
    element.Cir_no = cirNo;
    element.Active = true;
    this.ErrorMessage = '';
    this.BOMCuttingListConvertWireLengthChangeService.BaseParameter.BaseModel = element;
    this.BOMCuttingListConvertWireLengthChangeService.BaseParameter.ID = element.ID;
    this.BOMCuttingListConvertWireLengthChangeService.IsShowLoading = true;
    this.BOMCuttingListConvertWireLengthChangeService.SaveAsync().subscribe(
      (response: any) => {
        if (response?.StatusCode !== 200) {
          this.ErrorMessage = response?.Message || 'Lưu Wire Length Change thất bại.';
          return;
        }
        this.BOMCuttingListConvertWireLengthChangeService.SearchAll(
          this.WireLengthChangeSort,
          this.WireLengthChangePaginator
        );
      },
      (error) => {
        this.ErrorMessage = error?.error?.Message || 'Lưu Wire Length Change thất bại.';
      },
      () => {
        this.BOMCuttingListConvertWireLengthChangeService.IsShowLoading = false;
      }
    );
  }

  WireLengthChangeDelete(element: BOMCuttingListConvertWireLengthChange): void {
    this.ErrorMessage = '';
    if (!confirm('Do you want to delete this data?')) {
      return;
    }

    this.BOMCuttingListConvertWireLengthChangeService.BaseParameter.BaseModel = element;
    this.BOMCuttingListConvertWireLengthChangeService.BaseParameter.ID = element.ID;
    this.BOMCuttingListConvertWireLengthChangeService.IsShowLoading = true;
    this.BOMCuttingListConvertWireLengthChangeService.RemoveAsync().subscribe(
      (response: any) => {
        if (response?.StatusCode !== 200) {
          this.ErrorMessage = response?.Message || 'Xóa Wire Length Change thất bại.';
          return;
        }
        this.BOMCuttingListConvertWireLengthChangeService.SearchAll(
          this.WireLengthChangeSort,
          this.WireLengthChangePaginator
        );
      },
      (error) => {
        this.ErrorMessage = error?.error?.Message || 'Xóa Wire Length Change thất bại.';
      },
      () => {
        this.BOMCuttingListConvertWireLengthChangeService.IsShowLoading = false;
      }
    );
  }
}
