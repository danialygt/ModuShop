import type { FormEvent } from 'react';
import { useState } from 'react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { useMutation } from '@tanstack/react-query';
import { authApi } from '../api/endpoints';
import { ApiError } from '../api/client';
import { useAuth } from '../auth/AuthContext';
import type { Role, User } from '../api/types';

export function LoginPage() {
  const { login } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const from = (location.state as { from?: string } | null)?.from ?? '/';
  const [email, setEmail] = useState('customer@modushop.local');
  const [password, setPassword] = useState('Passw0rd!');
  const [error, setError] = useState<string | null>(null);

  const mutation = useMutation({
    mutationFn: () => authApi.login(email, password),
    onSuccess: (data) => {
      login(data.user, data.accessToken);
      navigate(from, { replace: true });
    },
    onError: (err) => {
      // Demo fallback when API is not running yet.
      if (err instanceof ApiError && (err.status === 0 || err.status >= 500 || err.status === 404)) {
        const demoUser: User = {
          id: 'demo-customer',
          email,
          displayName: email.split('@')[0] || 'Customer',
          roles: ['Customer'],
        };
        login(demoUser, 'demo-token');
        navigate(from, { replace: true });
        return;
      }
      setError(err instanceof Error ? err.message : 'Login failed');
    },
  });

  function onSubmit(e: FormEvent) {
    e.preventDefault();
    setError(null);
    mutation.mutate();
  }

  function demoLogin(role: Role) {
    const demoUser: User = {
      id: `demo-${role.toLowerCase()}`,
      email: `${role.toLowerCase()}@modushop.local`,
      displayName: role,
      roles: [role],
    };
    login(demoUser, `demo-${role.toLowerCase()}`);
    navigate(role === 'Seller' ? '/seller' : role === 'Admin' ? '/admin' : '/', { replace: true });
  }

  return (
    <section className="panel narrow">
      <h1>Login / ورود</h1>
      <p className="muted">Sign in to continue checkout and orders.</p>
      <form className="form" onSubmit={onSubmit}>
        <label>
          Email
          <input value={email} onChange={(e) => setEmail(e.target.value)} type="email" required />
        </label>
        <label>
          Password
          <input
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            type="password"
            required
          />
        </label>
        {error && <p className="form-error">{error}</p>}
        <button className="btn" type="submit" disabled={mutation.isPending}>
          {mutation.isPending ? 'Signing in…' : 'Sign in'}
        </button>
      </form>
      <div className="demo-row">
        <button type="button" className="btn ghost" onClick={() => demoLogin('Customer')}>
          Demo Customer
        </button>
        <button type="button" className="btn ghost" onClick={() => demoLogin('Seller')}>
          Demo Seller
        </button>
        <button type="button" className="btn ghost" onClick={() => demoLogin('Admin')}>
          Demo Admin
        </button>
      </div>
      <p>
        No account? <Link to="/register">Register / ثبت‌نام</Link>
      </p>
    </section>
  );
}
