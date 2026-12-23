import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WarehouseStockByValueStockModalComponent } from './warehouse-stock-by-value-stock-modal.component';

describe('WarehouseStockByValueStockModalComponent', () => {
  let component: WarehouseStockByValueStockModalComponent;
  let fixture: ComponentFixture<WarehouseStockByValueStockModalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ WarehouseStockByValueStockModalComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(WarehouseStockByValueStockModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
