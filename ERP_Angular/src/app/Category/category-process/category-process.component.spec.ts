import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CategoryProcessComponent } from './category-process.component';

describe('CategoryProcessComponent', () => {
  let component: CategoryProcessComponent;
  let fixture: ComponentFixture<CategoryProcessComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CategoryProcessComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CategoryProcessComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
