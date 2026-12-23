import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BOMCuttingListConvertJointTerminal } from './BOMCuttingListConvertJointTerminal.model';
import { BaseService } from './Base.service';

@Injectable({
    providedIn: 'root'
})
export class BOMCuttingListConvertJointTerminalService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'Code', 'Description', 'SortOrder', 'Action'];

    List: BOMCuttingListConvertJointTerminal[] | undefined;
    ListFilter: BOMCuttingListConvertJointTerminal[] | undefined;
    FormData!: BOMCuttingListConvertJointTerminal;

    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "BOMCuttingListConvertJointTerminal";
    }

    ImportFromExcelAsync(file: File) {
        this.Initialization();
        const url = this.APIURL + this.Controller + '/ImportFromExcelAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        formUpload.append('file', file, file.name);
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }

    ExportToExcelAsync() {
        this.Initialization();
        const url = this.APIURL + this.Controller + '/ExportToExcelAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
}
