import { CommonModule } from '@angular/common';
import { Component, computed, OnInit, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { InventoryService } from '../../core/services/inventory.service';
import { InventoryItem } from '../../shared/models/inventory.interface';

@Component({
  selector: 'app-inventory',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './inventory.html',
  styleUrl: './inventory.css'
})
export class Inventory implements OnInit {
  readonly items = signal<InventoryItem[]>([]);
  readonly loading = signal(false);
  readonly errorMessage = signal('');
  readonly successMessage = signal('');
  readonly lowStockCount = computed(() => this.items().filter(i => i.availableStock > 0 && i.availableStock <= i.reorderLevel).length);
  readonly outOfStockCount = computed(() => this.items().filter(i => i.availableStock === 0).length);
  selectedProductId: number | null = null;

  readonly updateForm = new FormGroup({
    availableStock: new FormControl(0, { nonNullable: true, validators: [Validators.required, Validators.min(0)] }),
    reorderLevel: new FormControl(0, { nonNullable: true, validators: [Validators.required, Validators.min(0)] })
  });

  readonly adjustForm = new FormGroup({
    adjustment: new FormControl(0, { nonNullable: true, validators: [Validators.required] })
  });

  constructor(private readonly inventoryService: InventoryService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.errorMessage.set('');
    this.inventoryService.getAll().subscribe({
      next: items => {
        this.items.set(items);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.errorMessage.set('Unable to load inventory.');
      }
    });
  }

  select(item: InventoryItem): void {
    this.selectedProductId = item.productId;
    this.updateForm.reset({ availableStock: item.availableStock, reorderLevel: item.reorderLevel });
    this.adjustForm.reset({ adjustment: 0 });
  }

  update(): void {
    if (!this.selectedProductId || this.updateForm.invalid) {
      this.updateForm.markAllAsTouched();
      return;
    }
    const value = this.updateForm.getRawValue();
    this.inventoryService.update(this.selectedProductId, value).subscribe({
      next: () => this.finishSuccess('Inventory updated successfully.'),
      error: error => this.finishError(error)
    });
  }

  adjust(): void {
    if (!this.selectedProductId || this.adjustForm.invalid) {
      this.adjustForm.markAllAsTouched();
      return;
    }
    const value = this.adjustForm.getRawValue();
    if (value.adjustment === 0) {
      this.errorMessage.set('Adjustment cannot be zero.');
      return;
    }
    this.inventoryService.adjust(this.selectedProductId, value).subscribe({
      next: () => this.finishSuccess('Stock adjusted successfully.'),
      error: error => this.finishError(error)
    });
  }

  private finishSuccess(message: string): void {
    this.successMessage.set(message);
    this.errorMessage.set('');
    this.load();
  }

  private finishError(error: unknown): void {
    if (typeof error === 'object' && error !== null && 'error' in error) {
      const apiError = (error as { error?: { message?: string } }).error;
      if (apiError?.message) this.errorMessage.set(apiError.message);
      else this.errorMessage.set('Inventory operation failed.');
    } else {
      this.errorMessage.set('Inventory operation failed.');
    }
  }
}
