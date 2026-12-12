import { HttpClient } from '@angular/common/http';
import { Injectable, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment.development';

export interface AuthResponse {
  userId: number;
  name: string;
  email: string;
  role: string;
  token: string;
  expiresAt: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  readonly user = signal<AuthResponse | null>(this.readStoredUser());
  private readonly apiUrl = `${environment.apiUrl}/api/auth`;
  constructor(private readonly http: HttpClient) {}

  register(request: { name: string; email: string; password: string }): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/register`, request).pipe(tap(result => this.store(result)));
  }

  login(request: { email: string; password: string }): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, request).pipe(tap(result => this.store(result)));
  }

  logout(): void {
    localStorage.removeItem('auth');
    this.user.set(null);
  }

  isAuthenticated(): boolean {
    const user = this.user();
    const expiresAt = user ? Date.parse(user.expiresAt) : Number.NaN;
    if (!user || !Number.isFinite(expiresAt) || expiresAt <= Date.now()) {
      if (user) this.logout();
      return false;
    }
    return true;
  }

  isAdmin(): boolean {
    return this.isAuthenticated() && this.user()?.role === 'Admin';
  }

  isCustomer(): boolean {
    return this.isAuthenticated() && this.user()?.role === 'Customer';
  }

  getToken(): string | null {
    return this.isAuthenticated() ? this.user()?.token ?? null : null;
  }

  private store(result: AuthResponse): void {
    localStorage.setItem('auth', JSON.stringify(result));
    this.user.set(result);
  }

  private readStoredUser(): AuthResponse | null {
    const stored = localStorage.getItem('auth');
    return stored ? JSON.parse(stored) as AuthResponse : null;
  }
}
