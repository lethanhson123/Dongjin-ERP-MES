import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { TraceabilityDetail } from './TraceabilityDetail.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
    providedIn: 'root'
})
export class TraceabilityDetailService extends BaseService {
    DisplayColumns001: string[] = ['No', 'ID', 'Code', 'MaterialName', 'ECN01', 'Date01', 'Quantity01', 'QuantityGAP01', 'ECN02', 'Date02', 'Quantity02', 'QuantityGAP02', 'ECN03', 'Date03', 'Quantity03', 'QuantityGAP03', 'ECN04', 'Date04', 'Quantity04', 'QuantityGAP04', 'ECN05', 'Date05', 'Quantity05', 'QuantityGAP05', 'ECN06', 'Date06', 'Quantity06', 'QuantityGAP06', 'ECN07', 'Date07', 'Quantity07', 'QuantityGAP07', 'ECN08', 'Date08', 'Quantity08', 'QuantityGAP08', 'ECN09', 'Date09', 'Quantity09', 'QuantityGAP09'];
    

    List: TraceabilityDetail[] | undefined;
    ListFilter: TraceabilityDetail[] | undefined;
    FormData!: TraceabilityDetail;    
    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "TraceabilityDetail";
    }   
}

