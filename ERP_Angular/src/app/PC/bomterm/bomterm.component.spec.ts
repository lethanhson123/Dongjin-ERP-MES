import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BOMTermComponent } from './bomterm.component';

describe('BOMTermComponent', () => {
  let component: BOMTermComponent;
  let fixture: ComponentFixture<BOMTermComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ BOMTermComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(BOMTermComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
