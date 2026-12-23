import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MembershipMenuGroupComponent } from './membership-menu-group.component';

describe('MembershipMenuGroupComponent', () => {
  let component: MembershipMenuGroupComponent;
  let fixture: ComponentFixture<MembershipMenuGroupComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MembershipMenuGroupComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MembershipMenuGroupComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
