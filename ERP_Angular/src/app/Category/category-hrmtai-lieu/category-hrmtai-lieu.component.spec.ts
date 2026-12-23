import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CategoryHRMTaiLieuComponent } from './category-hrmtai-lieu.component';

describe('CategoryHRMTaiLieuComponent', () => {
  let component: CategoryHRMTaiLieuComponent;
  let fixture: ComponentFixture<CategoryHRMTaiLieuComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CategoryHRMTaiLieuComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CategoryHRMTaiLieuComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
