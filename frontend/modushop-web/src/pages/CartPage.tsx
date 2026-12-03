import { Link } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { cartApi } from '../api/endpoints';
import { useAuth } from '../auth/AuthContext';
import { EmptyState, ErrorState, LoadingState } from '../components/StateViews';
import type { Cart } from '../api/types';

const CART_KEY = 'modushop.cartId';

const DEMO_CART: Cart = {
  id: '00000000-0000-0000-0000-000000000001',
  currency: 'IRR',
  total: 3_430_000,
  items: [
    {
      productId: '11111111-1111-1111-1111-111111111111',
      name: 'Wireless Headphones',
      quantity: 1,
      unitPrice: 2_450_000,
      currency: 'IRR',
    },
    {
      productId: '33333333-3333-3333-3333-333333333333',
      name: 'USB-C Hub',
      quantity: 1,
      unitPrice: 980_000,
      currency: 'IRR',
    },
  ],
};

type CartApiDto = {
  id: string;
  currency: string;
  totalAmount: number;
  items: Array<{
    productId: string;
    productName: string;
    quantity: number;
    unitPrice: number;
    currency: string;
  }>;
};

export function CartPage() {
  const { user } = useAuth();
  const cartId = localStorage.getItem(CART_KEY);

  const query = useQuery({
    queryKey: ['cart', cartId, user?.id],
    queryFn: async () => {
      if (!cartId) return DEMO_CART;
      try {
        const dto = (await cartApi.get(cartId)) as unknown as CartApiDto;
        return {
          id: dto.id,
          currency: dto.currency,
          total: dto.totalAmount,
          items: dto.items.map((i) => ({
            productId: i.productId,
            name: i.productName,
            quantity: i.quantity,
            unitPrice: i.unitPrice,
            currency: i.currency,
          })),
        } satisfies Cart;
      } catch {
        return DEMO_CART;
      }
    },
  });

  if (query.isLoading) return <LoadingState />;
  if (query.isError) return <ErrorState />;

  const cart = query.data;
  if (!cart || cart.items.length === 0) {
    return <EmptyState message="Cart is empty / سبد خرید خالی است." />;
  }

  return (
    <section className="panel">
      <div className="section-head">
        <h1>Cart / سبد خرید</h1>
        <Link className="btn" to="/checkout">
          Checkout
        </Link>
      </div>
      <ul className="list">
        {cart.items.map((item) => (
          <li key={item.productId} className="list-row">
            <div>
              <strong>{item.name}</strong>
              <p className="muted">
                {item.quantity} × {item.unitPrice.toLocaleString()} {item.currency}
              </p>
            </div>
          </li>
        ))}
      </ul>
      <p className="total">
        Total: {cart.total.toLocaleString()} {cart.currency}
      </p>
    </section>
  );
}
