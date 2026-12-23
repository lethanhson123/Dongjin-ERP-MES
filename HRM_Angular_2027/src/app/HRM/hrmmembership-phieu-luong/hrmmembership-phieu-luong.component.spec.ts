import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HRMMembershipPhieuLuongComponent } from './hrmmembership-phieu-luong.component';

describe('HRMMembershipPhieuLuongComponent', () => {
  let component: HRMMembershipPhieuLuongComponent;
  let fixture: ComponentFixture<HRMMembershipPhieuLuongComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ HRMMembershipPhieuLuongComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(HRMMembershipPhieuLuongComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
