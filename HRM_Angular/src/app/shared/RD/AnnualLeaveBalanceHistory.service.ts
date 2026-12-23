import { HttpClient, HttpResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { environment } from 'src/environments/environment';
import { LanguageService } from 'src/app/shared/Language.service';
import { BaseService } from '../ERP/Base.service';
import {
  AnnualLeaveBalanceHistoryExcelDownload,
  AnnualLeaveBalanceHistoryFilter,
  AnnualLeaveBalanceHistoryEmployeeOptionsFilter,
  AnnualLeaveBalanceHistoryEmployeeOptionsResult,
  AnnualLeaveBalanceHistoryListResult,
} from './AnnualLeaveBalanceHistory.model';
import { AnnualLeaveDepartmentOption } from './AnnualLeaveDepartmentOption.model';

@Injectable({
  providedIn: 'root',
})
export class AnnualLeaveBalanceHistoryService extends BaseService {
  APIURL: string = environment.APIRDURL;

  constructor(public httpClient: HttpClient, public LanguageService: LanguageService) {
    super(httpClient);
    this.Controller = 'AnnualLeaveBalanceHistory';
  }

  GetPagedListAsync(filter: AnnualLeaveBalanceHistoryFilter): Observable<AnnualLeaveBalanceHistoryListResult> {
    const url = this.APIURL + this.Controller + '/GetPagedListAsync';
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify({ ...filter, Language: this.LanguageService.Language }));
    return this.httpClient.post<AnnualLeaveBalanceHistoryListResult>(url, formUpload, { headers: this.Headers });
  }

  GetDepartmentOptionsAsync(filter: AnnualLeaveBalanceHistoryFilter): Observable<AnnualLeaveDepartmentOption[]> {
    const url = this.APIURL + this.Controller + '/GetDepartmentOptionsAsync';
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify({ ...filter, Language: this.LanguageService.Language }));
    return this.httpClient.post<AnnualLeaveDepartmentOption[]>(url, formUpload, { headers: this.Headers });
  }

  GetEmployeeOptionsAsync(
    filter: AnnualLeaveBalanceHistoryEmployeeOptionsFilter,
  ): Observable<AnnualLeaveBalanceHistoryEmployeeOptionsResult> {
    const url = this.APIURL + this.Controller + '/GetEmployeeOptionsAsync';
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(filter));
    return this.httpClient.post<AnnualLeaveBalanceHistoryEmployeeOptionsResult>(
      url, formUpload, { headers: this.Headers },
    );
  }

  ExportExcelAsync(filter: AnnualLeaveBalanceHistoryFilter): Observable<AnnualLeaveBalanceHistoryExcelDownload> {
    const url = this.APIURL + this.Controller + '/ExportExcelAsync';
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify({ ...filter, Language: this.LanguageService.Language }));
    return this.httpClient.post(url, formUpload, {
      headers: this.Headers,
      observe: 'response',
      responseType: 'blob',
    }).pipe(
      map((response: HttpResponse<Blob>) => ({
        Blob: response.body || new Blob(),
        FileName: this.GetFileNameFromContentDisposition(response.headers.get('Content-Disposition'))
          || 'AnnualLeaveBalanceHistory.xlsx',
      })),
    );
  }

  private GetFileNameFromContentDisposition(contentDisposition: string | null): string | null {
    if (!contentDisposition) {
      return null;
    }

    const encodedFileNameMatch = contentDisposition.match(/filename\*=UTF-8''([^;]+)/i);
    if (encodedFileNameMatch && encodedFileNameMatch[1]) {
      try {
        return decodeURIComponent(encodedFileNameMatch[1].trim().replace(/^"|"$/g, ''));
      } catch {
        return encodedFileNameMatch[1].trim().replace(/^"|"$/g, '');
      }
    }

    const fileNameMatch = contentDisposition.match(/filename="?([^";]+)"?/i);
    return fileNameMatch && fileNameMatch[1] ? fileNameMatch[1].trim() : null;
  }
}
