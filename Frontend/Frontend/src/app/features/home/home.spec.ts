import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { Home } from './home';
import { vi } from 'vitest';
import { ProductService } from '../../core/services/product.service';

describe('Home', () => {
  let component: Home;
  let fixture: ComponentFixture<Home>;
  let productService: { getAll: ReturnType<typeof vi.fn> };

  beforeEach(async () => {
    productService = {
      getAll: vi.fn().mockReturnValue(of([
        {
          productId: 1,
          productName: 'Real API product',
          description: null,
          price: 250,
          categoryId: 1,
          categoryName: 'Electronics',
          brandId: null,
          isActive: true
        }
      ]))
    };

    await TestBed.configureTestingModule({
      imports: [Home],
      providers: [{ provide: ProductService, useValue: productService }]
    }).compileComponents();

    fixture = TestBed.createComponent(Home);
    component = fixture.componentInstance;

    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
    expect(productService.getAll).toHaveBeenCalled();
  });

  it('renders products returned by the API', () => {
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Real API product');
    expect(component.products[0].price).toBe(250);
  });

  it('shows product API failures', () => {
    productService.getAll.mockReturnValueOnce(throwError(() => new Error('offline')));
    component.loadProducts();
    expect(component.errorMessage).toBe('Unable to communicate with the product API.');
  });

  it('should call showMessage when button is clicked', () => {
  const spy = vi.spyOn(component, 'showMessage');

  const button: HTMLButtonElement =
    fixture.nativeElement.querySelector('[data-testid="explore-button"]');

  button.click();

  expect(spy).toHaveBeenCalled();
});
});