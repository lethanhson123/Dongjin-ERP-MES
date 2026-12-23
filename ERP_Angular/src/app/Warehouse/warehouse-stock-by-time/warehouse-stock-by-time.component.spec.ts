import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WarehouseStockByTimeComponent } from './warehouse-stock-by-time.component';

describe('WarehouseStockByTimeComponent', () => {
  let component: WarehouseStockByTimeComponent;
  let fixture: ComponentFixture<WarehouseStockByTimeComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ WarehouseStockByTimeComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(WarehouseStockByTimeComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
