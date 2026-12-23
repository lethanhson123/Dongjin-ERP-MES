import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HRMNhanSuKeHoachCaLamViecDetailModalComponent } from './hrmnhan-su-ke-hoach-ca-lam-viec-detail-modal.component';

describe('HRMNhanSuKeHoachCaLamViecDetailModalComponent', () => {
  let component: HRMNhanSuKeHoachCaLamViecDetailModalComponent;
  let fixture: ComponentFixture<HRMNhanSuKeHoachCaLamViecDetailModalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ HRMNhanSuKeHoachCaLamViecDetailModalComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(HRMNhanSuKeHoachCaLamViecDetailModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
