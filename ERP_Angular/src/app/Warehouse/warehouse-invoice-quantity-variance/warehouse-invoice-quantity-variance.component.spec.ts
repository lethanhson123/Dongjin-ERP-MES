import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WarehouseInvoiceQuantityVarianceComponent } from './warehouse-invoice-quantity-variance.component';

describe('WarehouseInvoiceQuantityVarianceComponent', () => {
  let component: WarehouseInvoiceQuantityVarianceComponent;
  let fixture: ComponentFixture<WarehouseInvoiceQuantityVarianceComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ WarehouseInvoiceQuantityVarianceComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(WarehouseInvoiceQuantityVarianceComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
