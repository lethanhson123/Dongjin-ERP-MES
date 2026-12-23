import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { ActivatedRoute, NavigationEnd, Router } from '@angular/router';
import { Subscription } from 'rxjs';

import { BOMCuttingListConvertCompareComponent } from '../bom-cutting-list-convert-compare/bom-cutting-list-convert-compare.component';
import { BOMCuttingListConvertFileComponent } from '../bom-cutting-list-convert-file/bom-cutting-list-convert-file.component';
import { BOMCuttingListConvertCuttingService } from 'src/app/shared/ERP/BOMCuttingListConvertCutting.service';
import { BOMCuttingListConvertFileService } from 'src/app/shared/ERP/BOMCuttingListConvertFile.service';

@Component({
  selector: 'app-bom-cutting-list-convert',
  templateUrl: './bom-cutting-list-convert.component.html'
})
export class BOMCuttingListConvertComponent implements OnInit, OnDestroy {
  @ViewChild(BOMCuttingListConvertCompareComponent) CompareComponent: BOMCuttingListConvertCompareComponent;

  ActiveTab: string = 'compare';
  IsConvertTab: boolean = false;
  private FileListChangedSubscription?: Subscription;
  private RouteNavigationSubscription?: Subscription;

  constructor(
    public ActiveRouter: ActivatedRoute,
    public Router: Router,
    public BOMCuttingListConvertFileService: BOMCuttingListConvertFileService,
    public BOMCuttingListConvertCuttingService: BOMCuttingListConvertCuttingService
  ) {}

  ngOnInit(): void {
    this.SyncRouteTabState();

    this.RouteNavigationSubscription = this.Router.events.subscribe(event => {
      if (event instanceof NavigationEnd) {
        this.SyncRouteTabState();
      }
    });
  }

  ngOnDestroy(): void {
    this.FileListChangedSubscription?.unsubscribe();
    this.RouteNavigationSubscription?.unsubscribe();
  }

  OnRouteComponentActivated(component: any): void {
    if (component instanceof BOMCuttingListConvertFileComponent) {
      this.FileListChangedSubscription?.unsubscribe();
      this.FileListChangedSubscription = component.fileListChanged.subscribe((fileList: any[]) => {
        this.CompareComponent?.BuildReferenceFileSystemList(fileList);
      });
    }
  }

  OnRouteComponentDeactivated(): void {
    this.FileListChangedSubscription?.unsubscribe();
    this.FileListChangedSubscription = undefined;
  }

  OnDataSourceUploadCompleted(): void {
    this.CompareComponent?.ReloadFileListOnly();
  }

  private SyncRouteTabState(): void {
    const childRoutePath = this.ActiveRouter.firstChild?.routeConfig?.path;
    this.IsConvertTab = childRoutePath === 'Convert';

    if (this.IsConvertTab) {
      this.ActiveTab = 'convert';
      return;
    }

    if (childRoutePath === 'File') {
      this.ActiveTab = 'file';
      return;
    }

    if (childRoutePath === 'CarModel') {
      this.ActiveTab = 'carmodel';
      return;
    }

    if (childRoutePath === 'WireLengthChange') {
      this.ActiveTab = 'wirelengthchange';
      return;
    }

    if (childRoutePath === 'DataSource') {
      this.ActiveTab = 'datasource';
      return;
    }

    if (childRoutePath === 'JointTerminal') {
      this.ActiveTab = 'jointterminal';
      return;
    }

    if (childRoutePath === 'Direction') {
      this.ActiveTab = 'direction';
      return;
    }

    if (childRoutePath === 'Compare') {
      this.ActiveTab = 'compare';
      return;
    }

    this.ActiveTab = 'compare';
  }

  OpenConvertTab(): void {
    this.IsConvertTab = true;
    this.ActiveTab = 'convert';
    this.NavigateToChildRoute('Convert');
  }

  OpenFileTab(): void {
    this.IsConvertTab = false;
    this.ActiveTab = 'file';
    this.NavigateToChildRoute('File');
  }

  OpenCarModelTab(): void {
    this.IsConvertTab = false;
    this.ActiveTab = 'carmodel';
    this.NavigateToChildRoute('CarModel');
  }

  OpenDirectionTab(): void {
    this.IsConvertTab = false;
    this.ActiveTab = 'direction';
    this.NavigateToChildRoute('Direction');
  }

  OpenJointTerminalTab(): void {
    this.IsConvertTab = false;
    this.ActiveTab = 'jointterminal';
    this.NavigateToChildRoute('JointTerminal');
  }

  SelectTab(tabName: string): void {
    this.ActiveTab = tabName;
    this.IsConvertTab = false;

    let routeChild = 'Compare';
    if (tabName === 'datasource') {
      routeChild = 'DataSource';
    } else if (tabName === 'jointterminal') {
      routeChild = 'JointTerminal';
    } else if (tabName === 'direction') {
      routeChild = 'Direction';
    } else if (tabName === 'wirelengthchange') {
      routeChild = 'WireLengthChange';
    }
    this.NavigateToChildRoute(routeChild);
  }

  private NavigateToChildRoute(routePath: string): void {
    const activeChildRoute = this.ActiveRouter.firstChild;
    this.Router.navigate(activeChildRoute ? ['../' + routePath] : [routePath], {
      relativeTo: activeChildRoute || this.ActiveRouter,
      queryParams: { tab: null },
      queryParamsHandling: 'merge'
    });
  }
}
