import { apiFetch } from './client';
import type { Cart, Order, PaymentSession, Product, User } from './types';

export const authApi = {
  login: (email: string, password: string) =>
    apiFetch<{ accessToken: string; user: User }>('/api/identity/login', {
      method: 'POST',
      auth: false,
      body: JSON.stringify({ email, password }),
    }),
  register: (payload: { email: string; password: string; displayName: string; role?: string }) =>
    apiFetch<{ accessToken: string; user: User }>('/api/identity/register', {
      method: 'POST',
      auth: false,
      body: JSON.stringify(payload),
    }),
  me: () => apiFetch<User>('/api/identity/me'),
};

export const catalogApi = {
  list: () => apiFetch<Product[]>('/api/catalog/products'),
  get: (id: string) => apiFetch<Product>(`/api/catalog/products/${id}`),
};

export const cartApi = {
  get: () => apiFetch<Cart>('/api/cart'),
  addItem: (productId: string, quantity: number) =>
    apiFetch<Cart>('/api/cart/items', {
      method: 'POST',
      body: JSON.stringify({ productId, quantity }),
    }),
  removeItem: (productId: string) =>
    apiFetch<void>(`/api/cart/items/${productId}`, { method: 'DELETE' }),
};

export const orderApi = {
  checkout: (payload: { shippingAddress: string; promoCode?: string }) =>
    apiFetch<Order>('/api/orders/checkout', {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
  list: () => apiFetch<Order[]>('/api/orders'),
  get: (id: string) => apiFetch<Order>(`/api/orders/${id}`),
};

export const paymentApi = {
  initiate: (orderId: string) =>
    apiFetch<PaymentSession>('/api/payments/initiate', {
      method: 'POST',
      body: JSON.stringify({ orderId }),
    }),
  simulate: (paymentId: string, success: boolean) =>
    apiFetch<Order>(`/api/payments/${paymentId}/simulate`, {
      method: 'POST',
      body: JSON.stringify({ success }),
    }),
};

export const sellerApi = {
  products: () => apiFetch<Product[]>('/api/seller/products'),
  upsertProduct: (payload: Partial<Product> & { name: string; price: number }) =>
    apiFetch<Product>('/api/seller/products', {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
  inventory: () =>
    apiFetch<{ productId: string; quantityOnHand: number; quantityReserved: number }[]>(
      '/api/seller/inventory',
    ),
  adjustInventory: (productId: string, quantityOnHand: number) =>
    apiFetch<void>('/api/seller/inventory', {
      method: 'PUT',
      body: JSON.stringify({ productId, quantityOnHand }),
    }),
};

export const adminApi = {
  reportsStub: () =>
    apiFetch<{ ordersToday: number; gmv: number; currency: string }>('/api/admin/reports/summary'),
};
