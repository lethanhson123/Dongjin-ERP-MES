import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { BOMConvertToMaterial } from './BOMConvertToMaterial.model';
import { BaseService } from './Base.service';

@Injectable({
  providedIn: 'root',
})
export class BOMConvertToMaterialService extends BaseService {
  DisplayColumns001: string[] = ['No', 'ID', 'Date', 'MaterialCode', 'Quantity', 'BOMECN', 'BOMVersion', 'Note'];
  DisplayColumns002: string[] = ['No', 'ID', 'UpdateUserID', 'Date', 'MaterialCode', 'BOMECN', 'Quantity', 'FileName'];

  List: BOMConvertToMaterial[] | undefined;
  ListFilter: BOMConvertToMaterial[] | undefined;
  FormData!: BOMConvertToMaterial;
  APIURL: string = environment.APIMaterialURL;
  APIRootURL: string = environment.APIMaterialRootURL;
  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'BOMConvertToMaterial';
  }

  ExportByCodeToExcelAsync() {
    let url = this.APIURL + this.Controller + '/ExportByCodeToExcelAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }

  CreateBatchCode() {
    let url = this.APIURL + this.Controller + '/CreateBatchCode';
    const formUpload: FormData = new FormData();
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }

  SaveAndUploadFileAsync20261120Stream(
    onProgress: (processed: number, total: number) => void,
    signal?: AbortSignal
  ): Promise<any> {
    let url = this.APIURL + this.Controller + '/SaveAndUploadFileAsync20261120';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    if (this.FileToUpload) {
      if (this.FileToUpload.length > 0) {
        for (var i = 0; i < this.FileToUpload.length; i++) {
          formUpload.append('file[]', this.FileToUpload[i]);
        }
      }
    }
    const headers = new Headers({ Accept: 'application/x-ndjson' });
    const authorization = this.Headers.get('Authorization');
    if (authorization) {
      headers.append('Authorization', authorization);
    }
    return fetch(url, {
      method: 'POST',
      headers,
      body: formUpload,
      signal
    }).then(response => this.ReadProgressStream(response, onProgress));
  }

  private async ReadProgressStream(
    response: Response,
    onProgress: (processed: number, total: number) => void
  ): Promise<any> {
    if (!response.ok) {
      const errorResult = await response.json().catch(() => null);
      throw new Error(errorResult?.message || errorResult?.Message || 'Không thể xử lý file BOM.');
    }
    if (!response.headers.get('Content-Type')?.includes('application/x-ndjson') || !response.body) {
      throw new Error('Máy chủ không trả về luồng tiến độ hợp lệ.');
    }

    const reader = response.body.getReader();
    const decoder = new TextDecoder();
    let buffer = '';
    let doneEvent: any = null;

    const processLine = (line: string) => {
      const normalizedLine = line.trim();
      if (!normalizedLine) {
        return;
      }
      const event = JSON.parse(normalizedLine);
      if (event.type === 'progress') {
        onProgress(event.processed ?? event.Processed ?? 0, event.total ?? event.Total ?? 0);
      } else if (event.type === 'error') {
        throw new Error(event.message || 'Không thể xử lý file BOM.');
      } else if (event.type === 'done') {
        doneEvent = event;
      }
    };

    while (true) {
      const { value, done } = await reader.read();
      buffer += decoder.decode(value || new Uint8Array(), { stream: !done });
      let newlineIndex = buffer.indexOf('\n');
      while (newlineIndex >= 0) {
        processLine(buffer.slice(0, newlineIndex));
        buffer = buffer.slice(newlineIndex + 1);
        newlineIndex = buffer.indexOf('\n');
      }
      if (done) {
        break;
      }
    }

    processLine(buffer);
    if (!doneEvent || doneEvent.success === false || doneEvent.Success === false) {
      throw new Error(doneEvent?.message || doneEvent?.Message || 'Luồng xử lý kết thúc nhưng không có kết quả thành công.');
    }
    return doneEvent;
  }
  GetByBegin_EndToListAsync() {
    let url = this.APIURL + this.Controller + '/GetByBegin_EndToListAsync';
    const formUpload: FormData = new FormData();
    formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
    return this.httpClient.post(url, formUpload, { headers: this.Headers });
  }
}
