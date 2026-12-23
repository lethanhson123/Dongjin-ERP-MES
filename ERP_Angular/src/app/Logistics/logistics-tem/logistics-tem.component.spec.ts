import { ComponentFixture, TestBed } from '@angular/core/testing';

import { LogisticsTemComponent } from './logistics-tem.component';

describe('LogisticsTemComponent', () => {
  let component: LogisticsTemComponent;
  let fixture: ComponentFixture<LogisticsTemComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ LogisticsTemComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(LogisticsTemComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
