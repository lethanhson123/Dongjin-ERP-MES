import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ProductionOrderInfoSPSTComponent } from './production-order-info-spst.component';

describe('ProductionOrderInfoSPSTComponent', () => {
  let component: ProductionOrderInfoSPSTComponent;
  let fixture: ComponentFixture<ProductionOrderInfoSPSTComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ProductionOrderInfoSPSTComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ProductionOrderInfoSPSTComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
