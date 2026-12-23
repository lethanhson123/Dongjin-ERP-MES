import { ComponentFixture, TestBed } from '@angular/core/testing';

import { IQCHistoryComponent } from './iqchistory.component';

describe('IQCHistoryComponent', () => {
  let component: IQCHistoryComponent;
  let fixture: ComponentFixture<IQCHistoryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ IQCHistoryComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(IQCHistoryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
