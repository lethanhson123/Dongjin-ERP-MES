import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { ProductionOrderOutputSchedule } from './ProductionOrderOutputSchedule.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class ProductionOrderOutputScheduleService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'Begin', 'End', 'Note', 'Active', 'Save'];
    DisplayColumns002: string[] = ['No', 'ID', 'Begin', 'End', 'Code', 'Note', 'Active', 'Save'];
    DisplayColumns003: string[] = ['No', 'ID', 'CreateDate', 'Begin', 'End', 'Code', 'Note', 'Active', 'Save'];
    DisplayColumns004: string[] = ['Save', 'Active', 'No', 'ID', 'MaterialID', 'Begin', 'Code', 'Quantity', ];
    DisplayColumns005: string[] = ['No', 'Code', 'Quantity', ];
    DisplayColumns006: string[] = ['No', 'ID', 'Active', 'UpdateDate', 'UpdateUserName', 'ParentID', 'Code', 'Quantity', ];
    DisplayColumns007: string[] = ['Code', 'Quantity', ];
    DisplayColumns008: string[] = ['Code', ];
    DisplayColumns009: string[] = ['No', 'ParentID', 'Code', 'Quantity', 'QuantityActual', 'QuantityGAP', 'SortOrder'];    
    DisplayColumns010: string[] = ['Save', 'Active', 'No', 'ID', 'MaterialID', 'Begin', 'End', 'Code', 'Quantity', ];
    DisplayColumns011: string[] = ['Save', 'Active', 'No', 'ID', 'MaterialID', 'Begin', 'End', 'Code', 'Quantity', 'UpdateDate', 'UpdateUserName', ];
    DisplayColumns012: string[] = ['Save', 'Active', 'IsComplete', 'No', 'ID', 'ProductionOrderProductionPlanID', 'MaterialID', 'Begin', 'End', 'Code', 'Quantity', 'UpdateDate', 'UpdateUserName', ];

    List: ProductionOrderOutputSchedule[] | undefined;
    ListFilter: ProductionOrderOutputSchedule[] | undefined;
    FormData!: ProductionOrderOutputSchedule;
    APIURL: string = environment.APIProductionOrderURL;
    APIRootURL: string = environment.APIProductionOrderRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "ProductionOrderOutputSchedule";
    }
    GetByCompanyID_Date_SearchStringToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByCompanyID_Date_SearchStringToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByCompanyID_Begin_End_SearchStringToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByCompanyID_Begin_End_SearchStringToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetPOByCompanyID_Begin_End_SearchStringToListAsync() {
        let url = this.APIURL + this.Controller + '/GetPOByCompanyID_Begin_End_SearchStringToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
}

