import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HRMQuanLyCongNhanComponent } from './hrmquan-ly-cong-nhan.component';

describe('HRMQuanLyCongNhanComponent', () => {
  let component: HRMQuanLyCongNhanComponent;
  let fixture: ComponentFixture<HRMQuanLyCongNhanComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ HRMQuanLyCongNhanComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(HRMQuanLyCongNhanComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
