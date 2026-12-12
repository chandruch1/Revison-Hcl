import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment.development';
import { Cart, CheckoutRequest, Order } from '../../shared/models/order.interface';

@Injectable({ providedIn: 'root' })
export class OrderService {
  private readonly baseUrl = `${environment.apiUrl}/api`;

  constructor(private readonly http: HttpClient) {}

  getCart(): Observable<Cart> {
    return this.http.get<Cart>(`${this.baseUrl}/cart`);
  }

  addToCart(productId: number, quantity = 1): Observable<Cart> {
    return this.http.post<Cart>(`${this.baseUrl}/cart/items`, { productId, quantity });
  }

  updateCartItem(productId: number, quantity: number): Observable<Cart> {
    return this.http.post<Cart>(`${this.baseUrl}/cart/items`, { productId, quantity });
  }

  removeCartItem(productId: number): Observable<Cart> {
    return this.http.delete<Cart>(`${this.baseUrl}/cart/items/${productId}`);
  }

  checkout(request: CheckoutRequest): Observable<Order> {
    return this.http.post<Order>(`${this.baseUrl}/orders/checkout`, request);
  }

  getHistory(): Observable<Order[]> {
    return this.http.get<Order[]>(`${this.baseUrl}/orders`);
  }

  getAllForAdmin(): Observable<Order[]> {
    return this.http.get<Order[]>(`${this.baseUrl}/orders/admin`);
  }

  updateStatus(id: number, orderStatus: string): Observable<Order> {
    return this.http.patch<Order>(`${this.baseUrl}/orders/${id}/status`, { orderStatus });
  }

  getById(id: number): Observable<Order> {
    return this.http.get<Order>(`${this.baseUrl}/orders/${id}`);
  }

  cancel(id: number): Observable<Order> {
    return this.http.post<Order>(`${this.baseUrl}/orders/${id}/cancel`, {});
  }
}
