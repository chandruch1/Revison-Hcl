import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { map, switchMap } from 'rxjs';
import { BrandService } from '../../core/services/brand.service';
import { CategoryService } from '../../core/services/category.service';
import { ProductService } from '../../core/services/product.service';
import { Brand } from '../../shared/models/brand.interface';
import { Category } from '../../shared/models/category.interface';
import { Product } from '../../shared/models/product.interface';
import { OrderService } from '../../core/services/order.service';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './products.html',
  styleUrl: './products.css'
})
export class Products implements OnInit {
  products: Product[] = [];
  categories: Category[] = [];
  brands: Brand[] = [];
  loading = false;
  errorMessage = '';
  editingId: number | null = null;

  readonly productForm = new FormGroup({
    productName: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.pattern(/\S/)]
    }),
    description: new FormControl('', { nonNullable: true }),
    price: new FormControl<number | null>(null, {
      validators: [Validators.required, Validators.min(0.01)]
    }),
    categoryId: new FormControl<number | null>(null, Validators.required),
    brandId: new FormControl<number | null>(null),
    isActive: new FormControl(true, { nonNullable: true })
  });

  constructor(
    private readonly productService: ProductService,
    private readonly categoryService: CategoryService,
    private readonly brandService: BrandService,
    private readonly orderService: OrderService,
    private readonly changeDetector: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.loading = true;
    this.errorMessage = '';
    this.productService.getAll().pipe(
      switchMap(products => this.categoryService.getAll().pipe(
        switchMap(categories => this.brandService.getAll().pipe(
          map(brands => ({ products, categories, brands }))
        ))
      ))
    ).subscribe({
      next: result => {
        this.products = result.products;
        this.categories = result.categories;
        this.brands = result.brands;
        this.loading = false;
        this.changeDetector.markForCheck();
      },
      error: error => {
        this.loading = false;
        this.errorMessage = this.getErrorMessage(error);
        this.changeDetector.markForCheck();
      }
    });
  }

  submit(): void {
    if (this.productForm.invalid) {
      this.productForm.markAllAsTouched();
      return;
    }

    const formValue = this.productForm.getRawValue();
    if (formValue.price === null || formValue.categoryId === null) {
      this.productForm.markAllAsTouched();
      return;
    }

    const request = {
      productName: formValue.productName.trim(),
      description: formValue.description.trim() || null,
      price: formValue.price,
      categoryId: formValue.categoryId,
      brandId: formValue.brandId
    };

    this.loading = true;
    this.errorMessage = '';

    if (this.editingId === null) {
      this.productService.create(request).subscribe({
        next: () => this.finishOperation(),
        error: error => this.finishOperationWithError(error)
      });
    } else {
      this.productService.update(this.editingId, {
        ...request,
        isActive: formValue.isActive
      }).subscribe({
        next: () => this.finishOperation(),
        error: error => this.finishOperationWithError(error)
      });
    }
  }

  edit(product: Product): void {
    this.editingId = product.productId;
    this.productForm.reset({
      productName: product.productName,
      description: product.description ?? '',
      price: product.price,
      categoryId: product.categoryId,
      brandId: product.brandId,
      isActive: product.isActive
    });
  }

  cancelEdit(): void {
    this.editingId = null;
    this.productForm.reset({
      productName: '',
      description: '',
      price: null,
      categoryId: null,
      brandId: null,
      isActive: true
    });
  }

  addToCart(productId: number): void {
    this.orderService.addToCart(productId).subscribe({
      next: () => {
        this.errorMessage = '';
        this.changeDetector.markForCheck();
      },
      error: error => this.finishOperationWithError(error)
    });
  }

  delete(product: Product): void {
    if (!confirm(`Deactivate product "${product.productName}"?`)) {
      return;
    }

    this.loading = true;
    this.errorMessage = '';
    this.productService.delete(product.productId).subscribe({
      next: () => this.finishOperation(),
      error: error => this.finishOperationWithError(error)
    });
  }

  private finishOperation(): void {
    this.cancelEdit();
    this.loadData();
  }

  private finishOperationWithError(error: unknown): void {
    this.loading = false;
    this.errorMessage = this.getErrorMessage(error);
    this.changeDetector.markForCheck();
  }

  private getErrorMessage(error: unknown): string {
    if (typeof error === 'object' && error !== null && 'error' in error) {
      const body = (error as { error?: { message?: string } }).error;
      if (body?.message) {
        return body.message;
      }
    }
    return 'Unable to communicate with the product API.';
  }
}
