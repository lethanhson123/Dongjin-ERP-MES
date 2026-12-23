import { Component, OnInit } from '@angular/core';
import { PageEvent } from '@angular/material/paginator';
import { MatTableDataSource } from '@angular/material/table';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { HRMChamCongNhaAn } from 'src/app/shared/ERP/HRMChamCongNhaAn.model';
import { HRMChamCongNhaAnService } from 'src/app/shared/ERP/HRMChamCongNhaAn.service';

@Component({
  selector: 'app-hrm-chon-mon-an-history',
  templateUrl: './hrm-chon-mon-an-history.component.html',
  styleUrls: ['./hrm-chon-mon-an-history.component.css'],
})
export class HrmChonMonAnHistoryComponent implements OnInit {
  DisplayColumns: string[] = ['No', 'ID', 'MembershipCode', 'Date', 'CategoryHRMSuatAnName'];
  TotalCount = 0;
  PageIndex = 0;
  PageSize = 10;
  ErrorMessage = '';

  constructor(public HRMChamCongNhaAnService: HRMChamCongNhaAnService) {}

  ngOnInit(): void {
    this.HRMChamCongNhaAnService.DataSource = new MatTableDataSource([]);
    this.LoadHistory();
  }

  LoadHistory(): void {
    this.HRMChamCongNhaAnService.BaseParameter.PageIndex = this.PageIndex;
    this.HRMChamCongNhaAnService.BaseParameter.PageSize = this.PageSize;
    this.HRMChamCongNhaAnService.IsShowLoading = true;
    this.ErrorMessage = '';
    this.HRMChamCongNhaAnService.GetMyHistoryPagedAsync().subscribe(
      (res) => {
        const result = res as BaseResult;
        this.HRMChamCongNhaAnService.List = (result.List || []) as HRMChamCongNhaAn[];
        this.TotalCount = result.TotalCount || 0;
        this.HRMChamCongNhaAnService.DataSource = new MatTableDataSource(this.HRMChamCongNhaAnService.List);
      },
      (error) => {
        this.ErrorMessage = error?.error?.Message || error?.error?.message || error?.message || 'Không tải được lịch sử chọn suất ăn.';
        this.HRMChamCongNhaAnService.DataSource = new MatTableDataSource([]);
      },
      () => {
        this.HRMChamCongNhaAnService.IsShowLoading = false;
      },
    );
  }

  PageChanged(event: PageEvent): void {
    this.PageIndex = event.pageIndex;
    this.PageSize = event.pageSize;
    this.LoadHistory();
  }
}
