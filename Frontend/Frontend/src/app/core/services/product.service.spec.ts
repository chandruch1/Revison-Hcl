import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ProductService } from './product.service';
import { environment } from '../../../environments/environment.development';

describe('ProductService', () => {
  let service: ProductService;
  let httpTesting: HttpTestingController;
  const apiUrl = `${environment.apiUrl}/api/products`;
  const body = {
    productName: 'Laptop',
    description: 'Portable computer',
    price: 99.95,
    categoryId: 3,
    brandId: null
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(ProductService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpTesting.verify());

  it('uses the Product API endpoints and DTO payloads', () => {
    service.getAll().subscribe();
    const listRequest = httpTesting.expectOne(apiUrl);
    expect(listRequest.request.method).toBe('GET');
    listRequest.flush([]);

    service.getById(12).subscribe();
    const getRequest = httpTesting.expectOne(`${apiUrl}/12`);
    expect(getRequest.request.method).toBe('GET');
    getRequest.flush({
      productId: 12, ...body, categoryName: 'Computers', isActive: true
    });

    service.create(body).subscribe();
    const createRequest = httpTesting.expectOne(apiUrl);
    expect(createRequest.request.method).toBe('POST');
    expect(createRequest.request.body).toEqual(body);
    createRequest.flush({
      productId: 12, ...body, categoryName: 'Computers', isActive: true
    });

    const updateBody = { ...body, isActive: true };
    service.update(12, updateBody).subscribe();
    const updateRequest = httpTesting.expectOne(`${apiUrl}/12`);
    expect(updateRequest.request.method).toBe('PUT');
    expect(updateRequest.request.body).toEqual(updateBody);
    updateRequest.flush(null);

    service.delete(12).subscribe();
    const deleteRequest = httpTesting.expectOne(`${apiUrl}/12`);
    expect(deleteRequest.request.method).toBe('DELETE');
    deleteRequest.flush(null);
  });

  it('propagates invalid product IDs', () => {
    let status: number | undefined;
    service.getById(999).subscribe({
      error: error => status = error.status
    });
    httpTesting.expectOne(`${apiUrl}/999`).flush(
      { message: 'Product not found.' },
      { status: 404, statusText: 'Not Found' }
    );
    expect(status).toBe(404);
  });
});
