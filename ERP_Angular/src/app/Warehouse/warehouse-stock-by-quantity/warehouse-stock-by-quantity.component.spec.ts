import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WarehouseStockByQuantityComponent } from './warehouse-stock-by-quantity.component';

describe('WarehouseStockByQuantityComponent', () => {
  let component: WarehouseStockByQuantityComponent;
  let fixture: ComponentFixture<WarehouseStockByQuantityComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ WarehouseStockByQuantityComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(WarehouseStockByQuantityComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
