import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { BOMCuttingListConvertL1 } from './BOMCuttingListConvertL1.model';
import { BaseService } from './Base.service';

@Injectable({
    providedIn: 'root'
})
export class BOMCuttingListConvertL1Service extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'Code', 'Name', 'SortOrder', 'Active'];

    List: BOMCuttingListConvertL1[] | undefined;
    ListFilter: BOMCuttingListConvertL1[] | undefined;
    FormData!: BOMCuttingListConvertL1;    
    APIURL: string = environment.APIMaterialURL;
    APIRootURL: string = environment.APIMaterialRootURL;

    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "BOMCuttingListConvertL1";
    }

    GetByParentIDToListAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/GetByParentIDToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
}
