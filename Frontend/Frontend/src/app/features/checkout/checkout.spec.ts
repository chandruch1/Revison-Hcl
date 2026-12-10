import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Checkout } from './checkout';

describe('Checkout', () => {
  let fixture: ComponentFixture<Checkout>;
  let http: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Checkout],
      providers: [provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();
    fixture = TestBed.createComponent(Checkout);
    http = TestBed.inject(HttpTestingController);
    fixture.detectChanges();
  });

  it('validates delivery address', () => {
    const component = fixture.componentInstance;
    component.placeOrder();
    expect(component.checkoutForm.invalid).toBe(true);
  });

  it('loads cart and submits checkout', () => {
    const component = fixture.componentInstance;
    const cartRequest = http.expectOne(req => req.url.endsWith('/api/cart'));
    cartRequest.flush({ cartId: 1, items: [
      { cartItemId: 1, productId: 1, productName: 'Test', unitPrice: 10, quantity: 2, lineTotal: 20 }
    ], totalAmount: 20 });

    component.checkoutForm.patchValue({ deliveryAddress: '123 Complete Delivery Road', paymentMethod: 'Card' });
    component.placeOrder();
    const checkoutRequest = http.expectOne(req => req.url.endsWith('/api/orders/checkout'));
    checkoutRequest.flush({
      orderId: 1, orderDate: '2026-12-10T00:00:00Z', totalAmount: 20,
      orderStatus: 'Confirmed', deliveryAddress: '123 Complete Delivery Road',
      items: [], payment: { paymentId: 1, paymentMethod: 'Card', amount: 20, paymentStatus: 'Paid' }
    });
    expect(component.confirmation?.orderId).toBe(1);
  });
});
