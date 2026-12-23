import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CategoryProcessModalComponent } from './category-process-modal.component';

describe('CategoryProcessModalComponent', () => {
  let component: CategoryProcessModalComponent;
  let fixture: ComponentFixture<CategoryProcessModalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CategoryProcessModalComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CategoryProcessModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
