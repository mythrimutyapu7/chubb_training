import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';

export interface User {
  id: number;
  username: string;
  firstName: string;
  lastName: string;
  email: string;
  accessToken: string;
  refreshToken: string;
}

@Injectable({
  providedIn: 'root'
})
export class Auth {

  http = inject(HttpClient);

  isLoggedIn = signal(false);

  user = signal<User | null>(null);

  login(username: string, password: string) {

    return this.http.post<User>(
      'https://dummyjson.com/auth/login',
      {
        username,
        password
      }
    ).pipe(

      tap(response => {
        this.user.set(response);
        this.isLoggedIn.set(true);
      })

    );
  }

  logout() {
    this.user.set(null);
    this.isLoggedIn.set(false);
  }
}