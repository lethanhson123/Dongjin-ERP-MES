import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ProductionOrderInfoProductionComponent } from './production-order-info-production.component';

describe('ProductionOrderInfoProductionComponent', () => {
  let component: ProductionOrderInfoProductionComponent;
  let fixture: ComponentFixture<ProductionOrderInfoProductionComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ProductionOrderInfoComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ProductionOrderInfoProductionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
