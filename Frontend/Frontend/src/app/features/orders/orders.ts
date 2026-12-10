import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Order } from '../../shared/models/order.interface';
import { OrderService } from '../../core/services/order.service';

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
  constructor(private readonly orderService: OrderService) {}
  ngOnInit(): void {
    this.orderService.getHistory().subscribe({
      next: orders => this.orders = orders,
      error: () => this.errorMessage = 'Unable to load order history.'
    });
  }
  cancel(order: Order): void {
    this.orderService.cancel(order.orderId).subscribe({
      next: updated => order.orderStatus = updated.orderStatus,
      error: error => this.errorMessage = error?.error?.message ?? 'Unable to cancel the order.'
    });
  }
  canCancel(order: Order): boolean {
    return !['Shipped', 'Delivered', 'Cancelled'].includes(order.orderStatus);
  }
}
