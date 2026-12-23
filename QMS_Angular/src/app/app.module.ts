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
import { CategoryQCErrorComponent } from './Category/category-qcerror/category-qcerror.component';
import { WarehouseInputComponent } from './IQC/warehouse-input/warehouse-input.component';
import { WarehouseInputDetailBarcodeQCErrorDialogComponent } from './IQC/warehouse-input-detail-barcode-qcerror-dialog/warehouse-input-detail-barcode-qcerror-dialog.component';
import { IQCHistoryComponent } from './IQC/iqchistory/iqchistory.component';
import { IQCErrorDialogComponent } from './IQC/iqcerror-dialog/iqcerror-dialog.component';
import { IQCDashboardComponent } from './IQC/iqcdashboard/iqcdashboard.component';

@NgModule({
  declarations: [
    AppComponent,
    LoadingComponent,
    HomepageComponent,
    CategoryQCErrorComponent,
    WarehouseInputComponent,
    WarehouseInputDetailBarcodeQCErrorDialogComponent,
    IQCHistoryComponent,
    IQCErrorDialogComponent,
    IQCDashboardComponent,    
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
