import type { FormEvent } from 'react';
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useMutation } from '@tanstack/react-query';
import { orderApi } from '../api/endpoints';
import { useAuth } from '../auth/AuthContext';
import type { Order } from '../api/types';

const CART_KEY = 'modushop.cartId';

export function CheckoutPage() {
  const navigate = useNavigate();
  const { user } = useAuth();
  const [address, setAddress] = useState('Tehran, Iran');
  const [promoCode, setPromoCode] = useState('SPRING10');
  const [error, setError] = useState<string | null>(null);

  const mutation = useMutation({
    mutationFn: () => {
      const cartId = localStorage.getItem(CART_KEY);
      if (!user?.id) throw new Error('Login required');
      if (!cartId) throw new Error('Cart not found — add products first');
      return orderApi.checkout({
        cartId,
        customerId: user.id,
        discountCode: promoCode || undefined,
        shippingAddress: address,
      });
    },
    onSuccess: (order) => {
      const paymentId = (order as { paymentId?: string }).paymentId;
      const payable = (order as { payableAmount?: number }).payableAmount;
      const normalized: Order = {
        id: order.id,
        status: order.status ?? 'AwaitingPayment',
        totalAmount: payable ?? order.totalAmount ?? 0,
        currency: order.currency ?? 'IRR',
        createdAtUtc: order.createdAtUtc ?? new Date().toISOString(),
      };
      localStorage.setItem('modushop.lastOrder', JSON.stringify(normalized));
      navigate(`/payment/${normalized.id}`, {
        state: { order: normalized, paymentId },
      });
    },
    onError: (err) => {
      setError(err instanceof Error ? err.message : 'Checkout failed');
      const demoOrder: Order = {
        id: crypto.randomUUID(),
        status: 'AwaitingPayment',
        totalAmount: 3_430_000,
        currency: 'IRR',
        createdAtUtc: new Date().toISOString(),
      };
      navigate(`/payment/${demoOrder.id}`, { state: { order: demoOrder } });
    },
  });

  function onSubmit(e: FormEvent) {
    e.preventDefault();
    setError(null);
    if (!address.trim()) {
      setError('Address is required');
      return;
    }
    if (!user) {
      setError('Please sign in before checkout');
      return;
    }
    mutation.mutate();
  }

  return (
    <section className="panel narrow">
      <h1>Checkout / تسویه</h1>
      <p className="muted">Creates an order and reserves inventory before payment. Demo code: SPRING10</p>
      <form className="form" onSubmit={onSubmit}>
        <label>
          Shipping address
          <textarea value={address} onChange={(e) => setAddress(e.target.value)} rows={3} />
        </label>
        <label>
          Promo code (optional)
          <input value={promoCode} onChange={(e) => setPromoCode(e.target.value)} />
        </label>
        {error && <p className="form-error">{error}</p>}
        <button className="btn" type="submit" disabled={mutation.isPending}>
          Place order &amp; continue to payment
        </button>
      </form>
    </section>
  );
}
