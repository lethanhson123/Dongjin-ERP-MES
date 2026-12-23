import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from 'src/environments/environment';
import { BaseService } from './Base.service';

@Injectable({
  providedIn: 'root'
})
export class CategoryToleranceService extends BaseService {
  DisplayColumns001: string[] = ['No', 'Begin', 'End', 'CCH1', 'CCW1', 'ICH1', 'ICW1', 'Active', 'Save'];
  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'CategoryTolerance';
    this.APIURL = environment.APIMasterDataURL;
  }
}
