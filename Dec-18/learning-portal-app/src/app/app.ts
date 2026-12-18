import { Component, inject, signal } from '@angular/core';

import {
  Router,
  RouterOutlet,
  RouterLink,
  RouterLinkActive,
  NavigationEnd
} from '@angular/router';

import { Auth } from './auth';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

  router = inject(Router);
  auth = inject(Auth);

  currentRoute = signal(this.router.url);

  constructor() {

    this.router.events.subscribe(event => {

      if (event instanceof NavigationEnd) {
        this.currentRoute.set(event.urlAfterRedirects);
      }

    });

  }

  logout() {
    this.auth.logout();
    this.router.navigate(['/home']);
  }

}