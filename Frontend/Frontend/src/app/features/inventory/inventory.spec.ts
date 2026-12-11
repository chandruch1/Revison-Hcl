import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Inventory } from './inventory';

describe('Inventory', () => {
  let fixture: ComponentFixture<Inventory>;
  let http: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Inventory],
      providers: [provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();
    fixture = TestBed.createComponent(Inventory);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('validates stock adjustment', () => {
    fixture.detectChanges();
    http.expectOne(req => req.url.endsWith('/api/inventory')).flush([]);
    const component = fixture.componentInstance;
    component.adjustForm.patchValue({ adjustment: 0 });
    component.selectedProductId = 1;
    component.adjust();
    expect(component.errorMessage()).toBe('Adjustment cannot be zero.');
  });

  it('loads inventory and refreshes after adjustment', () => {
    fixture.detectChanges();
    http.expectOne(req => req.url.endsWith('/api/inventory')).flush([
      { inventoryId: 1, productId: 1, productName: 'Phone', availableStock: 5, reorderLevel: 2, lastUpdated: '' }
    ]);
    fixture.detectChanges();
    const component = fixture.componentInstance;
    component.select(component.items()[0]);
    component.adjustForm.patchValue({ adjustment: 3 });
    component.adjust();
    const adjust = http.expectOne(req => req.url.endsWith('/api/inventory/1/adjust'));
    adjust.flush({ inventoryId: 1, productId: 1, productName: 'Phone', availableStock: 8, reorderLevel: 2, lastUpdated: '' });
    http.expectOne(req => req.url.endsWith('/api/inventory')).flush([
      { inventoryId: 1, productId: 1, productName: 'Phone', availableStock: 8, reorderLevel: 2, lastUpdated: '' }
    ]);
  });
});
