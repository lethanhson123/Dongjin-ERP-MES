import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { ScrapCutting } from './ScrapCutting.model';
import { BaseService } from '../ERP/Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
  providedIn: 'root',
})
export class ScrapCuttingService extends BaseService {
  DisplayColumns001: string[] = [
    'No',
    'ORDER_IDX',
    'WireNumber',
    'Date',
    'MC',
    'Term1',
    'PriceTerm1',
    'Seal1',
    'SealPrice1',
    'WireCode',
    'WireLenght',
    'WirePrice',
    'Term2',
    'TermPrice2',
    'Seal2',
    'SealPrice2',
    'CREATE_DTM',
    'CREATE_USER',
    'UPDATE_DTM',
    'UPDATE_USER',
    'Save',
  ];
   DisplayColumns002: string[] = [
    'No',
    'MC',
    'Term1',
    'Seal1',
    'WireCode',
    'WireLenght',
    'Term2',
    'Seal2',
    'CREATE_DTM',
    'CREATE_USER',
    'UPDATE_DTM',
    'UPDATE_USER',    
  ];

  List: ScrapCutting[] | undefined;
  ListFilter: ScrapCutting[] | undefined;
  FormData!: ScrapCutting;
  APIURL: string = environment.APIMESURL;
  APIRootURL: string = environment.APIMESRootURL;
  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'ScrapCutting';
  }
}
