import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WIPHistoryComponent } from './wiphistory.component';

describe('WIPHistoryComponent', () => {
  let component: WIPHistoryComponent;
  let fixture: ComponentFixture<WIPHistoryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ WIPHistoryComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(WIPHistoryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
