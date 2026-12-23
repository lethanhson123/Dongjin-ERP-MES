import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { MaterialConvertQuantityBarcode } from './MaterialConvertQuantityBarcode.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class MaterialConvertQuantityBarcodeService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'CompanyName', 'ParentName', 'Quantity01', 'CategoryUnitName01', 'Quantity02', 'CategoryUnitName02',  'Note', 'SortOrder', 'Active', 'Save'];
    DisplayColumns002: string[] = ['No', 'Display', 'Barcode', 'Quantity'];

    List: MaterialConvertQuantityBarcode[] | undefined;
    ListFilter: MaterialConvertQuantityBarcode[] | undefined;
    FormData!: MaterialConvertQuantityBarcode;
    APIURL: string = environment.APIMaterialURL;
    APIRootURL: string = environment.APIMaterialRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "MaterialConvertQuantityBarcode";
    }
}

