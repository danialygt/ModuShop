import { Link, NavLink, Outlet } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';

export function Layout() {
  const { user, logout, hasRole } = useAuth();

  return (
    <div className="app-shell">
      <header className="topbar">
        <Link to="/" className="brand">
          ModuShop
        </Link>
        <nav className="nav">
          <NavLink to="/">Catalog</NavLink>
          {user && <NavLink to="/cart">Cart</NavLink>}
          {user && <NavLink to="/orders">Orders</NavLink>}
          {user && <NavLink to="/returns">Returns</NavLink>}
          {user && hasRole('Customer', 'Admin') && <NavLink to="/customer">Customer</NavLink>}
          {hasRole('Seller') && <NavLink to="/seller">Seller</NavLink>}
          {hasRole('Admin') && <NavLink to="/admin">Admin</NavLink>}
        </nav>
        <div className="auth-actions">
          {user ? (
            <>
              <span className="user-chip">{user.displayName}</span>
              <button type="button" className="btn ghost" onClick={logout}>
                Logout / خروج
              </button>
            </>
          ) : (
            <>
              <NavLink to="/login">Login</NavLink>
              <NavLink to="/register" className="btn">
                Register
              </NavLink>
            </>
          )}
        </div>
      </header>
      <main className="page">
        <Outlet />
      </main>
      <footer className="footer">
        <span>ModuShop educational modular monolith</span>
        <span>API: {import.meta.env.VITE_API_URL ?? 'http://localhost:5088'}</span>
      </footer>
    </div>
  );
}
