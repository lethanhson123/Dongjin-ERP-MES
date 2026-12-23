import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatTableDataSource } from '@angular/material/table';
import { environment } from 'src/environments/environment';
import { CategoryQCError } from './CategoryQCError.model';
import { BaseService } from './Base.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Injectable({
  providedIn: 'root',
})
export class CategoryQCErrorService extends BaseService {
  DisplayColumns001: string[] = [
    'Save',
    'Active',
       
    'Note',
    'Code',
    'Name',
    'Display',
    'Description', 
    'SortOrder',
    'UpdateDate',
    'UpdateUserID',  
    'ID', 
    'No',      
  ];

  List: CategoryQCError[] | undefined;
  ListFilter: CategoryQCError[] | undefined;
  FormData!: CategoryQCError;
  constructor(public httpClient: HttpClient) {
    super(httpClient);
    this.Controller = 'CategoryQCError';
  }
}
