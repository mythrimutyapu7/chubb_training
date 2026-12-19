import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { switchMap, tap, catchError, throwError } from 'rxjs';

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

  private currentUser = signal<AuthUser | null>(
    this.restoreSession()
  );

  user = this.currentUser.asReadonly();

  isLoggedIn = computed(() => this.user() !== null);

  isAdmin = computed(() => this.user()?.role === 'admin');

  private restoreSession(): AuthUser | null {

    try {

      const storedUser = localStorage.getItem('user');

      if (!storedUser) {
        return null;
      }

      const user: AuthUser = JSON.parse(storedUser);

      if (!user.simulated &&
          localStorage.getItem('accessToken') !== user.accessToken) {
        return null;
      }

      return user;

    } catch {
      return null;
    }
  }

  private saveSession(user: AuthUser) {

    this.currentUser.set(user);

    localStorage.setItem('user', JSON.stringify(user));

    if (user.accessToken) {
      localStorage.setItem('accessToken', user.accessToken);
    } else {
      localStorage.removeItem('accessToken');
    }
  }

  login(username: string, password: string) {

    this.logout();

    return this.http.post<LoginResponse>(
      'https://dummyjson.com/auth/login',
      { username, password }
    ).pipe(

      switchMap(response => {

        localStorage.setItem(
          'accessToken',
          response.accessToken
        );

        return this.http.get<AuthUser>(
          'https://dummyjson.com/auth/me'
        ).pipe(

          tap(profile => {

            this.saveSession({
              username: profile.username,
              role: profile.role,
              accessToken: response.accessToken,
              simulated: false
            });

          })

        );

      }),

      catchError(error => {
        this.logout();
        return throwError(() => error);
      })

    );
  }

  demoLogin(role: 'admin' | 'user') {

    this.saveSession({
      username: `demo-${role}`,
      role: role,
      simulated: true
    });

  }

  logout() {

    this.currentUser.set(null);

    localStorage.removeItem('user');
    localStorage.removeItem('accessToken');

  }
}