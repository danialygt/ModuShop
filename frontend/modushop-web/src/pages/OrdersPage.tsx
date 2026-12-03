import { Link } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { orderApi } from '../api/endpoints';
import { useAuth } from '../auth/AuthContext';
import { EmptyState, ErrorState, LoadingState } from '../components/StateViews';
import type { Order, OrderDetails } from '../api/types';

export const LAST_ORDER_KEY = 'modushop.lastOrder';

function mapOrderDetails(dto: OrderDetails): Order {
  return {
    id: dto.id,
    status: dto.status,
    totalAmount: dto.totalAmount,
    currency: dto.currency,
    createdAtUtc: dto.placedAtUtc ?? dto.createdAtUtc,
  };
}

function ordersFromLocalStorage(): Order[] {
  const raw = localStorage.getItem(LAST_ORDER_KEY);
  if (!raw) return [];
  try {
    return [JSON.parse(raw) as Order];
  } catch {
    return [];
  }
}

export function OrdersPage() {
  const { user } = useAuth();

  const query = useQuery({
    queryKey: ['orders', user?.id],
    enabled: !!user,
    queryFn: async () => {
      if (!user?.id) return [] as Order[];
      try {
        const list = await orderApi.listByCustomer(user.id);
        if (list.length > 0) return list.map(mapOrderDetails);
      } catch {
        // fall through to local demo order
      }
      return ordersFromLocalStorage();
    },
  });

  if (!user) {
    return (
      <EmptyState message="Sign in to view your orders. / برای مشاهده سفارش‌ها وارد شوید." />
    );
  }

  if (query.isLoading) return <LoadingState />;
  if (query.isError) return <ErrorState />;

  const orders = query.data ?? [];
  if (orders.length === 0) {
    return <EmptyState message="No orders yet / سفارشی ثبت نشده." />;
  }

  return (
    <section className="panel">
      <h1>Orders / سفارش‌ها</h1>
      <p className="muted">
        Loaded from API when available; otherwise your last checkout in this browser.
      </p>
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
      <p className="muted" style={{ marginTop: '1rem' }}>
        Need to send something back?{' '}
        <Link to="/returns">Request a return</Link>
      </p>
    </section>
  );
}