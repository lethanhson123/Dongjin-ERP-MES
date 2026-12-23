import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WarehouseStockByValueComponent } from './warehouse-stock-by-value.component';

describe('WarehouseStockByValueComponent', () => {
  let component: WarehouseStockByValueComponent;
  let fixture: ComponentFixture<WarehouseStockByValueComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ WarehouseStockByValueComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(WarehouseStockByValueComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
