import { AfterViewInit, Component, ViewChild } from '@angular/core';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';

import { NotificationService } from 'src/app/shared/Notification.service';
import { BOMCuttingListConvertCarModel } from 'src/app/shared/ERP/BOMCuttingListConvertCarModel.model';
import { BOMCuttingListConvertCarModelService } from 'src/app/shared/ERP/BOMCuttingListConvertCarModel.service';

@Component({
  selector: 'app-bom-cutting-list-convert-car-model',
  templateUrl: './bom-cutting-list-convert-car-model.component.html'
})
export class BOMCuttingListConvertCarModelComponent implements AfterViewInit {
  @ViewChild('CarModelSort') CarModelSort: MatSort;
  @ViewChild('CarModelPaginator') CarModelPaginator: MatPaginator;

  constructor(
    public NotificationService: NotificationService,
    public BOMCuttingListConvertCarModelService: BOMCuttingListConvertCarModelService
  ) {}

  ngAfterViewInit(): void {
    this.CarModelSearch();
  }

  CarModelSearch(): void {
    this.BOMCuttingListConvertCarModelService.SearchAll(this.CarModelSort, this.CarModelPaginator);
  }

  CarModelSave(element: BOMCuttingListConvertCarModel): void {
    this.BOMCuttingListConvertCarModelService.BaseParameter.BaseModel = element;
    this.NotificationService.warn(
      this.BOMCuttingListConvertCarModelService.ComponentSaveAll(this.CarModelSort, this.CarModelPaginator)
    );

    setTimeout(() => {
      this.BOMCuttingListConvertCarModelService.ComponentGetByActiveToListAsync(
        this.BOMCuttingListConvertCarModelService
      );
    }, 500);
  }
}
