import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { BOMTaktTime } from './BOMTaktTime.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class BOMTaktTimeService extends BaseService {
    DisplayColumns001: string[] = ['Save', 'No', 'ID', 'Active', 'ParentName', 'Code', 'Vehicle', 'Family', 'BOMCount', 'Quantity01', 'Quantity02', 'Quantity03', 'Quantity00', 'UpdateDate', 'UpdateUserCode',];

    List: BOMTaktTime[] | undefined;
    ListFilter: BOMTaktTime[] | undefined;
    FormData!: BOMTaktTime;
    APIURL: string = environment.APIMaterialURL;
    APIRootURL: string = environment.APIMaterialRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "BOMTaktTime";
    }
}

