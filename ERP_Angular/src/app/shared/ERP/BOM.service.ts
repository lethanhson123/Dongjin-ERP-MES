import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { BOM } from './BOM.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class BOMService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'CategoryFamilyName', 'MaterialName', 'Code', 'Version', 'Date', 'CompanyName', 'Active'];
    DisplayColumns002: string[] = ['No', 'ID', 'ParentID', 'ParentID01', 'CategoryFamilyName', 'MaterialName', 'Code', 'Quantity', 'Version', 'Date', 'CompanyName', 'Active'];
    DisplayColumns003: string[] = ['No', 'ID', 'MaterialName', 'Code', 'Quantity', 'Version', 'Date', 'CompanyName', 'UpdateUserCode', 'UpdateUserName', 'UpdateDate', 'Active'];
    DisplayColumns004: string[] = ['No', 'ID', 'CompanyName', 'MaterialCode', 'Code', 'Version', 'Date', 'UpdateUserCode', 'UpdateUserName', 'UpdateDate', 'Active'];
    DisplayColumns005: string[] = ['No', 'ID', 'CompanyName', 'MaterialCode', 'Code', 'Version', 'Date', 'BundleSize', 'Project', 'Item', 'Group', 'UpdateUserCode', 'UpdateDate', 'Active'];
    DisplayColumns006: string[] = ['No', 'ID', 'ParentID', 'ParentID01', 'MaterialName', 'Code', 'Quantity', 'Version', 'Date', 'BundleSize', 'Project', 'Item', 'Group', 'Active'];
    DisplayColumns007: string[] = ['No', 'ID', 'CompanyName', 'MaterialCode', 'Code', 'Version', 'Date', 'BundleSize', 'Strip1', 'Strip2', 'Project', 'Item', 'Group', 'UpdateUserCode', 'UpdateDate', 'Active'];
    DisplayColumns008: string[] = ['No', 'ID', 'ParentID', 'ParentID01', 'MaterialName', 'Code', 'Quantity', 'Version', 'Date', 'BundleSize', 'Strip1', 'Strip2', 'Project', 'Item', 'Group', 'Active'];
    DisplayColumns009: string[] = ['No', 'ID', 'ParentID', 'ParentID01', 'ParentID02', 'ParentID03', 'ParentID04', 'MaterialName', 'Code', 'Quantity', 'Version', 'Date', 'BundleSize', 'Strip1', 'Strip2', 'Project', 'Item', 'Group', 'Active'];
    DisplayColumns010: string[] = ['No', 'ID', 'ParentID', 'ParentID01', 'ParentID02', 'ParentID03', 'ParentID04', 'MaterialName', 'Code', 'Quantity', 'Version', 'Date', 'BundleSize', 'DirT1', 'DirT2', 'Project', 'Item', 'Stage', 'Active'];
    DisplayColumns011: string[] = ['No', 'ID', 'ParentID', 'ParentID01', 'ParentID02', 'ParentID03', 'ParentID04', 'MaterialName', 'Code', 'Quantity', 'Version', 'Date', 'BundleSize', 'DirT1', 'DirT2', 'Project', 'Item', 'Stage', 'Strip1', 'Strip2', 'Active', 'Save'];
    DisplayColumns012: string[] = ['No', 'ID', 'ParentID', 'ParentID01', 'ParentID02', 'ParentID03', 'ParentID04', 'Code', 'Quantity', 'Version', 'Date', 'BundleSize', 'DirT1', 'DirT2', 'Project', 'Item', 'Stage', 'Active'];
    DisplayColumns013: string[] = ['No', 'ID', 'CompanyName', 'ParentID', 'MaterialCode', 'Code', 'Version', 'Date', 'BundleSize', 'Quantity', 'Project', 'Item', 'Group', 'UpdateUserCode', 'UpdateDate', 'Active'];
    DisplayColumns014: string[] = ['No', 'ID', 'CompanyName', 'ParentID', 'MaterialCode', 'Code', 'Version', 'Date', 'Quantity', 'BundleSize', 'Level', 'BOMCount', 'RawMaterialCount', 'UpdateUserCode', 'UpdateDate', 'Active'];
    DisplayColumns015: string[] = ['No', 'ID', 'ParentID', 'ParentID01', 'ParentID02', 'ParentID03', 'ParentID04', 'Code', 'Quantity', 'Version', 'Date', 'BundleSize', 'DirT1', 'DirT2', 'Project', 'Item', 'Stage', 'Level', 'BOMCount', 'RawMaterialCount', 'Active'];
    DisplayColumns016: string[] = ['No', 'ID', 'CompanyName', 'ParentID', 'MaterialCode', 'Code', 'Version', 'Date', 'Quantity', 'BundleSize', 'Level', 'BOMCount', 'RawMaterialCount', 'UpdateUserCode', 'UpdateDate', 'IsLeadNo', 'Active'];
    DisplayColumns017: string[] = ['No', 'ID', 'ParentID', 'ParentID01', 'ParentID02', 'ParentID03', 'ParentID04', 'Code', 'Quantity', 'Version', 'Date', 'BundleSize', 'DirT1', 'DirT2', 'Project', 'Item', 'Stage', 'Level', 'BOMCount', 'RawMaterialCount', 'IsLeadNo', 'Active'];
    DisplayColumns018: string[] = ['No', 'ID', 'CompanyName', 'ParentID', 'MaterialCode', 'Code', 'Version', 'Date', 'Quantity', 'BundleSize', 'Level', 'BOMCount', 'RawMaterialCount', 'UpdateUserCode', 'UpdateDate', 'IsSPST', 'IsLeadNo', 'Active'];
    DisplayColumns019: string[] = ['No', 'ID', 'ParentID', 'ParentID01', 'ParentID02', 'ParentID03', 'ParentID04', 'Code', 'Quantity', 'Version', 'Date', 'BundleSize', 'DirT1', 'DirT2', 'Project', 'Item', 'Stage', 'Level', 'BOMCount', 'RawMaterialCount', 'IsSPST', 'IsLeadNo', 'Active'];
    DisplayColumns020: string[] = ['No', 'Active', 'ID', 'CompanyName', 'ParentID', 'MaterialCode', 'Code', 'Version', 'Date', 'Quantity', 'BundleSize', 'Level', 'BOMCount', 'RawMaterialCount', 'UpdateUserCode', 'UpdateDate',];
    DisplayColumns021: string[] = ['No', 'ID', 'CompanyName', 'ParentID', 'MaterialCode', 'Code', 'Version', 'Date', 'Quantity', 'BundleSize', 'Level', 'BOMCount', 'RawMaterialCount', 'UpdateUserCode', 'UpdateDate', 'Active'];
    DisplayColumns022: string[] = ['No', 'Code', 'ParentID', 'ParentID01', 'ParentID02', 'ParentID03', 'IsLeadNo', 'RowVersion', 'SortOrder', 'RawMaterialCount', 'Quantity', 'BOMCount', 'BundleSize', 'DirT1', 'NoT1', 'DirT2', 'NoT2', 'LeadNo', 'Project', 'Strip1', 'Strip2', 'Item', 'Group', 'WLink', 'Combination',];
    DisplayColumns023: string[] = ['No', 'Quantity',];
    DisplayColumns024: string[] = ['No', 'ParentID', 'ParentID01', 'ParentID02', 'ParentID03', 'ParentID04', 'IsLeadNo', 'Quantity', 'BOMCount', 'Note', 'UpdateDate', 'Project', 'Item', 'Group', 'WLink', 'Display',];
    DisplayColumns025: string[] = ['No', 'ParentID01', 'ParentID02', 'ParentID03', 'IsLeadNo', 'RowVersion', 'SortOrder', 'RawMaterialCount', 'Quantity', 'BOMCount', 'BundleSize', 'DirT1', 'NoT1', 'DirT2', 'NoT2', 'LeadNo', 'Project', 'Strip1', 'Strip2', 'Item', 'Group', 'WLink', 'Combination', 'Code', 'ParentID',];
    DisplayColumns026: string[] = ['No', 'ParentID', 'MaterialCode', 'Code', 'Version', 'Date', 'BOMCount', 'RawMaterialCount', 'UpdateUserCode', 'UpdateDate', 'Active'];
    DisplayColumns027: string[] = ['IsFinishGoods', 'No', 'Active', 'ID', 'CompanyName', 'ParentID', 'MaterialCode', 'Code', 'Version', 'Date', 'Quantity', 'BundleSize', 'Level', 'BOMCount', 'RawMaterialCount', 'UpdateUserCode', 'UpdateDate',];
    DisplayColumns028: string[] = ['No', 'ParentID', 'ParentID01', 'ParentID02', 'ParentID03', 'ParentID04', 'Code', 'Version', 'Date', 'Quantity', 'BundleSize', 'DirT1', 'DirT2', 'Project', 'Item', 'Stage', 'Level', 'BOMCount', 'RawMaterialCount', 'IsSPST', 'IsLeadNo', 'Active'];
    DisplayColumns029: string[] = ['IsFinishGoods', 'No', 'Active', 'ID', 'CompanyName', 'ParentID', 'MaterialCode', 'Code', 'Version', 'Date', 'Quantity', 'BundleSize', 'Level', 'BOMCount', 'RawMaterialCount', 'UpdateUserCode', 'UpdateDate', 'Code01', 'Code02', 'Code03', 'Code04', 'Code05', 'Code06', 'Code07', 'Code08',];
    DisplayColumns030: string[] = ['No', 'ParentID', 'MaterialCode', 'Code', 'Version', 'Date', 'BOMCount', 'RawMaterialCount', 'UpdateUserCode', 'UpdateDate', 'Active', 'Code01', 'Code02', 'Code03', 'Code04', 'Code05', 'Code06', 'Code07', 'Code08',];
    DisplayColumns031: string[] = ['IsFinishGoods', 'No', 'Active', 'ID', 'CompanyName', 'OriginalEquipmentManufacturer', 'ParentID', 'MaterialCode', 'Code', 'Version', 'Date', 'Quantity', 'BundleSize', 'Level', 'BOMCount', 'RawMaterialCount', 'UpdateUserCode', 'UpdateDate', 'Code01', 'Code02', 'Code03', 'Code04', 'Code05', 'Code06', 'Code07',];
    DisplayColumns032: string[] = ['No', 'OriginalEquipmentManufacturer', 'Code05', 'ParentID', 'MaterialCode', 'Code', 'Version', 'Date', 'BOMCount', 'RawMaterialCount', 'UpdateUserCode', 'UpdateDate', 'Active', 'Code01', 'Code02', 'Code03', 'Code04', 'Code06', 'Code07',];
    DisplayColumns033: string[] = ['IsFinishGoods', 'No', 'Active', 'IsReleased', 'ID', 'CompanyName', 'OriginalEquipmentManufacturer', 'ParentID', 'MaterialCode', 'Code', 'Version', 'Date', 'Quantity', 'BundleSize', 'Level', 'BOMCount', 'RawMaterialCount', 'UpdateUserCode', 'UpdateDate', 'Code01', 'Code02', 'Code03', 'Code04', 'Code05', 'Code06', 'Code07',];
    DisplayColumns034: string[] = ['No', 'Active', 'IsReleased', 'OriginalEquipmentManufacturer', 'Code05', 'ParentID', 'MaterialCode', 'Code', 'Version', 'Date', 'BOMCount', 'RawMaterialCount', 'UpdateUserCode', 'UpdateDate',  'Code01', 'Code02', 'Code03', 'Code04', 'Code06', 'Code07',];


    List: BOM[] | undefined;
    ListFilter: BOM[] | undefined;
    FormData!: BOM;
    APIURL: string = environment.APIMaterialURL;
    APIRootURL: string = environment.APIMaterialRootURL;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "BOM";
    }
    WarehouseOutputDetailBarcodeSaveAndUploadFileAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/WarehouseOutputDetailBarcodeSaveAndUploadFileAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        if (this.FileToUpload) {
            if (this.FileToUpload.length > 0) {
                for (var i = 0; i < this.FileToUpload.length; i++) {
                    formUpload.append('file[]', this.FileToUpload[i]);
                }
            }
        }
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    FGSaveAndUploadFileAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/FGSaveAndUploadFileAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        if (this.FileToUpload) {
            if (this.FileToUpload.length > 0) {
                for (var i = 0; i < this.FileToUpload.length; i++) {
                    formUpload.append('file[]', this.FileToUpload[i]);
                }
            }
        }
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    SaveListAndUploadFileAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/SaveListAndUploadFileAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        if (this.FileToUpload) {
            if (this.FileToUpload.length > 0) {
                for (var i = 0; i < this.FileToUpload.length; i++) {
                    formUpload.append('file[]', this.FileToUpload[i]);
                }
            }
        }
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    SaveByLEADAndUploadFileAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/SaveByLEADAndUploadFileAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        if (this.FileToUpload) {
            if (this.FileToUpload.length > 0) {
                for (var i = 0; i < this.FileToUpload.length; i++) {
                    formUpload.append('file[]', this.FileToUpload[i]);
                }
            }
        }
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    SaveByLEAD2026AndUploadFileAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/SaveByLEAD2026AndUploadFileAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        if (this.FileToUpload) {
            if (this.FileToUpload.length > 0) {
                for (var i = 0; i < this.FileToUpload.length; i++) {
                    formUpload.append('file[]', this.FileToUpload[i]);
                }
            }
        }
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    SaveByLEAD20260630AndUploadFileAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/SaveByLEAD20260630AndUploadFileAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        if (this.FileToUpload) {
            if (this.FileToUpload.length > 0) {
                for (var i = 0; i < this.FileToUpload.length; i++) {
                    formUpload.append('file[]', this.FileToUpload[i]);
                }
            }
        }
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    SaveByLEAD20260723AndUploadFilesAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/SaveByLEAD20260723AndUploadFilesAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        if (this.FileToUpload) {
            if (this.FileToUpload.length > 0) {
                for (var i = 0; i < this.FileToUpload.length; i++) {
                    formUpload.append('file[]', this.FileToUpload[i]);
                }
            }
        }
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    SaveByLEAD20260707AndUploadFileAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/SaveByLEAD20260707AndUploadFileAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        if (this.FileToUpload) {
            if (this.FileToUpload.length > 0) {
                for (var i = 0; i < this.FileToUpload.length; i++) {
                    formUpload.append('file[]', this.FileToUpload[i]);
                }
            }
        }
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    SaveByBOMRawMaterial20260630AndUploadFileAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/SaveByBOMRawMaterial20260630AndUploadFileAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        if (this.FileToUpload) {
            if (this.FileToUpload.length > 0) {
                for (var i = 0; i < this.FileToUpload.length; i++) {
                    formUpload.append('file[]', this.FileToUpload[i]);
                }
            }
        }
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    SaveByBOMRawMaterial20260723AndUploadFilesAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/SaveByBOMRawMaterial20260723AndUploadFilesAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        if (this.FileToUpload) {
            if (this.FileToUpload.length > 0) {
                for (var i = 0; i < this.FileToUpload.length; i++) {
                    formUpload.append('file[]', this.FileToUpload[i]);
                }
            }
        }
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    SaveByBOMRawMaterial20260707AndUploadFileAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/SaveByBOMRawMaterial20260707AndUploadFileAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        if (this.FileToUpload) {
            if (this.FileToUpload.length > 0) {
                for (var i = 0; i < this.FileToUpload.length; i++) {
                    formUpload.append('file[]', this.FileToUpload[i]);
                }
            }
        }
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    SaveByBOMRawMaterialAndUploadFileAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/SaveByBOMRawMaterialAndUploadFileAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        if (this.FileToUpload) {
            if (this.FileToUpload.length > 0) {
                for (var i = 0; i < this.FileToUpload.length; i++) {
                    formUpload.append('file[]', this.FileToUpload[i]);
                }
            }
        }
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    SaveByBOMRawMaterial2026AndUploadFileAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/SaveByBOMRawMaterial2026AndUploadFileAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        if (this.FileToUpload) {
            if (this.FileToUpload.length > 0) {
                for (var i = 0; i < this.FileToUpload.length; i++) {
                    formUpload.append('file[]', this.FileToUpload[i]);
                }
            }
        }
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    SaveOnlyLeadNoAndUploadFileAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/SaveOnlyLeadNoAndUploadFileAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        if (this.FileToUpload) {
            if (this.FileToUpload.length > 0) {
                for (var i = 0; i < this.FileToUpload.length; i++) {
                    formUpload.append('file[]', this.FileToUpload[i]);
                }
            }
        }
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    SaveByHookRackAndUploadFileAsync() {
        this.Initialization();
        let url = this.APIURL + this.Controller + '/SaveByHookRackAndUploadFileAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        if (this.FileToUpload) {
            if (this.FileToUpload.length > 0) {
                for (var i = 0; i < this.FileToUpload.length; i++) {
                    formUpload.append('file[]', this.FileToUpload[i]);
                }
            }
        }
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    CreateAutoAsync() {
        let url = this.APIURL + this.Controller + '/CreateAutoAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    SyncRADInfoByCompanyIDAsync(CompanyID: number) {
        let url = this.APIURL + this.Controller + '/SyncRADInfoByCompanyIDAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('CompanyID', String(CompanyID));
        return this.httpClient.post<BaseResult>(url, formUpload, { headers: this.Headers });
    }
    GetByCode_MaterialCodeToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByCode_MaterialCodeToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByCompanyID_Code_MaterialCodeToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByCompanyID_Code_MaterialCodeToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByCompanyID_SearchStringToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByCompanyID_SearchStringToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByCompanyID_PageAndPageSizeToListAsync() {
        let url = this.APIURL + this.Controller + '/GetByCompanyID_PageAndPageSizeToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));        
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GetByCompanyID_PageAndPageSizeToListAsync20261217(page: number, pageSize: number, newest: boolean) {
        const url = this.APIURL + this.Controller + '/GetByCompanyID_PageAndPageSizeToListAsync20261217';
        const formUpload = new FormData();
        formUpload.append('BaseParameter', JSON.stringify({
            CompanyID: this.BaseParameter.CompanyID, Active: this.BaseParameter.Active,
            IsShow: this.BaseParameter.IsShow, SearchString: this.BaseParameter.SearchString,
            Page: page, PageSize: pageSize, IsUpload: newest
        }));
        return this.httpClient.post<BaseResult>(url, formUpload, { headers: this.Headers });
    }
    ExportBOMLeadByIDToExcelAsync() {
        let url = this.APIURL + this.Controller + '/ExportBOMLeadByIDToExcelAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    ExportBOMLeadByECNToExcelAsync() {
        let url = this.APIURL + this.Controller + '/ExportBOMLeadByECNToExcelAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    ExportBOMByCompanyIDToExcelAsync() {
        let url = this.APIURL + this.Controller + '/ExportBOMByCompanyIDToExcelAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    GettrackmtimByCompanyID_PARTNO_ECN_QuantityToListAsync() {
        let url = this.APIURL + this.Controller + '/GettrackmtimByCompanyID_PARTNO_ECN_QuantityToListAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    SyncFinishGoodsListOftrackmtimAsync() {
        let url = this.APIURL + this.Controller + '/SyncFinishGoodsListOftrackmtimAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    Update2026Async() {
        let url = this.APIURL + this.Controller + '/Update2026Async';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
    SyncERPToMESByIDAsync() {
        let url = this.APIURL + this.Controller + '/SyncERPToMESByIDAsync';
        const formUpload: FormData = new FormData();
        formUpload.append('BaseParameter', JSON.stringify(this.BaseParameter));
        return this.httpClient.post(url, formUpload, { headers: this.Headers });
    }
}

