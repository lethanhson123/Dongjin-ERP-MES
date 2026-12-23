import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { InventoryFile } from './InventoryFile.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class InventoryFileService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'UpdateDate', 'UpdateUserCode', 'FileName', 'Save'];
    
    List: InventoryFile[] | undefined;
    ListFilter: InventoryFile[] | undefined;
    FormData!: InventoryFile;
    APIURL: string = environment.APIReportURL;
    APIRootURL: string = environment.APIReportRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "InventoryFile";
    }
}

