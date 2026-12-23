import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BOMViewComponent } from './bomview.component';

describe('BOMViewComponent', () => {
  let component: BOMViewComponent;
  let fixture: ComponentFixture<BOMViewComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ BOMViewComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(BOMViewComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
