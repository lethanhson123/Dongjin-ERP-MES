import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { HRMKyNang } from './HRMKyNang.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class HRMKyNangService extends BaseService {
    DisplayColumns001: string[] = ['No', 'CategoryDepartmentName', 'Display', 'CategoryProcessName', 'Quantity01', 'Quantity03', 'Quantity04', 'Quantity05', 'Quantity06', 'Active'];
    DisplayColumns002: string[] = ['CategoryDepartmentName', 'CategoryProcessName', 'Quantity01', 'Quantity03', 'Quantity04', 'Quantity05', 'Quantity06', 'Note'];

    List: HRMKyNang[] | undefined;
    ListFilter: HRMKyNang[] | undefined;
    FormData!: HRMKyNang;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "HRMKyNang";
    }
    GetByCategoryDepartmentIDToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByCategoryDepartmentIDToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
}

