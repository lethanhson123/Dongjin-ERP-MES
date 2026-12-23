import { Component, OnInit } from '@angular/core';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { HRMNhaAnThucDonService } from 'src/app/shared/ERP/HRMNhaAnThucDon.service';

@Component({
  selector: 'app-hrm-chon-mon-an-page',
  templateUrl: './hrm-chon-mon-an-page.component.html',
  styleUrls: ['./hrm-chon-mon-an-page.component.css'],
})
export class HrmChonMonAnPageComponent implements OnInit {
  constructor(public HRMNhaAnThucDonService: HRMNhaAnThucDonService) {}

  ngOnInit(): void {
    this.LoadMenu();
  }

  LoadMenu(): void {
    this.HRMNhaAnThucDonService.GetSortOrderAsync().subscribe(
      (res) => {
        this.HRMNhaAnThucDonService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
      },
      () => {},
    );
  }
}
