import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Cart, Order } from '../../shared/models/order.interface';
import { OrderService } from '../../core/services/order.service';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './checkout.html',
  styleUrl: './checkout.css'
})
export class Checkout implements OnInit {
  cart: Cart | null = null;
  confirmation: Order | null = null;
  errorMessage = '';
  readonly checkoutForm = new FormGroup({
    deliveryAddress: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(10), Validators.maxLength(500)]
    }),
    paymentMethod: new FormControl<'Card' | 'Cash' | 'UPI'>('Card', { nonNullable: true })
  });

  constructor(private readonly orderService: OrderService) {}

  ngOnInit(): void {
    this.orderService.getCart().subscribe({
      next: cart => this.cart = cart,
      error: () => this.errorMessage = 'Unable to load the shopping cart.'
    });
  }

  placeOrder(): void {
    if (this.checkoutForm.invalid) {
      this.checkoutForm.markAllAsTouched();
      return;
    }
    const value = this.checkoutForm.getRawValue();
    this.errorMessage = '';
    this.orderService.checkout({
      deliveryAddress: value.deliveryAddress.trim(),
      paymentMethod: value.paymentMethod
    }).subscribe({
      next: order => this.confirmation = order,
      error: error => this.errorMessage = error?.error?.detail ?? error?.error?.message ?? 'Checkout failed.'
    });
  }

  updateQuantity(productId: number, quantity: number): void {
    if (quantity < 1) return;
    this.orderService.updateCartItem(productId, quantity).subscribe({
      next: cart => this.cart = cart,
      error: error => this.errorMessage = error?.error?.detail ?? error?.error?.message ?? 'Unable to update cart.'
    });
  }

  removeItem(productId: number): void {
    this.orderService.removeCartItem(productId).subscribe({
      next: cart => this.cart = cart,
      error: error => this.errorMessage = error?.error?.detail ?? error?.error?.message ?? 'Unable to remove cart item.'
    });
  }
}
