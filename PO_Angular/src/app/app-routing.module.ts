import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { HomepageComponent } from './homepage/homepage.component';
import { ProductionOrderComponent } from './ProductionOrder/production-order/production-order.component';
import { ProductionOrderInfoComponent } from './ProductionOrder/production-order-info/production-order-info.component';
import { TraceabilityComponent } from './Traceability/traceability/traceability.component';
import { WorkOrderComponent } from './work-order/work-order.component';
import { OrderListComponent } from './order-list/order-list.component';
import { OrderListInfoComponent } from './order-list-info/order-list-info.component';
import { WIPComponent } from './WarehouseInventory/wip/wip.component';
import { WIPInfoComponent } from './WarehouseInventory/wipinfo/wipinfo.component';
import { StockComponent } from './stock/stock.component';
import { WireStampingToleranceComponent } from './WireStampingTolerance/wire-stamping-tolerance.component';

const routes: Routes = [
  {
    path: 'Homepage',
    component: HomepageComponent,
    data: { title: 'Homepage' },
  },
  {
    path: 'ProductionOrder',
    component: ProductionOrderComponent,
    data: { title: 'ProductionOrder' },
  },
  {
    path: 'ProductionOrderInfo/:ID',
    component: ProductionOrderInfoComponent,
    data: { title: 'ProductionOrderInfo' },
  },
  {
    path: 'Traceability',
    component: TraceabilityComponent,
    data: { title: 'Lệnh sản xuất | 생산 주문' },
  },
  {
    path: 'WorkOrder',
    component: WorkOrderComponent,
    data: { title: 'Work Order' },
  },
  {
    path: 'OrderList',
    component: OrderListComponent,
    data: { title: 'Order List' },
  },
  {
    path: 'OrderListInfo/:CompanyID/:ID',
    component: OrderListInfoComponent,
    data: { title: 'Order List Info' },
  },
  {
    path: 'WIP',
    component: WIPComponent,
    data: { title: 'WIP' },
  },
  {
    path: 'WIPInfo/:ID',
    component: WIPInfoComponent,
    data: { title: 'WIP Info' },
  },
   {
    path: 'Stock',
    component: StockComponent,
    data: { title: 'Stock' },
  },
  {
    path: 'WireStampingTolerance',
    component: WireStampingToleranceComponent,
    data: { title: 'Wire Stamping Tolerance' },
  },
];

@NgModule({
  imports: [RouterModule.forRoot(routes, { useHash: true, initialNavigation: 'enabled' })],
  exports: [RouterModule],
})
export class AppRoutingModule {}
