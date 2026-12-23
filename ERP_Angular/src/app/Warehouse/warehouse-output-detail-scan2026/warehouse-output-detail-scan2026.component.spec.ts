import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WarehouseOutputDetailScan2026Component } from './warehouse-output-detail-scan2026.component';

describe('WarehouseOutputDetailScan2026Component', () => {
  let component: WarehouseOutputDetailScan2026Component;
  let fixture: ComponentFixture<WarehouseOutputDetailScan2026Component>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ WarehouseOutputDetailScan2026Component ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(WarehouseOutputDetailScan2026Component);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
