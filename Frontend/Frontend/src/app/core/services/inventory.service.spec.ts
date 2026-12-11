import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../environments/environment.development';
import { InventoryService } from './inventory.service';

describe('InventoryService', () => {
  let service: InventoryService;
  let http: HttpTestingController;
  const apiUrl = `${environment.apiUrl}/api/inventory`;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(InventoryService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('uses inventory API endpoints', () => {
    service.getAll().subscribe();
    http.expectOne(apiUrl).flush([]);

    service.getLowStock().subscribe();
    http.expectOne(`${apiUrl}/low-stock`).flush([]);

    service.getOutOfStock().subscribe();
    http.expectOne(`${apiUrl}/out-of-stock`).flush([]);

    service.update(1, { availableStock: 10, reorderLevel: 2 }).subscribe();
    const update = http.expectOne(`${apiUrl}/1`);
    expect(update.request.method).toBe('PUT');
    update.flush({ inventoryId: 1, productId: 1, productName: 'Phone', availableStock: 10, reorderLevel: 2, lastUpdated: '' });

    service.adjust(1, { adjustment: -2 }).subscribe();
    const adjust = http.expectOne(`${apiUrl}/1/adjust`);
    expect(adjust.request.method).toBe('POST');
    adjust.flush({ inventoryId: 1, productId: 1, productName: 'Phone', availableStock: 8, reorderLevel: 2, lastUpdated: '' });
  });
});
