import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ProductionOrderDetailModalComponent } from './production-order-detail-modal.component';

describe('ProductionOrderDetailModalComponent', () => {
  let component: ProductionOrderDetailModalComponent;
  let fixture: ComponentFixture<ProductionOrderDetailModalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ProductionOrderDetailModalComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(ProductionOrderDetailModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
