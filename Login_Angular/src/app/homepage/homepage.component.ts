import { Component, OnInit, Inject, ElementRef, ViewChild, Renderer2, AfterViewInit, HostListener } from '@angular/core';
import { Router, NavigationEnd, ActivatedRoute } from '@angular/router';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { Membership } from 'src/app/shared/ERP/Membership.model';
import { MembershipService } from 'src/app/shared/ERP/Membership.service';

@Component({
  selector: 'app-homepage',
  templateUrl: './homepage.component.html',
  styleUrls: ['./homepage.component.css'],
})
export class HomepageComponent implements OnInit {
  private bodyClickListener?: () => void;
  MatKhauIsActive: boolean = true;
  ErrorMessage: string = '';

  private deferredPrompt: any;

  constructor(
    public ActiveRouter: ActivatedRoute,
    public Router: Router,
    private Renderer: Renderer2,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public MembershipService: MembershipService,
  ) {}

  ngOnInit(): void {
    this.BodyListener();
  }
  ngAfterViewInit() {
    if ('serviceWorker' in navigator) {
      navigator.serviceWorker
        .register('service-worker.js')
        .then((reg) => console.log('Service Worker registered!', reg))
        .catch((err) => console.log('Service Worker registration failed:', err));
    }

    const mobileInstall = document.getElementById('MobileInstall');
    if (mobileInstall) {
      mobileInstall.style.display = 'none';
    }
  }
  @HostListener('window:beforeinstallprompt', ['$event'])
  onBeforeInstallPrompt(e: Event) {    
    e.preventDefault();    
    this.deferredPrompt = e;

    const mobileInstall = document.getElementById('MobileInstall');
    if (mobileInstall) {
      mobileInstall.style.display = 'inline';
    }
  }
  installPWA() {
    const mobileInstall = document.getElementById('MobileInstall');
    if (mobileInstall) {
      mobileInstall.style.display = 'none';
    }

    if (this.deferredPrompt) {
      this.deferredPrompt.prompt();
      this.deferredPrompt.userChoice.then((choiceResult: { outcome: string }) => {
        if (choiceResult.outcome === 'accepted') {
          console.log('User accepted the install prompt');
        } else {
          console.log('User dismissed the install prompt');
        }
        this.deferredPrompt = null;
      });
    }
  }

  ngOnDestroy(): void {}
  MatKhauChangeType() {
    this.MatKhauIsActive = !this.MatKhauIsActive;
  }
  BodyListener() {
    this.bodyClickListener = this.Renderer.listen(document.body, 'keyup', (event) => {
      if (event) {
        if (event['keyCode'] == 13) {
          this.Login();
        }
      }
    });
  }

  Login() {
    this.ErrorMessage = '';
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.AuthenticationAsync().subscribe(
      (res) => {
        const result = res as BaseResult;
        this.MembershipService.BaseParameter.BaseModel = result.BaseModel;
        if (result.BaseModel && result.BaseModel.ID > 0 && result.BaseModel.Active == true) {
            localStorage.setItem(environment.Token, this.MembershipService.BaseParameter.BaseModel.Code);
            localStorage.setItem(environment.UserName, this.MembershipService.BaseParameter.BaseModel.UserName);
            localStorage.setItem(environment.FullName, this.MembershipService.BaseParameter.BaseModel.Name);
            localStorage.setItem(environment.FileName, this.MembershipService.BaseParameter.BaseModel.FileName);
            let DateTime = new Date();
            localStorage.setItem(environment.DateTime, DateTime.toString());

            try {
              localStorage.setItem(environment.UserID, this.MembershipService.BaseParameter.BaseModel.ID.toString());
              localStorage.setItem(environment.MembershipID, this.MembershipService.BaseParameter.BaseModel.ID.toString());
            } catch (error) {}
            try {
              localStorage.setItem(environment.CompanyID, this.MembershipService.BaseParameter.BaseModel.CompanyID.toString());
            } catch (error) {}
            try {
              localStorage.setItem(environment.CategoryDepartmentID, this.MembershipService.BaseParameter.BaseModel.CategoryDepartmentID.toString());
            } catch (error) {}

            let url = window.location.origin + '/#/Overview';
            window.location.href = url;

            // let url = environment.HRMURL + "#/Homepage/" + this.MembershipService.BaseParameter.BaseModel.Code;
            // window.location.href = url;
          } else {
            this.ErrorMessage = 'Mã nhân viên hoặc mật khẩu không chính xác.\n직원 코드 또는 비밀번호가 올바르지 않습니다.';
          }
      },
      (err) => {
        // this.NotificationService.warn(environment.LoginNotSuccess);
        this.ErrorMessage = 'Không thể kết nối hệ thống. Vui lòng thử lại.\n시스템에 연결할 수 없습니다. 다시 시도해 주세요.';
        this.MembershipService.IsShowLoading = false;
      },
      () => {
        this.MembershipService.IsShowLoading = false;
      },
    );
  }
  
}
