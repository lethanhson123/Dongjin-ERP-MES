import { Component, OnInit, Inject, ElementRef, ViewChild, Renderer2 } from '@angular/core';
import { Router, NavigationEnd, ActivatedRoute } from '@angular/router';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { Application } from 'src/app/shared/ERP/Application.model';
import { ApplicationService } from 'src/app/shared/ERP/Application.service';

import { Membership } from 'src/app/shared/ERP/Membership.model';
import { MembershipService } from 'src/app/shared/ERP/Membership.service';

import { BOM } from 'src/app/shared/ERP/BOM.model';
import { BOMService } from 'src/app/shared/ERP/BOM.service';

@Component({
  selector: 'app-overview',
  templateUrl: './overview.component.html',
  styleUrls: ['./overview.component.css'],
})
export class OverviewComponent implements OnInit {
  MatKhauIsActive: boolean = true;

  TraceabilityURL: string = environment.TraceabilityURL;
  RADURL: string = "http://192.168.103.221:83/";
  IsTickerDragging = false;
  IsTickerHovered = false;
  IsTickerPanelHidden = false;
  private tickerDragStartY = 0;
  private tickerBaseTime = 0;
  private tickerAnimation: Animation | null = null;
  private tickerTravelDistance = 1;

  constructor(
    public ActiveRouter: ActivatedRoute,
    public Router: Router,
    private Renderer: Renderer2,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public MembershipService: MembershipService,
    public ApplicationService: ApplicationService,
    public BOMService: BOMService,
  ) {
    this.MembershipSearch();
    this.MembershipApplicationSearch();
    this.BOMSearch();
  }

  ngOnInit(): void {}

  StartTickerDrag(event: MouseEvent) {
    if ((event.target as HTMLElement).closest('a')) return;
    this.IsTickerDragging = true;
    this.tickerDragStartY = event.clientY;
    this.PauseTickerAnimation();
    event.preventDefault();
  }

  MoveTickerDrag(event: MouseEvent) {
    if (!this.IsTickerDragging) return;
    this.DragTickerBy(event.clientY - this.tickerDragStartY);
    this.tickerDragStartY = event.clientY;
  }

  StartTickerTouch(event: TouchEvent) {
    if (event.touches.length !== 1) return;
    this.IsTickerDragging = true;
    this.tickerDragStartY = event.touches[0].clientY;
    this.PauseTickerAnimation();
  }

  MoveTickerTouch(event: TouchEvent) {
    if (!this.IsTickerDragging || event.touches.length !== 1) return;
    const currentY = event.touches[0].clientY;
    this.DragTickerBy(currentY - this.tickerDragStartY);
    this.tickerDragStartY = currentY;
    event.preventDefault();
  }

  EndTickerDrag() {
    if (!this.IsTickerDragging) return;
    this.IsTickerDragging = false;
    this.ResumeTickerAnimation();
  }

  OnTickerMouseEnter() {
    this.IsTickerHovered = true;
    if (!this.IsTickerDragging) this.PauseTickerAnimation();
  }

  OnTickerMouseLeave() {
    this.IsTickerHovered = false;
    this.EndTickerDrag();
    if (!this.IsTickerDragging) this.ResumeTickerAnimation();
  }

  EndTickerDragOnWindow() {
    this.EndTickerDrag();
  }

  private PauseTickerAnimation() {
    const content = document.querySelector('.marquee-content') as HTMLElement | null;
    if (!content) return;
    const animation = content.getAnimations()[0];
    if (!animation) return;
    this.tickerAnimation = animation;
    this.tickerTravelDistance = content.parentElement?.clientHeight + content.scrollHeight || 1;
    this.tickerBaseTime = Number(animation.currentTime) || 0;
    animation.pause();
  }

  private DragTickerBy(deltaY: number) {
    if (!this.tickerAnimation || this.tickerTravelDistance <= 0) return;
    const duration = Number(this.tickerAnimation.effect?.getComputedTiming().duration) || 50000;
    const timeDelta = (deltaY / this.tickerTravelDistance) * duration;
    const nextTime = (this.tickerBaseTime - timeDelta + duration) % duration;
    this.tickerBaseTime = nextTime;
    this.tickerAnimation.currentTime = nextTime;
  }

  private ResumeTickerAnimation() {
    if (!this.tickerAnimation) return;
    this.tickerAnimation.play();
    this.tickerAnimation = null;
  }

  StartTimer() {
    setInterval(() => {
      if (this.ApplicationService.List.length <= 2) {
        let DateTime01 = new Date(localStorage.getItem(environment.DateTime));
        let DateTime02 = new Date();
        let diffMs = Math.abs(DateTime02.getTime() - DateTime01.getTime());
        let diffHours = diffMs / (1000 * 60 * 60);
        if (diffHours >= 1) {
          localStorage.setItem(environment.UserID, '0');
          localStorage.setItem(environment.MembershipID, '0');
          let url = window.location.origin + '/#/' + environment.Homepage;
          window.location.href = url;
        }
      }
      this.BOMSearch();
    }, 600000);
  } 
  MembershipSearch() {
    this.MembershipService.BaseParameter.UserName = localStorage.getItem(environment.UserName);
    this.MembershipService.BaseParameter.Name = localStorage.getItem(environment.FullName);
  }
  Membership() {
    let url = window.location.origin + '/#/Membership';
    window.location.href = url;
  }
  Logout() {
    localStorage.setItem(environment.Token, environment.InitializationString);
    localStorage.setItem(environment.UserID, environment.InitializationString);
    localStorage.setItem(environment.MembershipID, environment.InitializationString);
    localStorage.setItem(environment.UserName, environment.InitializationString);
    localStorage.setItem(environment.FullName, environment.InitializationString);
    localStorage.setItem(environment.FileName, environment.InitializationString);
    this.BOMService.List = [];
    this.ApplicationService.List = [];
    let url = window.location.origin + '/#/Homepage';
    window.location.href = url;
  }
  MembershipApplicationSearch() {
    this.ApplicationService.IsShowLoading = false;
    this.ApplicationService.BaseParameter.Code = localStorage.getItem(environment.UserName);
    this.ApplicationService.BaseParameter.Active = true;
    this.ApplicationService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.MembershipID));
    if (this.ApplicationService.BaseParameter.MembershipID) {
      this.ApplicationService.GetByMembershipID_ActiveToListAsync().subscribe(
        (res) => {
          this.ApplicationService.List = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
          let url = window.location.origin;
          for (let i = 0; i < this.ApplicationService.List.length; i++) {
            this.ApplicationService.List[i].Code =
              (environment.UseNoteForLink ? this.ApplicationService.List[i].Note : this.ApplicationService.List[i].Code) + '?Token=' + localStorage.getItem(environment.Token);

            //this.ApplicationService.List[i].FileName = 'https://api.dongjin-global.com/Upload/Application/mes-djm_20260713151125.jpg';
          }
          this.StartTimer();
        },
        (err) => {},
        () => {
          this.ApplicationService.IsShowLoading = false;
        },
      );
    } else {
      let url = window.location.origin + '/#/' + environment.Homepage;
      window.location.href = url;
    }
  }
  BOMSearch() {
    // Do not leave the previous account's ticker entries visible while fetching.
    this.BOMService.List = [];
    this.BOMService.GetByApprovalPartNoL1ToListAsync().subscribe(
      (res) => {
        this.BOMService.List = (res as BaseResult).List;
        this.BOMService.List = this.BOMService.List.sort((a: any, b: any) => {
          const timeA = a?.UpdateDate ? new Date(a.UpdateDate).getTime() : 0;
          const timeB = b?.UpdateDate ? new Date(b.UpdateDate).getTime() : 0;
          return timeB - timeA;
        });
      },
      (err) => {},
      () => {
        this.ApplicationService.IsShowLoading = false;
      },
    );
  }
}
