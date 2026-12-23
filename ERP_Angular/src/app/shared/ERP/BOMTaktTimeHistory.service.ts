import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { BOMTaktTimeHistory } from './BOMTaktTimeHistory.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class BOMTaktTimeHistoryService extends BaseService {
    DisplayColumns001: string[] = ['Save', 'No', 'ID', 'Active', 'ParentName', 'Code', 'CategoryDepartmentName', 'Quantity00', 'Quantity01', 'Quantity02', 'Quantity03', 'Quantity04', 'Quantity05', 'Quantity06', 'UpdateDate', 'UpdateUserCode',];

    List: BOMTaktTimeHistory[] | undefined;
    ListFilter: BOMTaktTimeHistory[] | undefined;
    FormData!: BOMTaktTimeHistory;
    APIURL: string = environment.APIMaterialURL;
    APIRootURL: string = environment.APIMaterialRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "BOMTaktTimeHistory";
    }
}

