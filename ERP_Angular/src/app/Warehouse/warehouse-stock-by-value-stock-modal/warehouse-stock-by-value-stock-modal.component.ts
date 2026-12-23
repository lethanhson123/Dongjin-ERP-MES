import { Component, OnInit, ViewChild, ChangeDetectorRef } from '@angular/core';
import { MatDialogRef } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { WarehouseStockByValue } from 'src/app/shared/ERP/WarehouseStockByValue.model';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { WarehouseStockService } from 'src/app/shared/ERP/WarehouseStock.service';

@Component({
  selector: 'app-warehouse-stock-by-value-stock-modal',
  templateUrl: './warehouse-stock-by-value-stock-modal.component.html',
  styleUrls: ['./warehouse-stock-by-value-stock-modal.component.css']
})
export class WarehouseStockByValueStockModalComponent implements OnInit {
  DisplayColumns: string[] = ['No', 'BarcodeID', 'InvoiceInputID', 'DateScan', 'MaterialName', 'Barcode', 'ProductionCode', 'Quantity', 'QuantityOutput', 'QuantityInventory'];
  DetailList: WarehouseStockByValue[] | undefined;
  DataSource!: MatTableDataSource<WarehouseStockByValue>;
  IsShowLoading: boolean = false;
  IsShowZeroStock: boolean = false;
  CategoryUnitName: string = '';

  @ViewChild('WarehouseStockByValueStockSort') WarehouseStockByValueStockSort: MatSort;

  constructor(
    public DialogRef: MatDialogRef<WarehouseStockByValueStockModalComponent>,
    public WarehouseStockService: WarehouseStockService,
    private ChangeDetectorRef: ChangeDetectorRef,
  ) {
  }

  ngOnInit(): void {
    this.IsShowZeroStock = this.WarehouseStockService.BaseParameter.IsShowZeroStock || false;
    this.SearchDetail();
  }

  SearchDetail() {
    let baseModel = this.WarehouseStockService.BaseParameter.BaseModel;
    if (!baseModel || !baseModel.ID) {
      return;
    }
    this.WarehouseStockService.BaseParameter.ID = baseModel.ID;
    this.WarehouseStockService.BaseParameter.IsShowZeroStock = this.IsShowZeroStock;
    this.IsShowLoading = true;
    this.WarehouseStockService.GetStockByValueStockDetailToListAsync().subscribe(
      res => {
        this.DetailList = (res as BaseResult).List as WarehouseStockByValue[];
        this.CategoryUnitName = this.GetCategoryUnitName();
        this.DataSource = new MatTableDataSource(this.DetailList);
        this.DataSource.sort = this.WarehouseStockByValueStockSort;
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

  GetTotalInput(): number {
    if (!this.DetailList) {
      return 0;
    }
    return this.DetailList.reduce((sum, item) => sum + (item.Quantity || 0), 0);
  }

  GetTotalOutput(): number {
    if (!this.DetailList) {
      return 0;
    }
    return this.DetailList.reduce((sum, item) => sum + (item.QuantityOutput || 0), 0);
  }

  GetTotalStock(): number {
    if (!this.DetailList) {
      return 0;
    }
    return this.DetailList.reduce((sum, item) => sum + (item.QuantityInventory || 0), 0);
  }

  GetCategoryUnitName(): string {
    if (!this.DetailList) {
      return '';
    }
    let ListCategoryUnitName = this.DetailList.map(item => item.CategoryUnitName).filter(unitName => unitName);
    return [...new Set(ListCategoryUnitName)].join(',');
  }

  ShowZeroStockChange() {
    this.WarehouseStockService.BaseParameter.IsShowZeroStock = this.IsShowZeroStock;
    this.SearchDetail();
  }

  Close() {
    this.DialogRef.close();
  }
}
