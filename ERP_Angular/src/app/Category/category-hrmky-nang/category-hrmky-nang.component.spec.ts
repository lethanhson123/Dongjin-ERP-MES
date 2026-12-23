import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CategoryHRMKyNangComponent } from './category-hrmky-nang.component';

describe('CategoryHRMKyNangComponent', () => {
  let component: CategoryHRMKyNangComponent;
  let fixture: ComponentFixture<CategoryHRMKyNangComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CategoryHRMKyNangComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CategoryHRMKyNangComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
