import { AfterViewInit, Component, ElementRef, EventEmitter, Output, ViewChild } from '@angular/core';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';

import { NotificationService } from 'src/app/shared/Notification.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { BOMCuttingListConvertCarModelService } from 'src/app/shared/ERP/BOMCuttingListConvertCarModel.service';
import { BOMCuttingListConvertCutting } from 'src/app/shared/ERP/BOMCuttingListConvertCutting.model';
import { BOMCuttingListConvertCuttingService } from 'src/app/shared/ERP/BOMCuttingListConvertCutting.service';
import { BOMCuttingListConvertCuttingL1Detail } from 'src/app/shared/ERP/BOMCuttingListConvertCuttingL1Detail.model';
import { BOMCuttingListConvertCuttingL1DetailService } from 'src/app/shared/ERP/BOMCuttingListConvertCuttingL1Detail.service';
import { BOMCuttingListConvertFileService } from 'src/app/shared/ERP/BOMCuttingListConvertFile.service';
import { BOMCuttingListConvertL1 } from 'src/app/shared/ERP/BOMCuttingListConvertL1.model';
import { BOMCuttingListConvertL1Service } from 'src/app/shared/ERP/BOMCuttingListConvertL1.service';
import { environment } from 'src/environments/environment';
import { ConvertXlsToXlsxAsync, FormatCuttingRow } from '../bom-cutting-list-convert.helper';

@Component({
  selector: 'app-bom-cutting-list-convert-data-source',
  templateUrl: './bom-cutting-list-convert-data-source.component.html',
  styleUrls: ['./bom-cutting-list-convert-data-source.component.css']
})
export class BOMCuttingListConvertDataSourceComponent implements AfterViewInit {
  @ViewChild('DataSourceSort') DataSourceSort: MatSort;
  @ViewChild('DataSourcePaginator') DataSourcePaginator: MatPaginator;
  @ViewChild('dataSourceFileInput') dataSourceFileInput: ElementRef<HTMLInputElement>;

  @Output() dataSourceUploadCompleted = new EventEmitter<void>();

  URLTemplateDataSource: string;
  DataSourceSearchString: string = '';
  DataSourceModelFilter: number | null = null;
  DataSourceFileToUpload: FileList | Array<File> | null = null;
  DataSourceList: any[] = [];
  DataSourceTableData: MatTableDataSource<any> = new MatTableDataSource();
  SelectedRowDataSource: any = null;
  IsFreezeLeadNo: boolean = false;

  DataSourceStat: {
    MaxSP: number;
    MissingSP: number[];
    MissingSPText: string;
    MaxST: number;
    MissingST: number[];
    MissingSTText: string;
  } = {
    MaxSP: 0,
    MissingSP: [],
    MissingSPText: '',
    MaxST: 0,
    MissingST: [],
    MissingSTText: ''
  };

  BaseDataSourceColumns: string[] = [
    // 'Action',
    // 'SortOrder',
    'No',
    'Project', 'Item', 'Group', '1st_Step', '2nd_Step', '3rd_Step', '4th_Step',
    'Quantity', 'BundleSize', 'LeadNo', 'CombinationLeadNo',
    'T1Dir', 'T1No', 'T1Auto', 'T2Dir', 'T2No', 'T2Auto',
    'WLink', 'Term1', 'REF1', 'CCH1', 'CCW1', 'ICH1', 'ICW1',
    'SS1', 'Tube1', 'Strip1', 'WPartNo', 'WRNo', 'Wire', 'Diameter',
    'Color', 'Length', 'Term2', 'REF2', 'CCH2', 'CCW2', 'ICH2', 'ICW2',
    'SS2', 'Tube2', 'Tape', 'Strip2'
  ];
  DynamicL1Headers: BOMCuttingListConvertL1[] = [];
  SelectedL1FilterIDs: number[] = [];
  DataSourceDisplayedColumns: string[] = [
    // 'Action',
    // 'SortOrder',
    'No',
    'Project', 'Item', 'Group', '1st_Step', '2nd_Step', '3rd_Step', '4th_Step',
    'Quantity', 'BundleSize', 'LeadNo', 'CombinationLeadNo',
    'T1Dir', 'T1No', 'T1Auto', 'T2Dir', 'T2No', 'T2Auto',
    'WLink', 'Term1', 'REF1', 'CCH1', 'CCW1', 'ICH1', 'ICW1',
    'SS1', 'Tube1', 'Strip1', 'WPartNo', 'WRNo', 'Wire', 'Diameter',
    'Color', 'Length', 'Term2', 'REF2', 'CCH2', 'CCW2', 'ICH2', 'ICW2',
    'SS2', 'Tube2', 'Tape', 'Strip2'
  ];

  constructor(
    public NotificationService: NotificationService,
    public BOMCuttingListConvertCarModelService: BOMCuttingListConvertCarModelService,
    public BOMCuttingListConvertCuttingService: BOMCuttingListConvertCuttingService,
    public BOMCuttingListConvertCuttingL1DetailService: BOMCuttingListConvertCuttingL1DetailService,
    public BOMCuttingListConvertFileService: BOMCuttingListConvertFileService,
    public BOMCuttingListConvertL1Service: BOMCuttingListConvertL1Service
  ) {
    this.URLTemplateDataSource = this.BOMCuttingListConvertFileService.APIRootURL + 'Download/BOMLead.xlsx';
  }

  get CarModelList(): any[] {
    if (this.BOMCuttingListConvertCarModelService.ListFilter) {
      return this.BOMCuttingListConvertCarModelService.ListFilter.filter((item: any) => item && item.ID > 0);
    }
    return [];
  }

  ngAfterViewInit(): void {
    setTimeout(() => {
      this.ApplyDataSourceTableViewChild();
      this.SearchDataSource();
    }, 100);
  }

  ApplyDataSourceTableViewChild(): void {
    if (this.DataSourceSort) {
      this.DataSourceTableData.sort = this.DataSourceSort;
    }
    if (this.DataSourcePaginator) {
      this.DataSourcePaginator.pageSize = 20;
      this.DataSourceTableData.paginator = this.DataSourcePaginator;
    }
  }

  OnSelectRowDataSource(row: any): void {
    this.SelectedRowDataSource = this.SelectedRowDataSource === row ? null : row;
  }

  async ChangeDataSourceFile(event: any, files: FileList): Promise<void> {
    if (files && files.length > 0) {
      const file = files[0];
      const fileName = file.name.toLowerCase();
      if (!fileName.endsWith('.xlsx') && !fileName.endsWith('.xlsm') && !fileName.endsWith('.xls')) {
        this.NotificationService.warn('Hệ thống chỉ hỗ trợ định dạng file Excel (.xlsx, .xlsm, .xls)!');
        event.target.value = '';
        this.DataSourceFileToUpload = null;
        return;
      }

      try {
        const validFile = await this.ConvertXlsToXlsxAsync(file);
        this.DataSourceFileToUpload = [validFile];
      } catch (error) {
        event.target.value = '';
        this.DataSourceFileToUpload = null;
      }
    }
  }

  private async ConvertXlsToXlsxAsync(file: File): Promise<File> {
    const fileName = file.name;
    const lowerName = fileName.toLowerCase();

    if (!lowerName.endsWith('.xls') || lowerName.endsWith('.xlsx') || lowerName.endsWith('.xlsm')) {
      return file;
    }

    this.BOMCuttingListConvertFileService.IsShowLoading = true;
    this.NotificationService.warn(`Đang chuyển đổi định dạng file ${fileName} sang .xlsx...`);

    try {
      const convertedFile = await ConvertXlsToXlsxAsync(file);
      this.NotificationService.success(`Chuyển đổi file ${fileName} sang .xlsx thành công!`);
      return convertedFile;
    } catch (error) {
      console.error('Lỗi khi chuyển đổi file .xls sang .xlsx:', error);
      this.NotificationService.warn(`Không thể chuyển đổi file ${fileName}. Vui lòng lưu file dưới dạng .xlsx và thử lại!`);
      throw error;
    } finally {
      this.BOMCuttingListConvertFileService.IsShowLoading = false;
    }
  }

  SearchDataSource(): void {
    if (!this.DataSourceModelFilter || Number(this.DataSourceModelFilter) <= 0) {
      this.SelectedRowDataSource = null;
      this.DataSourceList = [];
      this.DynamicL1Headers = [];
      this.DataSourceDisplayedColumns = [...this.BaseDataSourceColumns];
      this.DataSourceTableData = new MatTableDataSource([]);
      this.ApplyDataSourceTableViewChild();
      this.DataSourceStat = {
        MaxSP: 0,
        MissingSP: [],
        MissingSPText: '',
        MaxST: 0,
        MissingST: [],
        MissingSTText: ''
      };
      return;
    }

    const carModelID = Number(this.DataSourceModelFilter);
    this.SelectedRowDataSource = null;
    this.SelectedL1FilterIDs = [];
    this.BOMCuttingListConvertCuttingService.IsShowLoading = true;
    this.BOMCuttingListConvertCuttingService.BaseParameter.ParentID = carModelID;
    this.BOMCuttingListConvertCuttingService.BaseParameter.SearchString = this.DataSourceSearchString
      ? this.DataSourceSearchString.trim()
      : '';
    this.BOMCuttingListConvertCuttingL1DetailService.BaseParameter.ParentID = carModelID;
    this.BOMCuttingListConvertL1Service.BaseParameter.ParentID = carModelID;

    this.BOMCuttingListConvertL1Service.GetByParentIDToListAsync().subscribe(
      (response: any) => {
        const l1Result = response as BaseResult;
        this.DynamicL1Headers = l1Result && l1Result.List
          ? l1Result.List
            .filter((item: any) => item && item.Active === true)
            .sort((firstItem, secondItem) =>
              firstItem.SortOrder > secondItem.SortOrder
                ? 1
                : (firstItem.ID > secondItem.ID ? 1 : -1)
            )
          : [];

        const dynamicColumnKeys = this.DynamicL1Headers.map(column => 'L1_' + column.ID);
        this.DataSourceDisplayedColumns = [...this.BaseDataSourceColumns, ...dynamicColumnKeys];
        this.LoadDataSourceDetails();
      },
      error => {
        this.DynamicL1Headers = [];
        this.DataSourceDisplayedColumns = [...this.BaseDataSourceColumns];
        this.LoadDataSourceDetails();
      }
    );
  }

  private LoadDataSourceDetails(): void {
    this.BOMCuttingListConvertCuttingL1DetailService.GetByParentIDToListAsync().subscribe(
      (response: any) => {
        const detailResult = response as BaseResult;
        const detailList: BOMCuttingListConvertCuttingL1Detail[] =
          detailResult && detailResult.List ? detailResult.List : [];

        const cuttingToL1Map = new Map<number, Set<number>>();
        for (const detail of detailList) {
          if (detail.BOMCuttingListConvertCuttingID && detail.BOMCuttingListConvertL1ID) {
            if (!cuttingToL1Map.has(detail.BOMCuttingListConvertCuttingID)) {
              cuttingToL1Map.set(detail.BOMCuttingListConvertCuttingID, new Set<number>());
            }
            cuttingToL1Map.get(detail.BOMCuttingListConvertCuttingID)!.add(detail.BOMCuttingListConvertL1ID);
          }
        }

        this.BOMCuttingListConvertCuttingService.GetByParentID_SearchStringToListAsync().subscribe(
          responseCutting => {
            this.BOMCuttingListConvertCuttingService.IsShowLoading = false;
            const cuttingResult = responseCutting as BaseResult;
            if (cuttingResult.List) {
              this.DataSourceList = cuttingResult.List.map(row => FormatCuttingRow(row));

              for (const row of this.DataSourceList) {
                const l1Set = row.ID ? cuttingToL1Map.get(row.ID) : null;
                for (const l1Header of this.DynamicL1Headers) {
                  const columnKey = 'L1_' + l1Header.ID;
                  row[columnKey] = l1Set && l1Header.ID && l1Set.has(l1Header.ID) ? 1 : '';
                }
              }

              this.DataSourceTableData = new MatTableDataSource(this.DataSourceList);
              if (cuttingResult.Note) {
                try {
                  const statistics = JSON.parse(cuttingResult.Note);
                  this.DataSourceStat = {
                    MaxSP: statistics.MaxSP || 0,
                    MissingSP: statistics.MissingSP || [],
                    MissingSPText: statistics.MissingSPText || '',
                    MaxST: statistics.MaxST || 0,
                    MissingST: statistics.MissingST || [],
                    MissingSTText: statistics.MissingSTText || ''
                  };
                } catch (error) {
                  console.error('Lỗi parse DataSourceStat:', error);
                }
              }
              this.ApplyDataSourceTableViewChild();
            }
          },
          error => {
            this.BOMCuttingListConvertCuttingService.IsShowLoading = false;
            this.NotificationService.warn('Không thể tải danh sách dữ liệu Data Source!');
          }
        );
      },
      error => {
        console.error('[Data-Source] Lỗi khi tải chi tiết L1 Detail:', error);
        this.BOMCuttingListConvertCuttingService.GetByParentID_SearchStringToListAsync().subscribe(
          responseCutting => {
            this.BOMCuttingListConvertCuttingService.IsShowLoading = false;
            const cuttingResult = responseCutting as BaseResult;
            if (cuttingResult.List) {
              this.DataSourceList = cuttingResult.List.map(row => FormatCuttingRow(row));
              this.DataSourceTableData = new MatTableDataSource(this.DataSourceList);
              this.ApplyDataSourceTableViewChild();
            }
          },
          error => {
            this.BOMCuttingListConvertCuttingService.IsShowLoading = false;
          }
        );
      }
    );
  }

  OnL1FilterChange(selectedL1IDs: any): void {
    this.SelectedL1FilterIDs = Array.isArray(selectedL1IDs)
      ? selectedL1IDs.map(selectedL1 => Number(selectedL1 && typeof selectedL1 === 'object'
        ? selectedL1.ID
        : selectedL1)).filter(selectedL1ID => Number.isFinite(selectedL1ID) && selectedL1ID > 0)
      : [];

    if (!this.SelectedL1FilterIDs || this.SelectedL1FilterIDs.length === 0) {
      const allDynamicColumnKeys = (this.DynamicL1Headers || []).map(column => 'L1_' + column.ID);
      this.DataSourceDisplayedColumns = [...this.BaseDataSourceColumns, ...allDynamicColumnKeys];
    } else {
      const selectedColumnKeys = (this.DynamicL1Headers || [])
        .filter(column => column.ID && this.SelectedL1FilterIDs.includes(column.ID))
        .map(column => 'L1_' + column.ID);
      this.DataSourceDisplayedColumns = [...this.BaseDataSourceColumns, ...selectedColumnKeys];
    }

    if (!this.DataSourceList || this.DataSourceList.length === 0) {
      this.DataSourceTableData = new MatTableDataSource([]);
      this.ApplyDataSourceTableViewChild();
      return;
    }

    if (!this.SelectedL1FilterIDs || this.SelectedL1FilterIDs.length === 0) {
      this.DataSourceTableData = new MatTableDataSource(this.DataSourceList);
    } else {
      const filteredRows = this.DataSourceList.filter(row =>
        this.SelectedL1FilterIDs.some(l1ID => row['L1_' + l1ID] === 1)
      );
      this.DataSourceTableData = new MatTableDataSource(filteredRows);
    }

    this.ApplyDataSourceTableViewChild();
  }

  DataSourceSave(element: BOMCuttingListConvertCutting): void {
    this.BOMCuttingListConvertCuttingService.IsShowLoading = true;
    this.BOMCuttingListConvertCuttingService.BaseParameter.BaseModel = element;
    this.BOMCuttingListConvertCuttingService.SaveAsync().subscribe(
      response => {
        this.BOMCuttingListConvertCuttingService.IsShowLoading = false;
        const result = response as BaseResult;
        if (result.StatusCode && result.StatusCode >= 400) {
          this.NotificationService.warn(result.Message ? result.Message : 'Lưu thất bại!');
        } else {
          this.NotificationService.success(result.Message ? result.Message : 'Lưu thành công!');
        }
      },
      error => {
        this.BOMCuttingListConvertCuttingService.IsShowLoading = false;
        let errorMessage = 'Có lỗi xảy ra khi lưu dữ liệu!';
        if (error?.error?.Message) {
          errorMessage = error.error.Message;
        } else if (error?.message) {
          errorMessage = error.message;
        }
        this.NotificationService.warn(errorMessage);
      }
    );
  }

  UploadDataSource(): void {
    if (!this.DataSourceModelFilter || Number(this.DataSourceModelFilter) <= 0) {
      this.NotificationService.warn('Vui lòng chọn Dòng xe (Car Model) trước khi tải file Data Source!');
      return;
    }

    if (!this.DataSourceFileToUpload || this.DataSourceFileToUpload.length === 0) {
      this.NotificationService.warn('Vui lòng chọn file Data Source để tải lên!');
      return;
    }

    const file = this.DataSourceFileToUpload[0];
    const fileName = file.name.toLowerCase();
    if (!fileName.endsWith('.xlsx') && !fileName.endsWith('.xlsm') && !fileName.endsWith('.xls')) {
      this.NotificationService.warn('Hệ thống chỉ hỗ trợ định dạng file Excel (.xlsx, .xlsm, .xls)!');
      return;
    }

    const carModelID = Number(this.DataSourceModelFilter);
    this.BOMCuttingListConvertFileService.IsShowLoading = true;
    this.BOMCuttingListConvertFileService.UploadDataSourceFileAsync(file, carModelID).subscribe(
      response => {
        this.BOMCuttingListConvertFileService.IsShowLoading = false;
        const result = response as BaseResult;

        if (result.StatusCode && result.StatusCode >= 400) {
          this.NotificationService.warn(result.Message ? result.Message : environment.UploadNotSuccess);
        } else {
          this.NotificationService.success(result.Message ? result.Message : environment.UploadSuccess);
          this.DataSourceFileToUpload = null;

          if (this.dataSourceFileInput && this.dataSourceFileInput.nativeElement) {
            this.dataSourceFileInput.nativeElement.value = '';
          }
          const fileInput = document.getElementById('bomCuttingListConvertDataSourceFileInput') as HTMLInputElement;
          if (fileInput) {
            fileInput.value = '';
          }

          this.SearchDataSource();
          this.dataSourceUploadCompleted.emit();
        }
      },
      error => {
        this.BOMCuttingListConvertFileService.IsShowLoading = false;
        let errorMessage = 'Có lỗi xảy ra khi tải file Data Source!';
        if (error?.error?.Message) {
          errorMessage = error.error.Message;
        } else if (error?.message) {
          errorMessage = error.message;
        }
        this.NotificationService.warn(errorMessage);
      }
    );
  }
}
