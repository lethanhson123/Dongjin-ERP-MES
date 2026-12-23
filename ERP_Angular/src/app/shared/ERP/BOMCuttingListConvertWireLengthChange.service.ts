import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { BaseService } from './Base.service';
import { BOMCuttingListConvertWireLengthChange } from './BOMCuttingListConvertWireLengthChange.model';

@Injectable({
    providedIn: 'root'
})
export class BOMCuttingListConvertWireLengthChangeService extends BaseService {
    DisplayColumns001: string[] = ['No', 'LeadNo', 'Cir_no', 'OriginalLength', 'ChangedLength', 'Action'];

    List: BOMCuttingListConvertWireLengthChange[] | undefined;
    ListFilter: BOMCuttingListConvertWireLengthChange[] | undefined;

    constructor(public httpClient: HttpClient) {
        super(httpClient);
        this.Controller = 'BOMCuttingListConvertWireLengthChange';
        this.DataSource = new MatTableDataSource<BOMCuttingListConvertWireLengthChange>([]);
        this.DataSource.filterPredicate = (item, filter) =>
            !item.ID || `${item.LeadNo || ''} ${item.Cir_no || ''}`.toLocaleLowerCase().includes(filter);
        this.DataSource.sortingDataAccessor = (item: any, property: string) =>
            property === 'Action' ? Number(item.ID || 0) : item[property];
    }
}
