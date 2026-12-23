import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { ProductionOrderFile } from './ProductionOrderFile.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class ProductionOrderFileService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'Display', 'Save'];
    DisplayColumns002: string[] = ['No', 'ID', 'Name', 'FileName', 'Save'];
    DisplayColumns003: string[] = ['No', 'ID', 'UpdateDate', 'UpdateUserCode', 'UpdateUserName', 'Name', 'FileName', 'Save'];
    DisplayColumns004: string[] = ['No', 'ID', 'UpdateDate', 'UpdateUserName', 'Name', 'Info', 'FileName', 'Save'];

    List: ProductionOrderFile[] | undefined;
    ListFilter: ProductionOrderFile[] | undefined;
    FormData!: ProductionOrderFile;
    APIURL: string = environment.APIProductionOrderURL;
    APIRootURL: string = environment.APIProductionOrderRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "ProductionOrderFile";
    }
}

