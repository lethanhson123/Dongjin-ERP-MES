import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BOMTaktTimeModalComponent } from './bomtakt-time-modal.component';

describe('BOMTaktTimeModalComponent', () => {
  let component: BOMTaktTimeModalComponent;
  let fixture: ComponentFixture<BOMTaktTimeModalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ BOMTaktTimeModalComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(BOMTaktTimeModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
