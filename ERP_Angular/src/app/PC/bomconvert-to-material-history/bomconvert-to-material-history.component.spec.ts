import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BOMConvertToMaterialHistoryComponent } from './bomconvert-to-material-history.component';

describe('BOMConvertToMaterialHistoryComponent', () => {
  let component: BOMConvertToMaterialHistoryComponent;
  let fixture: ComponentFixture<BOMConvertToMaterialHistoryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ BOMConvertToMaterialHistoryComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(BOMConvertToMaterialHistoryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
