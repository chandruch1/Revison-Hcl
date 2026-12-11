import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../environments/environment.development';
import { DashboardService } from './dashboard.service';

describe('DashboardService', () => {
  let service: DashboardService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(DashboardService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('requests the dashboard summary', () => {
    service.getSummary().subscribe();
    const request = http.expectOne(`${environment.apiUrl}/api/dashboard/summary`);
    expect(request.request.method).toBe('GET');
    request.flush({
      totalSales: 100, totalOrders: 2, totalProducts: 3, totalCustomers: 4,
      salesStatistics: [], orderStatusSummary: [], lowStockProducts: [], productSales: []
    });
  });
});
