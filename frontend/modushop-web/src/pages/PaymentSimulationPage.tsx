import { useState } from 'react';
import { useLocation, useNavigate, useParams } from 'react-router-dom';
import { useMutation } from '@tanstack/react-query';
import { paymentApi } from '../api/endpoints';
import type { Order } from '../api/types';

const LAST_ORDER_KEY = 'modushop.lastOrder';

export function PaymentSimulationPage() {
  const { orderId = '' } = useParams();
  const location = useLocation();
  const navigate = useNavigate();
  const state = location.state as { order?: Order; paymentId?: string } | null;
  const [paymentId, setPaymentId] = useState<string | null>(state?.paymentId ?? null);
  const [status, setStatus] = useState<string>(
    state?.paymentId
      ? `Checkout created payment ${state.paymentId} for order ${state.order?.id ?? orderId}`
      : 'Ready to initiate payment gateway simulation.',
  );

  const initiate = useMutation({
    mutationFn: () => paymentApi.initiate(state?.order?.id ?? orderId),
    onSuccess: (session) => {
      setPaymentId(session.paymentId);
      setStatus(`Payment ${session.paymentId} created for order ${session.orderId}`);
    },
    onError: () => {
      const demoId = crypto.randomUUID();
      setPaymentId(demoId);
      setStatus(`Demo payment ${demoId} ready (API offline).`);
    },
  });

  const simulate = useMutation({
    mutationFn: (success: boolean) => {
      if (!paymentId) throw new Error('No payment session');
      return paymentApi.simulate(paymentId, success);
    },
    onSuccess: (_data, success) => {
      const order: Order = state?.order ?? {
        id: orderId,
        status: success ? 'Paid' : 'Cancelled',
        totalAmount: 0,
        currency: 'IRR',
        createdAtUtc: new Date().toISOString(),
      };
      localStorage.setItem(
        LAST_ORDER_KEY,
        JSON.stringify({ ...order, status: success ? 'Paid' : 'Cancelled' }),
      );
      navigate('/orders');
    },
    onError: (_err, success) => {
      setStatus(success ? 'Demo: payment succeeded' : 'Demo: payment failed — inventory should release');
      navigate('/orders');
    },
  });

  return (
    <section className="panel narrow">
      <h1>Payment Simulation / شبیه‌سازی پرداخت</h1>
      <p className="muted">Order / Payment ref: {orderId}</p>
      <p>{status}</p>
      <div className="demo-row">
        <button
          type="button"
          className="btn"
          disabled={initiate.isPending || !!paymentId}
          onClick={() => initiate.mutate()}
        >
          Initiate payment
        </button>
        <button
          type="button"
          className="btn"
          disabled={!paymentId || simulate.isPending}
          onClick={() => simulate.mutate(true)}
        >
          Simulate success
        </button>
        <button
          type="button"
          className="btn ghost"
          disabled={!paymentId || simulate.isPending}
          onClick={() => simulate.mutate(false)}
        >
          Simulate failure
        </button>
      </div>
    </section>
  );
}
