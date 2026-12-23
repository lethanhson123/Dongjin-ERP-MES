import { Component, OnInit, ViewChild, ChangeDetectorRef, Inject } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { WarehouseStockByValue } from 'src/app/shared/ERP/WarehouseStockByValue.model';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { WarehouseStockService } from 'src/app/shared/ERP/WarehouseStock.service';
import * as XLSX from 'xlsx';

export interface WarehouseStockByTimeDetailModalData {
  ActionType: 'In' | 'Out';
  PeriodName: string;
  DateRange: string;
  CategoryDepartmentID: number;
  SearchString?: string;
  DateBegin: Date;
  DateEnd: Date;
  TotalValue: number;
}

@Component({
  selector: 'app-warehouse-stock-by-time-detail-modal',
  templateUrl: './warehouse-stock-by-time-detail-modal.component.html',
  styleUrls: ['./warehouse-stock-by-time-detail-modal.component.css']
})
export class WarehouseStockByTimeDetailModalComponent implements OnInit {
  DisplayColumns: string[] = [];
  DisplayColumnsIn: string[] = ['No', 'DateScan', 'BarcodeID', 'Barcode', 'MaterialID', 'MaterialName', 'ProductionCode', 'InvoiceInputID', 'Quantity', 'Price', 'TotalFinal'];
  DisplayColumnsOut: string[] = ['No', 'DateScan', 'BarcodeID', 'Barcode', 'MaterialID', 'MaterialName', 'ProductionCode', 'InvoiceInputID', 'Quantity', 'Price', 'TotalFinal'];

  DetailList: WarehouseStockByValue[] = [];
  DataSource!: MatTableDataSource<WarehouseStockByValue>;
  IsShowLoading: boolean = false;
  SearchKeyword: string = '';
  ApiTotalValue: number = 0;

  @ViewChild('DetailSort') DetailSort: MatSort;
  @ViewChild('DetailPaginator') DetailPaginator: MatPaginator;

  constructor(
    public DialogRef: MatDialogRef<WarehouseStockByTimeDetailModalComponent>,
    @Inject(MAT_DIALOG_DATA) public Data: WarehouseStockByTimeDetailModalData,
    public WarehouseStockService: WarehouseStockService,
    private ChangeDetectorRef: ChangeDetectorRef,
  ) {
  }

  ngOnInit(): void {
    if (this.Data.ActionType === 'In') {
      this.DisplayColumns = this.DisplayColumnsIn;
    } else {
      this.DisplayColumns = this.DisplayColumnsOut;
    }
    this.SearchDetail();
  }

  SearchDetail() {
    this.WarehouseStockService.BaseParameter.CategoryDepartmentID = this.Data.CategoryDepartmentID;
    this.WarehouseStockService.BaseParameter.SearchString = this.Data.SearchString || '';
    this.WarehouseStockService.BaseParameter.DateBegin = this.Data.DateBegin;
    this.WarehouseStockService.BaseParameter.DateEnd = this.Data.DateEnd;
    this.IsShowLoading = true;

    const request$ = this.Data.ActionType === 'In'
      ? this.WarehouseStockService.GetStockByTimeInputDetailToListAsync()
      : this.WarehouseStockService.GetStockByTimeOutputDetailToListAsync();

    request$.subscribe(
      res => {
        const baseResult = res as BaseResult;
        this.DetailList = (baseResult.List as WarehouseStockByValue[]) || [];
        this.ApiTotalValue = baseResult.Count01 || 0;
        this.DataSource = new MatTableDataSource(this.DetailList);
        this.DataSource.sort = this.DetailSort;
        this.DataSource.paginator = this.DetailPaginator;

        // Custom filter tìm kiếm theo nhiều trường
        this.DataSource.filterPredicate = (item: WarehouseStockByValue, filter: string) => {
          const barcode = item.Barcode ? item.Barcode.toLowerCase() : '';
          const materialName = item.MaterialName ? item.MaterialName.toLowerCase() : '';
          const productionCode = item.ProductionCode ? item.ProductionCode.toLowerCase() : '';
          const invoiceCode = item.InvoiceInputCode ? item.InvoiceInputCode.toLowerCase() : '';
          const materialID = item.MaterialID ? item.MaterialID.toString() : '';
          return barcode.includes(filter) || materialName.includes(filter) || productionCode.includes(filter) || invoiceCode.includes(filter) || materialID.includes(filter);
        };

        this.ApplyFilter();
        this.ChangeDetectorRef.detectChanges();
      },
      err => {
      },
      () => {
        this.IsShowLoading = false;
        this.ChangeDetectorRef.detectChanges();
      }
    );
  }

  ApplyFilter() {
    if (this.DataSource) {
      this.DataSource.filter = this.SearchKeyword.trim().toLowerCase();
      if (this.DataSource.paginator) {
        this.DataSource.paginator.firstPage();
      }
    }
  }

  GetTotalPrice(): number {
    // Nếu người dùng gõ từ khóa tìm kiếm (filter): tính tổng theo dữ liệu đã filter
    if (this.SearchKeyword && this.DataSource && this.DataSource.filteredData) {
      return this.DataSource.filteredData.reduce((sum, item) => sum + (item.TotalFinal || 0), 0);
    }
    // Mặc định: lấy tổng chính thức do API Backend tính toán và trả về
    return this.ApiTotalValue;
  }

  ExportExcel() {
    if (!this.DetailList || this.DetailList.length === 0) {
      return;
    }

    const worksheetData: any[][] = [
      [
        'No',
        'Scan Date',
        'Barcode ID',
        'Barcode',
        'Material ID',
        'Material Name',
        'Production Code',
        'Invoice ID',
        'Invoice Code',
        'Quantity',
        'Price (USD)',
        'Total (USD)',
      ],
      ...this.DetailList.map((item, index) => [
        index + 1,
        item.DateScan ? new Date(item.DateScan).toLocaleString() : '',
        item.BarcodeID || '',
        item.Barcode || '',
        item.MaterialID || '',
        item.MaterialName || '',
        item.ProductionCode || '',
        item.InvoiceInputID || '',
        item.InvoiceInputCode || '',
        item.Quantity || 0,
        item.Price || 0,
        item.TotalFinal || 0,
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

    const typeLabel = this.Data.ActionType === 'In' ? 'Inward' : 'Outward';
    const fileName = `StockByTime_${typeLabel}_${this.Data.PeriodName}_${new Date().getTime()}.xlsx`;
    XLSX.writeFile(wb, fileName);
  }

  Close() {
    this.DialogRef.close();
  }
}
