import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';
import { BrandService } from '../../core/services/brand.service';
import { Brands } from './brands';

describe('Brands', () => {
  let component: Brands;
  let fixture: ComponentFixture<Brands>;
  let brandService: {
    getAll: ReturnType<typeof vi.fn>;
    create: ReturnType<typeof vi.fn>;
    update: ReturnType<typeof vi.fn>;
    delete: ReturnType<typeof vi.fn>;
  };

  beforeEach(async () => {
    brandService = {
      getAll: vi.fn().mockReturnValue(of([
        { brandId: 1, brandName: 'Acme', description: 'Tools', isActive: true }
      ])),
      create: vi.fn().mockReturnValue(of({})),
      update: vi.fn().mockReturnValue(of({})),
      delete: vi.fn().mockReturnValue(of(undefined))
    };

    await TestBed.configureTestingModule({
      imports: [Brands],
      providers: [{ provide: BrandService, useValue: brandService }]
    }).compileComponents();

    fixture = TestBed.createComponent(Brands);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('loads and renders brands from the service', () => {
    expect(brandService.getAll).toHaveBeenCalled();
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Acme');
  });

  it('rejects a blank brand name', () => {
    component.brandForm.controls.brandName.setValue('   ');
    component.submit();
    expect(component.brandForm.controls.brandName.hasError('pattern')).toBe(true);
    expect(brandService.create).not.toHaveBeenCalled();
  });

  it('creates and updates brands with the API DTO shape', () => {
    component.brandForm.controls.brandName.setValue(' Acme ');
    component.submit();
    expect(brandService.create).toHaveBeenCalledWith({
      brandName: 'Acme', description: null
    });
    expect(brandService.getAll).toHaveBeenCalledTimes(2);

    component.edit(component.brands[0]);
    component.brandForm.controls.brandName.setValue('Acme Updated');
    component.submit();
    expect(brandService.update).toHaveBeenCalledWith(1, {
      brandName: 'Acme Updated', description: 'Tools', isActive: true
    });
  });

  it('soft-deletes after confirmation and reports duplicate errors', () => {
    vi.spyOn(window, 'confirm').mockReturnValue(true);
    component.delete(component.brands[0]);
    expect(brandService.delete).toHaveBeenCalledWith(1);

    brandService.create.mockReturnValueOnce(throwError(() => ({
      status: 409, error: { message: 'Brand name already exists.' }
    })));
    component.brandForm.controls.brandName.setValue('Acme');
    component.submit();
    expect(component.errorMessage).toBe('Brand name already exists.');
  });

  it('shows API connection failures', () => {
    brandService.getAll.mockReturnValueOnce(throwError(() => new Error('offline')));
    component.loadBrands();
    expect(component.errorMessage).toBe('Unable to communicate with the brand API.');
  });
});
