import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Auth } from '../services/auth';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  auth = inject(Auth);
  router = inject(Router);

  username = '';
  password = '';

  error = signal('');
  loading = signal(false);

  login() {

    this.error.set('');

    if (!this.username.trim() || !this.password) {
      this.error.set('Please enter username and password');
      return;
    }

    this.loading.set(true);

    this.auth.login(this.username, this.password).subscribe({

      next: () => {
        this.loading.set(false);
        this.router.navigate(['/dashboard']);
      },

      error: () => {
        this.loading.set(false);
        this.error.set('Login failed. Check your credentials or connection.');
      }

    });
  }

  demoLogin(role: 'admin' | 'user') {

    this.auth.demoLogin(role);

    this.router.navigate(['/dashboard']);
  }
}