import { Component, OnInit, OnDestroy } from '@angular/core';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { Subscription } from 'rxjs';
import { finalize } from 'rxjs/operators';
import { HRMMembershipLuongVaPhuCapService } from 'src/app/shared/ERP/HRMMembershipLuongVaPhuCap.service';
import { environment } from 'src/environments/environment';

@Component({
  selector: 'app-hrmmembership-salary-per-month001',
  templateUrl: './hrmmembership-salary-per-month001.component.html',
  styleUrls: ['./hrmmembership-salary-per-month001.component.css']
})
export class HRMMembershipSalaryPerMonth001Component implements OnInit, OnDestroy {
  selectedMonth = new Date().getMonth() + 1;
  selectedYear = new Date().getFullYear();
  readonly months = Array.from({ length: 12 }, (_, index) => ({ value: index + 1, label: `${index + 1}` }));
  readonly years = Array.from({ length: 11 }, (_, index) => new Date().getFullYear() - 5 + index);
  membershipCode = '';
  companyID?: number;
  companyName = '';
  safeHtml?: SafeHtml;
  loading = false;
  errorMessage = '';
  searched = false;
  private subscription?: Subscription;

  constructor(
    private salaryService: HRMMembershipLuongVaPhuCapService,
    private sanitizer: DomSanitizer
  ) { }

  ngOnInit(): void {
    this.loading = true;
    this.errorMessage = '';
    this.subscription = this.salaryService.GetCurrentMembership()
      .subscribe({
        next: (membership) => {
          this.membershipCode = membership?.userName || membership?.UserName || '';
          this.companyID = Number(membership?.companyID ?? membership?.CompanyID) || undefined;
          this.companyName = membership?.companyName || membership?.CompanyName || '';
          if (!this.membershipCode || !this.companyID) {
            this.errorMessage = 'Không lấy được thông tin nhân viên hoặc công ty đang đăng nhập.';
            this.loading = false;
            return;
          }

          this.search();
        },
        error: () => {
          this.loading = false;
          this.errorMessage = 'Không thể tải thông tin nhân viên đăng nhập.';
        }
      });
  }

  ngOnDestroy(): void {
    this.subscription?.unsubscribe();
  }

  search(): void {
    this.errorMessage = '';
    this.safeHtml = undefined;
    this.searched = true;
    if (this.selectedMonth < 1 || this.selectedMonth > 12 || !this.selectedYear || !this.membershipCode || !this.companyID) {
      this.errorMessage = 'Vui lòng chọn tháng/năm hợp lệ.';
      return;
    }

    const year = Number(this.selectedYear);
    const month = Number(this.selectedMonth);
    const parameter = {
      MembershipID: Number(localStorage.getItem(environment.UserID)) || undefined,
      SearchString: this.membershipCode,
      CompanyID: this.companyID,
      Date: `${year}-${String(month).padStart(2, '0')}-01T12:00:00.000Z`
    };
    this.loading = true;
    this.subscription = this.salaryService.GetSalarySlip(parameter)
      .pipe(finalize(() => this.loading = false))
      .subscribe({
        next: (html) => {
          // Use an opaque origin; the backend-generated HTML is displayed without executing same-origin scripts.
          const safeDocument = html.replace(/<script\b[^>]*>[\s\S]*?<\/script\s*>/gi, '');
          this.safeHtml = this.sanitizer.bypassSecurityTrustHtml(safeDocument);
        },
        error: (error) => {
          this.errorMessage = error?.status === 404
            ? 'Chưa có phiếu lương cho tháng/năm này.'
            : 'Không thể tải phiếu lương. Vui lòng thử lại.';
        }
      });
  }

}
