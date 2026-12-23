import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CategoryHRMQuanHuyenComponent } from './category-hrmquan-huyen.component';

describe('CategoryHRMQuanHuyenComponent', () => {
  let component: CategoryHRMQuanHuyenComponent;
  let fixture: ComponentFixture<CategoryHRMQuanHuyenComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CategoryHRMQuanHuyenComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CategoryHRMQuanHuyenComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
