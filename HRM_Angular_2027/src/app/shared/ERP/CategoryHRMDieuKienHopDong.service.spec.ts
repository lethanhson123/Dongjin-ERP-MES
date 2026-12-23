import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { LanguageService } from 'src/app/shared/Language.service';
import { CategoryHRMDieuKienHopDongService } from './CategoryHRMDieuKienHopDong.service';

describe('CategoryHRMDieuKienHopDongService', () => {
  let service: CategoryHRMDieuKienHopDongService;
  let languageService: LanguageService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [
        CategoryHRMDieuKienHopDongService,
        { provide: LanguageService, useValue: { Language: 'vi' } },
      ],
    });
    service = TestBed.inject(CategoryHRMDieuKienHopDongService);
    languageService = TestBed.inject(LanguageService);
  });

  it('uses Vietnamese name and falls back to the code when a translation is missing', () => {
    expect(service.getLocalizedName({ Code: 'TTD', Display: 'Thành Tín Đạt' } as any)).toBe('Thành Tín Đạt');
    expect(service.getLocalizedName({ Code: 'MD' } as any)).toBe('MD');
  });

  it('uses Korean name for Korean language', () => {
    (languageService as any).Language = 'kr';
    expect(service.getLocalizedName({ Code: 'REG', Display: 'Chính thức', Description: '정직원' } as any)).toBe('정직원');
  });
});
