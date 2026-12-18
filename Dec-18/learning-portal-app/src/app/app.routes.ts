import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Courses } from './courses/courses';
import { CourseDetails } from './course-details/course-details';
import { Dashboard } from './dashboard/dashboard';
import { Login } from './login/login';
import { NotFound } from './not-found/not-found';
import { authGuard } from './auth-guard';

export const routes: Routes = [

  { path: '', redirectTo: 'home', pathMatch: 'full' },

  { path: 'home', component: Home },

  { path: 'courses', component: Courses },

  { path: 'courses/:id', component: CourseDetails },

  {
    path: 'dashboard',
    component: Dashboard,
    canActivate: [authGuard]
  },

  { path: 'login', component: Login },

  { path: '**', component: NotFound }

];