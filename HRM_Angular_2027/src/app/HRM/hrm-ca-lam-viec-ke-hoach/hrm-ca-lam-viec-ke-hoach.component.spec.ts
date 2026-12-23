import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HRMCaLamViecKeHoachComponent } from './hrm-ca-lam-viec-ke-hoach.component';

describe('HRMCaLamViecKeHoachComponent', () => {
  let component: HRMCaLamViecKeHoachComponent;
  let fixture: ComponentFixture<HRMCaLamViecKeHoachComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ HRMCaLamViecKeHoachComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(HRMCaLamViecKeHoachComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
