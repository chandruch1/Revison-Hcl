import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Order } from '../../shared/models/order.interface';
import { OrderService } from '../../core/services/order.service';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './orders.html',
  styleUrl: './orders.css'
})
export class Orders implements OnInit {
  orders: Order[] = [];
  errorMessage = '';
  loading = true;
  readonly statuses = ['Pending', 'Confirmed', 'Processing', 'Shipped', 'Delivered'];

  constructor(
    private readonly orderService: OrderService,
    readonly auth: AuthService
  ) {}

  ngOnInit(): void {
    const request = this.auth.isAdmin()
      ? this.orderService.getAllForAdmin()
      : this.orderService.getHistory();
    request.subscribe({
      next: orders => {
        this.orders = orders;
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load orders.';
        this.loading = false;
      }
    });
  }

  cancel(order: Order): void {
    this.orderService.cancel(order.orderId).subscribe({
      next: updated => order.orderStatus = updated.orderStatus,
      error: error => this.errorMessage = error?.error?.detail ?? error?.error?.message ?? 'Unable to cancel the order.'
    });
  }

  updateStatus(order: Order, event: Event): void {
    const select = event.currentTarget;
    if (!(select instanceof HTMLSelectElement)) return;
    const status = select.value;
    if (status === order.orderStatus) return;
    this.orderService.updateStatus(order.orderId, status).subscribe({
      next: updated => order.orderStatus = updated.orderStatus,
      error: error => {
        this.errorMessage = error?.error?.detail ?? error?.error?.message ?? 'Unable to update the order.';
        select.value = order.orderStatus;
      }
    });
  }

  canCancel(order: Order): boolean {
    return !['Shipped', 'Delivered', 'Cancelled'].includes(order.orderStatus);
  }
}
