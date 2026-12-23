import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { TraceabilityHistory } from './TraceabilityHistory.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class TraceabilityHistoryService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'CompanyName', 'Active', 'ParentID', 'Date', 'Code', 'MaterialCode', 'Barcode', ];
    

    List: TraceabilityHistory[] | undefined;
    ListFilter: TraceabilityHistory[] | undefined;
    FormData!: TraceabilityHistory;    
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "TraceabilityHistory";
    }

    GetByCompanyID_Begin_End_SearchStringToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByCompanyID_Begin_End_SearchStringToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
     SaveWorkOrderFromERPAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/SaveWorkOrderFromERPAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    
}

