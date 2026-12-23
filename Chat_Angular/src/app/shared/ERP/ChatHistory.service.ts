import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { ChatHistory } from './ChatHistory.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class ChatHistoryService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ApplicationName', 'Active'];

    List: ChatHistory[] | undefined;
    ListFilter: ChatHistory[] | undefined;
    FormData!: ChatHistory;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "ChatHistory";
    }
    GetByMembershipIDToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByMembershipIDToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
}

