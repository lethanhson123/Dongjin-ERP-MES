import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BOMTaktTimeHistoryComponent } from './bomtakt-time-history.component';

describe('BOMTaktTimeHistoryComponent', () => {
  let component: BOMTaktTimeHistoryComponent;
  let fixture: ComponentFixture<BOMTaktTimeHistoryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ BOMTaktTimeHistoryComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(BOMTaktTimeHistoryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
