import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HRMMembershipSalaryPerMonth001Component } from './hrmmembership-salary-per-month001.component';

describe('HRMMembershipSalaryPerMonth001Component', () => {
  let component: HRMMembershipSalaryPerMonth001Component;
  let fixture: ComponentFixture<HRMMembershipSalaryPerMonth001Component>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ HRMMembershipSalaryPerMonth001Component ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(HRMMembershipSalaryPerMonth001Component);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
