export type Role = 'Customer' | 'Seller' | 'Admin' | 'Support';

export type User = {
  id: string;
  email: string;
  displayName: string;
  roles: Role[];
};

export type Product = {
  id: string;
  name: string;
  description?: string;
  price: number;
  currency: string;
  sellerId: string;
  status: string;
  imageUrl?: string;
};

export type CartItem = {
  productId: string;
  name: string;
  quantity: number;
  unitPrice: number;
  currency: string;
};

export type Cart = {
  id: string;
  items: CartItem[];
  total: number;
  currency: string;
};

export type Order = {
  id: string;
  status: string;
  totalAmount: number;
  currency: string;
  createdAtUtc: string;
};

export type PaymentSession = {
  paymentId: string;
  orderId: string;
  amount: number;
  currency: string;
  redirectUrl?: string;
};

export type OrderItemDetails = {
  productId: string;
  sellerId: string;
  productName: string;
  quantity: number;
  unitPrice: number;
  currency: string;
};

export type OrderDetails = Order & {
  customerId: string;
  items?: OrderItemDetails[];
  placedAtUtc?: string;
};

export type CustomerProfile = {
  id: string;
  userId: string;
  fullName: string;
  email: string;
  phone?: string;
  createdAtUtc: string;
};

export type ReturnRequestLine = {
  productId: string;
  quantity: number;
  unitPrice: number;
  currency: string;
};
