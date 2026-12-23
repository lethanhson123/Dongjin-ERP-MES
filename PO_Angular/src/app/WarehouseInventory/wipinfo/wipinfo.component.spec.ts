import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WIPInfoComponent } from './wipinfo.component';

describe('WIPInfoComponent', () => {
  let component: WIPInfoComponent;
  let fixture: ComponentFixture<WIPInfoComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ WIPInfoComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(WIPInfoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
