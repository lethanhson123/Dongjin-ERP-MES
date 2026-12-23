import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { Process } from './Process.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class ProcessService extends BaseService{
 DisplayColumns001: string[] = ['No', 'ID', 'ParentID', 'ParentName', 'CreateDate', 'CreateUserID', 'CreateUserCode', 'CreateUserName', 'UpdateDate', 'UpdateUserID', 'UpdateUserCode', 'UpdateUserName', 'RowVersion', 'SortOrder', 'Active', 'Code', 'Name', 'Display', 'Description', 'Note', 'FileName', 'CompanyID', 'CompanyName', 'DateBegin', 'DateEnd', 'CategoryDepartmentID', 'CategoryDepartmentName', 'CategoryProcedureID', 'CategoryProcedureName', 'CategoryProcessID', 'CategoryProcessName', 'Quantity01', 'Quantity02', 'Quantity03', 'Quantity04', 'Quantity05', 'Save'];

    List: Process[] | undefined;
    ListFilter: Process[] | undefined;
    FormData!: Process;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "Process";
    }
}

