import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ProductionOrderInfoLeadNoComponent } from './production-order-info-lead-no.component';

describe('ProductionOrderInfoLeadNoComponent', () => {
  let component: ProductionOrderInfoLeadNoComponent;
  let fixture: ComponentFixture<ProductionOrderInfoLeadNoComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ProductionOrderInfoLeadNoComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ProductionOrderInfoLeadNoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
