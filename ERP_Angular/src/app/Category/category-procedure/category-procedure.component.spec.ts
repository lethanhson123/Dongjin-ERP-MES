import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CategoryProcedureComponent } from './category-procedure.component';

describe('CategoryProcedureComponent', () => {
  let component: CategoryProcedureComponent;
  let fixture: ComponentFixture<CategoryProcedureComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CategoryProcedureComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CategoryProcedureComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
