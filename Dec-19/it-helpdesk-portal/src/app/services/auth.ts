import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { switchMap, tap } from 'rxjs';

export interface AuthUser {
  username: string;
  role: string;
  accessToken?: string;
  simulated?: boolean;
}

interface LoginResponse {
  username: string;
  accessToken: string;
}

@Injectable({
  providedIn: 'root'
})
export class Auth {

  private http = inject(HttpClient);

  private currentUser = signal<AuthUser | null>(null);

  user = this.currentUser.asReadonly();

  isLoggedIn = computed(() => this.user() !== null);

  isAdmin = computed(() => this.user()?.role === 'admin');

  login(username: string, password: string) {

    return this.http.post<LoginResponse>(
      'https://dummyjson.com/auth/login',
      { username, password }
    ).pipe(

      switchMap(response =>
        this.http.get<AuthUser>(
          'https://dummyjson.com/auth/me',
          {
            headers: {
              Authorization: `Bearer ${response.accessToken}`
            }
          }
        ).pipe(
          tap(profile => {
            this.currentUser.set({
              username: profile.username,
              role: profile.role,
              accessToken: response.accessToken,
              simulated: false
            });
          })
        )
      )

    );
  }

  demoLogin(role: 'admin' | 'user') {

    this.currentUser.set({
      username: `demo-${role}`,
      role: role,
      simulated: true
    });

  }

  logout() {
    this.currentUser.set(null);
  }
}