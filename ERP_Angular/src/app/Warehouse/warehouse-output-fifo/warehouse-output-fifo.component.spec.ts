import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WarehouseOutputFIFOComponent } from './warehouse-output-fifo.component';

describe('WarehouseOutputFIFOComponent', () => {
  let component: WarehouseOutputFIFOComponent;
  let fixture: ComponentFixture<WarehouseOutputFIFOComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ WarehouseOutputFIFOComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(WarehouseOutputFIFOComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
