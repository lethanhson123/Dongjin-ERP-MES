import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HRMMyProfileComponent } from './hrmmy-profile.component';

describe('HRMMyProfileComponent', () => {
  let component: HRMMyProfileComponent;
  let fixture: ComponentFixture<HRMMyProfileComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ HRMMyProfileComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(HRMMyProfileComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
