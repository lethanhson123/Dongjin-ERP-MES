import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HRMChamCongTheoLichComponent } from './hrmcham-cong-theo-lich.component';

describe('HRMChamCongTheoLichComponent', () => {
  let component: HRMChamCongTheoLichComponent;
  let fixture: ComponentFixture<HRMChamCongTheoLichComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ HRMChamCongTheoLichComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(HRMChamCongTheoLichComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
