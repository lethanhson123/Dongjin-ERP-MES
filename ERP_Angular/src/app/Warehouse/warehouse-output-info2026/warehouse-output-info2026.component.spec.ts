import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WarehouseOutputInfo2026Component } from './warehouse-output-info2026.component';

describe('WarehouseOutputInfo2026Component', () => {
  let component: WarehouseOutputInfo2026Component;
  let fixture: ComponentFixture<WarehouseOutputInfo2026Component>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ WarehouseOutputInfo2026Component ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(WarehouseOutputInfo2026Component);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
