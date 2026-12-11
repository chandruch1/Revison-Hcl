import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Dashboard } from './dashboard';

describe('Dashboard', () => {
  let fixture: ComponentFixture<Dashboard>;
  let http: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Dashboard],
      providers: [provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();
    fixture = TestBed.createComponent(Dashboard);
    http = TestBed.inject(HttpTestingController);
    fixture.detectChanges();
  });

  afterEach(() => http.verify());

  it('loads and displays dashboard data', () => {
    const request = http.expectOne(req => req.url.endsWith('/api/dashboard/summary'));
    request.flush({
      totalSales: 250, totalOrders: 3, totalProducts: 5, totalCustomers: 2,
      salesStatistics: [], orderStatusSummary: [], lowStockProducts: [], productSales: []
    });
    fixture.detectChanges();
    expect(fixture.componentInstance.summary()?.totalSales).toBe(250);
  });

  it('shows an error state', () => {
    http.expectOne(req => req.url.endsWith('/api/dashboard/summary')).flush(
      { message: 'Forbidden' }, { status: 403, statusText: 'Forbidden' });
    fixture.detectChanges();
    expect(fixture.componentInstance.errorMessage()).toContain('Unable');
  });
});
