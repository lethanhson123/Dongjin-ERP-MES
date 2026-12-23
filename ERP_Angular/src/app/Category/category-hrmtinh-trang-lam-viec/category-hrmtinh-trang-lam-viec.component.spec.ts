import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CategoryHRMTinhTrangLamViecComponent } from './category-hrmtinh-trang-lam-viec.component';

describe('CategoryHRMTinhTrangLamViecComponent', () => {
  let component: CategoryHRMTinhTrangLamViecComponent;
  let fixture: ComponentFixture<CategoryHRMTinhTrangLamViecComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CategoryHRMTinhTrangLamViecComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CategoryHRMTinhTrangLamViecComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
