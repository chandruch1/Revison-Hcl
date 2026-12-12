import { Routes } from '@angular/router';
import { Home } from './features/home/home';
import { Categories } from './features/categories/categories';
import { Brands } from './features/brands/brands';
import { Products } from './features/products/products';
import { Checkout } from './features/checkout/checkout';
import { Orders } from './features/orders/orders';
import { OrderDetails } from './features/order-details/order-details';
import { Auth } from './features/auth/auth';
import { authGuard, adminGuard } from './core/auth.guard';
import { Dashboard } from './features/dashboard/dashboard';
import { Inventory } from './features/inventory/inventory';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'home',
    pathMatch: 'full'
  },
  {
    path: 'home',
    component: Home
  },
  {
    path: 'categories',
    component: Categories,
    canActivate: [adminGuard]
  },
  {
    path: 'brands',
    component: Brands,
    canActivate: [adminGuard]
  },
  {
    path: 'products',
    component: Products,
    canActivate: [adminGuard]
  },
  {
    path: 'dashboard',
    component: Dashboard,
    canActivate: [adminGuard]
  },
  {
    path: 'inventory',
    component: Inventory,
    canActivate: [adminGuard]
  },
  {
    path: 'checkout',
    component: Checkout,
    canActivate: [authGuard]
  },
  {
    path: 'orders',
    component: Orders,
    canActivate: [authGuard]
  },
  {
    path: 'admin/orders',
    component: Orders,
    canActivate: [adminGuard]
  },
  {
    path: 'orders/:id',
    component: OrderDetails,
    canActivate: [authGuard]
  },
  {
    path: 'login',
    component: Auth
  }
];