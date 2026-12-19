import { Routes } from '@angular/router';

import { Home } from './home/home';
import { Login } from './login/login';
import { Dashboard } from './dashboard/dashboard';
import { Tickets } from './tickets/tickets';
import { TicketDetails } from './ticket-details/ticket-details';
import { Summary } from './summary/summary';
import { Admin } from './admin/admin';
import { NotFound } from './not-found/not-found';

import { authGuard } from './guards/auth-guard';
import { roleGuard } from './guards/role-guard';

export const routes: Routes = [

  {
    path: '',
    component: Home
  },

  {
    path: 'login',
    component: Login
  },

  {
    path: 'dashboard',
    component: Dashboard,
    canActivate: [authGuard],
    children: [

      {
        path: '',
        redirectTo: 'tickets',
        pathMatch: 'full'
      },

      {
        path: 'tickets',
        component: Tickets
      },

      {
        path: 'tickets/:id',
        component: TicketDetails
      },
{
  path: 'summary',
  component: Summary,
  canActivate: [roleGuard]
}

    ]
  },

  {
    path: 'admin',
    component: Admin,
    canActivate: [authGuard, roleGuard]
  },

  {
    path: '**',
    component: NotFound
  }

];