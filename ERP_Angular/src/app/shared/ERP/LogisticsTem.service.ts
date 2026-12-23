import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { LogisticsTem } from './LogisticsTem.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class LogisticsTemService extends BaseService {
    DisplayColumns001: string[] = ['Save', 'Active', 'No', 'Note', 'MaterialName', 'MaterialCode', 'CategoryUnitName', 'CategoryLocationName', 'Quantity', 'Quantity01',];

    List: LogisticsTem[] | undefined;
    ListFilter: LogisticsTem[] | undefined;
    FormData!: LogisticsTem;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "LogisticsTem";
    }
     GetByDate_SearchStringFilterToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByDate_SearchStringFilterToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    PrintByListAsync() {
        let url = this.APIURL + this.Controller + '/PrintByListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    RemoveRangeAsync() {
        let url = this.APIURL + this.Controller + '/RemoveRangeAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
}

