import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OrderListInfoComponent } from './order-list-info.component';

describe('OrderListInfoComponent', () => {
  let component: OrderListInfoComponent;
  let fixture: ComponentFixture<OrderListInfoComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ OrderListInfoComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(OrderListInfoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
