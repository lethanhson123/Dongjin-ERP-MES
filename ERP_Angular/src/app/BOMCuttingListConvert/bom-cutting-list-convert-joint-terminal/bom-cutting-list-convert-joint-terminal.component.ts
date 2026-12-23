import { AfterViewInit, Component, ViewChild } from '@angular/core';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';

import { NotificationService } from 'src/app/shared/Notification.service';
import { BOMCuttingListConvertJointTerminal } from 'src/app/shared/ERP/BOMCuttingListConvertJointTerminal.model';
import { BOMCuttingListConvertJointTerminalService } from 'src/app/shared/ERP/BOMCuttingListConvertJointTerminal.service';

@Component({
  selector: 'app-bom-cutting-list-convert-joint-terminal',
  templateUrl: './bom-cutting-list-convert-joint-terminal.component.html',
  styleUrls: ['./bom-cutting-list-convert-joint-terminal.component.css']
})
export class BOMCuttingListConvertJointTerminalComponent implements AfterViewInit {
  @ViewChild('JointTerminalSort') JointTerminalSort: MatSort;
  @ViewChild('JointTerminalPaginator') JointTerminalPaginator: MatPaginator;

  ErrorMessage: string = '';
  URLTemplate: string;
  JointTerminalFileToUpload: File | null = null;

  constructor(
    public NotificationService: NotificationService,
    public BOMCuttingListConvertJointTerminalService: BOMCuttingListConvertJointTerminalService
  ) {
    this.URLTemplate = this.BOMCuttingListConvertJointTerminalService.APIRootURL +
      'Download/BOMCuttingListConvert/BOMCuttingListConvertJointTerminalTemplate.xlsx';
  }

  ngAfterViewInit(): void {
    this.JointTerminalSearch();
  }

  JointTerminalSearch(): void {
    this.BOMCuttingListConvertJointTerminalService.SearchAll(this.JointTerminalSort, this.JointTerminalPaginator);
  }

  JointTerminalSave(element: BOMCuttingListConvertJointTerminal): void {
    this.BOMCuttingListConvertJointTerminalService.BaseParameter.BaseModel = element;
    this.NotificationService.warn(
      this.BOMCuttingListConvertJointTerminalService.ComponentSaveAll(this.JointTerminalSort, this.JointTerminalPaginator)
    );

    setTimeout(() => {
      this.BOMCuttingListConvertJointTerminalService.ComponentGetByActiveToListAsync(
        this.BOMCuttingListConvertJointTerminalService
      );
    }, 500);
  }

  JointTerminalDelete(element: BOMCuttingListConvertJointTerminal): void {
    this.BOMCuttingListConvertJointTerminalService.BaseParameter.BaseModel = element;
    this.NotificationService.warn(
      this.BOMCuttingListConvertJointTerminalService.ComponentDeleteAll(this.JointTerminalSort, this.JointTerminalPaginator)
    );
  }

  SelectImportFile(event: Event): void {
    const Input = event.target as HTMLInputElement;
    const File = Input.files && Input.files.length > 0 ? Input.files[0] : null;
    this.ErrorMessage = '';
    if (!File) {
      this.JointTerminalFileToUpload = null;
      return;
    }
    if (!File.name.toLocaleLowerCase().endsWith('.xlsx')) {
      this.ErrorMessage = 'Chỉ hỗ trợ file Excel .xlsx.';
      Input.value = '';
      this.JointTerminalFileToUpload = null;
      return;
    }
    this.JointTerminalFileToUpload = File;
  }

  ImportExcel(): void {
    if (!this.JointTerminalFileToUpload) {
      this.ErrorMessage = 'Vui lòng chọn file Excel để nhập.';
      return;
    }
    this.ErrorMessage = '';
    this.BOMCuttingListConvertJointTerminalService.IsShowLoading = true;
    this.BOMCuttingListConvertJointTerminalService.ImportFromExcelAsync(this.JointTerminalFileToUpload).subscribe(
      (response: any) => {
        if (response?.StatusCode !== 200) {
          this.ErrorMessage = response?.Message || 'Nhập Excel thất bại.';
          return;
        }
        this.NotificationService.success(response.Message || 'Đã nhập Joint Terminal.');
        this.JointTerminalSearch();
      },
      (error: any) => this.ErrorMessage = error?.error?.Message || 'Nhập Excel thất bại.'
    ).add(() => this.BOMCuttingListConvertJointTerminalService.IsShowLoading = false);
  }

  ExportToExcel(): void {
    this.ErrorMessage = '';
    this.BOMCuttingListConvertJointTerminalService.BaseParameter.SearchString =
      (this.BOMCuttingListConvertJointTerminalService.BaseParameter.SearchString || '').trim();
    this.BOMCuttingListConvertJointTerminalService.IsShowLoading = true;
    this.BOMCuttingListConvertJointTerminalService.ExportToExcelAsync().subscribe(
      (response: any) => {
        if (response?.StatusCode !== 200 || !response.Message) {
          this.ErrorMessage = response?.Message || 'Xuất Excel thất bại.';
          return;
        }
        window.open(response.Message, '_blank');
      },
      (error: any) => this.ErrorMessage = error?.error?.Message || 'Xuất Excel thất bại.'
    ).add(() => this.BOMCuttingListConvertJointTerminalService.IsShowLoading = false);
  }
}
