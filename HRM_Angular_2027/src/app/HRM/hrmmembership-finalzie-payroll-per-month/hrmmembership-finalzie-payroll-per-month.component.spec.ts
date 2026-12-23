import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HRMMembershipFinalziePayrollPerMonthComponent } from './hrmmembership-finalzie-payroll-per-month.component';

describe('HRMMembershipFinalziePayrollPerMonthComponent', () => {
  let component: HRMMembershipFinalziePayrollPerMonthComponent;
  let fixture: ComponentFixture<HRMMembershipFinalziePayrollPerMonthComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ HRMMembershipFinalziePayrollPerMonthComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(HRMMembershipFinalziePayrollPerMonthComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
