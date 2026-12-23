import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MembershipMenuGroupModalComponent } from './membership-menu-group-modal.component';

describe('MembershipMenuGroupModalComponent', () => {
  let component: MembershipMenuGroupModalComponent;
  let fixture: ComponentFixture<MembershipMenuGroupModalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MembershipMenuGroupModalComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MembershipMenuGroupModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
