import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HRMNgayNghiLeComponent } from './hrmngay-nghi-le.component';

describe('HRMNgayNghiLeComponent', () => {
  let component: HRMNgayNghiLeComponent;
  let fixture: ComponentFixture<HRMNgayNghiLeComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ HRMNgayNghiLeComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(HRMNgayNghiLeComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
