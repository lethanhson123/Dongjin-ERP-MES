import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { BOMCuttingListConvertFile } from './BOMCuttingListConvertFile.model';
import { BOMCuttingListCompareCustomSuffix } from './BOMCuttingListCompareSuffixOption.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class BOMCuttingListConvertFileService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'CreateDate', 'CreateUserName', 'OriginalFile', 'OriginalSize', 'ConvertedFile', 'ConvertedSize', 'Action'];


    List: BOMCuttingListConvertFile[] | undefined;
    ListFilter: BOMCuttingListConvertFile[] | undefined;
    FormData!: BOMCuttingListConvertFile;
    APIURL: string = environment.APIMaterialURL;
    APIRootURL: string = environment.APIMaterialRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "BOMCuttingListConvertFile";
    }

    GetAllWithConvertedToListAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/GetAllWithConvertedToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }

    // Lay danh sach distinct Description (loai file) de do vao dropdown Type
    GetDistinctDescriptionToListAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/GetDistinctDescriptionToListAsync';
        return this.httpClient.post(url, null, { headers: this.Headers });
    }

    // Convert file goc thanh file Excel Cutting List (ten method theo chuan ERP: Export...ToExcelAsync)
    ExportToExcelAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/ExportToExcelAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }

    // Upload file từ tab Compare, mặc định gắn Description = 'CCL_CUSTOMER', nhận thêm carModelID, l1ID và l1Code
    UploadCompareFileAsync(file: File, description: string = 'CCL_CUSTOMER', carModelID?: number | null, l1ID?: number | null, l1Code?: string | null) {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/SaveAndUploadFileAsync';
        const formUpload: FormData = new FormData();

        // Tạo bản sao BaseParameter và gắn Description, carModelID, L1ID, L1Code cho file
        const param = { ...this.BaseParameter };
        param.BaseModel = {
            ...param.BaseModel,
            ID: 0,
            Description: description,
            BOMCuttingListConvertCarModelID: carModelID ? carModelID : undefined,
            BOMCuttingListConvertL1ID: l1ID ? l1ID : undefined,
            L1Code: l1Code ? l1Code : undefined
        } as any;

        formUpload.append('BaseParameter', JSON.stringify(param));
        formUpload.append('file', file, file.name);

        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }

    // Gửi 2 file Excel lên Backend để validate 68 cột, so sánh 2 chiều và trích xuất ResultTable theo CarModelID + L1ID
    CompareExcelFilesAsync(newFile: File, referenceFile: File | null, carModelID?: number | null, l1ID?: number | null, referenceFileID?: number | null, selectedSuffixDataSourceID?: number | null, customSuffix?: BOMCuttingListCompareCustomSuffix | null) {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/CompareExcelFilesAsync';
        const formUpload: FormData = new FormData();

        formUpload.append('newFile', newFile, newFile.name);
        if (selectedSuffixDataSourceID) {
            formUpload.append('selectedSuffixDataSourceID', selectedSuffixDataSourceID.toString());
        }
        if (customSuffix) {
            formUpload.append('selectedProject', customSuffix.Project);
            formUpload.append('selectedItem', customSuffix.Item);
            formUpload.append('selectedGroup', customSuffix.Group || '');
            formUpload.append('selectedSuffix', customSuffix.Suffix);
        }
        if (referenceFile) {
            formUpload.append('referenceFile', referenceFile, referenceFile.name);
        }
        if (referenceFileID) {
            formUpload.append('referenceFileID', referenceFileID.toString());
        }
        if (carModelID) {
            formUpload.append('carModelID', carModelID.toString());
        }
        if (l1ID) {
            formUpload.append('l1ID', l1ID.toString());
        }

        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }

    ConvertExcelFileAsync(newFile: File, carModelID: number, project: string, item: string) {
        this.Initialization();
        const url = this.APIURL + this.Controller + '/ConvertExcelFileAsync';
        const formUpload: FormData = new FormData();

        formUpload.append('newFile', newFile, newFile.name);
        formUpload.append('carModelID', carModelID.toString());
        formUpload.append('project', project);
        formUpload.append('item', item);

        return this.httpClient.post<BaseResult>(url, formUpload, { headers: this.Headers });
    }

    // Gửi File mới và Car Model để lấy danh sách mã L1 được xếp hạng làm file cũ tham khảo.
    GetReferenceFileSuggestionsAsync(newFile: File, carModelID: number) {
        this.Initialization();
        const url = this.APIURL + this.Controller + '/GetReferenceFileSuggestionsAsync';
        const formUpload: FormData = new FormData();

        formUpload.append('newFile', newFile, newFile.name);
        formUpload.append('carModelID', carModelID.toString());

        return this.httpClient.post<BaseResult>(
            url,
            formUpload,
            { headers: this.Headers }
        );
    }

    // Upload và validate 43 cột chuẩn cho file Data Source từ Tab Data Source (bắt buộc kèm CarModelID)
    UploadDataSourceFileAsync(file: File, carModelID: number) {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/UploadDataSourceFileAsync';
        const formUpload: FormData = new FormData();

        const param = { ...this.BaseParameter };
        param.BaseModel = {
            ...param.BaseModel,
            ID: 0,
            Description: 'DATA_SOURCE',
            BOMCuttingListConvertCarModelID: carModelID
        } as any;

        formUpload.append('BaseParameter', JSON.stringify(param));
        formUpload.append('file', file, file.name);

        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
}
