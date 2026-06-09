import { Routes } from '@angular/router';
import { HomeComponent } from './features/public/home/home.component';
import { ContactComponent } from './features/public/contact/contact.component';
import { AdminDashboardComponent } from './features/admin/admin-dashboard.component';
import { ClientPortalComponent } from './features/portal/client-portal.component';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'en' },
  { path: ':locale', component: HomeComponent },
  { path: ':locale/contact', component: ContactComponent },
  { path: ':locale/admin', component: AdminDashboardComponent },
  { path: ':locale/portal', component: ClientPortalComponent },
  { path: '**', redirectTo: 'en' }
];

