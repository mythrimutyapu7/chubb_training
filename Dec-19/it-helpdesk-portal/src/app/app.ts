import { Component, inject } from '@angular/core';
import {
  Router,
  RouterLink,
  RouterOutlet,
  NavigationEnd
} from '@angular/router';

import { filter, map } from 'rxjs';
import { toSignal } from '@angular/core/rxjs-interop';
import { Auth } from './services/auth';

@Component({
  selector: 'app-root',
  imports: [RouterLink, RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

  auth = inject(Auth);
  router = inject(Router);

  currentRoute = toSignal(

    this.router.events.pipe(

      filter(event => event instanceof NavigationEnd),

      map(event => event.urlAfterRedirects)

    ),

    { initialValue: this.router.url }

  );

  logout() {

    this.auth.logout();

    this.router.navigate(['/login']);

  }
}