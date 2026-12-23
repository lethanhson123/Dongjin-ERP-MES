import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WarehouseInputDetailBarcodeQCErrorDialogComponent } from './warehouse-input-detail-barcode-qcerror-dialog.component';

describe('WarehouseInputDetailBarcodeQCErrorDialogComponent', () => {
  let component: WarehouseInputDetailBarcodeQCErrorDialogComponent;
  let fixture: ComponentFixture<WarehouseInputDetailBarcodeQCErrorDialogComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ WarehouseInputDetailBarcodeQCErrorDialogComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(WarehouseInputDetailBarcodeQCErrorDialogComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
