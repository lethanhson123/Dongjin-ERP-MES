import { ComponentFixture, TestBed } from '@angular/core/testing';

import { IQCComponent } from './iqc.component';

describe('IQCComponent', () => {
  let component: IQCComponent;
  let fixture: ComponentFixture<IQCComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ IQCComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(IQCComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
