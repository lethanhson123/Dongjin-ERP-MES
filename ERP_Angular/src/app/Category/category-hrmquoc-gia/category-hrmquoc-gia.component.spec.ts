import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CategoryHRMQuocGiaComponent } from './category-hrmquoc-gia.component';

describe('CategoryHRMQuocGiaComponent', () => {
  let component: CategoryHRMQuocGiaComponent;
  let fixture: ComponentFixture<CategoryHRMQuocGiaComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CategoryHRMQuocGiaComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CategoryHRMQuocGiaComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
