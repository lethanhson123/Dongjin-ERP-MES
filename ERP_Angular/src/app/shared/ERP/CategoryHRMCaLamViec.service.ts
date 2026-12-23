import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { CategoryHRMCaLamViec } from './CategoryHRMCaLamViec.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class CategoryHRMCaLamViecService extends BaseService{
 DisplayColumns001: string[] = ['No', 'ID', 'Code', 'Name', 'Quantity01', 'Quantity02', 'Quantity03', 'Quantity04', 'SortOrder', 'IsSync', 'Active', 'Save'];

    List: CategoryHRMCaLamViec[] | undefined;
    ListFilter: CategoryHRMCaLamViec[] | undefined;
    FormData!: CategoryHRMCaLamViec;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "CategoryHRMCaLamViec";
    }
}

