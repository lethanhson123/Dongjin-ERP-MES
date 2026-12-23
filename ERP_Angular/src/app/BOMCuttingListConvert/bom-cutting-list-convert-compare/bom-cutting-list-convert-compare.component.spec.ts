import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BOMCuttingListConvertCompareComponent } from './bom-cutting-list-convert-compare.component';

describe('BOMCuttingListConvertCompareComponent', () => {
  let component: BOMCuttingListConvertCompareComponent;
  let fixture: ComponentFixture<BOMCuttingListConvertCompareComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ BOMCuttingListConvertCompareComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(BOMCuttingListConvertCompareComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
