import { apiFetch } from './client';
import type {
  Cart,
  CustomerProfile,
  Order,
  OrderDetails,
  PaymentSession,
  Product,
  ReturnRequestLine,
  User,
} from './types';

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
  list: (search?: string) => {
    const q = search?.trim();
    const qs = q ? `?search=${encodeURIComponent(q)}` : '';
    return apiFetch<Product[]>(`/api/catalog/products${qs}`);
  },
  get: (id: string) => apiFetch<Product>(`/api/catalog/products/${id}`),
};

export const cartApi = {
  create: (customerId: string) =>
    apiFetch<{ id: string }>('/api/cart/', {
      method: 'POST',
      body: JSON.stringify({ customerId }),
    }),
  get: (cartId: string) => apiFetch<Cart>(`/api/cart/${cartId}`),
  addItem: (
    cartId: string,
    payload: {
      productId: string;
      sellerId: string;
      productName: string;
      quantity: number;
      unitPrice: number;
      currency: string;
    },
  ) =>
    apiFetch<void>(`/api/cart/${cartId}/items`, {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
};

export const orderApi = {
  checkout: (payload: {
    cartId: string;
    customerId: string;
    discountCode?: string;
    promoCode?: string;
    shippingAddress?: string;
  }) =>
    apiFetch<Order & { paymentId?: string; payableAmount?: number }>('/api/orders/checkout', {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
  get: (id: string) => apiFetch<Order>(`/api/orders/${id}`),
  listByCustomer: (customerId: string) =>
    apiFetch<OrderDetails[]>(`/api/orders/customer/${encodeURIComponent(customerId)}`),
};

export const returnApi = {
  request: (payload: {
    orderId: string;
    customerId: string;
    reason: string;
    lines: ReturnRequestLine[];
  }) =>
    apiFetch<{ id: string }>('/api/return/', {
      method: 'POST',
      body: JSON.stringify(payload),
    }),
};

export const customerApi = {
  get: (id: string) => apiFetch<CustomerProfile>(`/api/customer/${encodeURIComponent(id)}`),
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
  dailySales: (day: string, currency = 'IRR') =>
    apiFetch<{ dayUtc: string; currency: string; paidOrderCount: number; grossAmount: number }>(
      `/api/reporting/daily-sales?day=${encodeURIComponent(day)}&currency=${encodeURIComponent(currency)}`,
    ),
};
