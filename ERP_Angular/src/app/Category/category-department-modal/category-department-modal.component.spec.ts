import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CategoryDepartmentModalComponent } from './category-department-modal.component';

describe('CategoryDepartmentModalComponent', () => {
  let component: CategoryDepartmentModalComponent;
  let fixture: ComponentFixture<CategoryDepartmentModalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CategoryDepartmentModalComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CategoryDepartmentModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
