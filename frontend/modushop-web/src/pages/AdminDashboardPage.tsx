import { useQuery } from '@tanstack/react-query';
import { adminApi } from '../api/endpoints';
import { ErrorState, LoadingState } from '../components/StateViews';

export function AdminDashboardPage() {
  const day = new Date().toISOString().slice(0, 10);

  const query = useQuery({
    queryKey: ['admin-reports', day],
    queryFn: async () => {
      try {
        const sales = await adminApi.dailySales(day, 'IRR');
        return {
          ordersToday: sales.paidOrderCount,
          gmv: sales.grossAmount,
          currency: sales.currency,
        };
      } catch {
        return { ordersToday: 0, gmv: 0, currency: 'IRR' };
      }
    },
  });

  if (query.isLoading) return <LoadingState />;
  if (query.isError || !query.data) return <ErrorState />;

  const report = query.data;

  return (
    <section className="panel">
      <h1>Admin Dashboard / پنل ادمین</h1>
      <p className="muted">Daily sales projection from Reporting module (`payment.succeeded`).</p>
      <div className="stats">
        <div>
          <span className="muted">Paid orders today</span>
          <strong>{report.ordersToday}</strong>
        </div>
        <div>
          <span className="muted">GMV</span>
          <strong>
            {report.gmv.toLocaleString()} {report.currency}
          </strong>
        </div>
      </div>
    </section>
  );
}
