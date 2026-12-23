import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BOMCuttingListConvertComponent } from './bom-cutting-list-convert.component';

describe('BOMCuttingListConvertComponent', () => {
  let component: BOMCuttingListConvertComponent;
  let fixture: ComponentFixture<BOMCuttingListConvertComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ BOMCuttingListConvertComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(BOMCuttingListConvertComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
