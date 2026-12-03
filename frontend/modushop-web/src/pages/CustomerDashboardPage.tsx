import { Link } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { authApi, customerApi } from '../api/endpoints';
import { useAuth } from '../auth/AuthContext';
import { ErrorState, LoadingState } from '../components/StateViews';

export function CustomerDashboardPage() {
  const { user } = useAuth();

  const profileQuery = useQuery({
    queryKey: ['customer-dashboard', user?.id],
    enabled: !!user,
    queryFn: async () => {
      let displayUser = user!;
      try {
        displayUser = await authApi.me();
      } catch {
        // keep session user
      }

      let customerNote: string | null = null;
      try {
        const profile = await customerApi.get(displayUser.id);
        customerNote = profile.fullName;
      } catch {
        customerNote = null;
      }

      return { displayUser, customerNote };
    },
  });

  if (!user) {
    return (
      <section className="panel narrow">
        <h1>Customer / مشتری</h1>
        <p className="muted">Sign in to open your dashboard.</p>
        <Link to="/login" className="btn">
          Login
        </Link>
      </section>
    );
  }

  if (profileQuery.isLoading) return <LoadingState />;
  if (profileQuery.isError) return <ErrorState message="Could not load profile." />;

  const { displayUser, customerNote } = profileQuery.data!;

  return (
    <section className="panel">
      <h1>Customer dashboard / پیشخوان مشتری</h1>
      <p className="muted">Profile stub — links to shopping flows.</p>
      <div className="list" style={{ marginTop: '1.25rem' }}>
        <div className="list-row">
          <div>
            <strong>{displayUser.displayName}</strong>
            <p className="muted">{displayUser.email}</p>
            {customerNote && <p className="muted">Customer record: {customerNote}</p>}
          </div>
          <span className="user-chip">{displayUser.roles.join(', ')}</span>
        </div>
      </div>
      <nav className="dashboard-grid" style={{ marginTop: '1.5rem' }}>
        <Link to="/cart" className="panel">
          <h2>Cart</h2>
          <p className="muted">View items and proceed to checkout.</p>
        </Link>
        <Link to="/orders" className="panel">
          <h2>Orders</h2>
          <p className="muted">Track purchases and payment status.</p>
        </Link>
        <Link to="/returns" className="panel">
          <h2>Returns</h2>
          <p className="muted">Request a return for delivered items.</p>
        </Link>
        <Link to="/" className="panel">
          <h2>Catalog</h2>
          <p className="muted">Continue shopping.</p>
        </Link>
      </nav>
    </section>
  );
}