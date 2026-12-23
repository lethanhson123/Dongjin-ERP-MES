import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { BOMCuttingListConvertCuttingL1Detail } from './BOMCuttingListConvertCuttingL1Detail.model';
import { BaseService } from './Base.service';

@Injectable({
    providedIn: 'root'
})
export class BOMCuttingListConvertCuttingL1DetailService extends BaseService {
    List: BOMCuttingListConvertCuttingL1Detail[] | undefined;
    ListFilter: BOMCuttingListConvertCuttingL1Detail[] | undefined;
    FormData!: BOMCuttingListConvertCuttingL1Detail;    
    APIURL: string = environment.APIMaterialURL;
    APIRootURL: string = environment.APIMaterialRootURL;

    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "BOMCuttingListConvertCuttingL1Detail";
    }

    GetByParentIDToListAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/GetByParentIDToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
}
