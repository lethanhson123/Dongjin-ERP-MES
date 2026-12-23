import { Component, OnInit, ViewChild, ChangeDetectorRef } from '@angular/core';
import { MatDialogRef } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { WarehouseStockByValue } from 'src/app/shared/ERP/WarehouseStockByValue.model';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { WarehouseStockService } from 'src/app/shared/ERP/WarehouseStock.service';

@Component({
  selector: 'app-warehouse-stock-by-value-total-price-modal',
  templateUrl: './warehouse-stock-by-value-total-price-modal.component.html',
  styleUrls: ['./warehouse-stock-by-value-total-price-modal.component.css']
})
export class WarehouseStockByValueTotalPriceModalComponent implements OnInit {
  DisplayColumns: string[] = ['No', 'BarcodeID', 'InvoiceInputID', 'InvoiceInputCode', 'Barcode', 'ProductID', 'QuantitySNP', 'Quantity', 'QuantityOutput', 'QuantityInventory', 'CategoryUnitName', 'Price', 'TotalFinal'];
  DetailList: WarehouseStockByValue[] | undefined;
  DataSource!: MatTableDataSource<WarehouseStockByValue>;
  IsShowLoading: boolean = false;
  IsShowZeroStock: boolean = false;

  @ViewChild('WarehouseStockByValueTotalPriceSort') WarehouseStockByValueTotalPriceSort: MatSort;

  constructor(
    public DialogRef: MatDialogRef<WarehouseStockByValueTotalPriceModalComponent>,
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
    this.WarehouseStockService.BaseParameter.ListID = this.GetInvoiceInputIDs(baseModel.InvoiceInputIDList);
    this.WarehouseStockService.BaseParameter.IsShowZeroStock = this.IsShowZeroStock;
    this.IsShowLoading = true;
    this.WarehouseStockService.GetStockByValueTotalPriceDetailToListAsync().subscribe(
      res => {
        this.DetailList = (res as BaseResult).List as WarehouseStockByValue[];
        this.DataSource = new MatTableDataSource(this.DetailList);
        this.DataSource.sort = this.WarehouseStockByValueTotalPriceSort;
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

  ShowZeroStockChange() {
    this.WarehouseStockService.BaseParameter.IsShowZeroStock = this.IsShowZeroStock;
    this.SearchDetail();
  }

  GetInvoiceInputIDs(invoiceInputIDList: string): number[] {
    if (!invoiceInputIDList) {
      return [];
    }
    return invoiceInputIDList.split(',').map(invoiceInputID => Number(invoiceInputID.trim())).filter(invoiceInputID => invoiceInputID > 0);
  }

  GetTotalStock(): number {
    if (!this.DetailList) {
      return 0;
    }
    return this.DetailList.reduce((sum, item) => sum + (item.QuantityInventory || 0), 0);
  }

  GetTotalPrice(): number {
    if (!this.DetailList) {
      return 0;
    }
    return this.DetailList.reduce((sum, item) => sum + (item.TotalFinal || 0), 0);
  }

  Close() {
    this.DialogRef.close();
  }
}
