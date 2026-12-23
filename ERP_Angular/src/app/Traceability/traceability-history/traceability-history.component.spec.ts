import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TraceabilityHistoryComponent } from './traceability-history.component';

describe('TraceabilityHistoryComponent', () => {
  let component: TraceabilityHistoryComponent;
  let fixture: ComponentFixture<TraceabilityHistoryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ TraceabilityHistoryComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(TraceabilityHistoryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
