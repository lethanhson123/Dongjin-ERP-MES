import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CategoryDepartmentViewComponent } from './category-department-view.component';

describe('CategoryDepartmentViewComponent', () => {
  let component: CategoryDepartmentViewComponent;
  let fixture: ComponentFixture<CategoryDepartmentViewComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CategoryDepartmentViewComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CategoryDepartmentViewComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
