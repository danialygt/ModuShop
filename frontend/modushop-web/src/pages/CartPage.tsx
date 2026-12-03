import { Link } from 'react-router-dom';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { cartApi } from '../api/endpoints';
import { EmptyState, ErrorState, LoadingState } from '../components/StateViews';
import type { Cart } from '../api/types';

const DEMO_CART: Cart = {
  id: 'demo-cart',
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

export function CartPage() {
  const queryClient = useQueryClient();
  const query = useQuery({
    queryKey: ['cart'],
    queryFn: async () => {
      try {
        return await cartApi.get();
      } catch {
        return DEMO_CART;
      }
    },
  });

  const removeMutation = useMutation({
    mutationFn: (productId: string) => cartApi.removeItem(productId),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['cart'] }),
    onError: (_err, productId) => {
      queryClient.setQueryData<Cart>(['cart'], (prev) => {
        if (!prev) return prev;
        const items = prev.items.filter((i) => i.productId !== productId);
        return {
          ...prev,
          items,
          total: items.reduce((sum, i) => sum + i.unitPrice * i.quantity, 0),
        };
      });
    },
  });

  if (query.isLoading) return <LoadingState />;
  if (query.isError) return <ErrorState />;

  const cart = query.data;
  if (!cart || cart.items.length === 0) {
    return (
      <EmptyState message="Cart is empty / سبد خرید خالی است." />
    );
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
            <button
              type="button"
              className="btn ghost"
              onClick={() => removeMutation.mutate(item.productId)}
            >
              Remove
            </button>
          </li>
        ))}
      </ul>
      <p className="total">
        Total: {cart.total.toLocaleString()} {cart.currency}
      </p>
    </section>
  );
}
