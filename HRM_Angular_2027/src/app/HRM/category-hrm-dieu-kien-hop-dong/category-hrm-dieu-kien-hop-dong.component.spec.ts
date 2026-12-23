import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NotificationService } from 'src/app/shared/Notification.service';
import { CategoryHRMDieuKienHopDongService } from 'src/app/shared/ERP/CategoryHRMDieuKienHopDong.service';
import { CategoryHRMDieuKienHopDongComponent } from './category-hrm-dieu-kien-hop-dong.component';

describe('CategoryHRMDieuKienHopDongComponent', () => {
  let component: CategoryHRMDieuKienHopDongComponent;
  let fixture: ComponentFixture<CategoryHRMDieuKienHopDongComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [CategoryHRMDieuKienHopDongComponent],
      providers: [
        { provide: NotificationService, useValue: { IsMobile: true } },
        { provide: CategoryHRMDieuKienHopDongService, useValue: {
          List: [],
          BaseParameter: { SearchString: '' },
          DataSource: { data: [], filter: '' },
          DisplayColumns001: [],
        } },
      ]
    }).compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(CategoryHRMDieuKienHopDongComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
