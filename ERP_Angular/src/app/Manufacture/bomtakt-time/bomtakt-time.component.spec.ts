import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BOMTaktTimeComponent } from './bomtakt-time.component';

describe('BOMTaktTimeComponent', () => {
  let component: BOMTaktTimeComponent;
  let fixture: ComponentFixture<BOMTaktTimeComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ BOMTaktTimeComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(BOMTaktTimeComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
