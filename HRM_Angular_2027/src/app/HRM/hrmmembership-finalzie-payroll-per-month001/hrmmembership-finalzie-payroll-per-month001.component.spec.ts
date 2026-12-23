import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HRMMembershipFinalziePayrollPerMonth001Component } from './hrmmembership-finalzie-payroll-per-month001.component';

describe('HRMMembershipFinalziePayrollPerMonth001Component', () => {
  let component: HRMMembershipFinalziePayrollPerMonth001Component;
  let fixture: ComponentFixture<HRMMembershipFinalziePayrollPerMonth001Component>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ HRMMembershipFinalziePayrollPerMonth001Component ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(HRMMembershipFinalziePayrollPerMonth001Component);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
