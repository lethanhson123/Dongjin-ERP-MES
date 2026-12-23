import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import * as XLSX from 'xlsx';
import * as FileSaver from 'file-saver';

import { WarehouseInventory } from 'src/app/shared/ERP/WarehouseInventory.model';
import { WarehouseInventoryService } from 'src/app/shared/ERP/WarehouseInventory.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';

export interface WarehouseInventoryItem extends WarehouseInventory {}

@Component({
  selector: 'app-wip',
  templateUrl: './wip.component.html',
  styleUrls: ['./wip.component.css'],
})
export class WIPComponent implements OnInit {
  @ViewChild('WarehouseInventorySort') WarehouseInventorySort: MatSort;
  @ViewChild('WarehouseInventoryPaginator') WarehouseInventoryPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public WarehouseInventoryService: WarehouseInventoryService,
    public CompanyService: CompanyService,
  ) {
    this.CompanySearch();
  }

  ngOnInit(): void {}
  ngAfterViewInit() {}
  CompanySearch() {
    this.CompanyService.ComponentGetByMembershipID_ActiveToListAsync(this.WarehouseInventoryService);
  }
  WarehouseInventorySearch() {    
    if (this.WarehouseInventoryService.BaseParameter.SearchString.length > 0) {
      this.WarehouseInventoryService.BaseParameter.SearchString = this.WarehouseInventoryService.BaseParameter.SearchString.trim();
      if (this.WarehouseInventoryService.DataSource) {
        this.WarehouseInventoryService.DataSource.filter = this.WarehouseInventoryService.BaseParameter.SearchString.toLowerCase();
      }
    } else {
      this.WarehouseInventoryService.IsShowLoading = true;
      this.WarehouseInventoryService.GetWIP20261104ByCompanyIDAsync().subscribe(
        (res) => {
          this.WarehouseInventoryService.List = (res as BaseResult).List.sort((a, b) => (a.Quantity00 < b.Quantity00 ? 1 : -1));
          this.WarehouseInventoryService.DataSource = new MatTableDataSource(this.WarehouseInventoryService.List);
          this.WarehouseInventoryService.DataSource.sort = this.WarehouseInventorySort;
          this.WarehouseInventoryService.DataSource.paginator = this.WarehouseInventoryPaginator;
        },
        (err) => {},
        () => {
          this.WarehouseInventoryService.IsShowLoading = false;
        },
      );
    }
  }
  WarehouseInventoryExcel() {
    const filteredData: WarehouseInventory[] = (this.WarehouseInventoryService.DataSource ? this.WarehouseInventoryService.DataSource.filteredData : []) as WarehouseInventory[];
    const worksheetData = [
      ['No', 'ID', 'OEM', 'Family', 'PART NO', 'STOCK', 'WAREHOUSE', 'WIP', 'Invoice'],
      ...filteredData.map((element, index) => [
        index + 1,
        element.ID || 0,
        element.Note || '',
        element.Description || '',
        element.MaterialCode || '',
        element.Quantity00 || 0,
        element.Quantity01 || 0,
        element.Quantity02 || 0,
        element.Quantity03 || 0,
      ]),
    ];
    const ws: XLSX.WorkSheet = XLSX.utils.aoa_to_sheet(worksheetData);

    // Auto width cho các cột
    const colWidths = worksheetData[0].map((_, colIndex) => {
      const maxLength = worksheetData.reduce((max, row) => {
        const val = row[colIndex] != null ? row[colIndex].toString() : '';
        return Math.max(max, val.length);
      }, 0);
      return { wch: maxLength + 3 };
    });
    ws['!cols'] = colWidths;

    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Sheet1');

    let DateNow = new Date();
    let DateCode =
      DateNow.getFullYear().toString().substring(2, 4) +
      ('0' + (DateNow.getMonth() + 1)).slice(-2) +
      ('0' + DateNow.getDate()).slice(-2) +
      ('0' + DateNow.getHours()).slice(-2) +
      ('0' + DateNow.getMinutes()).slice(-2) +
      ('0' + DateNow.getSeconds()).slice(-2);
    let filename = 'WIP-' + DateCode + '.xlsx';
    XLSX.writeFile(wb, filename);
  }
  WarehouseInventorySync() {
    this.WarehouseInventoryService.IsShowLoading = true;
    this.WarehouseInventoryService.SyncWIP20261104ByCompanyIDAsync().subscribe(
      (res) => {
        this.WarehouseInventorySearch();
      },
      (err) => {},
      () => {
        this.WarehouseInventoryService.IsShowLoading = false;
      },
    );
  }
}
