import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-auth',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './auth.html'
})
export class Auth {
  isRegister = false;
  errorMessage = '';
  readonly form = new FormGroup({
    name: new FormControl('', { nonNullable: true }),
    email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email] }),
    password: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.minLength(8)] })
  });

  constructor(private readonly auth: AuthService, private readonly router: Router) {}

  submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const value = this.form.getRawValue();
    const request = this.isRegister
      ? this.auth.register({ name: value.name.trim(), email: value.email, password: value.password })
      : this.auth.login({ email: value.email, password: value.password });
    request.subscribe({
      next: () => this.router.navigate(['/home']),
      error: error => this.errorMessage = error?.error?.detail ?? error?.error?.message ?? 'Authentication failed.'
    });
  }
}
