import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { BrandService } from './brand.service';
import { environment } from '../../../environments/environment.development';

describe('BrandService', () => {
  let service: BrandService;
  let httpTesting: HttpTestingController;
  const apiUrl = `${environment.apiUrl}/api/brands`;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(BrandService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpTesting.verify());

  it('uses the Brand API endpoints and payloads', () => {
    service.getAll().subscribe();
    const listRequest = httpTesting.expectOne(apiUrl);
    expect(listRequest.request.method).toBe('GET');
    listRequest.flush([]);

    service.getById(7).subscribe();
    const getRequest = httpTesting.expectOne(`${apiUrl}/7`);
    expect(getRequest.request.method).toBe('GET');
    getRequest.flush({ brandId: 7, brandName: 'Acme', description: null, isActive: true });

    const createBody = { brandName: 'Acme', description: null };
    service.create(createBody).subscribe();
    const createRequest = httpTesting.expectOne(apiUrl);
    expect(createRequest.request.method).toBe('POST');
    expect(createRequest.request.body).toEqual(createBody);
    createRequest.flush({ brandId: 7, ...createBody, isActive: true });

    const updateBody = { ...createBody, isActive: true };
    service.update(7, updateBody).subscribe();
    const updateRequest = httpTesting.expectOne(`${apiUrl}/7`);
    expect(updateRequest.request.method).toBe('PUT');
    expect(updateRequest.request.body).toEqual(updateBody);
    updateRequest.flush({ brandId: 7, ...updateBody });

    service.delete(7).subscribe();
    const deleteRequest = httpTesting.expectOne(`${apiUrl}/7`);
    expect(deleteRequest.request.method).toBe('DELETE');
    deleteRequest.flush({ message: 'Brand deactivated successfully.' });
  });

  it('propagates missing-brand responses', () => {
    let status: number | undefined;
    service.getById(999).subscribe({
      error: error => status = error.status
    });
    httpTesting.expectOne(`${apiUrl}/999`).flush(
      { message: 'Brand not found.' },
      { status: 404, statusText: 'Not Found' }
    );
    expect(status).toBe(404);
  });
});
