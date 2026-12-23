import { Component, HostListener } from '@angular/core';
import { ConnectedPosition } from '@angular/cdk/overlay';
import { MatTableDataSource } from '@angular/material/table';
import * as XLSX from 'xlsx';
import { saveAs } from 'file-saver';

import {
  ConvertXlsToXlsxAsync as ConvertXlsToXlsxUsingHelper,
  FormatCuttingRow as FormatCuttingRowUsingHelper
} from '../bom-cutting-list-convert.helper';
import { BOMCuttingListConvertCarModelService } from 'src/app/shared/ERP/BOMCuttingListConvertCarModel.service';
import { BOMCuttingListConvertCuttingService } from 'src/app/shared/ERP/BOMCuttingListConvertCutting.service';
import { BOMCuttingListConvertFileService } from 'src/app/shared/ERP/BOMCuttingListConvertFile.service';
import { NotificationService } from 'src/app/shared/Notification.service';

@Component({
  selector: 'app-bom-cutting-list-convert-convert',
  templateUrl: './bom-cutting-list-convert-convert.component.html',
  styleUrls: ['./bom-cutting-list-convert-convert.component.css']
})
export class BOMCuttingListConvertConvertComponent {
  SelectedFile: File | null = null;
  SelectedCarModelID: number | null = null;
  ProjectInput: string = '';
  ItemInput: string = '';
  IsFileInvalid: boolean = false;
  IsConvertingFile: boolean = false;
  IsCarModelInvalid: boolean = false;
  IsProjectInvalid: boolean = false;
  IsItemInvalid: boolean = false;
  readonly RequiredFileHeaders: string[] = [
    'subno', 'lnk_ind', 'c_gru', 'cir_no', 'w_name', 'sq', 'color', 'dim',
    'mdim1', 'mdim2', 'fstrip', 'tstrip', 'fpc', 'tpc', 'fpc1', 'tpc1',
    'fpc2', 'tpc2', 'ftml', 'j_sym1', 'j_sym2', 'j_sym3', 'j_sym4', 'j_sym5',
    'j_sym6', 'j_sym7', 'ttml', 'fsd', 'tsd', 'fpc3', 'tpc3', 'jno_l',
    'jno_r', 'b_1', 'jtml_l', 'jtml_r', 'flink', 'tlink', 'a_dim', 'dim_p',
    'fw_in', 'tw_in', 'tw', 'twcir_no', 'rela_cir', 'b_2', 'b_3', 'b_4',
    'b_5', 'b_6', 'b_7', 'b_8', 'w_code', 'b_9', 'b_10', 'fstrip2',
    'tstrip2', 'mstt', 'fstt', 'tstt', 'f_cno', 't_cno', 'f_hno', 't_hno',
    'l_c_id', 'r_c_id', 'part_no', 'instruct'
  ];
  ConvertTableSearchString: string = '';
  IsFreezeLeadNo: boolean = false;
  ConvertTableDataSource: MatTableDataSource<any> = new MatTableDataSource([]);
  SelectedRowConvert: any = null;

  IsConvertColumnPickerOpen: boolean = false;
  ConvertColumnSearchKeyword: string = '';
  readonly ConvertColumnPickerPositions: ConnectedPosition[] = [
    {
      originX: 'end',
      originY: 'bottom',
      overlayX: 'end',
      overlayY: 'top',
      offsetY: 4
    },
    {
      originX: 'end',
      originY: 'top',
      overlayX: 'end',
      overlayY: 'bottom',
      offsetY: -4
    }
  ];

  readonly CONVERT_FIXED_COLUMNS: string[] = ['No'];

  readonly ConvertTableColumns: string[] = [
    'No',
    'Project', 'Item', 'Group', '1st_Step', '2nd_Step', '3rd_Step', '4th_Step',
    'Quantity', 'BundleSize', 'LeadNo', 'CombinationLeadNo',
    'T1Dir', 'T1No', 'T1Auto', 'T2Dir', 'T2No', 'T2Auto',
    'WLink', 'Term1', 'REF1', 'CCH1', 'CCW1', 'ICH1', 'ICW1',
    'SS1', 'Tube1', 'Strip1', 'WPartNo', 'WRNo', 'Wire', 'Diameter',
    'Color', 'Length', 'Term2', 'REF2', 'CCH2', 'CCW2', 'ICH2', 'ICW2',
    'SS2', 'Tube2', 'Tape', 'Strip2', 'L1'
  ];

  // Cấu hình các cột hiển thị ban đầu và khi bấm nút Mặc định.
  readonly CONVERT_DEFAULT_COLUMNS: string[] = this.ConvertTableColumns.filter(
    column => !['Group', '3rd_Step', '4th_Step', 'CombinationLeadNo', 'WLink', 'WRNo', 'REF1', 'REF2'].includes(column)
  );

  ConvertDisplayedColumns: string[] = [...this.CONVERT_DEFAULT_COLUMNS];

  readonly CONVERT_COLUMN_OPTIONS: { Key: string; Label: string }[] = [
    { Key: 'Project', Label: 'Project' }, { Key: 'Item', Label: 'Item' }, { Key: 'Group', Label: 'Group' },
    { Key: '1st_Step', Label: '1st_Step' }, { Key: '2nd_Step', Label: '2nd_Step' }, { Key: '3rd_Step', Label: '3rd_Step' }, { Key: '4th_Step', Label: '4th_Step' },
    { Key: 'Quantity', Label: 'Quantity' }, { Key: 'BundleSize', Label: 'Bundle Size' }, { Key: 'LeadNo', Label: 'LEAD NO' }, { Key: 'CombinationLeadNo', Label: 'Combination Lead NO' },
    { Key: 'T1Dir', Label: 'T1.Dir' }, { Key: 'T1No', Label: 'T1.No' }, { Key: 'T1Auto', Label: 'T1.Auto' }, { Key: 'T2Dir', Label: 'T2.Dir' }, { Key: 'T2No', Label: 'T2.No' }, { Key: 'T2Auto', Label: 'T2.Auto' },
    { Key: 'WLink', Label: 'W/Link' }, { Key: 'Term1', Label: 'Term1' }, { Key: 'REF1', Label: 'REF1' }, { Key: 'CCH1', Label: 'CCH1' }, { Key: 'CCW1', Label: 'CCW1' }, { Key: 'ICH1', Label: 'ICH1' }, { Key: 'ICW1', Label: 'ICW1' },
    { Key: 'SS1', Label: 'SS1' }, { Key: 'Tube1', Label: 'Tube1' }, { Key: 'Strip1', Label: 'Strip1' }, { Key: 'WPartNo', Label: 'W.Part no' }, { Key: 'WRNo', Label: 'W.R/No' }, { Key: 'Wire', Label: 'Wire' }, { Key: 'Diameter', Label: 'Diameter' },
    { Key: 'Color', Label: 'Color' }, { Key: 'Length', Label: 'Length' }, { Key: 'Term2', Label: 'Term2' }, { Key: 'REF2', Label: 'REF2' }, { Key: 'CCH2', Label: 'CCH2' }, { Key: 'CCW2', Label: 'CCW2' }, { Key: 'ICH2', Label: 'ICH2' }, { Key: 'ICW2', Label: 'ICW2' },
    { Key: 'SS2', Label: 'SS2' }, { Key: 'Tube2', Label: 'Tube2' }, { Key: 'Tape', Label: 'Tape' }, { Key: 'Strip2', Label: 'Strip2' }, { Key: 'L1', Label: 'L1' }
  ];

  get FilteredConvertColumnOptions(): { Key: string; Label: string }[] {
    const keyword = this.ConvertColumnSearchKeyword.trim().toLowerCase();
    if (!keyword) return this.CONVERT_COLUMN_OPTIONS;
    return this.CONVERT_COLUMN_OPTIONS.filter(column =>
      column.Label.toLowerCase().includes(keyword) || column.Key.toLowerCase().includes(keyword)
    );
  }

  ToggleConvertColumnPicker(event?: Event): void {
    if (event) event.stopPropagation();
    this.IsConvertColumnPickerOpen = !this.IsConvertColumnPickerOpen;
  }

  IsConvertColumnSelected(columnKey: string): boolean {
    return this.ConvertDisplayedColumns.includes(columnKey);
  }

  ToggleConvertColumn(columnKey: string, event: Event): void {
    event.stopPropagation();
    if (this.CONVERT_FIXED_COLUMNS.includes(columnKey)) return;
    const selectedColumns = new Set(this.ConvertDisplayedColumns);
    if (selectedColumns.has(columnKey)) {
      selectedColumns.delete(columnKey);
    } else {
      selectedColumns.add(columnKey);
    }
    this.ConvertDisplayedColumns = this.GetOrderedConvertColumns(selectedColumns);
  }

  SelectAllConvertColumns(): void {
    this.ConvertDisplayedColumns = this.GetOrderedConvertColumns(
      new Set(this.CONVERT_FIXED_COLUMNS.concat(this.CONVERT_COLUMN_OPTIONS.map(c => c.Key)))
    );
  }

  ClearConvertColumns(): void {
    this.ConvertDisplayedColumns = [...this.CONVERT_FIXED_COLUMNS];
  }

  ResetConvertColumnsToDefault(): void {
    this.ConvertDisplayedColumns = [...this.CONVERT_DEFAULT_COLUMNS];
  }

  private GetOrderedConvertColumns(selectedColumns: Set<string>): string[] {
    return this.ConvertTableColumns.filter(column => selectedColumns.has(column));
  }

  @HostListener('document:click')
  CloseConvertColumnPicker(): void {
    this.IsConvertColumnPickerOpen = false;
  }

  readonly ConvertTableColumnLabels: { [columnName: string]: string } = {
    BundleSize: 'Bundle Size',
    LeadNo: 'LEAD NO',
    CombinationLeadNo: 'Combination Lead NO',
    T1Dir: 'T1.Dir',
    T1No: 'T1.No',
    T1Auto: 'T1.Auto',
    T2Dir: 'T2.Dir',
    T2No: 'T2.No',
    T2Auto: 'T2.Auto',
    WLink: 'W/Link',
    WPartNo: 'W.Part no',
    WRNo: 'W.R/No'
  };

  constructor(
    public NotificationService: NotificationService,
    public BOMCuttingListConvertCarModelService: BOMCuttingListConvertCarModelService,
    public BOMCuttingListConvertCuttingService: BOMCuttingListConvertCuttingService,
    public BOMCuttingListConvertFileService: BOMCuttingListConvertFileService
  ) {}

  get CarModelList(): any[] {
    if (this.BOMCuttingListConvertCarModelService.ListFilter) {
      return this.BOMCuttingListConvertCarModelService.ListFilter.filter((item: any) => item && item.ID > 0);
    }
    return [];
  }

  async OnFileSelected(event: Event): Promise<void> {
    const fileInput = event.target as HTMLInputElement;
    const selectedFile = fileInput.files && fileInput.files.length > 0
      ? fileInput.files[0]
      : null;

    this.SelectedFile = null;

    if (!selectedFile) {
      return;
    }

    const fileName = selectedFile.name.toLowerCase();
    const isExcelFile = fileName.endsWith('.xlsx')
      || fileName.endsWith('.xlsm')
      || fileName.endsWith('.xls');

    if (!isExcelFile) {
      this.SelectedFile = null;
      this.IsFileInvalid = true;
      fileInput.value = '';
      this.NotificationService.warn('Hệ thống chỉ hỗ trợ định dạng file Excel (.xlsx, .xlsm, .xls)!');
      return;
    }

    const isLegacyExcelFile = fileName.endsWith('.xls');
    this.IsConvertingFile = isLegacyExcelFile;

    if (isLegacyExcelFile) {
      this.NotificationService.warn(`Đang chuyển đổi định dạng file ${selectedFile.name} sang .xlsx...`);
    }

    try {
      this.SelectedFile = await ConvertXlsToXlsxUsingHelper(selectedFile);
      this.IsFileInvalid = false;

      if (isLegacyExcelFile) {
        this.NotificationService.success(`Chuyển đổi file ${selectedFile.name} sang .xlsx thành công!`);
      }
    } catch (error) {
      this.SelectedFile = null;
      this.IsFileInvalid = true;
      fileInput.value = '';
      this.NotificationService.warn(`Không thể chuyển đổi file ${selectedFile.name}. Vui lòng lưu file dưới dạng .xlsx và thử lại!`);
    } finally {
      this.IsConvertingFile = false;
    }
  }

  OnCarModelChanged(): void {
    this.IsCarModelInvalid = !this.SelectedCarModelID || Number(this.SelectedCarModelID) <= 0;
  }

  OnProjectChanged(): void {
    this.IsProjectInvalid = !this.ProjectInput.trim();
  }

  OnItemChanged(): void {
    this.IsItemInvalid = !this.ItemInput.trim();
  }

  ExportResult(): void {
    if (!this.SelectedCarModelID || Number(this.SelectedCarModelID) <= 0) {
      this.IsCarModelInvalid = true;
      this.NotificationService.warn('Vui lòng chọn Car Model trước khi xuất kết quả!');
      return;
    }

    const carModelID = Number(this.SelectedCarModelID);
    const resultData = this.ConvertTableDataSource.data || [];
    const l1Code = resultData.length > 0 ? this.ConvertTableColumnLabels['L1'] : '';

    this.BOMCuttingListConvertFileService.IsShowLoading = true;
    this.NotificationService.warn('Đang khởi tạo và xuất kết quả Excel...');

    this.BOMCuttingListConvertCuttingService.ExportConvertTabResultToExcelStreamAsync(
      carModelID,
      l1Code,
      resultData
    ).subscribe(
      (response: any) => {
        this.BOMCuttingListConvertFileService.IsShowLoading = false;
        const blob = response.body as Blob;
        if (!blob || blob.size === 0) {
          this.NotificationService.warn('Không có dữ liệu để xuất file!');
          return;
        }

        const now = new Date();
        const pad = (value: number) => value < 10 ? '0' + value : '' + value;
        const timeStamp = `${now.getFullYear()}${pad(now.getMonth() + 1)}${pad(now.getDate())}${pad(now.getHours())}${pad(now.getMinutes())}${pad(now.getSeconds())}`;
        const selectedCarModel = this.CarModelList.find(carModel => carModel && Number(carModel.ID) === carModelID);
        const carModelName = selectedCarModel?.Name
          ? selectedCarModel.Name.trim().replace(/[\\/:*?"<>|]/g, '_').replace(/\s+/g, '_')
          : `Model_${carModelID}`;
        const downloadFileName = `BOMLead_Convert_${carModelName}_${timeStamp}.xlsx`;

        saveAs(blob, downloadFileName);
        this.NotificationService.success(`Xuất file ${downloadFileName} thành công!`);
      },
      () => {
        this.BOMCuttingListConvertFileService.IsShowLoading = false;
        this.NotificationService.warn('Có lỗi xảy ra khi xuất kết quả!');
      }
    );
  }

  async OnConvertClick(): Promise<void> {
    if (this.IsConvertingFile) {
      this.NotificationService.warn('Vui lòng chờ chuyển đổi file hoàn tất!');
      return;
    }

    this.IsFileInvalid = !this.SelectedFile;
    this.IsCarModelInvalid = !this.SelectedCarModelID || Number(this.SelectedCarModelID) <= 0;
    this.IsProjectInvalid = !this.ProjectInput.trim();
    this.IsItemInvalid = !this.ItemInput.trim();

    if (this.IsFileInvalid) {
      this.NotificationService.warn('Vui lòng chọn File mới trước!');
      return;
    }

    if (this.IsCarModelInvalid) {
      this.NotificationService.warn('Vui lòng chọn Car Model!');
      return;
    }

    if (this.IsProjectInvalid) {
      this.NotificationService.warn('Vui lòng nhập Project!');
      return;
    }

    if (this.IsItemInvalid) {
      this.NotificationService.warn('Vui lòng nhập Item!');
      return;
    }

    this.IsFileInvalid = !(await this.ValidateConvertFileHeadersAsync(this.SelectedFile!));
    if (this.IsFileInvalid) {
      return;
    }

    this.ConvertTableDataSource.data = [];
    this.SelectedRowConvert = null;
    this.ConvertTableColumnLabels['L1'] = 'L1';
    this.BOMCuttingListConvertFileService.IsShowLoading = true;

    this.BOMCuttingListConvertFileService.ConvertExcelFileAsync(
      this.SelectedFile!,
      Number(this.SelectedCarModelID),
      this.ProjectInput.trim(),
      this.ItemInput.trim()
    ).subscribe(
      (response: any) => {
        this.BOMCuttingListConvertFileService.IsShowLoading = false;

        if (!response || response.StatusCode !== 200 || !response.BaseModel) {
          this.NotificationService.warn(response?.Message || 'Không thể tạo dữ liệu Convert.');
          return;
        }

        const convertResult = response.BaseModel;
        let displayIndex = 1;
        const resultData = (convertResult.ResultData || []).map((row: any) => {
          const formattedRow = FormatCuttingRowUsingHelper({ ...row });
          const isGroupHeader = formattedRow.IsGroupHeader === true;

          formattedRow.DisplayNo = isGroupHeader ? '' : displayIndex++;

          return formattedRow;
        });

        this.ConvertTableColumnLabels['L1'] = convertResult.L1Code || 'L1';
        this.ConvertTableDataSource.data = resultData;
        this.NotificationService.success(`Convert thành công: ${resultData.length} dòng.`);
      },
      (error: any) => {
        this.BOMCuttingListConvertFileService.IsShowLoading = false;
        this.NotificationService.warn(error?.error?.Message || 'Không thể tạo dữ liệu Convert.');
      }
    );
  }

  private async ValidateConvertFileHeadersAsync(file: File): Promise<boolean> {
    try {
      const workbook = XLSX.read(await file.arrayBuffer(), { type: 'array' });
      const firstSheetName = workbook.SheetNames[0];
      const worksheet = firstSheetName ? workbook.Sheets[firstSheetName] : null;
      const worksheetRange = worksheet?.['!ref'];

      if (!worksheet || !worksheetRange) {
        this.NotificationService.warn(`File [${file.name}] không có sheet Excel hợp lệ hoặc không có dữ liệu!`);
        return false;
      }

      const lastColumnIndex = XLSX.utils.decode_range(worksheetRange).e.c;
      if (lastColumnIndex + 1 < this.RequiredFileHeaders.length) {
        this.NotificationService.warn(
          `File [${file.name}] không đủ ${this.RequiredFileHeaders.length} cột theo template Compare CCL!`
        );
        return false;
      }

      for (let columnIndex = 0; columnIndex < this.RequiredFileHeaders.length; columnIndex++) {
        const cellAddress = XLSX.utils.encode_cell({ r: 0, c: columnIndex });
        const actualHeader = String(worksheet[cellAddress]?.v ?? '').trim().toLowerCase();
        const expectedHeader = this.RequiredFileHeaders[columnIndex];

        if (actualHeader !== expectedHeader) {
          this.NotificationService.warn(
            `File [${file.name}] cột ${columnIndex + 1} không đúng (mong đợi: ${expectedHeader}, nhận được: ${actualHeader || '(trống)'}).`
          );
          return false;
        }
      }

      return true;
    } catch (error) {
      this.NotificationService.warn(`Không thể đọc file [${file.name}]. Vui lòng kiểm tra lại file Excel!`);
      return false;
    }
  }

  FilterConvertTable(): void {
    this.ConvertTableDataSource.filter = this.ConvertTableSearchString.trim().toLowerCase();
  }

  OnSelectRowConvert(row: any): void {
    this.SelectedRowConvert = this.SelectedRowConvert === row ? null : row;
  }

  GetConvertTableCellValue(row: any, column: string, rowIndex: number): any {
    if (column === 'No') {
      return row.DisplayNo === undefined ? rowIndex + 1 : row.DisplayNo;
    }

    if (column === '1st_Step') return row['1st_Step'] || row.Step1 || '';
    if (column === '2nd_Step') return row['2nd_Step'] || row.Step2 || '';
    if (column === '3rd_Step') return row['3rd_Step'] || row.Step3 || '';
    if (column === '4th_Step') return row['4th_Step'] || row.Step4 || '';

    return row[column] === null || row[column] === undefined ? '' : row[column];
  }

  GetRowClass(row: any, isSelected: boolean): string {
    if (isSelected) {
      return 'RowActive';
    }
    if (row && (row.IsNewSolution === true || row['IsNewSolution'] === true)) {
      return 'RowNewCreated';
    }
    return '';
  }
}
