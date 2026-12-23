import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';

import * as XLSX from 'xlsx';
import * as FileSaver from 'file-saver';

import { CategoryHRMPhongBan } from 'src/app/shared/ERP/CategoryHRMPhongBan.model';
import { CategoryHRMPhongBanService } from 'src/app/shared/ERP/CategoryHRMPhongBan.service';

@Component({
  selector: 'app-category-hrmphong-ban',
  templateUrl: './category-hrmphong-ban.component.html',
  styleUrls: ['./category-hrmphong-ban.component.css']
})
export class CategoryHRMPhongBanComponent implements OnInit {

  @ViewChild('CategoryHRMPhongBanSort') CategoryHRMPhongBanSort: MatSort;
  @ViewChild('CategoryHRMPhongBanPaginator') CategoryHRMPhongBanPaginator: MatPaginator;

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public CategoryHRMPhongBanService: CategoryHRMPhongBanService,
  ) { }

  ngOnInit(): void {

  }
  ngAfterViewInit() {
    this.CategoryHRMPhongBanSearch();
  }
  CategoryHRMPhongBanSearch() {
    this.CategoryHRMPhongBanService.SearchAll(this.CategoryHRMPhongBanSort, this.CategoryHRMPhongBanPaginator);
  }
  CategoryHRMPhongBanSave(element: CategoryHRMPhongBan) {
    this.CategoryHRMPhongBanService.BaseParameter.BaseModel = element;
    this.NotificationService.warn(this.CategoryHRMPhongBanService.ComponentSaveAll(this.CategoryHRMPhongBanSort, this.CategoryHRMPhongBanPaginator));
  }
  CategoryHRMPhongBanDelete(element: CategoryHRMPhongBan) {
    this.CategoryHRMPhongBanService.BaseParameter.ID = element.ID;
    this.NotificationService.warn(this.CategoryHRMPhongBanService.ComponentDeleteAll(this.CategoryHRMPhongBanSort, this.CategoryHRMPhongBanPaginator));
  }
   CategoryHRMPhongBanExcel() {
      const filteredData = this.CategoryHRMPhongBanService.DataSource ? this.CategoryHRMPhongBanService.DataSource.filteredData : [];
      const worksheetData = [
        ['No', 'Code', 'Việt Nam', 'Korea',],
        ...filteredData.map((element, index) => [
          index + 1,
          element.Code,
          element.Name,
          element.Display,          
        ]),
      ];
      const ws: XLSX.WorkSheet = XLSX.utils.aoa_to_sheet(worksheetData);
  
      // Tự động điều chỉnh độ rộng cột theo nội dung dài nhất.
      const colWidths = worksheetData[0].map((_, colIndex) => {
        const maxLength = worksheetData.reduce((max, row) => {
          const value = row[colIndex] != null ? row[colIndex].toString() : '';
          return Math.max(max, value.length);
        }, 0);
        return { wch: maxLength + 3 };
      });
      ws['!cols'] = colWidths;
  
      const wb: XLSX.WorkBook = XLSX.utils.book_new();
      XLSX.utils.book_append_sheet(wb, ws, 'Sheet1');
  
      
      let DateNow = new Date();
      let DateCode =
        DateNow.getFullYear().toString().substring(2, 4) +
        ('0' + (DateNow.getMonth() + 1)).slice(-2) +
        ('0' + DateNow.getDate()).slice(-2) +
        ('0' + DateNow.getHours()).slice(-2) +
        ('0' + DateNow.getMinutes()).slice(-2) +
        ('0' + DateNow.getSeconds()).slice(-2);
      let filename = 'HRMPhongBan-' + DateCode + '.xlsx';
      XLSX.writeFile(wb, filename);
    }
}