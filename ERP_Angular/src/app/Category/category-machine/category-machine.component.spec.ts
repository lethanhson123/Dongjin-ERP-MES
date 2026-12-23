import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CategoryMachineComponent } from './category-machine.component';

describe('CategoryMachineComponent', () => {
  let component: CategoryMachineComponent;
  let fixture: ComponentFixture<CategoryMachineComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CategoryMachineComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CategoryMachineComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
