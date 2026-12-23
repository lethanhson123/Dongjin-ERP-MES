import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BOMViewInfoComponent } from './bomview-info.component';

describe('BOMViewInfoComponent', () => {
  let component: BOMViewInfoComponent;
  let fixture: ComponentFixture<BOMViewInfoComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ BOMViewInfoComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(BOMViewInfoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
