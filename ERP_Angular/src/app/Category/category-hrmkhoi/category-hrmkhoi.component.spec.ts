import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CategoryHRMKhoiComponent } from './category-hrmkhoi.component';

describe('CategoryHRMKhoiComponent', () => {
  let component: CategoryHRMKhoiComponent;
  let fixture: ComponentFixture<CategoryHRMKhoiComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CategoryHRMKhoiComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CategoryHRMKhoiComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
