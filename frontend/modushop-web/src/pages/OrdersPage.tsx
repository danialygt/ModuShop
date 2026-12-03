import { useQuery } from '@tanstack/react-query';
import { EmptyState, ErrorState, LoadingState } from '../components/StateViews';
import type { Order } from '../api/types';

const LAST_ORDER_KEY = 'modushop.lastOrder';

export function OrdersPage() {
  const query = useQuery({
    queryKey: ['orders'],
    queryFn: async () => {
      const raw = localStorage.getItem(LAST_ORDER_KEY);
      if (!raw) return [] as Order[];
      try {
        return [JSON.parse(raw) as Order];
      } catch {
        return [] as Order[];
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
