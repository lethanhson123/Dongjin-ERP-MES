import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { BOMCuttingListConvertCarModel } from './BOMCuttingListConvertCarModel.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class BOMCuttingListConvertCarModelService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'Name', 'Description', 'SortOrder', 'Active', 'Save'];

    List: BOMCuttingListConvertCarModel[] | undefined;
    ListFilter: BOMCuttingListConvertCarModel[] | undefined;
    FormData!: BOMCuttingListConvertCarModel;    
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "BOMCuttingListConvertCarModel";
    }
}

