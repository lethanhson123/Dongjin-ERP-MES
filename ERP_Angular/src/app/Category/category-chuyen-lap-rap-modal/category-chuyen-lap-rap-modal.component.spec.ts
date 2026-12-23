import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CategoryChuyenLapRapModalComponent } from './category-chuyen-lap-rap-modal.component';

describe('CategoryChuyenLapRapModalComponent', () => {
  let component: CategoryChuyenLapRapModalComponent;
  let fixture: ComponentFixture<CategoryChuyenLapRapModalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CategoryChuyenLapRapModalComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CategoryChuyenLapRapModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
