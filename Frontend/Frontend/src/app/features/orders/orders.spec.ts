import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { provideRouter } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { OrderService } from '../../core/services/order.service';
import { Orders } from './orders';

describe('Orders', () => {
  let fixture: ComponentFixture<Orders>;

  it('loads admin orders and presents an empty state', async () => {
    const orderService = {
      getAllForAdmin: vi.fn(() => of([])),
      getHistory: vi.fn(() => of([]))
    };
    await TestBed.configureTestingModule({
      imports: [Orders],
      providers: [
        provideRouter([]),
        { provide: AuthService, useValue: { isAdmin: () => true } },
        { provide: OrderService, useValue: orderService }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Orders);
    fixture.detectChanges();
    await fixture.whenStable();

    expect(orderService.getAllForAdmin).toHaveBeenCalledOnce();
    expect(fixture.nativeElement.textContent).toContain('Manage Orders');
    expect(fixture.nativeElement.textContent).toContain('No orders to display.');
  });

  it('loads customer history when the current user is not an administrator', async () => {
    const orderService = {
      getAllForAdmin: vi.fn(() => of([])),
      getHistory: vi.fn(() => of([]))
    };
    await TestBed.configureTestingModule({
      imports: [Orders],
      providers: [
        provideRouter([]),
        { provide: AuthService, useValue: { isAdmin: () => false } },
        { provide: OrderService, useValue: orderService }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Orders);
    fixture.detectChanges();
    await fixture.whenStable();

    expect(orderService.getHistory).toHaveBeenCalledOnce();
    expect(fixture.nativeElement.textContent).toContain('My Orders');
  });
});
