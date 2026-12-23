import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BOMDetailCompareComponent } from './bomdetail-compare.component';

describe('BOMDetailCompareComponent', () => {
  let component: BOMDetailCompareComponent;
  let fixture: ComponentFixture<BOMDetailCompareComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ BOMDetailCompareComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(BOMDetailCompareComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
