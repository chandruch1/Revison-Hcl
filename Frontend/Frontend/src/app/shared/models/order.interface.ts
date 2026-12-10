export interface CartItem {
  cartItemId: number;
  productId: number;
  productName: string;
  unitPrice: number;
  quantity: number;
  lineTotal: number;
}

export interface Cart {
  cartId: number;
  items: CartItem[];
  totalAmount: number;
}

export interface OrderItem {
  orderItemId: number;
  productId: number;
  productName: string;
  quantity: number;
  unitPrice: number;
  lineTotal: number;
}

export interface OrderPayment {
  paymentId: number;
  paymentMethod: string;
  amount: number;
  paymentStatus: string;
}

export interface Order {
  orderId: number;
  orderDate: string;
  totalAmount: number;
  orderStatus: string;
  deliveryAddress: string;
  items: OrderItem[];
  payment: OrderPayment | null;
}

export interface CheckoutRequest {
  deliveryAddress: string;
  paymentMethod: 'Card' | 'Cash' | 'UPI';
}
