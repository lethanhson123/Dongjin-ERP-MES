import { Component, ElementRef, ViewChild } from '@angular/core';
import { MatDialogRef } from '@angular/material/dialog';
import * as XLSX from 'xlsx';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { HRMMembershipLuongVaPhuCapService } from 'src/app/shared/ERP/HRMMembershipLuongVaPhuCap.service';
import { NotificationService } from 'src/app/shared/Notification.service';
import { environment } from 'src/environments/environment';

interface SalaryColumn { header: string; required: boolean; }
interface ImportRow { excelRow: number; membershipCode: string; companyName: string; month: number | null; year: number | null; values: { [name: string]: number | null }; }
interface PreviewResponse { StatusCode?: number; Message?: string; List?: ImportRow[]; }

@Component({
  selector: 'app-membership-luong-va-phu-cap-modal',
  templateUrl: './membership-luong-va-phu-cap-modal.component.html',
  styleUrls: ['./membership-luong-va-phu-cap-modal.component.css']
})
export class MembershipLuongVaPhuCapModalComponent {
  @ViewChild('fileInput') private fileInput?: ElementRef<HTMLInputElement>;

  readonly columns: SalaryColumn[] = [
    { header: 'Mã nhân viên', required: true }, { header: 'Công ty', required: true }, { header: 'Tháng/Năm', required: false },
    ...['Lương cơ bản', 'Lương tính TC và BHXH', 'Tiền trách nhiệm', 'Chuyên cần (HĐLĐ)', 'PC xăng xe', 'Thâm niên', 'PC công việc', 'Phụ cấp khác', 'Phụ cấp nhà ở', 'Lương theo ngày công', 'Tổng PC thực tế', 'Chuyên cần (A)', 'TC thường (h) 150%', 'TC sau 4h (185%)', 'TC đêm (h) 210%', 'TC CN (h) 200%', 'TC đêm CN 270%', 'Tăng ca lễ 300%', 'PC cơm', 'Chi khác (bù lương, BHYT, hỗ trợ CTLP, tiền phụ nữ,...)', 'BHXH', 'BHYT', 'BHTN', 'Thuế TNCN', 'Công đoàn', 'Đi trễ, về sớm', 'Trừ khác', 'Đồng phục'].map(header => ({ header, required: false }))
  ];
  companies: Company[] = [];
  selectedFile: File | null = null;
  errors: string[] = [];
  rows: ImportRow[] = [];
  filteredRows: ImportRow[] = [];
  searchTerm = '';
  preview: PreviewResponse | null = null;
  isLoading = false;
  isImporting = false;
  previewToken = '';
  private readonly maxFileSize = 20 * 1024 * 1024;
  readonly URLTemplate = this.importService.APIRootURL + 'Download/TemplateLuongNhanSu01.xlsx';

  constructor(
    private dialogRef: MatDialogRef<MembershipLuongVaPhuCapModalComponent>,
    private companyService: CompanyService,
    private importService: HRMMembershipLuongVaPhuCapService,
    private notificationService: NotificationService,
  ) {
    this.loadCompanies();
  }

  private loadCompanies(): void {
    this.companyService.BaseParameter.Active = true;
    this.companyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.companyService.GetByMembershipID_ActiveToListAsync().subscribe((res) => {
      this.companies = (((res as BaseResult).List || []) as Company[]).filter(company => !!company.ID);
    }, () => this.errors = ['Không tải được danh sách công ty được phép truy cập.']);
  }

  async onFileSelected(event: Event): Promise<void> {
    const input = event.target as HTMLInputElement;
    const file = input.files && input.files.length ? input.files[0] : null;
    this.resetPreview();
    if (!file) return;
    if (!file.name.toLowerCase().endsWith('.xlsx') || file.size > this.maxFileSize) {
      this.errors = [file.size > this.maxFileSize ? 'File vượt quá giới hạn 20 MB.' : 'Vui lòng chọn file .xlsx.'];
      input.value = '';
      return;
    }
    this.selectedFile = file;
    this.isLoading = true;
    try {
      const data = await file.arrayBuffer();
      const workbook = XLSX.read(data, { type: 'array', cellDates: true });
      const sheet = workbook.Sheets[workbook.SheetNames[0]];
      if (!sheet) throw new Error('Workbook không có sheet dữ liệu.');
      this.rows = this.parseWorksheet(sheet);
      if (!this.rows.length) throw new Error('Không tìm thấy dòng dữ liệu nhân viên trong file.');
      this.requestPreview();
    } catch (error: any) {
      this.errors = [error?.message || 'Không đọc được file Excel.'];
    } finally {
      this.isLoading = false;
    }
  }

  private parseWorksheet(sheet: XLSX.WorkSheet): ImportRow[] {
    const matrix = XLSX.utils.sheet_to_json<any[]>(sheet, { header: 1, raw: true, defval: null, blankrows: true });
    const canonicalHeaders = new Map(this.columns.map(column => [this.normalize(column.header), column.header]));
    canonicalHeaders.set(this.normalize('Chuyên cần (HĐLĐ)'), 'Chuyên cần (HĐLĐ)');
    canonicalHeaders.set(this.normalize('Chuyên cần (A)'), 'Chuyên cần (A)');
    canonicalHeaders.set(this.normalize('BHXH 8%'), 'BHXH');
    canonicalHeaders.set(this.normalize('BHYT 1.5%'), 'BHYT');
    canonicalHeaders.set(this.normalize('BHTN 1%'), 'BHTN');
    canonicalHeaders.set(this.normalize('Chỉ khác (bù lương, BHYT, hỗ trợ CTLP, tiền phụ nữ,...)'), 'Chi khác (bù lương, BHYT, hỗ trợ CTLP, tiền phụ nữ,....)');
    const requiredHeaders = Array.from(canonicalHeaders.keys());
    const headerIndex = matrix.findIndex(row => {
      const values = (row || []).map(value => this.normalize(value));
      return values.includes(this.normalize('Mã nhân viên')) && values.includes(this.normalize('Công ty'));
    });
    if (headerIndex < 0) throw new Error('Không tìm thấy hàng tiêu đề (Mã nhân viên, Công ty).');
    const rawHeaders = (matrix[headerIndex] || []).map(value => this.normalize(value));
    const headers = rawHeaders.map(header => canonicalHeaders.get(header) || header);
    const positions = new Map<string, number>();
    headers.forEach((header, index) => { if (header) positions.set(this.normalize(header), index); });
    const missing = this.columns.filter(column => column.required && !positions.has(this.normalize(column.header))).map(column => column.header);
    if (missing.length) throw new Error(`Thiếu cột bắt buộc: ${missing.join(', ')}.`);
    const duplicates = this.columns.filter(column => headers.filter(header => this.normalize(header) === this.normalize(column.header)).length > 1).map(column => column.header);
    if (duplicates.length) throw new Error(`Tiêu đề bị lặp: ${duplicates.join(', ')}.`);
    const unknown = rawHeaders.filter(header => header && !requiredHeaders.includes(header));
    if (unknown.length) throw new Error(`Tiêu đề không nhận diện: ${unknown.join(', ')}.`);

    const result: ImportRow[] = [];
    matrix.slice(headerIndex + 1).forEach((line, offset) => {
      const excelRow = headerIndex + offset + 2;
      if (!line || line.every(value => value === null || value === undefined || String(value).trim() === '')) return;
      const valueAt = (header: string) => line[positions.get(this.normalize(canonicalHeaders.get(this.normalize(header)) || header))];
      const membershipCode = String(valueAt('Mã nhân viên') ?? '').trim();
      const companyName = String(valueAt('Công ty') ?? '').trim();
      if (!membershipCode || !companyName) { this.errors.push(`Dòng ${excelRow}: thiếu Mã nhân viên hoặc Công ty.`); return; }
      const excelDate = valueAt('Tháng/Năm');
      let year: number | null = null;
      let month: number | null = null;
      if (excelDate !== null && excelDate !== undefined && String(excelDate).trim() !== '') {
        const date = excelDate instanceof Date ? excelDate : (typeof excelDate === 'number' ? XLSX.SSF.parse_date_code(excelDate) : null);
        if (!date) { this.errors.push(`Dòng ${excelRow}, Tháng/Năm: phải là ô ngày Excel hoặc để trống để áp dụng mặc định.`); return; }
        year = date instanceof Date ? date.getFullYear() : date.y;
        month = date instanceof Date ? date.getMonth() + 1 : date.m;
        if (!year || !month || month < 1 || month > 12) { this.errors.push(`Dòng ${excelRow}, Tháng/Năm: ngày không hợp lệ.`); return; }
      }
      const values: { [name: string]: number | null } = {};
      let valid = true;
      this.columns.slice(3).forEach(column => {
        const raw = valueAt(column.header);
        if (raw === null || raw === undefined || String(raw).trim() === '') { values[column.header] = null; return; }
        const amount = typeof raw === 'number' ? raw : Number(String(raw).replace(/[\s,]/g, ''));
        if (!Number.isFinite(amount) || amount < 0) { this.errors.push(`Dòng ${excelRow}, ${column.header}: số tiền không hợp lệ.`); valid = false; }
        else values[column.header] = amount;
      });
      if (valid) result.push({ excelRow, membershipCode, companyName, month, year, values });
    });
    return result;
  }

  private requestPreview(): void {
    this.isLoading = true;
    this.importService.PreviewImport(this.rows).subscribe((response: PreviewResponse) => {
      this.preview = response;
      const serverRows = response.List || [];
      this.rows = serverRows.map((row: any) => ({
        excelRow: row.excelRow ?? row.ExcelRow,
        membershipCode: row.membershipCode ?? row.MembershipCode,
        companyName: row.companyName ?? row.CompanyName,
        month: row.month ?? row.Month ?? null,
        year: row.year ?? row.Year ?? null,
        values: row.values ?? row.Values ?? {},
      }));
      if (response.StatusCode !== 200 || !response.List) {
        this.filteredRows = [];
        this.errors = [response.Message || 'Không thể đọc dữ liệu import.'];
        this.previewToken = '';
        return;
      }
      this.filteredRows = this.rows.slice();
      this.previewToken = 'parsed';
    }, (error: any) => {
      const body = error?.error;
      this.errors = [body?.Message || 'Không thể đọc dữ liệu import.'];
      this.previewToken = '';
    }, () => this.isLoading = false);
  }

  save(): void {
    if (this.isImporting || !this.previewToken || this.errors.length) return;
    this.isImporting = true;
    this.importService.SaveAndUploadExcelFile(this.rows).subscribe((response: any) => {
      if (response.StatusCode !== 200) { this.errors = response.Note ? JSON.parse(response.Note) : [response.Message || 'Import thất bại.']; return; }
      this.notificationService.success(response.Message || 'Import lương và phụ cấp thành công.');
      this.dialogRef.close(true);
    }, (error: any) => {
      const body = error?.error;
      this.errors = body?.Note ? JSON.parse(body.Note) : [body?.Message || 'Import thất bại.'];
    }, () => this.isImporting = false);
  }

  close(): void { if (!this.isImporting) this.dialogRef.close(false); }

  refreshUpload(): void {
    if (this.isLoading || this.isImporting) return;
    this.resetPreview();
    if (this.fileInput) this.fileInput.nativeElement.value = '';
  }

  searchRows(): void {
    const term = this.searchTerm.trim().toLocaleLowerCase('vi-VN');
    if (!term) {
      this.filteredRows = this.rows.slice();
      return;
    }

    this.filteredRows = this.rows.filter(row =>
      String(row.membershipCode ?? '').toLocaleLowerCase('vi-VN').includes(term));
  }

  private resetPreview(): void {
    this.selectedFile = null; this.rows = []; this.filteredRows = []; this.searchTerm = ''; this.preview = null; this.previewToken = ''; this.errors = [];
  }

  private normalize(value: any): string {
    return String(value ?? '')
      .replace(/\s+/g, ' ')
      .trim()
      .replace(/\s*\(\s*/g, '(')
      .replace(/\s*\)/g, ')')
      .replace(/[….]+/g, '...')
      .toLocaleLowerCase('vi-VN');
  }
}
