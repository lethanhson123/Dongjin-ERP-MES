import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PerformanceListTagComponent } from './performance-list-tag.component';

describe('PerformanceListTagComponent', () => {
  let component: PerformanceListTagComponent;
  let fixture: ComponentFixture<PerformanceListTagComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ PerformanceListTagComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(PerformanceListTagComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
