import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';
import { AppRoutingModule } from './app-routing.module';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { CKEditorModule } from 'ngx-ckeditor';
import { ChartsModule } from 'ng2-charts';
import { CookieService } from 'ngx-cookie-service';
import { MAT_DATE_LOCALE } from '@angular/material/core';
import { MaterialModule } from './material/material.module';
import { GoogleMapsModule } from '@angular/google-maps';
import { NotificationService } from './shared/Notification.service';
import { MatMenuModule } from '@angular/material/menu';
import { AppComponent } from './app.component';
import { LoadingComponent } from './loading/loading.component';
import { HomepageComponent } from './homepage/homepage.component';
import { MaterialModalComponent } from './PC/material-modal/material-modal.component';
import { ProductionOrderComponent } from './ProductionOrder/production-order/production-order.component';
import { ProductionOrderInfoComponent } from './ProductionOrder/production-order-info/production-order-info.component';
import { ProductionOrderInfoProductionComponent } from './ProductionOrder/production-order-info-production/production-order-info-production.component';
import { ProductionOrderInfoLeadNoComponent } from './ProductionOrder/production-order-info-lead-no/production-order-info-lead-no.component';
import { ProductionOrderInfoSPSTComponent } from './ProductionOrder/production-order-info-spst/production-order-info-spst.component';
import { ProductionOrderProductionPlanBackupComponent } from './ProductionOrder/production-order-production-plan-backup/production-order-production-plan-backup.component';
import { ProductionOrderProductionPlanBackupModalComponent } from './ProductionOrder/production-order-production-plan-backup-modal/production-order-production-plan-backup-modal.component';
import { TraceabilityComponent } from './Traceability/traceability/traceability.component';
import { WorkOrderComponent } from './work-order/work-order.component';
import { OrderListComponent } from './order-list/order-list.component';
import { OrderListInfoComponent } from './order-list-info/order-list-info.component';
import { WIPComponent } from './WarehouseInventory/wip/wip.component';
import { WIPInfoComponent } from './WarehouseInventory/wipinfo/wipinfo.component';
import { StockComponent } from './stock/stock.component';
import { WireStampingToleranceComponent } from './WireStampingTolerance/wire-stamping-tolerance.component';

@NgModule({
  declarations: [
    AppComponent,
    LoadingComponent,
    HomepageComponent,    
    ProductionOrderComponent,
    ProductionOrderInfoComponent,
    ProductionOrderInfoProductionComponent,
    ProductionOrderInfoLeadNoComponent,
    ProductionOrderInfoSPSTComponent,
    ProductionOrderProductionPlanBackupComponent,
    ProductionOrderProductionPlanBackupModalComponent,
    MaterialModalComponent,
    TraceabilityComponent,    
    WorkOrderComponent,
    OrderListComponent,
    OrderListInfoComponent,
    WIPComponent,
    WIPInfoComponent,
    StockComponent,
    WireStampingToleranceComponent,
],
  imports: [
    BrowserModule.withServerTransition({ appId: 'serverApp' }),
    FormsModule,
    HttpClientModule,
    AppRoutingModule,
    BrowserAnimationsModule,
    MaterialModule,
    GoogleMapsModule,
    ChartsModule,
    CKEditorModule,
    MatMenuModule,
  ],
  providers: [
    CookieService,
    NotificationService,
    { provide: MAT_DATE_LOCALE, useValue: 'en-GB' }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
