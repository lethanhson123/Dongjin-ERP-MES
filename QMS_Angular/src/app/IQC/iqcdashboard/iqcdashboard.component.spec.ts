import { ComponentFixture, TestBed } from '@angular/core/testing';

import { IQCDashboardComponent } from './iqcdashboard.component';

describe('IQCDashboardComponent', () => {
  let component: IQCDashboardComponent;
  let fixture: ComponentFixture<IQCDashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ IQCDashboardComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(IQCDashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
