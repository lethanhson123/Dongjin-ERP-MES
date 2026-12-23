import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MaterialConvertQuantityComponent } from './material-convert-quantity.component';

describe('MaterialConvertQuantityComponent', () => {
  let component: MaterialConvertQuantityComponent;
  let fixture: ComponentFixture<MaterialConvertQuantityComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MaterialConvertQuantityComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MaterialConvertQuantityComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
