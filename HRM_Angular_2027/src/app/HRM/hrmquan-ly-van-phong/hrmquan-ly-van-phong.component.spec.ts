import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HRMQuanLyVanPhongComponent } from './hrmquan-ly-van-phong.component';

describe('HRMQuanLyVanPhongComponent', () => {
  let component: HRMQuanLyVanPhongComponent;
  let fixture: ComponentFixture<HRMQuanLyVanPhongComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ HRMQuanLyVanPhongComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(HRMQuanLyVanPhongComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
