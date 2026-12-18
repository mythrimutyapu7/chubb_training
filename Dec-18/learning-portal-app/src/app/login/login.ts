import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Auth } from '../auth';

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
    this.loading.set(true);

    this.auth.login(this.username, this.password)
      .subscribe({

        next: () => {
          this.loading.set(false);
          this.router.navigate(['/dashboard/profile']);
        },

        error: () => {
          this.error.set('Login failed. Check your credentials or connection.');
          this.loading.set(false);
        }

      });
  }
}