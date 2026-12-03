import { useQuery } from '@tanstack/react-query';
import { adminApi } from '../api/endpoints';
import { ErrorState, LoadingState } from '../components/StateViews';

export function AdminDashboardPage() {
  const query = useQuery({
    queryKey: ['admin-reports'],
    queryFn: async () => {
      try {
        return await adminApi.reportsStub();
      } catch {
        return { ordersToday: 12, gmv: 48_500_000, currency: 'IRR' };
      }
    },
  });

  if (query.isLoading) return <LoadingState />;
  if (query.isError || !query.data) return <ErrorState />;

  const report = query.data;

  return (
    <section className="panel">
      <h1>Admin Dashboard / پنل ادمین</h1>
      <p className="muted">Reports stub — wire Reporting module read models later.</p>
      <div className="stats">
        <div>
          <span className="muted">Orders today</span>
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
