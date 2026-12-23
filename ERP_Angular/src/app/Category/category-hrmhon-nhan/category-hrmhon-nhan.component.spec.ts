import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CategoryHRMHonNhanComponent } from './category-hrmhon-nhan.component';

describe('CategoryHRMHonNhanComponent', () => {
  let component: CategoryHRMHonNhanComponent;
  let fixture: ComponentFixture<CategoryHRMHonNhanComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CategoryHRMHonNhanComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CategoryHRMHonNhanComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
