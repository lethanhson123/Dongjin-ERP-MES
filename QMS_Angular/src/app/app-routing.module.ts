import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { HomepageComponent } from './homepage/homepage.component';
import { CategoryQCErrorComponent } from './Category/category-qcerror/category-qcerror.component';
import { WarehouseInputComponent } from './IQC/warehouse-input/warehouse-input.component';
import { IQCHistoryComponent } from './IQC/iqchistory/iqchistory.component';
import { IQCDashboardComponent } from './IQC/iqcdashboard/iqcdashboard.component';

const routes: Routes = [
  {
    path: 'Homepage',
    component: HomepageComponent,
    data: { title: 'Homepage' },
  },
   {
    path: 'WarehouseInput',
    component: WarehouseInputComponent,
    data: { title: 'Warehouse Input' },
  },
   {
    path: 'IQCHistory',
    component: IQCHistoryComponent,
    data: { title: 'IQC History' },
  },
  {
    path: 'IQCDashboard',
    component: IQCDashboardComponent,
    data: { title: 'IQC Dashboard' },
  },
   {
    path: 'CategoryQCError',
    component: CategoryQCErrorComponent,
    data: { title: 'Category QCError' },
  },
];

@NgModule({
  imports: [RouterModule.forRoot(routes, { useHash: true, initialNavigation: 'enabled' })],
  exports: [RouterModule],
})
export class AppRoutingModule {}
