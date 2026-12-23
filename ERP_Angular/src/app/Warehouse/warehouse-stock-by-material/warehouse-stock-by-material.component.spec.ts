import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WarehouseStockByMaterialComponent } from './warehouse-stock-by-material.component';

describe('WarehouseStockByMaterialComponent', () => {
  let component: WarehouseStockByMaterialComponent;
  let fixture: ComponentFixture<WarehouseStockByMaterialComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ WarehouseStockByMaterialComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(WarehouseStockByMaterialComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
