import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CategoryService } from '../../core/services/category.service';
import { Category } from '../../shared/models/category.interface';

@Component({
  selector: 'app-categories',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './categories.html',
  styleUrl: './categories.css'
})
export class Categories implements OnInit {
  categories: Category[] = [];
  loading = false;
  errorMessage = '';
  editingId: number | null = null;

  readonly categoryForm = new FormGroup({
    categoryName: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(100)]
    }),
    description: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(500)]
    }),
    isActive: new FormControl(true, { nonNullable: true })
  });

  constructor(
    private readonly categoryService: CategoryService,
    private readonly changeDetector: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.loading = true;
    this.errorMessage = '';
    this.categoryService.getAll().subscribe({
      next: categories => {
        this.categories = categories;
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
    if (this.categoryForm.invalid) {
      this.categoryForm.markAllAsTouched();
      return;
    }

    const formValue = this.categoryForm.getRawValue();
    const request = {
      categoryName: formValue.categoryName.trim(),
      description: formValue.description.trim() || null
    };

    this.loading = true;
    this.errorMessage = '';

    if (this.editingId === null) {
      this.categoryService.create(request).subscribe({
        next: () => this.finishOperation(),
        error: error => this.finishOperationWithError(error)
      });
    } else {
      this.categoryService.update(this.editingId, {
        ...request,
        isActive: formValue.isActive
      }).subscribe({
        next: () => this.finishOperation(),
        error: error => this.finishOperationWithError(error)
      });
    }
  }

  edit(category: Category): void {
    this.editingId = category.categoryId;
    this.categoryForm.reset({
      categoryName: category.categoryName,
      description: category.description ?? '',
      isActive: category.isActive
    });
  }

  cancelEdit(): void {
    this.editingId = null;
    this.categoryForm.reset({
      categoryName: '',
      description: '',
      isActive: true
    });
  }

  delete(category: Category): void {
    if (!confirm(`Deactivate category "${category.categoryName}"?`)) {
      return;
    }

    this.loading = true;
    this.errorMessage = '';
    this.categoryService.delete(category.categoryId).subscribe({
      next: () => this.finishOperation(),
      error: error => this.finishOperationWithError(error)
    });
  }

  private finishOperation(): void {
    this.cancelEdit();
    this.loadCategories();
  }

  private finishOperationWithError(error: unknown): void {
    this.loading = false;
    this.errorMessage = this.getErrorMessage(error);
    this.changeDetector.markForCheck();
  }

  private getErrorMessage(error: unknown): string {
    if (typeof error === 'object' && error !== null && 'error' in error) {
      const apiError = (error as { error?: { message?: string } }).error;
      if (apiError?.message) {
        return apiError.message;
      }
    }
    return 'Unable to communicate with the category API.';
  }
}
