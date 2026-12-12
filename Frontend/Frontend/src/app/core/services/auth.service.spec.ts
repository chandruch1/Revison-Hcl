import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { AuthService, AuthResponse } from './auth.service';

describe('AuthService', () => {
  let service: AuthService;
  let http: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [AuthService, provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
  });

  it('stores login token', () => {
    const response: AuthResponse = {
      userId: 1, name: 'Customer', email: 'customer@test.local', role: 'Customer',
      token: 'test-token', expiresAt: new Date(Date.now() + 60_000).toISOString()
    };
    service.login({ email: response.email, password: 'Password123!' }).subscribe();
    const request = http.expectOne(req => req.url.endsWith('/api/auth/login'));
    request.flush(response);
    expect(service.getToken()).toBe('test-token');
  });

  it('clears expired authentication before returning a token', () => {
    service.user.set({
      userId: 1, name: 'Customer', email: 'customer@test.local', role: 'Customer',
      token: 'expired-token', expiresAt: '2000-01-01T00:00:00Z'
    });
    localStorage.setItem('auth', 'stale-session');

    expect(service.getToken()).toBeNull();
    expect(localStorage.getItem('auth')).toBeNull();
  });
});
