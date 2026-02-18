import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.scss'
})
export class LoginComponent {
  email = signal('');
  password = signal('');
  error = signal('');
  isRegister = signal(false);

  constructor(private auth: AuthService, private router: Router) {}

  submit(): void {
    this.error.set('');

    const obs = this.isRegister()
      ? this.auth.register({ email: this.email(), password: this.password() })
      : this.auth.login({ email: this.email(), password: this.password() });

    obs.subscribe({
      next: () => this.router.navigate(['/albums']),
      error: (err) => {
        let msg = 'Something went wrong';
        const body = err.error;
        if (body) {
          if (typeof body.error === 'string') {
            msg = body.error;
          } else if (Array.isArray(body.errors)) {
            msg = body.errors.join(', ');
          } else if (body.errors && typeof body.errors === 'object') {
            msg = Object.values<string[]>(body.errors).flat().join(', ');
          } else if (typeof body === 'string') {
            msg = body;
          }
        }
        this.error.set(msg);
      }
    });
  }

  toggleMode(): void {
    this.isRegister.update(v => !v);
    this.error.set('');
  }
}
