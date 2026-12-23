import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HRMMembershipSalaryPerMonthComponent } from './hrmmembership-salary-per-month.component';

describe('HRMMembershipSalaryPerMonthComponent', () => {
  let component: HRMMembershipSalaryPerMonthComponent;
  let fixture: ComponentFixture<HRMMembershipSalaryPerMonthComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ HRMMembershipSalaryPerMonthComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(HRMMembershipSalaryPerMonthComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
