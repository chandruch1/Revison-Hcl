import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Order } from '../../shared/models/order.interface';
import { OrderService } from '../../core/services/order.service';

@Component({
  selector: 'app-order-details',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './order-details.html',
  styleUrl: './order-details.css'
})
export class OrderDetails implements OnInit {
  order: Order | null = null;
  errorMessage = '';
  constructor(private readonly route: ActivatedRoute, private readonly orderService: OrderService) {}
  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.orderService.getById(id).subscribe({
      next: order => this.order = order,
      error: () => this.errorMessage = 'Order not found.'
    });
  }
}
