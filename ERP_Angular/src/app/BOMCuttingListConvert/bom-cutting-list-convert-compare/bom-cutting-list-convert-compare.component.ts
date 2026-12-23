import { Component, ViewChild, AfterViewInit, ElementRef, NgZone, ChangeDetectorRef, HostListener, TemplateRef } from '@angular/core';
import { ConnectedPosition } from '@angular/cdk/overlay';
import { FormControl } from '@angular/forms';
import { MatDialog, MatDialogConfig, MatDialogRef } from '@angular/material/dialog';
import { BOMCuttingListCompareCustomSuffix, BOMCuttingListCompareSuffixOption } from 'src/app/shared/ERP/BOMCuttingListCompareSuffixOption.model';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { saveAs } from 'file-saver';

import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { BOMCuttingListConvertFile } from 'src/app/shared/ERP/BOMCuttingListConvertFile.model';
import { BOMCuttingListConvertFileSuggestionResult } from 'src/app/shared/ERP/BOMCuttingListConvertFileSuggestion.model';
import { BOMCuttingListConvertFileService } from 'src/app/shared/ERP/BOMCuttingListConvertFile.service';
import { BOMCuttingListConvertCarModelService } from 'src/app/shared/ERP/BOMCuttingListConvertCarModel.service';
import { BOMCuttingListConvertL1 } from 'src/app/shared/ERP/BOMCuttingListConvertL1.model';
import { BOMCuttingListConvertL1Service } from 'src/app/shared/ERP/BOMCuttingListConvertL1.service';
import { BOMCuttingListConvertCuttingService } from 'src/app/shared/ERP/BOMCuttingListConvertCutting.service';
import { BOMCuttingListConvertSuggestionModalComponent } from '../bom-cutting-list-convert-suggestion-modal/bom-cutting-list-convert-suggestion-modal.component';
import { BOMCuttingListConvertAlternativeSolutionModalComponent } from '../bom-cutting-list-convert-alternative-solution-modal/bom-cutting-list-convert-alternative-solution-modal.component';
import { BOMCuttingListConvertCompareSuffixModalComponent } from '../bom-cutting-list-convert-compare-suffix-modal/bom-cutting-list-convert-compare-suffix-modal.component';
import { ConvertXlsToXlsxAsync as ConvertXlsToXlsxUsingHelper, FormatCuttingRow as FormatCuttingRowUsingHelper } from '../bom-cutting-list-convert.helper';

@Component({
  selector: 'app-bom-cutting-list-convert-compare',
  templateUrl: './bom-cutting-list-convert-compare.component.html',
  styleUrls: ['./bom-cutting-list-convert-compare.component.css']
})
export class BOMCuttingListConvertCompareComponent implements AfterViewInit {

  @ViewChild('NewFileSort') NewFileSort: MatSort;
  @ViewChild('ReferenceFileSort') ReferenceFileSort: MatSort;
  @ViewChild('NewFileErrorSort') NewFileErrorSort: MatSort;
  @ViewChild('NewFileErrorPaginator') NewFileErrorPaginator: MatPaginator;
  @ViewChild('SolutionSort') SolutionSort: MatSort;
  @ViewChild('SolutionPaginator') SolutionPaginator: MatPaginator;

  @ViewChild('ResultSort') ResultSort: MatSort;
  @ViewChild('ResultPaginator') ResultPaginator: MatPaginator;



  @ViewChild('referenceFileInput') referenceFileInput: ElementRef<HTMLInputElement>;
  @ViewChild('multipleSolutionWarningTemplate') multipleSolutionWarningTemplate: TemplateRef<any>;

  @ViewChild('newTableContainer') newTableContainer: ElementRef;
  @ViewChild('refTableContainer') refTableContainer: ElementRef;
  @ViewChild('errorTableContainer') errorTableContainer: ElementRef;
  @ViewChild('solutionTableContainer') solutionTableContainer: ElementRef;

  IsSyncScroll: boolean = true;
  ActiveScrollSource: 'new' | 'ref' | null = null;
  private NewTableScrollElement: HTMLElement | null = null;
  private ReferenceTableScrollElement: HTMLElement | null = null;
  private NewTableScrollHandler: ((event: Event) => void) | null = null;
  private ReferenceTableScrollHandler: ((event: Event) => void) | null = null;

  ActiveProcessingScrollSource: 'error' | 'solution' | null = null;
  private ErrorTableScrollElement: HTMLElement | null = null;
  private SolutionTableScrollElement: HTMLElement | null = null;
  private ErrorTableScrollHandler: ((event: Event) => void) | null = null;
  private SolutionTableScrollHandler: ((event: Event) => void) | null = null;

  URLTemplateCompare: string;
  // Danh sách 16 cột hiển thị cố định của 2 bảng Tab Compare (No, CHECK + 14 cột kỹ thuật cốt lõi)
  readonly COMPARE_DISPLAY_COLUMNS: string[] = [
    'No', 'CHECK',
    'subno', 'lnk_ind', 'cir_no', 'w_name', 'sq', 'color', 'dim',
    'fpc', 'tpc', 'fpc1', 'tpc1', 'ftml', 'ttml', 'w_code'
  ];

  // Danh sách 15 cột hiển thị cho Bảng Dây Cần Xử Lý bên trái theo đúng thứ tự File gốc
  readonly ERROR_DISPLAY_COLUMNS: string[] = [
    'No', 'CHECK',
    'subno', 'lnk_ind', 'cir_no',
    'ftml', 'fpc', 'fpc1',
    'w_name', 'sq', 'color', 'dim',
    'ttml', 'tpc', 'tpc1'
  ];

  // Danh sách 16 cột hiển thị cho Bảng Phương Án Xử Lý bên phải (xếp đúng thứ tự Data Source gốc)
  readonly SOLUTION_DISPLAY_COLUMNS: string[] = [
    'No', 'AlternativeAction',
    '1st_Step', '2nd_Step', '3rd_Step', '4th_Step',
    'LeadNo',
    'Term1', 'SS1', 'Tube1', 'Wire', 'Diameter', 'Color', 'Length', 'Term2', 'SS2', 'Tube2'
  ];

  NewFileToUpload: FileList | Array<File> | null = null;
  ReferenceFileToUpload: FileList | Array<File> | null = null;
  // Danh sách file CCL_CUSTOMER dùng cho dropdown chọn file cũ trên hệ thống.
  ReferenceFileSystemList: any[] = [];
  SelectedReferenceFileID: number | null = null;
  SelectedReferenceFile: any = null;
  IsNewFileInvalid: boolean = false;
  IsCarModelInvalid: boolean = false;
  IsCompareL1Invalid: boolean = false;
  IsReferenceFileInvalid: boolean = false;

  NewFileName: string = '';
  ReferenceFileName: string = '';
  NewFileHeaders: string[] = [];
  ReferenceFileHeaders: string[] = [];
  NewFileData: any[] = [];
  ReferenceFileData: any[] = [];
  IsCompareLoaded: boolean = false;

  SelectedRowNew: any = null;
  SelectedRowRef: any = null;
  SelectedRowNewError: any = null;
  SelectedRowSolution: any = null;
  SelectedRowResult: any = null;
  CompareModelFilter: number | null = null;
  CompareL1Filter: number | null = null;
  CompareL1List: BOMCuttingListConvertL1[] = [];
  IsLoadingCompareL1: boolean = false;
  CompareSuffixList: BOMCuttingListCompareSuffixOption[] = [];
  SelectedCompareSuffix: number | string | null = null;
  CustomCompareSuffix: BOMCuttingListCompareCustomSuffix | null = null;
  IsLoadingCompareSuffix: boolean = false;
  IsCompareSuffixInvalid: boolean = false;
  CompareSuffixError: string = '';
  IsCompareSuffixResultStale: boolean = false;
  private LastSuccessfulCompareSuffixKey: string | null = null;
  private CompareSuffixRequestVersion: number = 0;
  readonly CUSTOM_COMPARE_SUFFIX_OPTION: string = '__CUSTOM_SUFFIX__';
  CompareSearchString: string = '';
  MultipleCandidatesCount: number = 0;

  CompareCountTrue: number = 0;
  CompareCountFalse: number = 0;
  CompareCountNA: number = 0;

  RefCountTrue: number = 0;
  RefCountFalse: number = 0;
  RefCountNA: number = 0;

  CompareStatusFilter: 'all' | 'true' | 'false' | 'na' = 'all';

  NewFileDataSource: MatTableDataSource<any> = new MatTableDataSource();
  ReferenceFileDataSource: MatTableDataSource<any> = new MatTableDataSource();
  NewFileErrorDataSource: MatTableDataSource<any> = new MatTableDataSource();
  NewFileErrorData: any[] = [];
  SolutionDataSource: MatTableDataSource<any> = new MatTableDataSource();
  SolutionData: any[] = [];
  NewFileDisplayedColumns: string[] = [];
  ReferenceFileDisplayedColumns: string[] = [];
  NewFileErrorDisplayedColumns: string[] = [];
  SolutionDisplayedColumns: string[] = [];

  // Dữ liệu cho Bảng Kết Quả (Result Table) trong Tab Convert (43 cột Data Source + 2 cột L1 động)
  ResultData: any[] = [];
  ResultDataSource: MatTableDataSource<any> = new MatTableDataSource();
  ResultDisplayedColumns: string[] = [];
  ResultSelectedL1Code: string = '';
  ResultNewFilePartNo: string = '';
  ResultSearchString: string = '';
  IsFreezeResultLeadNo: boolean = false;
  IsResultColumnPickerOpen: boolean = false;
  ResultColumnSearchKeyword: string = '';
  readonly ResultColumnPickerPositions: ConnectedPosition[] = [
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

  readonly RESULT_FIXED_COLUMNS: string[] = ['No', '1st_Step', '2nd_Step', 'LeadNo', 'L1_Selected', 'L1_NewFile'];
  readonly RESULT_DEFAULT_COLUMNS: string[] = [
    ...this.RESULT_FIXED_COLUMNS,
    'Term1', 'SS1', 'Tube1', 'Wire', 'Diameter', 'Color', 'Length', 'Term2', 'SS2', 'Tube2'
  ];
  readonly RESULT_COLUMN_OPTIONS: { Key: string; Label: string }[] = [
    { Key: 'Project', Label: 'Project' }, { Key: 'Item', Label: 'Item' }, { Key: 'Group', Label: 'Group' },
    { Key: '1st_Step', Label: '1st Step' }, { Key: '2nd_Step', Label: '2nd Step' }, { Key: '3rd_Step', Label: '3rd Step' }, { Key: '4th_Step', Label: '4th Step' },
    { Key: 'Quantity', Label: 'Quantity' }, { Key: 'BundleSize', Label: 'Bundle Size' }, { Key: 'LeadNo', Label: 'Lead No' }, { Key: 'CombinationLeadNo', Label: 'Combination Lead No' },
    { Key: 'T1Dir', Label: 'T1 Dir' }, { Key: 'T1No', Label: 'T1 No' }, { Key: 'T1Auto', Label: 'T1 Auto' }, { Key: 'T2Dir', Label: 'T2 Dir' }, { Key: 'T2No', Label: 'T2 No' }, { Key: 'T2Auto', Label: 'T2 Auto' },
    { Key: 'WLink', Label: 'WLink' }, { Key: 'Term1', Label: 'Term1' }, { Key: 'REF1', Label: 'REF1' }, { Key: 'CCH1', Label: 'CCH1' }, { Key: 'CCW1', Label: 'CCW1' }, { Key: 'ICH1', Label: 'ICH1' }, { Key: 'ICW1', Label: 'ICW1' },
    { Key: 'SS1', Label: 'SS1' }, { Key: 'Tube1', Label: 'Tube1' }, { Key: 'Strip1', Label: 'Strip1' }, { Key: 'WPartNo', Label: 'WPart No' }, { Key: 'WRNo', Label: 'WR No' }, { Key: 'Wire', Label: 'Wire' }, { Key: 'Diameter', Label: 'Diameter' },
    { Key: 'Color', Label: 'Color' }, { Key: 'Length', Label: 'Length' }, { Key: 'Term2', Label: 'Term2' }, { Key: 'REF2', Label: 'REF2' }, { Key: 'CCH2', Label: 'CCH2' }, { Key: 'CCW2', Label: 'CCW2' }, { Key: 'ICH2', Label: 'ICH2' }, { Key: 'ICW2', Label: 'ICW2' },
    { Key: 'SS2', Label: 'SS2' }, { Key: 'Tube2', Label: 'Tube2' }, { Key: 'Tape', Label: 'Tape' }, { Key: 'Strip2', Label: 'Strip2' }
  ];

  get FilteredResultColumnOptions(): { Key: string; Label: string }[] {
    const keyword = this.ResultColumnSearchKeyword.trim().toLowerCase();
    if (!keyword) return this.RESULT_COLUMN_OPTIONS;
    return this.RESULT_COLUMN_OPTIONS.filter(column => column.Label.toLowerCase().includes(keyword) || column.Key.toLowerCase().includes(keyword));
  }

  ToggleResultColumnPicker(event?: Event): void {
    if (event) event.stopPropagation();
    this.IsResultColumnPickerOpen = !this.IsResultColumnPickerOpen;
  }

  IsResultColumnSelected(columnKey: string): boolean {
    return this.ResultDisplayedColumns.includes(columnKey);
  }

  ToggleResultColumn(columnKey: string, event: Event): void {
    event.stopPropagation();
    if (this.RESULT_FIXED_COLUMNS.includes(columnKey)) return;
    const selectedColumns = new Set(this.ResultDisplayedColumns);
    if (selectedColumns.has(columnKey)) selectedColumns.delete(columnKey);
    else selectedColumns.add(columnKey);
    this.ResultDisplayedColumns = this.GetOrderedResultColumns(selectedColumns);
  }

  SelectAllResultColumns(): void {
    this.ResultDisplayedColumns = this.GetOrderedResultColumns(new Set(this.RESULT_FIXED_COLUMNS.concat(this.RESULT_COLUMN_OPTIONS.map(column => column.Key))));
  }

  ClearResultColumns(): void {
    this.ResultDisplayedColumns = [...this.RESULT_FIXED_COLUMNS];
  }

  ResetResultColumnsToDefault(): void {
    this.ResultDisplayedColumns = [...this.RESULT_DEFAULT_COLUMNS];
  }

  private GetOrderedResultColumns(selectedColumns: Set<string>): string[] {
    const allColumns = [
      'No', 'Project', 'Item', 'Group', '1st_Step', '2nd_Step', '3rd_Step', '4th_Step',
      'Quantity', 'BundleSize', 'LeadNo', 'CombinationLeadNo',
      'T1Dir', 'T1No', 'T1Auto', 'T2Dir', 'T2No', 'T2Auto',
      'WLink', 'Term1', 'REF1', 'CCH1', 'CCW1', 'ICH1', 'ICW1',
      'SS1', 'Tube1', 'Strip1', 'WPartNo', 'WRNo', 'Wire', 'Diameter',
      'Color', 'Length', 'Term2', 'REF2', 'CCH2', 'CCW2', 'ICH2', 'ICW2',
      'SS2', 'Tube2', 'Tape', 'Strip2', 'L1_Selected', 'L1_NewFile'
    ];
    return allColumns.filter(column => selectedColumns.has(column));
  }

  @HostListener('document:click')
  CloseResultColumnPicker(): void {
    this.IsResultColumnPickerOpen = false;
  }

  // Getter danh sách Car Model cho các Dropdown (chỉ lấy các dòng xe hợp lệ có ID > 0, loại bỏ dòng ID = 0 dùng để thêm mới ở Tab Car Model)
  get CarModelList(): any[] {
    if (this.BOMCuttingListConvertCarModelService.ListFilter) {
      return this.BOMCuttingListConvertCarModelService.ListFilter.filter((item: any) => item && item.ID > 0);
    }
    return [];
  }


  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,
    public BOMCuttingListConvertFileService: BOMCuttingListConvertFileService,
    public BOMCuttingListConvertCarModelService: BOMCuttingListConvertCarModelService,
    public BOMCuttingListConvertL1Service: BOMCuttingListConvertL1Service,
    public BOMCuttingListConvertCuttingService: BOMCuttingListConvertCuttingService,
    private ngZone: NgZone,
    private changeDetectorRef: ChangeDetectorRef
  ) {
    this.URLTemplateCompare = this.BOMCuttingListConvertFileService.APIRootURL + "Download/BOMCuttingListConvert/BOMCuttingListConvertCCLTemplate.xlsx";
  }

  ngAfterViewInit() {
    setTimeout(() => {
      this.Search();
      this.InitializeScrollSyncListeners();
      this.InitializeProcessingScrollSyncListeners();
      // Tải danh sách Car Model đang Active để nạp vào dropdown của tab Data Source
      this.BOMCuttingListConvertCarModelService.ComponentGetByActiveToListAsync(this.BOMCuttingListConvertCarModelService);
    });
  }

  InitializeScrollSyncListeners() {
    const newTableElement = this.newTableContainer?.nativeElement;
    const refTableElement = this.refTableContainer?.nativeElement;

    if (!newTableElement || !refTableElement) {
      return;
    }

    if (
      this.NewTableScrollElement === newTableElement &&
      this.ReferenceTableScrollElement === refTableElement
    ) {
      return;
    }

    if (this.NewTableScrollElement && this.NewTableScrollHandler) {
      this.NewTableScrollElement.removeEventListener('scroll', this.NewTableScrollHandler);
    }
    if (this.ReferenceTableScrollElement && this.ReferenceTableScrollHandler) {
      this.ReferenceTableScrollElement.removeEventListener('scroll', this.ReferenceTableScrollHandler);
    }

    this.ngZone.runOutsideAngular(() => {
      this.NewTableScrollHandler = () => {
        if (!this.IsSyncScroll || this.ActiveScrollSource !== 'new') {
          return;
        }
        window.requestAnimationFrame(() => {
          refTableElement.scrollTop = newTableElement.scrollTop;
          refTableElement.scrollLeft = newTableElement.scrollLeft;
        });
      };

      this.ReferenceTableScrollHandler = () => {
        if (!this.IsSyncScroll || this.ActiveScrollSource !== 'ref') {
          return;
        }
        window.requestAnimationFrame(() => {
          newTableElement.scrollTop = refTableElement.scrollTop;
          newTableElement.scrollLeft = refTableElement.scrollLeft;
        });
      };

      newTableElement.addEventListener('scroll', this.NewTableScrollHandler, { passive: true });
      refTableElement.addEventListener('scroll', this.ReferenceTableScrollHandler, { passive: true });
    });

    this.NewTableScrollElement = newTableElement;
    this.ReferenceTableScrollElement = refTableElement;
  }

  InitializeProcessingScrollSyncListeners() {
    const errorTableElement = this.errorTableContainer?.nativeElement;
    const solutionTableElement = this.solutionTableContainer?.nativeElement;

    if (!errorTableElement || !solutionTableElement) {
      return;
    }

    if (
      this.ErrorTableScrollElement === errorTableElement &&
      this.SolutionTableScrollElement === solutionTableElement
    ) {
      return;
    }

    if (this.ErrorTableScrollElement && this.ErrorTableScrollHandler) {
      this.ErrorTableScrollElement.removeEventListener('scroll', this.ErrorTableScrollHandler);
    }
    if (this.SolutionTableScrollElement && this.SolutionTableScrollHandler) {
      this.SolutionTableScrollElement.removeEventListener('scroll', this.SolutionTableScrollHandler);
    }

    this.ngZone.runOutsideAngular(() => {
      this.ErrorTableScrollHandler = () => {
        if (!this.IsSyncScroll || this.ActiveProcessingScrollSource !== 'error') {
          return;
        }
        window.requestAnimationFrame(() => {
          solutionTableElement.scrollTop = errorTableElement.scrollTop;
        });
      };

      this.SolutionTableScrollHandler = () => {
        if (!this.IsSyncScroll || this.ActiveProcessingScrollSource !== 'solution') {
          return;
        }
        window.requestAnimationFrame(() => {
          errorTableElement.scrollTop = solutionTableElement.scrollTop;
        });
      };

      errorTableElement.addEventListener('scroll', this.ErrorTableScrollHandler, { passive: true });
      solutionTableElement.addEventListener('scroll', this.SolutionTableScrollHandler, { passive: true });
    });

    this.ErrorTableScrollElement = errorTableElement;
    this.SolutionTableScrollElement = solutionTableElement;
  }

  Search() {
    this.BOMCuttingListConvertFileService.BaseParameter.Active = true;
    this.BOMCuttingListConvertFileService.IsShowLoading = true;
    this.BOMCuttingListConvertFileService.GetAllWithConvertedToListAsync().subscribe(
      res => {
        const Result = (res as BaseResult);
        const ListOriginal = Result.List ? Result.List : [];
        const ListConverted = Result.ListChild ? Result.ListChild : [];
        ListOriginal.forEach((itemOriginal: any) => {
          itemOriginal.ListChild = ListConverted.filter((itemConverted: any) => itemConverted.ParentID == itemOriginal.ID);
        });
        this.BOMCuttingListConvertFileService.List = ListOriginal;
        this.BuildReferenceFileSystemList(ListOriginal);
      },
      err => {
        this.BOMCuttingListConvertFileService.IsShowLoading = false;
      },
      () => {
        this.BOMCuttingListConvertFileService.IsShowLoading = false;
      }
    );
  }

  // Tải lại danh sách file tham khảo để cập nhật các gợi ý trong Tab Compare.
  ReloadFileListOnly() {
    this.BOMCuttingListConvertFileService.BaseParameter.Active = true;
    this.BOMCuttingListConvertFileService.GetAllWithConvertedToListAsync().subscribe(
      res => {
        const Result = (res as BaseResult);
        const ListOriginal = Result.List ? Result.List : [];
        const ListConverted = Result.ListChild ? Result.ListChild : [];
        ListOriginal.forEach((itemOriginal: any) => {
          itemOriginal.ListChild = ListConverted.filter((itemConverted: any) => itemConverted.ParentID == itemOriginal.ID);
        });

        this.BuildReferenceFileSystemList(ListOriginal);
      },
      err => {
        console.log(err);
      }
    );
  }

  // Lọc file CCL_CUSTOMER để chuẩn bị dữ liệu cho dropdown chọn file cũ trên hệ thống.
  BuildReferenceFileSystemList(fileList: any[]) {
    this.ReferenceFileSystemList = (fileList || []).filter((file: any) =>
      file &&
      file.Description &&
      file.Description.toUpperCase() === 'CCL_CUSTOMER' &&
      file.Name
    );
  }

  // Chuyển đổi tự động file Excel đời cũ (.xls) sang định dạng .xlsx qua SheetJS ngay trên trình duyệt
  async ConvertXlsToXlsxAsync(file: File): Promise<File> {
    const fileName = file.name;
    const lowerName = fileName.toLowerCase();

    // Nếu đã là .xlsx hoặc .xlsm thì giữ nguyên
    if (!lowerName.endsWith('.xls') || lowerName.endsWith('.xlsx') || lowerName.endsWith('.xlsm')) {
      return file;
    }

    this.BOMCuttingListConvertFileService.IsShowLoading = true;
    this.NotificationService.warn(`Đang chuyển đổi định dạng file ${fileName} sang .xlsx...`);

    try {
      const convertedFile = await ConvertXlsToXlsxUsingHelper(file);
      this.NotificationService.success(`Chuyển đổi file ${fileName} sang .xlsx thành công!`);
      return convertedFile;
    } catch (error) {
      console.error("Lỗi khi chuyển đổi file .xls sang .xlsx:", error);
      this.NotificationService.warn(`Không thể chuyển đổi file ${fileName}. Vui lòng lưu file dưới dạng .xlsx và thử lại!`);
      throw error;
    } finally {
      this.BOMCuttingListConvertFileService.IsShowLoading = false;
    }
  }

  async ChangeNewFile(event, files: FileList) {
    if (files && files.length > 0) {
      const file = files[0];
      const fileName = file.name.toLowerCase();
      if (!fileName.endsWith('.xlsx') && !fileName.endsWith('.xlsm') && !fileName.endsWith('.xls')) {
        this.NotificationService.warn("Hệ thống chỉ hỗ trợ định dạng file Excel (.xlsx, .xlsm, .xls)!");
        event.target.value = '';
        this.NewFileToUpload = null;
        this.IsNewFileInvalid = true;
        return;
      }

      try {
        // Tự động convert sang .xlsx nếu là file .xls
        const validFile = await this.ConvertXlsToXlsxAsync(file);
        this.NewFileToUpload = [validFile];
        this.IsNewFileInvalid = false;

        // Reset view khi chọn file mới
        this.IsCompareLoaded = false;
        this.NewFileHeaders = [];
        this.NewFileData = [];
        this.CompareCountTrue = 0;
        this.CompareCountFalse = 0;
        this.CompareCountNA = 0;
        this.RefCountTrue = 0;
        this.RefCountFalse = 0;
        this.RefCountNA = 0;
        this.CompareStatusFilter = 'all';
      } catch (err) {
        event.target.value = '';
        this.NewFileToUpload = null;
        this.IsNewFileInvalid = true;
      }
    }
  }

  async ChangeReferenceFile(event, files: FileList) {
    // Khi chọn file từ máy, bỏ lựa chọn file đã lưu trên hệ thống.
    this.SelectedReferenceFileID = null;
    this.SelectedReferenceFile = null;
    this.IsReferenceFileInvalid = false;
    if (files && files.length > 0) {
      const file = files[0];
      const fileName = file.name.toLowerCase();
      if (!fileName.endsWith('.xlsx') && !fileName.endsWith('.xlsm') && !fileName.endsWith('.xls')) {
        this.NotificationService.warn("Hệ thống chỉ hỗ trợ định dạng file Excel (.xlsx, .xlsm, .xls)!");
        event.target.value = '';
        this.ReferenceFileToUpload = null;
        this.IsReferenceFileInvalid = true;
        return;
      }

      try {
        // Tự động convert sang .xlsx nếu là file .xls
        const validFile = await this.ConvertXlsToXlsxAsync(file);
        this.ReferenceFileToUpload = [validFile];

        // Reset view khi chọn file mới
        this.IsCompareLoaded = false;
        this.ReferenceFileHeaders = [];
        this.ReferenceFileData = [];
      } catch (err) {
        event.target.value = '';
        this.ReferenceFileToUpload = null;
        this.IsReferenceFileInvalid = true;
      }
    }

  }

  // Chọn file cũ đã lưu trên hệ thống; chỉ chuẩn bị state, chưa tải file vật lý ở bước này.
  OnSelectReferenceFileFromSystem(selectedFile: any) {
    this.ReferenceFileToUpload = null;
    this.IsCompareLoaded = false;
    this.ReferenceFileHeaders = [];
    this.ReferenceFileData = [];

    if (!selectedFile) {
      this.SelectedReferenceFileID = null;
      this.CompareModelFilter = null;
      this.CompareL1Filter = null;
      this.CompareL1List = [];
      this.LoadCompareSuffixes();
      return;
    }

    if (this.referenceFileInput) {
      this.referenceFileInput.nativeElement.value = '';
    }

    this.SelectedReferenceFileID = selectedFile.ID;
    this.IsReferenceFileInvalid = false;
    this.CompareModelFilter = selectedFile.BOMCuttingListConvertCarModelID || null;
    this.CompareL1Filter = selectedFile.BOMCuttingListConvertL1ID || null;

    if (this.CompareModelFilter) {
      this.OnCompareModelChange(selectedFile.BOMCuttingListConvertL1ID || null);
    } else {
      this.CompareL1List = [];
      this.LoadCompareSuffixes();
    }
  }

  /**
   * Khi đổi Car Model ở tab Convert: tải danh sách mã L1 tương ứng
   */
  OnCompareModelChange: (selectedL1ID?: number | null) => void = (selectedL1ID: number | null = null) => {
    this.LoadCompareSuffixes();
    this.IsCarModelInvalid = !this.CompareModelFilter;
    this.CompareL1Filter = null;
    this.CompareL1List = [];

    const carModelID = Number(this.CompareModelFilter);
    if (!carModelID || carModelID <= 0) {
      return;
    }

    this.IsLoadingCompareL1 = true;
    this.BOMCuttingListConvertL1Service.BaseParameter.ParentID = carModelID;
    this.BOMCuttingListConvertL1Service.GetByParentIDToListAsync().subscribe(
      (res: any) => {
        this.IsLoadingCompareL1 = false;
        const result = res as BaseResult;
        if (result && result.List) {
          this.CompareL1List = result.List.filter((item: any) => item && item.Active);
          if (selectedL1ID && this.CompareL1List.some((item: any) => item.ID === selectedL1ID)) {
            this.CompareL1Filter = selectedL1ID;
          }
        } else {
          this.CompareL1List = [];
        }
      },
      (err: any) => {
        this.IsLoadingCompareL1 = false;
        console.error("Lỗi khi tải danh sách L1 theo Car Model:", err);
        this.CompareL1List = [];
      }
    );
  };

  private LoadCompareSuffixes(): void {
    const requestVersion = ++this.CompareSuffixRequestVersion;
    const carModelID = Number(this.CompareModelFilter);
    this.CompareSuffixList = [];
    const hadCompareSuffixSelection = this.SelectedCompareSuffix !== null;
    this.SelectedCompareSuffix = null;
    this.CustomCompareSuffix = null;
    this.IsCompareSuffixResultStale = this.IsCompareLoaded
      && (hadCompareSuffixSelection || this.LastSuccessfulCompareSuffixKey !== null);
    this.IsCompareSuffixInvalid = false;
    this.CompareSuffixError = '';
    this.IsLoadingCompareSuffix = false;
    if (!carModelID || carModelID <= 0) {
      return;
    }

    this.IsLoadingCompareSuffix = true;
    this.BOMCuttingListConvertCuttingService.GetDistinctSuffixByParentIDToListAsync(carModelID).subscribe(
      response => {
        if (requestVersion !== this.CompareSuffixRequestVersion || carModelID !== Number(this.CompareModelFilter)) {
          return;
        }
        this.IsLoadingCompareSuffix = false;
        if (response && response.Success === true && Array.isArray(response.Data)) {
          this.CompareSuffixList = response.Data;
        } else {
          this.CompareSuffixError = response?.Error || 'Không tải được danh sách suffix. Vui lòng chọn lại Car Model để thử lại.';
        }
      },
      () => {
        if (requestVersion !== this.CompareSuffixRequestVersion || carModelID !== Number(this.CompareModelFilter)) {
          return;
        }
        this.IsLoadingCompareSuffix = false;
        this.CompareSuffixError = 'Không tải được danh sách suffix. Vui lòng chọn lại Car Model để thử lại.';
      }
    );
  }

  GetCompareSuffixSelectionKey(): string {
    if (this.SelectedCompareSuffix === this.CUSTOM_COMPARE_SUFFIX_OPTION) {
      const custom = this.CustomCompareSuffix;
      return custom
        ? `custom:${custom.Project.trim()}|${custom.Item.trim()}|${custom.Group.trim()}|${custom.Suffix.trim()}`
        : 'custom:empty';
    }
    return this.SelectedCompareSuffix === null ? '' : `datasource:${this.SelectedCompareSuffix}`;
  }

  OnCompareSuffixChanged(value?: number | string | null): void {
    if (value === this.CUSTOM_COMPARE_SUFFIX_OPTION) {
      this.OpenCustomCompareSuffixModal();
      return;
    }

    this.OnCompareSuffixSelectionChanged();
  }

  private OpenCustomCompareSuffixModal(): void {
    const dialogRef = this.Dialog.open(BOMCuttingListConvertCompareSuffixModalComponent, {
      width: '460px',
      maxWidth: '90vw',
      panelClass: 'compare-custom-suffix-overlay-pane',
      data: this.CustomCompareSuffix
    });

    dialogRef.afterClosed().subscribe((value: BOMCuttingListCompareCustomSuffix | undefined) => {
      if (value) {
        this.CustomCompareSuffix = value;
        this.SelectedCompareSuffix = this.CUSTOM_COMPARE_SUFFIX_OPTION;
        this.IsCompareSuffixInvalid = false;
      } else if (this.SelectedCompareSuffix === this.CUSTOM_COMPARE_SUFFIX_OPTION) {
        this.SelectedCompareSuffix = null;
        this.CustomCompareSuffix = null;
        this.IsCompareSuffixInvalid = false;
      }
      this.OnCompareSuffixSelectionChanged();
    });
  }

  private OnCompareSuffixSelectionChanged(): void {
    this.IsCompareSuffixInvalid = this.SelectedCompareSuffix === null
      || (this.SelectedCompareSuffix !== this.CUSTOM_COMPARE_SUFFIX_OPTION
        && !this.CompareSuffixList.some(option => option.ID === Number(this.SelectedCompareSuffix)))
      || (this.SelectedCompareSuffix === this.CUSTOM_COMPARE_SUFFIX_OPTION
        && (!this.CustomCompareSuffix?.Project.trim() || !this.CustomCompareSuffix?.Item.trim() || !this.CustomCompareSuffix?.Suffix.trim()));
    this.IsCompareSuffixResultStale = this.LastSuccessfulCompareSuffixKey !== null
      && this.GetCompareSuffixSelectionKey() !== this.LastSuccessfulCompareSuffixKey;
  }

  GetCompareSuffixOptionLabel(option: BOMCuttingListCompareSuffixOption): string {
    return option.DisplayLabel;
  }

  OnCompareL1Change() {
    if (this.CompareL1Filter) {
      this.IsCompareL1Invalid = false;
    }
  }

  ExportResult() {
    if (this.IsCompareSuffixResultStale) {
      return;
    }
    if (!this.CompareModelFilter) {
      this.NotificationService.warn("Vui lòng chọn Car Model trước khi xuất kết quả!");
      return;
    }

    const carModelID = Number(this.CompareModelFilter);
    const newPartNo = this.ResultNewFilePartNo ? this.ResultNewFilePartNo.trim() : '';
    const validCuttingIds: number[] = [];
    const newCreatedWires = (this.SolutionData || [])
      .filter(row => row
        && row.IsNewSolution === true
        && (row.IsGroupHeader === true || !(row.ID || row.Id || row.id)))
      .map(row => ({ ...row }));

    if (this.IsCompareLoaded && this.ResultData && this.ResultData.length > 0) {
      for (let i = 0; i < this.ResultData.length; i++) {
        const row = this.ResultData[i];
        if (!row) {
          continue;
        }

        const isSolution = row.IsSolution === true || row['IsSolution'] === true;
        const l1Value = row['L1_NewFile'] !== undefined
          ? row['L1_NewFile']
          : (newPartNo ? row[newPartNo] : null);
        const isL1Active = l1Value !== null
          && l1Value !== undefined
          && String(l1Value).trim() !== ''
          && Number(l1Value) === 1;

        if (isSolution || isL1Active) {
          const rowId = row.ID || row.Id || row.id || row['ID'];
          if (rowId && Number(rowId) > 0) {
            validCuttingIds.push(Number(rowId));
          }
        }
      }
    }

    const existingL1 = (this.CompareL1List || []).some(item =>
      item && item.Active && item.Code
      && newPartNo
      && item.Code.trim().toLowerCase() === newPartNo.toLowerCase()
    );

    if (existingL1) {
      const shouldExport = confirm(`Mã L1 "${newPartNo}" đã tồn tại trong Car Model này.\n\nBấm OK để xuất kết quả mà không thêm cột mới.`);
      if (!shouldExport) {
        return;
      }
    }

    this.BOMCuttingListConvertFileService.IsShowLoading = true;
    this.NotificationService.warn("Đang khởi tạo và xuất kết quả Excel...");

    this.BOMCuttingListConvertCuttingService.ExportCompareResultToExcelStreamAsync(carModelID, newPartNo, validCuttingIds, newCreatedWires).subscribe(
      (response: any) => {
        this.BOMCuttingListConvertFileService.IsShowLoading = false;
        const blob = response.body as Blob;
        if (!blob || blob.size === 0) {
          this.NotificationService.warn("Không có dữ liệu để xuất file!");
          return;
        }

        let downloadFileName = '';
        const contentDisposition = response.headers.get('content-disposition') || response.headers.get('Content-Disposition');
        if (contentDisposition) {
          const match = contentDisposition.match(/filename="?([^";]+)"?/i);
          if (match && match[1]) {
            downloadFileName = match[1].trim();
          }
        }

        if (!downloadFileName) {
          const now = new Date();
          const pad = (n: number) => n < 10 ? '0' + n : '' + n;
          const timeStamp = `${now.getFullYear()}${pad(now.getMonth() + 1)}${pad(now.getDate())}${pad(now.getHours())}${pad(now.getMinutes())}${pad(now.getSeconds())}`;
          const matchedModel = (this.CarModelList || []).find(item => item && item.ID === carModelID);
          const carModelName = matchedModel?.Name ? matchedModel.Name.trim().replace(/\s+/g, '_') : `Model_${carModelID}`;
          downloadFileName = `BOMLead_${carModelName}_${timeStamp}.xlsx`;
        }

        saveAs(blob, downloadFileName);
        this.NotificationService.success(`Xuất file ${downloadFileName} thành công!`);
      },
      err => {
        this.BOMCuttingListConvertFileService.IsShowLoading = false;
        console.error("Lỗi xuất kết quả:", err);
        this.NotificationService.warn("Có lỗi xảy ra khi xuất kết quả!");
      }
    );
  }

  // TODO: Bổ sung logic xác định và hiển thị danh sách file cũ được gợi ý.
  ViewReferenceFileSuggestions() {
    this.IsNewFileInvalid = !this.NewFileToUpload || this.NewFileToUpload.length === 0;
    this.IsCarModelInvalid = !this.CompareModelFilter || Number(this.CompareModelFilter) <= 0;

    if (this.IsNewFileInvalid) {
      this.NotificationService.warn('Vui lòng chọn File mới trước!');
      return;
    }

    if (this.IsCarModelInvalid) {
      this.NotificationService.warn('Vui lòng chọn Car Model trước!');
      return;
    }

    const newFile = this.NewFileToUpload[0];
    this.BOMCuttingListConvertFileService.IsShowLoading = true;
    this.NotificationService.warn('Đang tạo danh sách gợi ý file cũ...');

    this.BOMCuttingListConvertFileService.GetReferenceFileSuggestionsAsync(
      newFile,
      Number(this.CompareModelFilter)
    ).subscribe(
      (response: any) => {
        this.BOMCuttingListConvertFileService.IsShowLoading = false;
        const suggestionResult: BOMCuttingListConvertFileSuggestionResult = response?.BaseModel;

        if (!response || response.StatusCode !== 200 || !suggestionResult) {
          this.NotificationService.warn(response?.Message || 'Không thể tạo danh sách gợi ý file cũ.');
          return;
        }

        const dialogConfig = new MatDialogConfig();
        dialogConfig.disableClose = true;
        dialogConfig.width = '850px';
        dialogConfig.maxWidth = '95vw';
        dialogConfig.data = suggestionResult;

        const dialogRef = this.Dialog.open(BOMCuttingListConvertSuggestionModalComponent, dialogConfig);
        dialogRef.afterClosed().subscribe((selectedSuggestion: any) => {
          if (!selectedSuggestion || !selectedSuggestion.L1ID) {
            return;
          }

          this.CompareL1Filter = selectedSuggestion.L1ID;
          this.IsCompareL1Invalid = false;
          this.OnCompareModelChange(selectedSuggestion.L1ID);

          const suggestedReferenceFile = (this.ReferenceFileSystemList || []).find(file =>
            file
            && Number(file.BOMCuttingListConvertCarModelID) === Number(this.CompareModelFilter)
            && Number(file.BOMCuttingListConvertL1ID) === Number(selectedSuggestion.L1ID)
          );
          if (suggestedReferenceFile) {
            this.SelectedReferenceFile = suggestedReferenceFile;
            this.SelectedReferenceFileID = suggestedReferenceFile.ID;
            this.ReferenceFileToUpload = null;
          }

          this.NotificationService.success(`Đã chọn mã L1 ${selectedSuggestion.L1Code}.`);
        });
      },
      (error: any) => {
        this.BOMCuttingListConvertFileService.IsShowLoading = false;
        console.error('Lỗi khi lấy gợi ý file cũ:', error);
        this.NotificationService.warn('Không thể tạo danh sách gợi ý file cũ.');
      }
    );
  }

  OpenAlternativeSolutionModal(solutionRow: any): void {
    if (!solutionRow || !solutionRow.HasAlternativeSolutions || !Array.isArray(solutionRow.Candidates)) {
      return;
    }

    const dialogConfig = new MatDialogConfig();
    dialogConfig.disableClose = true;
    dialogConfig.width = '1200px';
    dialogConfig.maxWidth = '98vw';
    dialogConfig.data = {
      Candidates: solutionRow.Candidates,
      SelectedCandidateKey: solutionRow.SelectedCandidateKey,
      GroupLabel: solutionRow.LeadNo || solutionRow['1st_Step'] || ''
    };

    const dialogRef = this.Dialog.open(BOMCuttingListConvertAlternativeSolutionModalComponent, dialogConfig);
    dialogRef.afterClosed().subscribe((selectedCandidate: any) => {
      if (selectedCandidate) {
        this.ApplyAlternativeSolution(solutionRow, selectedCandidate);
      }
    });
  }

  /**
   * Thay thế cả nhóm dòng của phương án và cập nhật cờ xuất file theo ứng viên mới.
   */
  private ApplyAlternativeSolution(solutionRow: any, selectedCandidate: any): void {
    const solutionStartIndex = this.SolutionData.indexOf(solutionRow);
    if (solutionStartIndex < 0) {
      return;
    }

    const oldSolutionRows = this.GetSolutionGroupRows(solutionStartIndex);
    const oldCuttingIds = oldSolutionRows
      .map(row => this.GetCuttingRowId(row))
      .filter((id): id is number => id !== null);
    const selectedCandidateRows = Array.isArray(selectedCandidate.Rows)
      ? selectedCandidate.Rows
      : [];

    if (selectedCandidateRows.length === 0) {
      return;
    }

    const replacementRows = selectedCandidateRows.map((row: any, rowIndex: number) => {
      const formattedRow = this.FormatCuttingRow({ ...row });
      const oldRow = oldSolutionRows[rowIndex];

      return {
        ...formattedRow,
        DisplayNo: rowIndex === 0 ? solutionRow.DisplayNo : '',
        IsOriginalError: oldRow ? oldRow.IsOriginalError : solutionRow.IsOriginalError,
        IsGroupHeader: rowIndex === 0 && selectedCandidate.CandidateType === 'Bundle',
        CandidateCount: rowIndex === 0 ? solutionRow.CandidateCount : undefined,
        HasAlternativeSolutions: rowIndex === 0 ? solutionRow.HasAlternativeSolutions : false,
        Candidates: rowIndex === 0 ? solutionRow.Candidates : undefined,
        SelectedCandidateKey: rowIndex === 0 ? selectedCandidate.CandidateKey : undefined
      };
    });

    this.SolutionData.splice(solutionStartIndex, oldSolutionRows.length, ...replacementRows);
    this.SolutionDataSource.data = this.SolutionData;

    const newCuttingIds = (selectedCandidate.CuttingIds || selectedCandidateRows)
      .map((rowOrId: any) => typeof rowOrId === 'object'
        ? this.GetCuttingRowId(rowOrId)
        : this.GetNumericId(rowOrId))
      .filter((id: number | null): id is number => id !== null);

    this.UpdateResultSolutionFlags(oldCuttingIds, newCuttingIds, selectedCandidateRows);
    this.MultipleCandidatesCount = this.SolutionData.filter(row =>
      row && (row.HasAlternativeSolutions === true || Number(row.CandidateCount) > 1)
    ).length;
  }

  /** Lấy nhóm bundle hiện tại, bắt đầu từ header và kết thúc trước header kế tiếp. */
  private GetSolutionGroupRows(solutionStartIndex: number): any[] {
    const solutionRows: any[] = [];
    const firstRow = this.SolutionData[solutionStartIndex];
    const isBundle = firstRow && firstRow.IsGroupHeader === true;

    for (let index = solutionStartIndex; index < this.SolutionData.length; index++) {
      const currentRow = this.SolutionData[index];
      if (index > solutionStartIndex && (currentRow.IsGroupHeader === true || !isBundle)) {
        break;
      }
      solutionRows.push(currentRow);
    }

    return solutionRows;
  }

  /** Bổ sung các dây mới để bảng kết quả hiển thị giống những dòng Excel sẽ nối thêm. */
  private AppendNewSolutionRowsToResultData(solutionRows: any[]): void {
    const existingRows = new Set(
      this.ResultData
        .map(row => this.GetCuttingRowId(row))
        .filter((id): id is number => id !== null)
    );
    const newRows: any[] = [];

    (solutionRows || []).forEach((solutionRow: any) => {
      if (!solutionRow || solutionRow.IsNewSolution !== true) {
        return;
      }

      const isGroupHeader = solutionRow.IsGroupHeader === true;
      const rowId = this.GetCuttingRowId(solutionRow);
      if (!isGroupHeader && rowId !== null) {
        return;
      }

      const resultRow = this.FormatCuttingRow({ ...solutionRow });
      resultRow.IsSolution = true;
      resultRow['IsSolution'] = true;
      resultRow.L1_NewFile = 1;
      if (this.ResultNewFilePartNo) {
        resultRow[this.ResultNewFilePartNo] = 1;
      }

      if (rowId !== null) {
        if (existingRows.has(rowId)) {
          return;
        }
        existingRows.add(rowId);
      }
      newRows.push(resultRow);
    });

    this.ResultData = [...this.ResultData, ...newRows];
  }

  /** Đồng bộ cờ solution và cờ L1 của các dòng Data Source để ExportResult đọc đúng ID. */
  private UpdateResultSolutionFlags(
    oldCuttingIds: number[],
    newCuttingIds: number[],
    selectedCandidateRows: any[]
  ): void {
    const oldIdSet = new Set(oldCuttingIds);
    const newIdSet = new Set(newCuttingIds);
    const existingResultIds = new Set(
      this.ResultData
        .map(resultRow => this.GetCuttingRowId(resultRow))
        .filter((id): id is number => id !== null)
    );
    // Ứng viên thay thế có thể chưa thuộc L1 tham khảo nên chưa có trong ResultData ban đầu.
    selectedCandidateRows.forEach((candidateRow: any) => {
      const candidateId = this.GetCuttingRowId(candidateRow);
      if (candidateId === null || existingResultIds.has(candidateId)) {
        return;
      }

      this.ResultData.push({
        ...this.FormatCuttingRow({ ...candidateRow }),
        IsSolution: true,
        L1_NewFile: 1,
        ...(this.ResultNewFilePartNo ? { [this.ResultNewFilePartNo]: 1 } : {})
      });
      existingResultIds.add(candidateId);
    });

    this.ResultData.forEach((resultRow: any) => {
      const resultRowId = this.GetCuttingRowId(resultRow);
      if (resultRowId === null) {
        return;
      }

      if (oldIdSet.has(resultRowId)) {
        resultRow.IsSolution = false;
        resultRow['IsSolution'] = false;
        resultRow.L1_NewFile = 0;
        if (this.ResultNewFilePartNo) {
          resultRow[this.ResultNewFilePartNo] = 0;
        }
      }

      if (newIdSet.has(resultRowId)) {
        resultRow.IsSolution = true;
        resultRow['IsSolution'] = true;
        resultRow.L1_NewFile = 1;
        if (this.ResultNewFilePartNo) {
          resultRow[this.ResultNewFilePartNo] = 1;
        }
      }
    });

    this.ResultDataSource.data = [...this.ResultData];
  }

  private GetCuttingRowId(row: any): number | null {
    if (!row) {
      return null;
    }

    return this.GetNumericId(row.ID ?? row.Id ?? row.id);
  }

  private GetNumericId(value: any): number | null {
    const numericId = Number(value);
    return Number.isFinite(numericId) && numericId > 0 ? numericId : null;
  }

  private OpenMultipleSolutionWarningDialog(): MatDialogRef<any> | null {
    if (!this.multipleSolutionWarningTemplate) {
      return null;
    }

    return this.Dialog.open(this.multipleSolutionWarningTemplate, {
      width: '380px',
      maxWidth: '90vw',
      panelClass: 'cuttingListConvert-confirm-dialog-pane'
    });
  }

  CompareConvert() {
    this.IsCarModelInvalid = !this.CompareModelFilter || Number(this.CompareModelFilter) <= 0;
    this.IsCompareL1Invalid = !this.CompareL1Filter || Number(this.CompareL1Filter) <= 0;
    this.IsNewFileInvalid = !this.NewFileToUpload || this.NewFileToUpload.length === 0;
    this.IsReferenceFileInvalid = (!this.ReferenceFileToUpload || this.ReferenceFileToUpload.length === 0)
      && !this.SelectedReferenceFileID;

    if (this.IsCarModelInvalid) {
      this.NotificationService.warn("Vui lòng chọn Car Model!");
      return;
    }
    if (this.IsCompareL1Invalid) {
      this.NotificationService.warn("Vui lòng chọn Mã L1!");
      return;
    }
    this.IsCompareSuffixInvalid = this.SelectedCompareSuffix === null
      || (this.SelectedCompareSuffix !== this.CUSTOM_COMPARE_SUFFIX_OPTION
        && !this.CompareSuffixList.some(option => option.ID === Number(this.SelectedCompareSuffix)))
      || (this.SelectedCompareSuffix === this.CUSTOM_COMPARE_SUFFIX_OPTION
        && (!this.CustomCompareSuffix?.Project.trim() || !this.CustomCompareSuffix?.Item.trim() || !this.CustomCompareSuffix?.Suffix.trim()));
    if (this.IsLoadingCompareSuffix || this.CompareSuffixError || this.IsCompareSuffixInvalid) {
      return;
    }
    if (this.IsNewFileInvalid) {
      this.NotificationService.warn("Vui lòng chọn File mới!");
      return;
    }
    if (this.IsReferenceFileInvalid) {
      this.NotificationService.warn("Vui lòng tải lên hoặc chọn File cũ tham khảo trên hệ thống!");
      return;
    }

    this.NotificationService.warn("Đang kiểm tra và so sánh 2 file Excel...");

    // Reset data trước khi nhận kết quả
    this.NewFileHeaders = [];
    this.ReferenceFileHeaders = [];
    this.NewFileData = [];
    this.ReferenceFileData = [];
    this.IsCompareLoaded = false;
    this.SelectedRowNew = null;
    this.SelectedRowRef = null;
    this.SelectedRowNewError = null;
    this.SelectedRowSolution = null;
    this.SelectedRowResult = null;

    const newFile = this.NewFileToUpload[0];
    const referenceFile = this.ReferenceFileToUpload && this.ReferenceFileToUpload.length > 0
      ? this.ReferenceFileToUpload[0]
      : null;
    const selectedReferenceFile = this.SelectedReferenceFile;
    const requestedSuffixKey = this.GetCompareSuffixSelectionKey();
    const requestedSuffixDataSourceID = this.SelectedCompareSuffix === this.CUSTOM_COMPARE_SUFFIX_OPTION
      ? null
      : Number(this.SelectedCompareSuffix);
    const requestedCustomSuffix = this.SelectedCompareSuffix === this.CUSTOM_COMPARE_SUFFIX_OPTION && this.CustomCompareSuffix
      ? { ...this.CustomCompareSuffix }
      : null;

    // Gọi API Backend thực hiện validate 68 cột chuẩn, so sánh 2 chiều và bóc tách dữ liệu theo CarModelID + L1ID
    this.BOMCuttingListConvertFileService.IsShowLoading = true;
    this.BOMCuttingListConvertFileService.CompareExcelFilesAsync(
      newFile,
      referenceFile,
      this.CompareModelFilter,
      this.CompareL1Filter,
      this.SelectedReferenceFileID,
      requestedSuffixDataSourceID,
      requestedCustomSuffix
    ).subscribe(
      (response: any) => {
        this.BOMCuttingListConvertFileService.IsShowLoading = false;
        this.ngZone.run(() => {
          if (!response || response.StatusCode !== 200 || !response.BaseModel) {
            const errorMsg = response?.Message || "Có lỗi xảy ra khi so sánh file trên hệ thống!";
            this.NotificationService.warn(errorMsg);
            this.changeDetectorRef.detectChanges();
            return;
          }

          const compareResult = response.BaseModel;

          this.NewFileName = compareResult.NewFileName || newFile.name;
          this.ReferenceFileName = compareResult.ReferenceFileName || referenceFile?.name || selectedReferenceFile?.Name || '';
          this.NewFileData = compareResult.NewFileData || [];
          this.ReferenceFileData = compareResult.ReferenceFileData || [];

          // Khởi tạo cột hiển thị cố định: 16 cột cho so sánh, 10 cột cho bảng lỗi, 13 cột cho phương án xử lý
          this.NewFileDisplayedColumns = [...this.COMPARE_DISPLAY_COLUMNS];
          this.ReferenceFileDisplayedColumns = [...this.COMPARE_DISPLAY_COLUMNS];
          this.NewFileErrorDisplayedColumns = [...this.ERROR_DISPLAY_COLUMNS];
          this.SolutionDisplayedColumns = [...this.SOLUTION_DISPLAY_COLUMNS];

          // Gán DataSource cho bảng Material Table
          this.NewFileDataSource = new MatTableDataSource(this.NewFileData);
          this.ReferenceFileDataSource = new MatTableDataSource(this.ReferenceFileData);

          // Bảng dây cần xử lý của File Mới (gồm các dòng lỗi và các dòng cùng bộ SP/ST)
          // Nhận trực tiếp danh sách đã được Backend mở rộng trọn bộ SP/ST kèm dòng header trống và cờ IsOriginalError
          const rawErrorRows: any[] = compareResult.NewFileErrorRows || [];
          let errorDisplayIndex = 1;
          this.NewFileErrorData = rawErrorRows.map((item: any) => {
            const isGroupHeader = item.IsGroupHeader === true;
            const isOriginalError = !isGroupHeader && item.IsOriginalError !== false;
            return {
              ...item,
              IsGroupHeader: isGroupHeader,
              IsOriginalError: isOriginalError,
              DisplayNo: isOriginalError ? errorDisplayIndex++ : ''
            };
          });
          this.NewFileErrorDataSource = new MatTableDataSource(this.NewFileErrorData);

          // Bảng Phương án xử lý: Nhận kết quả map 5 tiêu chí từ Backend (số dòng luôn tương ứng 1-1 với bảng lỗi bên trái)
          this.SolutionData = (compareResult.SolutionData || []).map((row, index) => {
            const formatted = this.FormatCuttingRow(row);
            // Gán số thứ tự No và các cờ đồng bộ với dòng tương ứng bên bảng lỗi
            const correspondingErrorRow = this.NewFileErrorData[index];
            formatted.DisplayNo = correspondingErrorRow ? correspondingErrorRow.DisplayNo : '';
            formatted.IsOriginalError = correspondingErrorRow ? correspondingErrorRow.IsOriginalError : true;
            formatted.IsGroupHeader = correspondingErrorRow ? correspondingErrorRow.IsGroupHeader : false;
            return formatted;
          });
          this.SolutionDataSource = new MatTableDataSource(this.SolutionData);
          this.MultipleCandidatesCount = this.SolutionData.filter(row =>
            row && (row.HasAlternativeSolutions === true || Number(row.CandidateCount) > 1)
          ).length;

          if (this.MultipleCandidatesCount > 0) {
            this.OpenMultipleSolutionWarningDialog();
          }

          // Cập nhật cấu hình bộ lọc kết hợp từ khoá và trạng thái CHECK
          this.SetupCompareFilterPredicates();
          this.FilterCompare();

          // Cập nhật số lượng thống kê từ Backend cho cả 2 bảng
          this.CompareCountTrue = compareResult.CountTrue ?? 0;
          this.CompareCountFalse = compareResult.CountFalse ?? 0;
          this.CompareCountNA = compareResult.CountNA ?? 0;

          this.RefCountTrue = compareResult.RefCountTrue ?? 0;
          this.RefCountFalse = compareResult.RefCountFalse ?? 0;
          this.RefCountNA = compareResult.RefCountNA ?? 0;

          // Xử lý Bảng Kết Quả (ResultData: 43 cột Data Source + 2 cột L1 động)
          this.ResultData = (compareResult.ResultData || []).map(row => this.FormatCuttingRow(row));
          this.ResultSelectedL1Code = compareResult.SelectedL1Code || '';
          this.ResultNewFilePartNo = compareResult.NewFilePartNo || '';
          this.AppendNewSolutionRowsToResultData(compareResult.SolutionData || []);

          // Xây dựng danh sách cột hiển thị cho Bảng Kết Quả
          const baseCols = [
            'No',
            'Project', 'Item', 'Group', '1st_Step', '2nd_Step', '3rd_Step', '4th_Step',
            'Quantity', 'BundleSize', 'LeadNo', 'CombinationLeadNo',
            'T1Dir', 'T1No', 'T1Auto', 'T2Dir', 'T2No', 'T2Auto',
            'WLink', 'Term1', 'REF1', 'CCH1', 'CCW1', 'ICH1', 'ICW1',
            'SS1', 'Tube1', 'Strip1', 'WPartNo', 'WRNo', 'Wire', 'Diameter',
            'Color', 'Length', 'Term2', 'REF2', 'CCH2', 'CCW2', 'ICH2', 'ICW2',
            'SS2', 'Tube2', 'Tape', 'Strip2'
          ];
          // Dùng 2 key định danh kỹ thuật duy nhất để tránh lỗi Duplicate column definition khi mã Part No trùng nhau
           this.ResultDisplayedColumns = this.GetOrderedResultColumns(new Set(this.RESULT_DEFAULT_COLUMNS));

          this.ResultDataSource = new MatTableDataSource(this.ResultData);
          this.SetupResultFilterPredicate();

           this.LastSuccessfulCompareSuffixKey = requestedSuffixKey;
           this.IsCompareSuffixResultStale = this.GetCompareSuffixSelectionKey() !== requestedSuffixKey;
           this.IsCompareLoaded = true;
           setTimeout(() => {
             this.InitializeScrollSyncListeners();
             this.InitializeProcessingScrollSyncListeners();
           }, 0);
           this.NotificationService.success("So sánh dữ liệu thành công!");

          // Lưu 2 file lên Backend (gắn Type CCL_CUSTOMER, carModelID, kiểm tra trùng lặp theo MD5 Hash)
          // Lưu ý: File mới chưa gắn L1 nên truyền null; File cũ tham khảo gắn đúng L1ID và L1Code
          this.BOMCuttingListConvertFileService.UploadCompareFileAsync(newFile, 'CCL_CUSTOMER', this.CompareModelFilter, null, null).subscribe(
            (resNew: any) => {
              if (resNew && resNew.Message) {
                console.log("Upload New File:", resNew.Message);
              }
              if (referenceFile) {
                this.BOMCuttingListConvertFileService.UploadCompareFileAsync(referenceFile, 'CCL_CUSTOMER', this.CompareModelFilter, this.CompareL1Filter, this.ResultSelectedL1Code).subscribe(
                  (resRef: any) => {
                    if (resRef && resRef.Message) {
                      console.log("Upload Ref File:", resRef.Message);
                    }
                    // Sau khi lưu xong cả 2 file: chỉ làm mới Tab File, không ảnh hưởng Tab Convert
                    this.ReloadFileListOnly();
                  },
                  errRef => {
                    console.error("Lỗi khi lưu file tham khảo:", errRef);
                  }
                );
              } else {
                this.ReloadFileListOnly();
              }
            },
            errNew => {
              console.error("Lỗi khi lưu file mới:", errNew);
            }
          );

          this.changeDetectorRef.detectChanges();
        });

        setTimeout(() => {
           // Bảng Kết Quả giữ nguyên thứ tự chuẩn từ Data Source, không gán sort
          if (this.ResultPaginator) this.ResultDataSource.paginator = this.ResultPaginator;
        }, 100);
      },
      (error: any) => {
        this.BOMCuttingListConvertFileService.IsShowLoading = false;
        console.error("Lỗi khi so sánh file:", error);
        const errorMsg = error?.error?.Message || error?.message || "Có lỗi xảy ra khi gửi file lên server.";
        this.NotificationService.warn(errorMsg);
      }
    );
  }

  OnSelectRowNew(row: any) {
    this.SelectedRowNew = this.SelectedRowNew === row ? null : row;
  }

  OnSelectRowRef(row: any) {
    this.SelectedRowRef = this.SelectedRowRef === row ? null : row;
  }

  OnSelectRowNewError(row: any) {
    this.SelectedRowNewError = this.SelectedRowNewError === row ? null : row;
  }

  OnSelectRowSolution(row: any) {
    this.SelectedRowSolution = this.SelectedRowSolution === row ? null : row;
  }

  OnSelectRowResult(row: any) {
    this.SelectedRowResult = this.SelectedRowResult === row ? null : row;
  }

  /**
   * Trả về CSS class tương ứng cho từng dòng (Row) của Bảng Kết Quả:
   * - Nếu là dòng giải pháp được xử lý thay thế thành công (IsSolution = true): tô màu xanh (RowCheckTrue)
   * - Nếu cột L1 Mới bị xoá số 1 (null, undefined hoặc rỗng) do dính False/NA từ File Cũ -> tô màu hồng nhạt (RowResultExcluded)
   */
  GetResultRowClass(row: any, isSelected: boolean): string {
    if (!row) return '';
    if (isSelected) return 'RowActive';
    if (row.IsSolution === true || row['IsSolution'] === true) {
      return 'RowCheckTrue';
    }
    const val = row['L1_NewFile'] !== undefined ? row['L1_NewFile'] : (this.ResultNewFilePartNo ? row[this.ResultNewFilePartNo] : null);
    if (val === null || val === undefined || String(val).trim() === '') {
      return 'RowResultExcluded';
    }
    return '';
  }

  /**
   * Trả về CSS class tương ứng cho từng dòng (Row) dựa trên trạng thái CHECK và trạng thái chọn
   */
  GetRowClass(row: any, isSelected: boolean): string {
    if (isSelected) {
      return 'RowActive';
    }
    if (row) {
      if (row.IsNewSolution === true || row['IsNewSolution'] === true) {
        return 'RowNewCreated';
      }

      // Dòng header trống của bộ SP/ST hoặc dòng đi kèm không bị lỗi -> không tô màu nền
      if (row.IsGroupHeader === true || row.IsOriginalError === false) {
        return '';
      }

      const check = String(row['CHECK'] || '').trim().toUpperCase();
      if (check === 'FALSE') return 'RowCheckFalse';
      if (check === 'NA') return 'RowCheckNA';
      if (check === 'TRUE') return 'RowCheckTrue';
    }
    return '';
  }

  // Hàm SyncScroll giữ lại để tương thích nếu cần gọi
  SyncScroll(source: 'new' | 'ref') {
    // Đã được xử lý native qua addEventListener trong InitializeScrollSyncListeners để đạt hiệu năng 60fps
  }

  // Bật/tắt lọc theo trạng thái CHECK (T / F / NA), click lại chính nó thì huỷ lọc
  ToggleStatusFilter(status: 'true' | 'false' | 'na') {
    if (this.CompareStatusFilter === status) {
      this.CompareStatusFilter = 'all';
    } else {
      this.CompareStatusFilter = status;
    }
    this.FilterCompare();
  }

  // Cấu hình filterPredicate kết hợp từ khoá tìm kiếm và nút trạng thái CHECK
  private SetupCompareFilterPredicates() {
    const filterFn = (data: any, filter: string) => {
      // 1. Kiểm tra trạng thái CHECK
      if (this.CompareStatusFilter !== 'all') {
        const rowCheck = String(data?.CHECK || '').trim().toLowerCase();
        if (rowCheck !== this.CompareStatusFilter) {
          return false;
        }
      }

      // 2. Kiểm tra từ khoá tìm kiếm
      const keyword = (this.CompareSearchString || '').trim().toLowerCase();
      if (!keyword) {
        return true;
      }

      // Tìm kiếm trong toàn bộ các cột của dòng
      return Object.values(data).some(val =>
        String(val ?? '').toLowerCase().includes(keyword)
      );
    };

    if (this.NewFileDataSource) {
      this.NewFileDataSource.filterPredicate = filterFn;
    }
    if (this.ReferenceFileDataSource) {
      this.ReferenceFileDataSource.filterPredicate = filterFn;
    }
  }

  FilterCompare() {
    const combinedFilterKey = `${this.CompareSearchString || ''}_${this.CompareStatusFilter}_${Date.now()}`;
    if (this.NewFileDataSource) {
      if (!this.NewFileDataSource.filterPredicate) {
        this.SetupCompareFilterPredicates();
      }
      this.NewFileDataSource.filter = combinedFilterKey;
    }
    if (this.ReferenceFileDataSource) {
      if (!this.ReferenceFileDataSource.filterPredicate) {
        this.SetupCompareFilterPredicates();
      }
      this.ReferenceFileDataSource.filter = combinedFilterKey;
    }
  }

  /**
   * Thiết lập filterPredicate cho Bảng Kết Quả
   */
  SetupResultFilterPredicate() {
    if (!this.ResultDataSource) {
      return;
    }
    this.ResultDataSource.filterPredicate = (data: any, filter: string) => {
      if (!filter) {
        return true;
      }
      const searchTerms = filter.toLowerCase().split(' ').filter(term => term.length > 0);
      const dataStr = Object.values(data).map(val => String(val || '')).join(' ').toLowerCase();
      return searchTerms.every(term => dataStr.includes(term));
    };
  }

  /**
   * Thực hiện tìm kiếm trên Bảng Kết Quả
   */
  FilterResult() {
    if (this.ResultDataSource) {
      this.ResultDataSource.filter = (this.ResultSearchString || '').trim();
    }
  }

  /**
   * Chuẩn hóa định dạng số cho từng dòng dữ liệu Cutting (dùng chung cho cả Data Source và Bảng Kết Quả)
   * - 2 chữ số thập phân: CCH1, CCW1, ICH1, ICW1, Diameter, CCH2, CCW2, ICH2, ICW2 (chuẩn '0.00')
   * - 1 chữ số thập phân: Strip1, Strip2 (chuẩn '0.0')
   * - Số nguyên: Quantity, BundleSize, Length
   * - Nếu null, undefined, rỗng hoặc = 0 thì trả về rỗng để ô sạch sẽ
   */
  FormatCuttingRow(row: any): any {
    return FormatCuttingRowUsingHelper(row);
  }

}
