import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { BOMCuttingListConvertCutting } from './BOMCuttingListConvertCutting.model';
import { BOMCuttingListCompareSuffixOption } from './BOMCuttingListCompareSuffixOption.model';
import { BaseService } from './Base.service';

@Injectable({
    providedIn: 'root'
})
export class BOMCuttingListConvertCuttingService extends BaseService {
    List: BOMCuttingListConvertCutting[] | undefined;
    ListFilter: BOMCuttingListConvertCutting[] | undefined;
    FormData!: BOMCuttingListConvertCutting;
    APIURL: string = environment.APIMaterialURL;
    APIRootURL: string = environment.APIMaterialRootURL;

    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "BOMCuttingListConvertCutting";
    }

    GetByParentID_SearchStringToListAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/GetByParentID_SearchStringToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }

    GetDistinctSuffixByParentIDToListAsync(carModelID: number) {
        this.Initialization();
        const url = this.APIURL + this.Controller + '/GetDistinctSuffixByParentIDToListAsync';
        const formUpload: FormData = new FormData();
        const param = { ...this.BaseParameter, ParentID: carModelID };
        formUpload.append('BaseParameter', JSON.stringify(param));
        return this.httpClient.post<{ Success: boolean; Data: BOMCuttingListCompareSuffixOption[]; Error?: string }>(
            url, formUpload, { headers: this.Headers }
        );
    }

    ExportDataSourceToExcelStreamAsync(carModelID: number) {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/ExportDataSourceToExcelStreamAsync';
        const formUpload: FormData = new FormData();
        const param = { ...this.BaseParameter, ParentID: carModelID };
        formUpload.append('BaseParameter', JSON.stringify(param));
        return this.httpClient.post(url, formUpload, {
            headers: this.Headers,
            responseType: 'blob',
            observe: 'response'
        });
    }

    ExportCompareResultToExcelStreamAsync(carModelID: number, newFilePartNo: string, cuttingIDs: number[], newCreatedWires: any[]) {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/ExportCompareResultToExcelStreamAsync';
        const formUpload: FormData = new FormData();
        const param = {
            ...this.BaseParameter,
            ParentID: carModelID,
            Code: newFilePartNo,
            ListID: cuttingIDs,
            NewCreatedWires: newCreatedWires
        };
        formUpload.append('BaseParameter', JSON.stringify(param));
        return this.httpClient.post(url, formUpload, {
            headers: this.Headers,
            responseType: 'blob',
            observe: 'response'
        });
    }

    ExportConvertTabResultToExcelStreamAsync(carModelID: number, l1Code: string, resultData: any[] = []) {
        this.Initialization();
        const url = this.APIURL + this.Controller + '/ExportConvertTabResultToExcelStreamAsync';
        const formUpload: FormData = new FormData();

        formUpload.append('carModelID', carModelID.toString());
        if (resultData.length > 0) {
            formUpload.append('l1Code', l1Code);
            formUpload.append('resultData', JSON.stringify(resultData));
        }

        return this.httpClient.post(url, formUpload, {
            headers: this.Headers,
            responseType: 'blob',
            observe: 'response'
        });
    }
}
