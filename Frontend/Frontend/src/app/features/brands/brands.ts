import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { BrandService } from '../../core/services/brand.service';
import { Brand } from '../../shared/models/brand.interface';

@Component({
  selector: 'app-brands',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './brands.html',
  styleUrl: './brands.css'
})
export class Brands implements OnInit {
  brands: Brand[] = [];
  loading = false;
  errorMessage = '';
  editingId: number | null = null;

  readonly brandForm = new FormGroup({
    brandName: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.pattern(/\S/)]
    }),
    description: new FormControl('', { nonNullable: true }),
    isActive: new FormControl(true, { nonNullable: true })
  });

  constructor(
    private readonly brandService: BrandService,
    private readonly changeDetector: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadBrands();
  }

  loadBrands(): void {
    this.loading = true;
    this.errorMessage = '';
    this.brandService.getAll().subscribe({
      next: brands => {
        this.brands = brands;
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
    if (this.brandForm.invalid) {
      this.brandForm.markAllAsTouched();
      return;
    }

    const formValue = this.brandForm.getRawValue();
    const request = {
      brandName: formValue.brandName.trim(),
      description: formValue.description.trim() || null
    };

    this.loading = true;
    this.errorMessage = '';

    if (this.editingId === null) {
      this.brandService.create(request).subscribe({
        next: () => this.finishOperation(),
        error: error => this.finishOperationWithError(error)
      });
    } else {
      this.brandService.update(this.editingId, {
        ...request,
        isActive: formValue.isActive
      }).subscribe({
        next: () => this.finishOperation(),
        error: error => this.finishOperationWithError(error)
      });
    }
  }

  edit(brand: Brand): void {
    this.editingId = brand.brandId;
    this.brandForm.reset({
      brandName: brand.brandName,
      description: brand.description ?? '',
      isActive: brand.isActive
    });
  }

  cancelEdit(): void {
    this.editingId = null;
    this.brandForm.reset({ brandName: '', description: '', isActive: true });
  }

  delete(brand: Brand): void {
    if (!confirm(`Deactivate brand "${brand.brandName}"?`)) {
      return;
    }

    this.loading = true;
    this.errorMessage = '';
    this.brandService.delete(brand.brandId).subscribe({
      next: () => this.finishOperation(),
      error: error => this.finishOperationWithError(error)
    });
  }

  private finishOperation(): void {
    this.cancelEdit();
    this.loadBrands();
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
    return 'Unable to communicate with the brand API.';
  }
}
