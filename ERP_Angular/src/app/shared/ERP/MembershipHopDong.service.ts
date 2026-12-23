import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { MembershipHopDong } from './MembershipHopDong.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class MembershipHopDongService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'CategoryHRMTaiLieuID', 'Code', 'Name', 'Day', 'Hour', 'Salary', 'SalaryDay', 'SalaryHour', 'FileName', 'UpdateDate', 'UpdateUserCode', 'Active', 'Save'];

    List: MembershipHopDong[] | undefined;
    ListFilter: MembershipHopDong[] | undefined;
    FormData!: MembershipHopDong;
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "MembershipHopDong";
    }
}

