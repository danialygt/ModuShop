import type { FormEvent } from 'react';
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useMutation } from '@tanstack/react-query';
import { orderApi } from '../api/endpoints';
import type { Order } from '../api/types';

export function CheckoutPage() {
  const navigate = useNavigate();
  const [address, setAddress] = useState('Tehran, Iran');
  const [promoCode, setPromoCode] = useState('');
  const [error, setError] = useState<string | null>(null);

  const mutation = useMutation({
    mutationFn: () => orderApi.checkout({ shippingAddress: address, promoCode: promoCode || undefined }),
    onSuccess: (order) => navigate(`/payment/${order.id}`),
    onError: () => {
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
    mutation.mutate();
  }

  return (
    <section className="panel narrow">
      <h1>Checkout / تسویه</h1>
      <p className="muted">Creates an order and reserves inventory before payment.</p>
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
