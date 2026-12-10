import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';
import { BrandService } from '../../core/services/brand.service';
import { CategoryService } from '../../core/services/category.service';
import { ProductService } from '../../core/services/product.service';
import { Products } from './products';

describe('Products', () => {
  let component: Products;
  let fixture: ComponentFixture<Products>;
  let productService: {
    getAll: ReturnType<typeof vi.fn>;
    create: ReturnType<typeof vi.fn>;
    update: ReturnType<typeof vi.fn>;
    delete: ReturnType<typeof vi.fn>;
  };
  let categoryService: { getAll: ReturnType<typeof vi.fn> };
  let brandService: { getAll: ReturnType<typeof vi.fn> };

  beforeEach(async () => {
    productService = {
      getAll: vi.fn().mockReturnValue(of([
        {
          productId: 5, productName: 'Laptop', description: null, price: 99.95,
          categoryId: 3, categoryName: 'Computers', brandId: 2, isActive: true
        }
      ])),
      create: vi.fn().mockReturnValue(of({})),
      update: vi.fn().mockReturnValue(of(undefined)),
      delete: vi.fn().mockReturnValue(of(undefined))
    };
    categoryService = {
      getAll: vi.fn().mockReturnValue(of([
        { categoryId: 3, categoryName: 'Computers', description: null, isActive: true }
      ]))
    };
    brandService = {
      getAll: vi.fn().mockReturnValue(of([
        { brandId: 2, brandName: 'Acme', description: null, isActive: true }
      ]))
    };

    await TestBed.configureTestingModule({
      imports: [Products],
      providers: [
        { provide: ProductService, useValue: productService },
        { provide: CategoryService, useValue: categoryService },
        { provide: BrandService, useValue: brandService }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Products);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('loads products and category/brand selections from their APIs', () => {
    expect(productService.getAll).toHaveBeenCalled();
    expect(categoryService.getAll).toHaveBeenCalled();
    expect(brandService.getAll).toHaveBeenCalled();
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Laptop');
  });

  it('validates product name, positive price, and category', () => {
    component.submit();
    expect(component.productForm.invalid).toBe(true);
    expect(productService.create).not.toHaveBeenCalled();
  });

  it('creates, updates, and soft-deletes using Product DTO fields', () => {
    component.productForm.setValue({
      productName: ' Laptop ',
      description: '',
      price: 99.95,
      categoryId: 3,
      brandId: 2,
      isActive: true
    });
    component.submit();
    expect(productService.create).toHaveBeenCalledWith({
      productName: 'Laptop',
      description: null,
      price: 99.95,
      categoryId: 3,
      brandId: 2
    });

    component.edit(component.products[0]);
    component.productForm.controls.productName.setValue('Laptop Updated');
    component.submit();
    expect(productService.update).toHaveBeenCalledWith(5, {
      productName: 'Laptop Updated',
      description: null,
      price: 99.95,
      categoryId: 3,
      brandId: 2,
      isActive: true
    });

    vi.spyOn(window, 'confirm').mockReturnValue(true);
    component.delete(component.products[0]);
    expect(productService.delete).toHaveBeenCalledWith(5);
  });

  it('surfaces product API validation and connection errors', () => {
    productService.create.mockReturnValueOnce(throwError(() => ({
      status: 400, error: { message: 'Invalid CategoryId.' }
    })));
    component.productForm.setValue({
      productName: 'Laptop',
      description: '',
      price: 99.95,
      categoryId: 999,
      brandId: null,
      isActive: true
    });
    component.submit();
    expect(component.errorMessage).toBe('Invalid CategoryId.');

    productService.getAll.mockReturnValueOnce(throwError(() => new Error('offline')));
    component.loadData();
    expect(component.errorMessage).toBe('Unable to communicate with the product API.');
  });
});
