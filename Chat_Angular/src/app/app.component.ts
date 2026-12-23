import { Component } from '@angular/core';
import { HttpClient, HttpParams, HttpHeaders } from '@angular/common/http';
import { DomSanitizer } from '@angular/platform-browser';
import { environment } from 'src/environments/environment';
import { Router, NavigationEnd, ActivatedRoute } from '@angular/router';
import { Title } from '@angular/platform-browser';
import { filter, map } from 'rxjs/operators';

import { NotificationService } from 'src/app/shared/Notification.service';
import { BaseResult } from './shared/ERP/BaseResult.model';

import { MembershipToken } from 'src/app/shared/ERP/MembershipToken.model';
import { MembershipTokenService } from 'src/app/shared/ERP/MembershipToken.service';

import { Membership } from 'src/app/shared/ERP/Membership.model';
import { MembershipService } from 'src/app/shared/ERP/Membership.service';

import { MembershipHistoryURL } from 'src/app/shared/ERP/MembershipHistoryURL.model';
import { MembershipHistoryURLService } from 'src/app/shared/ERP/MembershipHistoryURL.service';

import { CategoryMenu } from 'src/app/shared/ERP/CategoryMenu.model';
import { CategoryMenuService } from 'src/app/shared/ERP/CategoryMenu.service';

import { ChatHistory } from 'src/app/shared/ERP/ChatHistory.model';
import { ChatHistoryService } from 'src/app/shared/ERP/ChatHistory.service';

import { Chat } from 'src/app/shared/ERP/Chat.model';
import { ChatService } from 'src/app/shared/ERP/Chat.service';

import { DownloadService } from 'src/app/shared/Download.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css'],
})
export class AppComponent {
  PageTitle = environment.PageTitle;
  PageDescription = environment.PageDescription;
  PageTitleShort = environment.PageTitleShort;
  queryString: string = environment.InitializationString;
  queryStringSub: string = environment.InitializationString;
  Token: string = environment.InitializationString;
  IsAuthentication: boolean = false;
  MenuWidth: number = 130;
  MenuCSS: any;
  LanguageFlag: string = 'en.png';
  LanguageID: number = 1;
  constructor(
    public ActiveRouter: ActivatedRoute,
    public Router: Router,
    public Sanitizer: DomSanitizer,
    public TitleService: Title,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public MembershipTokenService: MembershipTokenService,
    public MembershipHistoryURLService: MembershipHistoryURLService,
    public MembershipService: MembershipService,
    public CategoryMenuService: CategoryMenuService,
    public ChatHistoryService: ChatHistoryService,
    public ChatService: ChatService,
  ) {
    this.GetByQueryString();
    this.CategoryMenuService.BaseParameter.LanguageID = 1;
    let LanguageID = localStorage.getItem(environment.LanguageID);
    if (LanguageID == null) {
      localStorage.setItem(environment.LanguageID, this.CategoryMenuService.BaseParameter.LanguageID.toString());
    } else {
      this.CategoryMenuService.BaseParameter.LanguageID = Number(localStorage.getItem(environment.LanguageID));
    }

    this.Router.events
      .pipe(
        filter((event) => event instanceof NavigationEnd),
        map(() => {
          let child = this.ActiveRouter.firstChild;
          while (child) {
            if (child.firstChild) {
              child = child.firstChild;
            } else if (child.snapshot.data && child.snapshot.data['title']) {
              return child.snapshot.data['title'];
            } else {
              return null;
            }
          }
          return null;
        }),
      )
      .subscribe((data: any) => {
        if (data) {
          this.TitleService.setTitle(data + ' - DONGJIN GLOBAL');
        }
      });

    this.MenuCSS = 'width: ' + this.MenuWidth + 'px;';
    this.MenuCSS = this.Sanitizer.bypassSecurityTrustStyle(this.MenuCSS);
  }
  ngOnInit(): void {}
  ngAfterViewInit() {
    //this.StartTimer();
  }
  ChangeLanguage(ID: number, Action: number) {
    this.CategoryMenuService.BaseParameter.LanguageID = ID;
    localStorage.setItem(environment.LanguageID, this.CategoryMenuService.BaseParameter.LanguageID.toString());
    switch (this.CategoryMenuService.BaseParameter.LanguageID) {
      case 1:
        this.LanguageFlag = 'en.png';
        break;
      case 2:
        this.LanguageFlag = 'vi.png';
        break;
      case 3:
        this.LanguageFlag = 'kr.png';
        break;
    }
    for (var i = 0; i < this.CategoryMenuService.ListChild.length; i++) {
      switch (this.CategoryMenuService.BaseParameter.LanguageID) {
        case 1:
          this.CategoryMenuService.ListChild[i].Name = this.CategoryMenuService.ListChild[i].NameEnglish;
          break;
        case 2:
          this.CategoryMenuService.ListChild[i].Name = this.CategoryMenuService.ListChild[i].NameVietNam;
          break;
        case 3:
          this.CategoryMenuService.ListChild[i].Name = this.CategoryMenuService.ListChild[i].NameKorea;
          break;
      }
    }
    if (Action == 0) {
      window.location.reload();
    }
  }
  ChatHistorySearch() {
    if (this.MembershipService.BaseParameter.BaseModel.ID > 0) {
      this.ChatHistoryService.BaseParameter.ID = this.MembershipService.BaseParameter.BaseModel.ID;
      this.ChatHistoryService.GetByMembershipIDToListAsync().subscribe(
        (res) => {
          this.ChatHistoryService.List01 = (res as BaseResult).List.sort((a, b) => (a.SortOrder > b.SortOrder ? 1 : -1));
          this.ChatHistoryService.List = [];
          this.ChatHistoryService.BaseParameter.BaseModel = this.ChatHistoryService.List01.find((o) => o.SortOrder == 0);
          this.ChatHistoryService.BaseParameter.BaseModel.Active = true;
          this.ChatHistoryService.List.push(this.ChatHistoryService.BaseParameter.BaseModel);
          this.ChatHistoryService.List02 = this.ChatHistoryService.List01.filter((o) => o.SortOrder > 0);
          this.ChatHistoryService.List02 = this.ChatHistoryService.List02.sort((a, b) => (a.UpdateDate < b.UpdateDate ? 1 : -1));
          for (let i = 0; i < this.ChatHistoryService.List02.length; i++) {
            this.ChatHistoryService.List02[i].Active = false;
            if (this.ChatHistoryService.List02[i].ListChatMembership && this.ChatHistoryService.List02[i].ListChatMembership.length) {
              this.ChatHistoryService.List02[i].ListChatMembershipFilter = this.ChatHistoryService.List02[i].ListChatMembership.sort((a, b) => (a.UserName > b.UserName ? 1 : -1));
            }
            this.ChatHistoryService.List.push(this.ChatHistoryService.List02[i]);
          }
          this.ChatSearch();
        },
        (err) => {},
        () => {},
      );
    }
  }
  ChatSearch() {
    this.ChatService.BaseParameter.Code = this.ChatHistoryService.BaseParameter.BaseModel.Code;
    this.ChatService.BaseParameter.ID = this.MembershipService.BaseParameter.BaseModel.ID;
    this.ChatService.GetByCodeToListAsync().subscribe(
      (res) => {
        this.ChatService.List = (res as BaseResult).List.sort((a, b) => (a.UpdateDate > b.UpdateDate ? 1 : -1));
        for (let i = 0; i < this.ChatService.List.length; i++) {
          if (this.ChatService.List[i].ParentID == this.ChatService.BaseParameter.ID) {
            this.ChatService.List[i].Active = true;
          } else {
            this.ChatService.List[i].Active = false;
          }
        }
      },
      (err) => {},
      () => {},
    );
  }
  GetByQueryString() {
    this.Router.events.forEach((event) => {
      if (event instanceof NavigationEnd) {
        this.queryString = event.url;
        const queryIndex = this.queryString.indexOf('?');
        const query = queryIndex >= 0 ? this.queryString.substring(queryIndex + 1) : '';
        const token = new URLSearchParams(query).get(environment.Token);
        if (token) {
          localStorage.setItem(environment.Token, token);
          const cleanUrl = this.Router.url.split('?')[0];
          this.Router.navigateByUrl(cleanUrl, { replaceUrl: true });
          return;
        }
        this.AuthenticationByTokenAsync();
      }
    });
  }
  AuthenticationByTokenAsync() {
    this.MembershipTokenService.BaseParameter.Token = localStorage.getItem(environment.Token);
    let IsAuthentication = true;
    if (this.MembershipTokenService.BaseParameter.Token == null) {
      IsAuthentication = false;
    } else {
      this.MembershipTokenService.AuthenticationByTokenAsync().subscribe(
        (res) => {
          this.MembershipTokenService.BaseParameter.BaseModel = (res as BaseResult).BaseModel;
          if (this.MembershipTokenService.BaseParameter.BaseModel != null) {
            if (this.MembershipTokenService.BaseParameter.BaseModel.ParentID > 0) {
              this.MembershipService.BaseParameter.ID = this.MembershipTokenService.BaseParameter.BaseModel.ParentID;
              let Bearer = this.MembershipService.Headers.getAll('Authorization')[0];
              Bearer = Bearer.trim();
              if (Bearer == environment.Bearer || Bearer == 'Bearer') {
                this.MembershipService.Headers = new HttpHeaders();
                this.MembershipService.Headers = this.MembershipService.Headers.append('Authorization', 'Bearer ' + this.MembershipTokenService.BaseParameter.Token);
              }
              this.MembershipService.GetByIDAsync().subscribe(
                (res) => {
                  this.MembershipService.FormData = (res as BaseResult).BaseModel;
                  this.MembershipService.BaseParameter.BaseModel = this.MembershipService.FormData;
                  localStorage.setItem(environment.Token, this.MembershipTokenService.BaseParameter.Token);
                  localStorage.setItem(environment.UserID, this.MembershipService.FormData.ID.toString());
                  localStorage.setItem(environment.UserName, this.MembershipService.FormData.UserName);
                  localStorage.setItem(environment.FullName, this.MembershipService.FormData.Name);
                  localStorage.setItem(environment.FileName, this.MembershipService.FormData.FileName);
                  if (this.MembershipService.FormData.CompanyID == null) {
                    this.MembershipService.FormData.CompanyID = 0;
                  }
                  if (this.MembershipService.FormData.CategoryDepartmentID == null) {
                    this.MembershipService.FormData.CategoryDepartmentID = 0;
                  }
                  localStorage.setItem(environment.CompanyID, this.MembershipService.FormData.CompanyID.toString());
                  localStorage.setItem(environment.CategoryDepartmentID, this.MembershipService.FormData.CategoryDepartmentID.toString());
                  this.Token = this.MembershipTokenService.BaseParameter.Token;
                  this.MembershipHistoryURLSave();
                  this.CategoryMenuGetToListAsync();
                  this.ChatHistorySearch();
                },
                (err) => {
                  IsAuthentication = false;
                  this.RouterNavigate(IsAuthentication, 1);
                },
                () => {},
              );
            } else {
              IsAuthentication = false;
              this.RouterNavigate(IsAuthentication, 2);
            }
          } else {
            IsAuthentication = false;
            this.RouterNavigate(IsAuthentication, 3);
          }
        },
        (err) => {
          IsAuthentication = false;
          this.RouterNavigate(IsAuthentication, 4);
        },
      );
    }
    this.RouterNavigate(IsAuthentication, 0);
  }
  RouterNavigate(IsAuthentication: boolean, Action: number) {
    if (IsAuthentication == false) {
      let url = window.location.origin + '/#/' + environment.Login;
      window.location.href = environment.LoginURL;
    }
  }
  CategoryMenuGetToListAsync() {
    localStorage.setItem(environment.Token, this.MembershipTokenService.BaseParameter.Token);
    if (this.queryString) {
      if (this.queryString.length > 0) {
        this.queryStringSub = this.queryString.substring(1, this.queryString.length);
      }
    }
    let Bearer = this.CategoryMenuService.Headers.getAll('Authorization')[0];
    Bearer = Bearer.trim();
    if (Bearer == environment.Bearer || Bearer == 'Bearer') {
      this.CategoryMenuService.Headers = new HttpHeaders();
      this.CategoryMenuService.Headers = this.CategoryMenuService.Headers.append('Authorization', 'Bearer ' + this.Token);
    }
    this.CategoryMenuService.BaseParameter.MembershipID = this.MembershipService.FormData.ID;
    this.CategoryMenuService.BaseParameter.ApplicationID = 28;
    this.CategoryMenuService.BaseParameter.Active = true;
    this.CategoryMenuService.GetByMembershipID_ApplicationID_ActiveToListAsync().subscribe(
      (res) => {
        this.CategoryMenuService.ListChild = (res as BaseResult).List.sort((a, b) => (a.SortOrder < b.SortOrder ? 1 : -1));
        this.CategoryMenuService.ListParent = [];
        let IsAuthentication = false;
        for (var i = 0; i < this.CategoryMenuService.ListChild.length; i++) {
          if (this.queryStringSub == this.CategoryMenuService.ListChild[i].Code) {
            this.CategoryMenuService.ListChild[i].Active = true;
          } else {
            this.CategoryMenuService.ListChild[i].Active = false;
          }
          if (this.queryStringSub.indexOf(this.CategoryMenuService.ListChild[i].Code) > -1) {
            IsAuthentication = true;
          }
          this.CategoryMenuService.ListChild[i].Code = this.CategoryMenuService.ListChild[i].Code;

          if (this.CategoryMenuService.ListChild[i].IsBlank == true) {
            this.CategoryMenuService.ListChild[i].Code = this.CategoryMenuService.ListChild[i].Code + '?Token=' + this.MembershipTokenService.BaseParameter.Token;
            if (this.CategoryMenuService.ListChild[i].Code.includes('Membership')) {
              this.CategoryMenuService.ListChild[i].Code = '#/' + this.CategoryMenuService.ListChild[i].Code + '?Token=' + this.MembershipTokenService.BaseParameter.Token;
            }
          }
        }
        for (var i = 0; i < this.CategoryMenuService.ListChild.length; i++) {
          if (this.CategoryMenuService.ListChild[i].ParentID == 0) {
            let IsParentActive = this.CategoryMenuService.ListChild[i].Active == true;
            this.CategoryMenuService.ListChild[i].Active = IsParentActive;
            this.CategoryMenuService.ListChild[i].ListChild = [];
            for (var j = 0; j < this.CategoryMenuService.ListChild.length; j++) {
              if (this.CategoryMenuService.ListChild[i].ID == this.CategoryMenuService.ListChild[j].ParentID) {
                this.CategoryMenuService.ListChild[i].ListChild.push(this.CategoryMenuService.ListChild[j]);
                if (this.CategoryMenuService.ListChild[j].Active == true) {
                  this.CategoryMenuService.ListChild[i].Active = true;
                  console.log('this.CategoryMenuService.ListChild[i]', this.CategoryMenuService.ListChild[i]);
                }
              }
            }
            this.CategoryMenuService.ListParent.push(this.CategoryMenuService.ListChild[i]);
          }
        }

        if (this.queryStringSub.includes(environment.Homepage)) {
          IsAuthentication = true;
        }
        if (this.queryStringSub.includes('Info')) {
          IsAuthentication = true;
        }
        if (this.queryStringSub.includes('Find')) {
          IsAuthentication = true;
        }
        if (this.queryStringSub.includes('Mobile')) {
          IsAuthentication = true;
        }
        this.RouterNavigate(IsAuthentication, 6);

        this.CategoryMenuService.BaseParameter.LanguageID = Number(localStorage.getItem(environment.LanguageID));
        this.ChangeLanguage(this.CategoryMenuService.BaseParameter.LanguageID, 1);
      },
      (err) => {},
    );
  }
  MenuClick(itemParent: CategoryMenu) {
    for (var i = 0; i < this.CategoryMenuService.ListParent.length; i++) {
      this.CategoryMenuService.ListParent[i].CSS = 'display: none;';
      this.CategoryMenuService.ListParent[i].CSS = this.Sanitizer.bypassSecurityTrustStyle(this.CategoryMenuService.ListParent[i].CSS);

      let left = this.MenuWidth * i;
      let height = itemParent.ListChild.length * 44;
      if (itemParent.ID == this.CategoryMenuService.ListParent[i].ID) {
        itemParent.Active = !itemParent.Active;
        if (itemParent.Active == true) {
          itemParent.CSS = 'transform-origin: 100% 0px; opacity: 1; transform: scaleX(1) scaleY(1); display: block; width: 300px; height: ' + height + 'px; top: 64px; left: ' + left + 'px;';
          itemParent.CSS = this.Sanitizer.bypassSecurityTrustStyle(itemParent.CSS);
        }
      }
    }
  }
  Logout() {
    localStorage.setItem(environment.Token, environment.InitializationString);
    localStorage.setItem(environment.UserID, environment.InitializationString);
    localStorage.setItem(environment.UserName, environment.InitializationString);
    localStorage.setItem(environment.FullName, environment.InitializationString);
    localStorage.setItem(environment.FileName, environment.InitializationString);
    window.location.href = environment.LoginURL;
    //window.location.reload();
  }
  private timerInterval: any;
  StartTimer() {
    this.timerInterval = setInterval(() => {
      let Token = localStorage.getItem(environment.Token);
      if (Token == null) {
        window.location.reload();
      } else {
        clearInterval(this.timerInterval);
        this.timerInterval = null;
      }
    }, 1000);
  }
  NotificationGetByParentID() {
    this.NotificationService.GetByParentIDToListAsync().subscribe(
      (res) => {
        this.NotificationService.List = (res as BaseResult).List;
      },
      (err) => {},
      () => {},
    );
  }
  MembershipHistoryURLSave() {
    this.MembershipHistoryURLService.BaseParameter.BaseModel.URL = window.location.href;
    this.MembershipHistoryURLService.BaseParameter.BaseModel.Name = this.MembershipService.FormData.Name;
    this.MembershipHistoryURLService.BaseParameter.BaseModel.Token = this.Token;
    this.MembershipHistoryURLService.BaseParameter.BaseModel.ParentID = this.MembershipService.FormData.ID;
    this.MembershipHistoryURLService.BaseParameter.BaseModel.ParentName = this.MembershipService.FormData.UserName;
    this.MembershipHistoryURLService.BaseParameter.BaseModel.IPAddress = localStorage.getItem(environment.IPRegistryIP);
    this.MembershipHistoryURLService.BaseParameter.BaseModel.IPAddressLocal = window.location.hostname;
    if (this.MembershipHistoryURLService.BaseParameter.BaseModel.IPAddress == null || this.MembershipHistoryURLService.BaseParameter.BaseModel.IPAddress.length == 0) {
      this.DownloadService.GetIPData()
        .then((res) => {
          this.MembershipHistoryURLService.BaseParameter.BaseModel.IPAddress = res['ip'];
          this.MembershipHistoryURLService.BaseParameter.BaseModel.Type = res['user_agent']['device']['type'];
          this.MembershipHistoryURLService.BaseParameter.BaseModel.Longitude = res['location']['longitude'];
          this.MembershipHistoryURLService.BaseParameter.BaseModel.Latitude = res['location']['latitude'];
          this.MembershipHistoryURLService.BaseParameter.BaseModel.Country = res['location']['country']['name'];
          this.MembershipHistoryURLService.BaseParameter.BaseModel.Region = res['location']['region']['name'];
          this.MembershipHistoryURLService.BaseParameter.BaseModel.City = res['location']['city'];

          localStorage.setItem(environment.IPRegistryIP, this.MembershipHistoryURLService.BaseParameter.BaseModel.IPAddress);
          localStorage.setItem(environment.IPRegistryDevice, this.MembershipHistoryURLService.BaseParameter.BaseModel.Type);
          localStorage.setItem(environment.IPRegistryLongitude, this.MembershipHistoryURLService.BaseParameter.BaseModel.Longitude);
          localStorage.setItem(environment.IPRegistryLatitude, this.MembershipHistoryURLService.BaseParameter.BaseModel.Latitude);
          localStorage.setItem(environment.IPRegistryCountryName, this.MembershipHistoryURLService.BaseParameter.BaseModel.Country);
          localStorage.setItem(environment.IPRegistryRegionName, this.MembershipHistoryURLService.BaseParameter.BaseModel.Region);
          localStorage.setItem(environment.IPRegistryCityName, this.MembershipHistoryURLService.BaseParameter.BaseModel.City);
        })
        .catch((error) => {})
        .finally(() => {
          this.MembershipHistoryURLService.SaveAsync().subscribe(
            (res) => {},
            (err) => {},
          );
        });
    } else {
      this.MembershipHistoryURLService.BaseParameter.BaseModel.IPAddress = localStorage.getItem(environment.IPRegistryIP);
      this.MembershipHistoryURLService.BaseParameter.BaseModel.Type = localStorage.getItem(environment.IPRegistryDevice);
      this.MembershipHistoryURLService.BaseParameter.BaseModel.Longitude = localStorage.getItem(environment.IPRegistryLongitude);
      this.MembershipHistoryURLService.BaseParameter.BaseModel.Latitude = localStorage.getItem(environment.IPRegistryLatitude);
      this.MembershipHistoryURLService.BaseParameter.BaseModel.Country = localStorage.getItem(environment.IPRegistryCountryName);
      this.MembershipHistoryURLService.BaseParameter.BaseModel.Region = localStorage.getItem(environment.IPRegistryRegionName);
      this.MembershipHistoryURLService.BaseParameter.BaseModel.City = localStorage.getItem(environment.IPRegistryCityName);
      this.MembershipHistoryURLService.SaveAsync().subscribe(
        (res) => {},
        (err) => {},
      );
    }
  }
}
