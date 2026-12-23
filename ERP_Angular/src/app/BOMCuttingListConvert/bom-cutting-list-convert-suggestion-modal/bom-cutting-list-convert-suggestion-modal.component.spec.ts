import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BOMCuttingListConvertSuggestionModalComponent } from './bom-cutting-list-convert-suggestion-modal.component';

describe('BOMCuttingListConvertSuggestionModalComponent', () => {
  let component: BOMCuttingListConvertSuggestionModalComponent;
  let fixture: ComponentFixture<BOMCuttingListConvertSuggestionModalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ BOMCuttingListConvertSuggestionModalComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(BOMCuttingListConvertSuggestionModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
