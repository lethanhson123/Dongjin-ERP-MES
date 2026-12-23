import { Injectable } from '@angular/core';
import { HttpClient, HttpResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from 'src/environments/environment';
import { LanguageService } from '../Language.service';
import { AnnualLeaveWorkerCopyResult, AnnualLeaveWorkerExcelValidationResult, AnnualLeaveWorkerSaveModel, AnnualLeaveWorkerSaveResult } from './AnnualLeaveWorkerRequest.model';
import { BaseService } from '../ERP/Base.service';
import { AnnualLeaveWorkerCreateDraftResult, AnnualLeaveWorkerDepartmentTreeNode, AnnualLeaveWorkerDraftResult, AnnualLeaveWorkerPrintResult, AnnualLeaveWorkerRequestListFilter, AnnualLeaveWorkerRequestListResult, AnnualLeaveWorkerWorkerLookupResult } from './AnnualLeaveWorkerRequest.model';

@Injectable({ providedIn: 'root' })
export class AnnualLeaveWorkerRequestService extends BaseService {
  APIURL: string = environment.APIRDURL;

  constructor(public httpClient: HttpClient, private LanguageService: LanguageService) {
    super(httpClient);
    this.Controller = 'AnnualLeaveWorker';
  }

  CreateDraftAsync(): Observable<AnnualLeaveWorkerCreateDraftResult> {
    return this.httpClient.post<AnnualLeaveWorkerCreateDraftResult>(
      this.APIURL + this.Controller + '/CreateDraftAsync', {}, { headers: this.Headers });
  }

  GetDraftAsync(approvalRequestId: number): Observable<AnnualLeaveWorkerDraftResult> {
    return this.PostByApprovalRequestId<AnnualLeaveWorkerDraftResult>('GetDraftAsync', approvalRequestId);
  }

  GetPrintAsync(approvalRequestId: number): Observable<AnnualLeaveWorkerPrintResult> {
    return this.PostByApprovalRequestId<AnnualLeaveWorkerPrintResult>('GetPrintAsync', approvalRequestId);
  }

  SaveDraftAsync(model: AnnualLeaveWorkerSaveModel, files: File[] = []): Observable<AnnualLeaveWorkerSaveResult> {
    return this.PostDraft('SaveDraftAsync', model, files);
  }

  SubmitDraftAsync(model: AnnualLeaveWorkerSaveModel, files: File[] = []): Observable<AnnualLeaveWorkerSaveResult> {
    return this.PostDraft('SubmitDraftAsync', model, files);
  }

  DownloadAttachmentAsync(approvalRequestId: number, attachmentId: number): Observable<Blob> {
    const formUpload = new FormData();
    formUpload.append('ApprovalRequestId', String(approvalRequestId));
    formUpload.append('AttachmentId', String(attachmentId));
    return this.httpClient.post(this.APIURL + this.Controller + '/DownloadAttachmentAsync', formUpload,
      { headers: this.Headers, responseType: 'blob' });
  }

  RecallApprovalAsync(approvalRequestId: number): Observable<AnnualLeaveWorkerSaveResult> {
    return this.PostByApprovalRequestId<AnnualLeaveWorkerSaveResult>('RecallApprovalAsync', approvalRequestId);
  }

  CopyDraftAsync(approvalRequestId: number): Observable<AnnualLeaveWorkerCopyResult> {
    return this.PostByApprovalRequestId<AnnualLeaveWorkerCopyResult>('CopyDraftAsync', approvalRequestId);
  }

  DownloadTemplateAsync(): Observable<HttpResponse<Blob>> {
    return this.httpClient.post(this.APIURL + this.Controller + '/DownloadTemplateAsync', {},
      { headers: this.Headers, observe: 'response', responseType: 'blob' });
  }

  ValidateUploadExcelAsync(file: File, approvalRequestId: number, companyId: number): Observable<AnnualLeaveWorkerExcelValidationResult> {
    return this.PostExcel('ValidateUploadExcelAsync', file, approvalRequestId, companyId);
  }

  SaveUploadedExcelFileAsync(file: File, approvalRequestId: number, companyId: number): Observable<AnnualLeaveWorkerExcelValidationResult> {
    return this.PostExcel('SaveUploadedExcelFileAsync', file, approvalRequestId, companyId);
  }

  DeleteDraftAsync(approvalRequestId: number): Observable<{ StatusCode: number; Message: string }> {
    return this.PostByApprovalRequestId<{ StatusCode: number; Message: string }>('DeleteDraftAsync', approvalRequestId);
  }

  GetWorkerLookupsAsync(companyId: number | null, search = ''): Observable<AnnualLeaveWorkerWorkerLookupResult> {
    const formUpload = new FormData();
    if (companyId !== null) formUpload.append('CompanyId', String(companyId));
    if (search.trim()) formUpload.append('Search', search.trim());
    return this.httpClient.post<AnnualLeaveWorkerWorkerLookupResult>(
      this.APIURL + this.Controller + '/GetWorkerLookupsAsync', formUpload, { headers: this.Headers });
  }

  GetDepartmentTreeAsync(): Observable<AnnualLeaveWorkerDepartmentTreeNode[]> {
    const headers = this.Headers.set('Accept-Language', this.LanguageService.Language);
    return this.httpClient.post<AnnualLeaveWorkerDepartmentTreeNode[]>(
      this.APIURL + this.Controller + '/GetDepartmentTreeAsync', {}, { headers });
  }

  GetListAsync(filter: AnnualLeaveWorkerRequestListFilter): Observable<AnnualLeaveWorkerRequestListResult> {
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(filter));
    return this.httpClient.post<AnnualLeaveWorkerRequestListResult>(
      this.APIURL + this.Controller + '/GetListAsync', formUpload, { headers: this.Headers });
  }

  ExportExcelAsync(filter: AnnualLeaveWorkerRequestListFilter, language: string): Observable<HttpResponse<Blob>> {
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify({ ...filter, Language: language }));
    return this.httpClient.post(this.APIURL + this.Controller + '/ExportExcelAsync', formUpload,
      { headers: this.Headers, observe: 'response', responseType: 'blob' });
  }

  private PostByApprovalRequestId<T>(action: string, approvalRequestId: number): Observable<T> {
    const formUpload = new FormData();
    formUpload.append('ApprovalRequestId', String(approvalRequestId));
    return this.httpClient.post<T>(this.APIURL + this.Controller + '/' + action, formUpload, { headers: this.Headers });
  }

  private PostDraft(action: string, model: AnnualLeaveWorkerSaveModel, files: File[]): Observable<AnnualLeaveWorkerSaveResult> {
    const formUpload = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(model));
    files.forEach(file => formUpload.append('files', file));
    return this.httpClient.post<AnnualLeaveWorkerSaveResult>(
      this.APIURL + this.Controller + '/' + action, formUpload, { headers: this.Headers });
  }

  private PostExcel(action: string, file: File, approvalRequestId: number, companyId: number): Observable<AnnualLeaveWorkerExcelValidationResult> {
    const formUpload = new FormData();
    formUpload.append('file', file, file.name);
    formUpload.append('ApprovalRequestId', String(approvalRequestId));
    formUpload.append('CompanyId', String(companyId));
    return this.httpClient.post<AnnualLeaveWorkerExcelValidationResult>(
      this.APIURL + this.Controller + '/' + action, formUpload, { headers: this.Headers });
  }
}
