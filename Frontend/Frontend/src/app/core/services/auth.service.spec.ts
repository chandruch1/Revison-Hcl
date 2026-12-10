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
      token: 'test-token', expiresAt: '2026-12-11T00:00:00Z'
    };
    service.login({ email: response.email, password: 'Password123!' }).subscribe();
    const request = http.expectOne(req => req.url.endsWith('/api/auth/login'));
    request.flush(response);
    expect(service.getToken()).toBe('test-token');
  });
});
