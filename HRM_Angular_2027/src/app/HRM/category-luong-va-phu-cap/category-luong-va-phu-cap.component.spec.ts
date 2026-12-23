import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CategoryLuongVaPhuCapComponent } from './category-luong-va-phu-cap.component';

describe('CategoryLuongVaPhuCapComponent', () => {
  let component: CategoryLuongVaPhuCapComponent;
  let fixture: ComponentFixture<CategoryLuongVaPhuCapComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CategoryLuongVaPhuCapComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CategoryLuongVaPhuCapComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
