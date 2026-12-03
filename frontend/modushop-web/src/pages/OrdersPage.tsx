import { useQuery } from '@tanstack/react-query';
import { orderApi } from '../api/endpoints';
import { EmptyState, ErrorState, LoadingState } from '../components/StateViews';
import type { Order } from '../api/types';

const DEMO_ORDERS: Order[] = [
  {
    id: 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa',
    status: 'Paid',
    totalAmount: 3_430_000,
    currency: 'IRR',
    createdAtUtc: new Date().toISOString(),
  },
];

export function OrdersPage() {
  const query = useQuery({
    queryKey: ['orders'],
    queryFn: async () => {
      try {
        return await orderApi.list();
      } catch {
        return DEMO_ORDERS;
      }
    },
  });

  if (query.isLoading) return <LoadingState />;
  if (query.isError) return <ErrorState />;

  const orders = query.data ?? [];
  if (orders.length === 0) return <EmptyState message="No orders yet / سفارشی ثبت نشده." />;

  return (
    <section className="panel">
      <h1>Orders / سفارش‌ها</h1>
      <ul className="list">
        {orders.map((order) => (
          <li key={order.id} className="list-row">
            <div>
              <strong>{order.id.slice(0, 8)}…</strong>
              <p className="muted">{new Date(order.createdAtUtc).toLocaleString()}</p>
            </div>
            <div className="order-meta">
              <span className={`badge status-${order.status.toLowerCase()}`}>{order.status}</span>
              <strong>
                {order.totalAmount.toLocaleString()} {order.currency}
              </strong>
            </div>
          </li>
        ))}
      </ul>
    </section>
  );
}
