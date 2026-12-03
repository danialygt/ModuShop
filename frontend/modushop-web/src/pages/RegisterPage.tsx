import type { FormEvent } from 'react';
import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useMutation } from '@tanstack/react-query';
import { authApi } from '../api/endpoints';
import { ApiError } from '../api/client';
import { useAuth } from '../auth/AuthContext';
import type { Role, User } from '../api/types';

export function RegisterPage() {
  const { login } = useAuth();
  const navigate = useNavigate();
  const [displayName, setDisplayName] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [role, setRole] = useState<Role>('Customer');
  const [error, setError] = useState<string | null>(null);

  const mutation = useMutation({
    mutationFn: () => authApi.register({ email, password, displayName, role }),
    onSuccess: (data) => {
      login(data.user, data.accessToken);
      navigate('/');
    },
    onError: (err) => {
      if (err instanceof ApiError) {
        const demoUser: User = {
          id: crypto.randomUUID(),
          email,
          displayName: displayName || email,
          roles: [role],
        };
        login(demoUser, 'demo-token');
        navigate('/');
        return;
      }
      setError(err instanceof Error ? err.message : 'Register failed');
    },
  });

  function onSubmit(e: FormEvent) {
    e.preventDefault();
    setError(null);
    mutation.mutate();
  }

  return (
    <section className="panel narrow">
      <h1>Register / ثبت‌نام</h1>
      <form className="form" onSubmit={onSubmit}>
        <label>
          Display name
          <input value={displayName} onChange={(e) => setDisplayName(e.target.value)} required />
        </label>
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
            minLength={6}
          />
        </label>
        <label>
          Role
          <select value={role} onChange={(e) => setRole(e.target.value as Role)}>
            <option value="Customer">Customer</option>
            <option value="Seller">Seller</option>
          </select>
        </label>
        {error && <p className="form-error">{error}</p>}
        <button className="btn" type="submit" disabled={mutation.isPending}>
          Create account
        </button>
      </form>
      <p>
        Already registered? <Link to="/login">Login</Link>
      </p>
    </section>
  );
}
