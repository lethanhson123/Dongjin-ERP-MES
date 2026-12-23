import { AfterViewInit, Component, EventEmitter, Output, ViewChild } from '@angular/core';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';

import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { BOMCuttingListConvertCarModelService } from 'src/app/shared/ERP/BOMCuttingListConvertCarModel.service';
import { BOMCuttingListConvertFileService } from 'src/app/shared/ERP/BOMCuttingListConvertFile.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Component({
  selector: 'app-bom-cutting-list-convert-file',
  templateUrl: './bom-cutting-list-convert-file.component.html'
})
export class BOMCuttingListConvertFileComponent implements AfterViewInit {
  @ViewChild('FileSort') FileSort: MatSort;
  @ViewChild('FilePaginator') FilePaginator: MatPaginator;

  @Output() fileListChanged = new EventEmitter<any[]>();

  FileSearchString: string = '';
  FileTypeFilter: string = 'all';
  FileCarModelFilter: number | null = null;
  FileActiveOnly: boolean = true;
  TypeList: string[] = [];
  FileDataSource: MatTableDataSource<any> = new MatTableDataSource();
  FileDisplayedColumns: string[] = ['ID', 'Name', 'FileName', 'FileSize', 'Description', 'CarModel', 'L1Code', 'CreateDate', 'CreateUserName'
    // , 'Action'
  ];

  constructor(
    public NotificationService: NotificationService,
    public BOMCuttingListConvertFileService: BOMCuttingListConvertFileService,
    public BOMCuttingListConvertCarModelService: BOMCuttingListConvertCarModelService
  ) {}

  get CarModelList(): any[] {
    if (this.BOMCuttingListConvertCarModelService.ListFilter) {
      return this.BOMCuttingListConvertCarModelService.ListFilter.filter((item: any) => item && item.ID > 0);
    }
    return [];
  }

  ngAfterViewInit(): void {
    this.LoadFileList();
  }

  LoadFileList(): void {
    this.SetFileActiveFilterParameter();
    this.BOMCuttingListConvertFileService.IsShowLoading = true;
    this.BOMCuttingListConvertFileService.GetAllWithConvertedToListAsync().subscribe(
      response => {
        const result = response as BaseResult;
        const originalFiles = result.List ? result.List : [];
        const convertedFiles = result.ListChild ? result.ListChild : [];

        originalFiles.forEach((originalFile: any) => {
          originalFile.ListChild = convertedFiles.filter((convertedFile: any) =>
            convertedFile.ParentID == originalFile.ID
          );
        });

        this.FileDataSource = new MatTableDataSource(originalFiles);
        this.FilterFile();
        this.ApplyFileTableViewChild();
        this.GetDistinctTypes();
        this.fileListChanged.emit(originalFiles);
      },
      error => {
        this.BOMCuttingListConvertFileService.IsShowLoading = false;
        console.log(error);
      },
      () => {
        this.BOMCuttingListConvertFileService.IsShowLoading = false;
      }
    );
  }

  private SetFileActiveFilterParameter(): void {
    this.BOMCuttingListConvertFileService.BaseParameter.Active = this.FileActiveOnly
      ? true
      : undefined;
  }

  OnFileActiveFilterChange(): void {
    this.LoadFileList();
  }

  GetDistinctTypes(): void {
    this.BOMCuttingListConvertFileService.GetDistinctDescriptionToListAsync().subscribe(
      response => {
        const result = response as any;
        if (result && result.Data) {
          this.TypeList = result.Data;
        }
      },
      error => {
        this.TypeList = [];
      }
    );
  }

  FilterFile(): void {
    if (!this.FileDataSource) {
      return;
    }

    const keyword = (this.FileSearchString || '').trim().toLowerCase();
    const typeFilter = this.FileTypeFilter;
    const carModelFilter = this.FileCarModelFilter;

    this.FileDataSource.filterPredicate = (data: any, filter: string) => {
      const matchesType = !typeFilter || typeFilter === 'all' || (data.Description && data.Description === typeFilter);
      if (!matchesType) {
        return false;
      }

      const matchesCarModel = !carModelFilter || data.BOMCuttingListConvertCarModelID === carModelFilter;
      if (!matchesCarModel) {
        return false;
      }

      if (!keyword) {
        return true;
      }

      const carModelName = (data.CarModelName || '').toLowerCase();
      const l1Code = (data.L1Code || '').toLowerCase();
      const displayedUserName = data.UpdateUserName ?? data.CreateUserName ?? '';

      return (data.Name && data.Name.toLowerCase().includes(keyword))
        || (data.FileName && data.FileName.toLowerCase().includes(keyword))
        || (data.Description && data.Description.toLowerCase().includes(keyword))
        || (carModelName && carModelName.includes(keyword))
        || (l1Code && l1Code.includes(keyword))
        || displayedUserName.toLowerCase().includes(keyword);
    };

    this.FileDataSource.filter = keyword + '|' + typeFilter + '|' + (carModelFilter || '');
  }

  private ApplyFileTableViewChild(): void {
    if (!this.FileDataSource) {
      return;
    }

    this.FileDataSource.sortingDataAccessor = (item: any, property: string) => {
      if (property === 'CreateDate') {
        const dateValue = item.UpdateDate || item.CreateDate;
        if (!dateValue) {
          return 0;
        }

        const timestamp = new Date(dateValue).getTime();
        return Number.isNaN(timestamp) ? 0 : timestamp;
      }

      return item[property];
    };

    if (this.FileSort) {
      if (!this.FileSort.active) {
        this.FileSort.active = 'CreateDate';
        this.FileSort.direction = 'desc';
      }
      this.FileDataSource.sort = this.FileSort;
    }

    if (this.FilePaginator) {
      this.FileDataSource.paginator = this.FilePaginator;
    }
  }

  Remove(element: any): void {
    this.BOMCuttingListConvertFileService.BaseParameter.ID = element.ID;
    if (!confirm(environment.DeleteConfirm)) {
      return;
    }

    this.BOMCuttingListConvertFileService.IsShowLoading = true;
    this.BOMCuttingListConvertFileService.RemoveAsync().subscribe(
      response => {
        this.LoadFileList();
        this.NotificationService.warn(environment.DeleteSuccess);
      },
      error => {
        this.BOMCuttingListConvertFileService.IsShowLoading = false;
        this.NotificationService.warn(environment.DeleteNotSuccess);
      }
    );
  }

  DownloadFile(fileUrl: string): void {
    if (fileUrl) {
      window.open(fileUrl, '_blank');
    }
  }
}
