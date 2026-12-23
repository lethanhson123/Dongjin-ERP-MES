import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WarehouseOutputDetailScan2027Component } from './warehouse-output-detail-scan2027.component';

describe('WarehouseOutputDetailScan2027Component', () => {
  let component: WarehouseOutputDetailScan2027Component;
  let fixture: ComponentFixture<WarehouseOutputDetailScan2027Component>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ WarehouseOutputDetailScan2027Component ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(WarehouseOutputDetailScan2027Component);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
