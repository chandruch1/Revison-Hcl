import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { CategoryService } from './category.service';
import { environment } from '../../../environments/environment.development';

describe('CategoryService', () => {
  let service: CategoryService;
  let httpTesting: HttpTestingController;
  const apiUrl = `${environment.apiUrl}/api/categories`;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(CategoryService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpTesting.verify());

  it('gets all categories', () => {
    service.getAll().subscribe();
    const request = httpTesting.expectOne(apiUrl);
    expect(request.request.method).toBe('GET');
    request.flush([]);
  });

  it('gets a category by ID', () => {
    service.getById(12).subscribe();
    const request = httpTesting.expectOne(`${apiUrl}/12`);
    expect(request.request.method).toBe('GET');
    request.flush({ categoryId: 12, categoryName: 'Electronics', description: null, isActive: true });
  });

  it('creates a category', () => {
    const body = { categoryName: 'Electronics', description: 'Devices' };
    service.create(body).subscribe();
    const request = httpTesting.expectOne(apiUrl);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(body);
    request.flush({ categoryId: 1, ...body, isActive: true });
  });

  it('updates a category', () => {
    const body = { categoryName: 'Electronics', description: 'Devices', isActive: true };
    service.update(12, body).subscribe();
    const request = httpTesting.expectOne(`${apiUrl}/12`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(body);
    request.flush(null);
  });

  it('soft deletes a category', () => {
    service.delete(12).subscribe();
    const request = httpTesting.expectOne(`${apiUrl}/12`);
    expect(request.request.method).toBe('DELETE');
    request.flush(null);
  });
});
