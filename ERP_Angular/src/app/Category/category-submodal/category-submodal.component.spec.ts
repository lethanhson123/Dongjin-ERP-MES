import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CategorySUBModalComponent } from './category-submodal.component';

describe('CategorySUBModalComponent', () => {
  let component: CategorySUBModalComponent;
  let fixture: ComponentFixture<CategorySUBModalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CategorySUBModalComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CategorySUBModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
