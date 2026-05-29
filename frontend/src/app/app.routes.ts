import { Routes } from '@angular/router';
import { Login } from './features/auth/login/login';
import { Register } from './features/auth/register/register';
import { authGuard } from './core/guards/auth-guard';
import { adminGuard } from './core/guards/admin-guard';
import { EventList } from './features/events/event-list/event-list';
import { EventDetail } from './features/events/event-detail/event-detail';
import { AccessHub } from './features/access/access-hub/access-hub';
import { Passes } from './features/passes/passes';
import { Partners } from './features/partners/partners';
import { MyReservations } from './features/reservations/my-reservations/my-reservations';
import { AdminDashboard } from './features/admin/admin-dashboard/admin-dashboard';
import { EventForm } from './features/admin/event-form/event-form';

export const routes: Routes = [
  { path: '', redirectTo: '/events', pathMatch: 'full' },
  { path: 'login', component: Login },
  { path: 'register', component: Register },
  { path: 'events', component: EventList },
  { path: 'events/:id', component: EventDetail },
  { path: 'parteneri', component: Partners },
  {
    path: 'my-account',
    component: AccessHub,
    canActivate: [authGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'passes' },
      { path: 'passes', component: Passes },
      { path: 'reservations', component: MyReservations }
    ]
  },
  { path: 'admin', component: AdminDashboard, canActivate: [authGuard, adminGuard] },
  { path: 'admin/events/new', component: EventForm, canActivate: [authGuard, adminGuard] },
  { path: 'admin/events/:id/edit', component: EventForm, canActivate: [authGuard, adminGuard] },
  { path: '**', redirectTo: '/events' }
];
