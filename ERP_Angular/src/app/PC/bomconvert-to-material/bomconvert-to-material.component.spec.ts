import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BOMConvertToMaterialComponent } from './bomconvert-to-material.component';

describe('BOMConvertToMaterialComponent', () => {
  let component: BOMConvertToMaterialComponent;
  let fixture: ComponentFixture<BOMConvertToMaterialComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ BOMConvertToMaterialComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(BOMConvertToMaterialComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
