import { Routes } from '@angular/router';

import { Home } from './home/home';
import { Courses } from './courses/courses';
import { CourseDetails } from './course-details/course-details';
import { Dashboard } from './dashboard/dashboard';
import { Login } from './login/login';
import { NotFound } from './not-found/not-found';

import { Profile } from './dashboard/profile/profile';
import { Progress } from './dashboard/progress/progress';

import { authGuard } from './auth-guard';

export const routes: Routes = [

  { path: '', redirectTo: 'home', pathMatch: 'full' },

  { path: 'home', component: Home },

  { path: 'courses', component: Courses },

  { path: 'courses/:id', component: CourseDetails },

  {
    path: 'dashboard',
    component: Dashboard,
    canActivate: [authGuard],

    children: [

      {
        path: '',
        redirectTo: 'profile',
        pathMatch: 'full'
      },

      { path: 'profile', component: Profile },

      { path: 'progress', component: Progress }

    ]
  },

  { path: 'login', component: Login },

  { path: '**', component: NotFound }

];