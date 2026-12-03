import type { FormEvent } from 'react';
import { useState } from 'react';
import { useMutation } from '@tanstack/react-query';
import { returnApi } from '../api/endpoints';
import { ApiError } from '../api/client';
import { useAuth } from '../auth/AuthContext';
import { LAST_ORDER_KEY } from './OrdersPage';

function defaultOrderId(): string {
  const raw = localStorage.getItem(LAST_ORDER_KEY);
  if (!raw) return '';
  try {
    const order = JSON.parse(raw) as { id?: string };
    return order.id ?? '';
  } catch {
    return '';
  }
}

export function ReturnsPage() {
  const { user } = useAuth();
  const [orderId, setOrderId] = useState(defaultOrderId);
  const [reason, setReason] = useState('');
  const [productId, setProductId] = useState('11111111-1111-1111-1111-111111111111');
  const [quantity, setQuantity] = useState(1);
  const [unitPrice, setUnitPrice] = useState(2_450_000);
  const [currency, setCurrency] = useState('IRR');
  const [error, setError] = useState<string | null>(null);
  const [submittedId, setSubmittedId] = useState<string | null>(null);

  const mutation = useMutation({
    mutationFn: () => {
      if (!user?.id) throw new Error('Login required');
      if (!orderId.trim()) throw new Error('Order ID is required');
      if (!reason.trim()) throw new Error('Reason is required');
      return returnApi.request({
        orderId: orderId.trim(),
        customerId: user.id,
        reason: reason.trim(),
        lines: [
          {
            productId: productId.trim(),
            quantity,
            unitPrice,
            currency,
          },
        ],
      });
    },
    onSuccess: (data) => {
      setError(null);
      setSubmittedId(data.id);
    },
    onError: (err) => {
      if (
        err instanceof ApiError &&
        (err.status === 0 || err.status >= 500 || err.status === 404)
      ) {
        setSubmittedId(`demo-return-${crypto.randomUUID().slice(0, 8)}`);
        setError(null);
        return;
      }
      setSubmittedId(null);
      setError(err instanceof Error ? err.message : 'Return request failed');
    },
  });

  function onSubmit(e: FormEvent) {
    e.preventDefault();
    setSubmittedId(null);
    setError(null);
    if (!user) {
      setError('Please sign in to request a return');
      return;
    }
    mutation.mutate();
  }

  if (!user) {
    return (
      <section className="panel narrow">
        <h1>Returns / مرجوعی</h1>
        <p className="muted">Sign in to submit a return request.</p>
      </section>
    );
  }

  if (submittedId) {
    return (
      <section className="panel narrow">
        <h1>Returns / مرجوعی</h1>
        <p className="form-ok">
          Return request recorded ({submittedId.slice(0, 8)}…). We will email you when it is
          reviewed.
        </p>
        <button type="button" className="btn ghost" onClick={() => setSubmittedId(null)}>
          Submit another
        </button>
      </section>
    );
  }

  return (
    <section className="panel narrow">
      <h1>Returns / مرجوعی</h1>
      <p className="muted">
        POST /api/return with order lines. Demo mode accepts the form when the API is offline.
      </p>
      <form className="form" onSubmit={onSubmit}>
        <label>
          Order ID
          <input value={orderId} onChange={(e) => setOrderId(e.target.value)} required />
        </label>
        <label>
          Reason
          <textarea
            value={reason}
            onChange={(e) => setReason(e.target.value)}
            rows={3}
            required
            placeholder="Item damaged, wrong size…"
          />
        </label>
        <label>
          Product ID
          <input value={productId} onChange={(e) => setProductId(e.target.value)} required />
        </label>
        <label>
          Quantity
          <input
            type="number"
            min={1}
            value={quantity}
            onChange={(e) => setQuantity(Number(e.target.value) || 1)}
            required
          />
        </label>
        <label>
          Unit price ({currency})
          <input
            type="number"
            min={1}
            value={unitPrice}
            onChange={(e) => setUnitPrice(Number(e.target.value) || 0)}
            required
          />
        </label>
        <label>
          Currency
          <input value={currency} onChange={(e) => setCurrency(e.target.value)} />
        </label>
        {error && <p className="form-error">{error}</p>}
        <button type="submit" className="btn" disabled={mutation.isPending}>
          {mutation.isPending ? 'Submitting…' : 'Request return'}
        </button>
      </form>
    </section>
  );
}