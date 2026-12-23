import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { CategoryChuyenLapRap } from './CategoryChuyenLapRap.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class CategoryChuyenLapRapService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'Code', 'Name', 'Display', 'Note', 'SortOrder', 'Active', 'Save'];

    List: CategoryChuyenLapRap[] | undefined;
    ListFilter: CategoryChuyenLapRap[] | undefined;
    FormData!: CategoryChuyenLapRap;    
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "CategoryChuyenLapRap";
    }
}

