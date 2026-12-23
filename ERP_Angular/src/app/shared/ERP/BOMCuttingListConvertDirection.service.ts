import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BOMCuttingListConvertDirection } from './BOMCuttingListConvertDirection.model';
import { BaseService } from './Base.service';

@Injectable({
    providedIn: 'root'
})
export class BOMCuttingListConvertDirectionService extends BaseService {
    List: BOMCuttingListConvertDirection[] | undefined;
    ListFilter: BOMCuttingListConvertDirection[] | undefined;
    FormData!: BOMCuttingListConvertDirection;

    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = "BOMCuttingListConvertDirection";
    }
}
