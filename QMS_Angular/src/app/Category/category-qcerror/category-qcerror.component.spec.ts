import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CategoryQCErrorComponent } from './category-qcerror.component';

describe('CategoryQCErrorComponent', () => {
  let component: CategoryQCErrorComponent;
  let fixture: ComponentFixture<CategoryQCErrorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CategoryQCErrorComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CategoryQCErrorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
