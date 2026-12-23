import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { HomepageComponent } from './homepage/homepage.component';
import { OverviewComponent } from './overview/overview.component';
import { MembershipComponent } from './membership/membership.component';
import { AuthGuard } from './shared/ERP/AuthGuard.service';
import { PolicyComponent } from './policy/policy.component';

const routes: Routes = [
  { path: '', redirectTo: '/Homepage', pathMatch: 'full' },
  {
    path: 'Homepage',
    component: HomepageComponent,
    data: { title: 'Homepage' },
  },
  {
    path: 'Overview',
    component: OverviewComponent,
    data: { title: 'Overview' },
    canActivate: [AuthGuard],
  },
  {
    path: 'Membership',
    component: MembershipComponent,
    data: { title: 'Membership' },
    canActivate: [AuthGuard],
  },
  {
    path: 'Policy',
    component: PolicyComponent,
    data: { title: 'Policy' },
    canActivate: [AuthGuard],
  },
];

@NgModule({
  imports: [RouterModule.forRoot(routes, { useHash: true, initialNavigation: 'enabled' })],
  exports: [RouterModule],
})
export class AppRoutingModule {}
