import { Component, ElementRef, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { HRMSoDoToChuc } from 'src/app/shared/ERP/HRMSoDoToChuc.model';
import { HRMSoDoToChucService } from 'src/app/shared/ERP/HRMSoDoToChuc.service';

import { Company } from 'src/app/shared/ERP/Company.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { HRMSoDoToChucModalComponent } from '../hrmso-do-to-chuc-modal/hrmso-do-to-chuc-modal.component';

@Component({
  selector: 'app-hrmso-do-to-chuc001',
  templateUrl: './hrmso-do-to-chuc001.component.html',
  styleUrls: ['./hrmso-do-to-chuc001.component.css']
})
export class HRMSoDoToChuc001Component implements OnInit, OnDestroy {

  @ViewChild('HRMSoDoToChucSort') HRMSoDoToChucSort: MatSort;
  @ViewChild('HRMSoDoToChucPaginator') HRMSoDoToChucPaginator: MatPaginator;
  @ViewChild('KhungOverflowParent') KhungOverflowParentRef: ElementRef;
  @ViewChild('KhungOverflowChild') KhungOverflowChildRef: ElementRef;
  @ViewChild('KhungOverflow1') KhungOverflow1Ref: ElementRef;
  @ViewChild('ChartContent') ChartContentRef: ElementRef;

  isSpaceDown = false;
  isPanning = false;
  private isFirstFit = true;
  private panStartX = 0;
  private panStartY = 0;
  private panStartScrollLeft = 0;
  private panStartScrollTop = 0;
  private boundKeyDown = (e: KeyboardEvent) => this.onKeyDown(e);
  private boundKeyUp = (e: KeyboardEvent) => this.onKeyUp(e);
  private boundMouseMove = (e: MouseEvent) => this.onPanMove(e);
  private boundMouseUp = () => this.onPanEnd();

  constructor(
    public Dialog: MatDialog,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public HRMSoDoToChucService: HRMSoDoToChucService,
    public CompanyService: CompanyService,
  ) {
    this.HRMSoDoToChucService.BaseParameter.Count = 1000;
    this.CompanySearch();
  }

  ngOnInit(): void {
    window.addEventListener('keydown', this.boundKeyDown);
    window.addEventListener('keyup', this.boundKeyUp);
  }

  ngOnDestroy(): void {
    window.removeEventListener('keydown', this.boundKeyDown);
    window.removeEventListener('keyup', this.boundKeyUp);
    window.removeEventListener('mousemove', this.boundMouseMove);
    window.removeEventListener('mouseup', this.boundMouseUp);
  }

  ngAfterViewInit(): void {}

  onKeyDown(e: KeyboardEvent): void {
    const target = e.target as HTMLElement;
    if (target && (target.tagName === 'INPUT' || target.tagName === 'SELECT' || target.tagName === 'TEXTAREA' || target.isContentEditable)) return;
    if (e.code === 'Space') {
      this.isSpaceDown = true;
      e.preventDefault();
    }
  }

  onKeyUp(e: KeyboardEvent): void {
    if (e.code === 'Space') {
      this.isSpaceDown = false;
      if (this.isPanning) this.onPanEnd();
    }
  }

  onPanStart(e: MouseEvent): void {
    if (!this.isSpaceDown || e.button !== 0) return;
    const parent = this.KhungOverflowParentRef.nativeElement as HTMLElement;
    this.isPanning = true;
    this.panStartX = e.clientX;
    this.panStartY = e.clientY;
    this.panStartScrollLeft = parent.scrollLeft;
    this.panStartScrollTop = parent.scrollTop;
    e.preventDefault();
    window.addEventListener('mousemove', this.boundMouseMove);
    window.addEventListener('mouseup', this.boundMouseUp);
  }

  onPanMove(e: MouseEvent): void {
    if (!this.isPanning) return;
    const parent = this.KhungOverflowParentRef.nativeElement as HTMLElement;
    parent.scrollLeft = this.panStartScrollLeft - (e.clientX - this.panStartX);
    parent.scrollTop = this.panStartScrollTop - (e.clientY - this.panStartY);
    e.preventDefault();
  }

  onPanEnd(): void {
    this.isPanning = false;
    window.removeEventListener('mousemove', this.boundMouseMove);
    window.removeEventListener('mouseup', this.boundMouseUp);
  }

  onWheel(e: WheelEvent): void {
    if (!this.isSpaceDown) return;
    e.preventDefault();
    const parent = this.KhungOverflowParentRef.nativeElement as HTMLElement;
    const content = this.KhungOverflow1Ref.nativeElement as HTMLElement;
    const oldZoom = this.zoomLevel;
    const newZoom = Math.max(0.1, Math.min(oldZoom + (e.deltaY < 0 ? 0.1 : -0.1), 2));
    if (newZoom === oldZoom) return;

    const rect = parent.getBoundingClientRect();
    const pointerX = e.clientX - rect.left + parent.scrollLeft;
    const pointerY = e.clientY - rect.top + parent.scrollTop;
    const marginLeft = parseFloat(content.style.marginLeft) || 0;
    const marginTop = parseFloat(content.style.marginTop) || 0;
    const contentX = (pointerX - marginLeft * oldZoom) / oldZoom;
    const contentY = (pointerY - marginTop * oldZoom) / oldZoom;
    this.zoomLevel = newZoom;
    setTimeout(() => {
      parent.scrollLeft = contentX * newZoom + marginLeft * newZoom - (e.clientX - rect.left);
      parent.scrollTop = contentY * newZoom + marginTop * newZoom - (e.clientY - rect.top);
    });
  }

  zoomLevel: number = 1;
  zoomIn() {
    this.zoomLevel = Math.min(this.zoomLevel + 0.1, 2);
  }

  zoomOut() {
    this.zoomLevel = Math.max(this.zoomLevel - 0.1, 0.1);
  }

  resetZoom() {
    this.zoomLevel = 1; // Trở về mặc định 100%
  }
  CompanySearch() {
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      (res) => {
        this.CompanyService.ListFilter = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
        if (this.CompanyService.ListFilter && this.CompanyService.ListFilter.length > 0) {
          this.HRMSoDoToChucService.BaseParameter.CompanyID = this.CompanyService.ListFilter[0].ID;
          this.HRMSoDoToChucSearch();
        }
      },
      (err) => {},
      () => {},
    );
  }

  buildTree(list: any[], parentId: any = 0, visited: Set<any> = new Set()): any[] {
    return list
      .filter((item) => item.ParentID == parentId)
      .map((item) => {
        if (visited.has(item.ID)) {
          console.warn(`Phát hiện vòng lặp vô hạn ở ID: ${item.ID}`);
          return null;
        }
        visited.add(item.ID);

        const children = this.buildTree(list, item.ID, visited);

        return {
          ...item,
          children: children.filter((c) => c !== null),
        };
      })
      .filter((item) => item !== null);
  }
  HRMSoDoToChucSearch() {
    this.HRMSoDoToChucService.IsShowLoading = true;
    this.HRMSoDoToChucService.BaseParameter.Active = true;
    this.HRMSoDoToChucService.GetByCompanyIDAndActiveToListAsync().subscribe(
      (res) => {
        this.HRMSoDoToChucService.BaseResult = res as BaseResult;
        this.HRMSoDoToChucService.List = this.HRMSoDoToChucService.BaseResult.List;
        this.HRMSoDoToChucService.BaseParameter.LanguageID = Number(localStorage.getItem(environment.LanguageID));
        for (let i = 0; i < this.HRMSoDoToChucService.List.length; i++) {
          switch (this.HRMSoDoToChucService.BaseParameter.LanguageID) {
            case 1:
              this.HRMSoDoToChucService.List[i].CategoryHRMPhongBanName = this.HRMSoDoToChucService.List[i].CategoryHRMPhongBanName01;
              this.HRMSoDoToChucService.List[i].CategoryPositionName = this.HRMSoDoToChucService.List[i].CategoryPositionName01;
              this.HRMSoDoToChucService.List[i].Mission = this.HRMSoDoToChucService.List[i].Mission01;
              break;
            case 2:
              this.HRMSoDoToChucService.List[i].CategoryHRMPhongBanName = this.HRMSoDoToChucService.List[i].CategoryHRMPhongBanName03;
              this.HRMSoDoToChucService.List[i].CategoryPositionName = this.HRMSoDoToChucService.List[i].CategoryPositionName02;
              this.HRMSoDoToChucService.List[i].Mission = this.HRMSoDoToChucService.List[i].Mission02;
              break;
            case 3:
              this.HRMSoDoToChucService.List[i].CategoryHRMPhongBanName = this.HRMSoDoToChucService.List[i].CategoryHRMPhongBanName02;
              this.HRMSoDoToChucService.List[i].CategoryPositionName = this.HRMSoDoToChucService.List[i].CategoryPositionName03;
              this.HRMSoDoToChucService.List[i].Mission = this.HRMSoDoToChucService.List[i].Mission03;
              break;
          }
        }
      },
      (err) => {},
      () => {
        this.HRMSoDoToChucService.IsShowLoading = false;
        if (this.isFirstFit) {
          this.isFirstFit = false;
          setTimeout(() => this.autoFit());
        }
      },
    );
  }

  autoFit(): void {
    if (!this.KhungOverflowParentRef || !this.KhungOverflowChildRef || !this.KhungOverflow1Ref) return;
    const parent = this.KhungOverflowParentRef.nativeElement as HTMLElement;
    const child = this.KhungOverflowChildRef.nativeElement as HTMLElement;
    const content = this.KhungOverflow1Ref.nativeElement as HTMLElement;

    const parentWidth = parent.clientWidth;
    const parentHeight = parent.clientHeight;

    // Đo kích thước thật của nội dung (bỏ scale tạm thời)
    const prevTransform = child.style.transform;
    child.style.transform = 'none';
    const contentNode = this.ChartContentRef?.nativeElement as HTMLElement;
    const contentWidth = Math.max(child.scrollWidth, contentNode?.scrollWidth || 0);
    const contentHeight = Math.max(child.scrollHeight, contentNode?.scrollHeight || 0);
    child.style.transform = prevTransform;

    if (!contentWidth || !contentHeight || !parentWidth || !parentHeight) return;

    // Fit cả ngang lẫn dọc, chừa 4% lề
    const scaleX = parentWidth / contentWidth;
    const scaleY = parentHeight / contentHeight;
    const newZoom = Math.max(0.1, Math.min(Math.min(scaleX, scaleY) * 0.96, 2));
    this.zoomLevel = newZoom;

    // Canh giữa nội dung (margin tính theo px gốc rồi bù scale)
    const scaledWidth = contentWidth * newZoom;
    const scaledHeight = contentHeight * newZoom;
    content.style.marginLeft = scaledWidth < parentWidth ? (parentWidth - scaledWidth) / 2 / newZoom + 'px' : '0px';
    content.style.marginRight = content.style.marginLeft;
    content.style.marginTop = scaledHeight < parentHeight ? (parentHeight - scaledHeight) / 2 / newZoom + 'px' : '0px';
    content.style.marginBottom = '0px';

    setTimeout(() => {
      parent.scrollLeft = 0;
      parent.scrollTop = 0;
    });
  }
  HRMSoDoToChucSearch001(ID: number) {
    let List = this.HRMSoDoToChucService.List.filter((o) => o.ParentID == ID).sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));    
    if (List.length > 1) {
      this.HRMSoDoToChucService.BaseParameter.Sum = this.HRMSoDoToChucService.BaseParameter.Sum - this.HRMSoDoToChucService.BaseParameter.Count / 2;
    }
    return List;
  }
  HRMSoDoToChucAdd(ID: number) {
    this.HRMSoDoToChucService.IsShowLoading = true;
    this.HRMSoDoToChucService.BaseParameter.ID = ID;
    this.HRMSoDoToChucService.GetByIDAsync().subscribe(
      (res) => {
        this.HRMSoDoToChucService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
        this.HRMSoDoToChucService.BaseParameter.BaseModel.CompanyID = this.HRMSoDoToChucService.BaseParameter.CompanyID;
        const dialogConfig = new MatDialogConfig();
        dialogConfig.disableClose = true;
        dialogConfig.autoFocus = true;
        dialogConfig.width = environment.DialogConfigWidth;
        const dialog = this.Dialog.open(HRMSoDoToChucModalComponent, dialogConfig);
        dialog.afterClosed().subscribe(() => {
          this.HRMSoDoToChucSearch();
        });
      },
      (err) => {},
      () => {
        this.HRMSoDoToChucService.IsShowLoading = false;
      },
    );
  }  
}