import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MemberShipListModal02Component } from './member-ship-list-modal02.component';

describe('MemberShipListModal02Component', () => {
  let component: MemberShipListModal02Component;
  let fixture: ComponentFixture<MemberShipListModal02Component>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MemberShipListModal02Component ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MemberShipListModal02Component);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('shows a warning when preview contains memberships that will be created', () => {
    component.List = [{ ID: 0, UserName: 'MISSING01', Name: 'Nguyen Van A' } as any];
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('MISSING01');
    expect(fixture.nativeElement.textContent).toContain('chưa có hồ sơ');
  });
});
