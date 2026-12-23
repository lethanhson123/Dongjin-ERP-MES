import { Router } from '@angular/router';
import { TestBed } from '@angular/core/testing';
import { AppRoutingModule } from './app-routing.module';
import { CategoryHRMDieuKienHopDongComponent } from './HRM/category-hrm-dieu-kien-hop-dong/category-hrm-dieu-kien-hop-dong.component';
import { CategoryHRMQuocTichComponent } from './HRM/category-hrmquoc-tich/category-hrmquoc-tich.component';

describe('AppRoutingModule category routes', () => {
  let routes: any[];

  beforeEach(() => {
    TestBed.configureTestingModule({ imports: [AppRoutingModule] });
    routes = TestBed.inject(Router).config;
  });

  it('routes contract condition category to its existing screen', () => {
    const route = routes.find((item) => item.path === 'CategoryHRMDieuKienHopDong');
    expect(route?.component).toBe(CategoryHRMDieuKienHopDongComponent);
  });

  it('keeps the nationality category route registered', () => {
    const route = routes.find((item) => item.path === 'CategoryHRMQuocTich');
    expect(route?.component).toBe(CategoryHRMQuocTichComponent);
  });
});
