import { ComponentFixture, TestBed } from '@angular/core/testing';

import { IQCErrorDialogComponent } from './iqcerror-dialog.component';

describe('IQCErrorDialogComponent', () => {
  let component: IQCErrorDialogComponent;
  let fixture: ComponentFixture<IQCErrorDialogComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ IQCErrorDialogComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(IQCErrorDialogComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
