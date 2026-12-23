import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MembershipLuongVaPhuCapModalComponent } from './membership-luong-va-phu-cap-modal.component';

describe('MembershipLuongVaPhuCapModalComponent', () => {
  let component: MembershipLuongVaPhuCapModalComponent;
  let fixture: ComponentFixture<MembershipLuongVaPhuCapModalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MembershipLuongVaPhuCapModalComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MembershipLuongVaPhuCapModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
