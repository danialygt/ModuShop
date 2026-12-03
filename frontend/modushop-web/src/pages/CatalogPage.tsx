import type { FormEvent } from 'react';
import { useEffect, useState } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { catalogApi } from '../api/endpoints';
import { EmptyState, ErrorState, LoadingState } from '../components/StateViews';
import type { Product } from '../api/types';

const DEMO_PRODUCTS: Product[] = [
  {
    id: '11111111-1111-1111-1111-111111111111',
    name: 'Wireless Headphones',
    description: 'Noise-cancelling over-ear',
    price: 2_450_000,
    currency: 'IRR',
    sellerId: 'seller-1',
    status: 'Published',
  },
  {
    id: '22222222-2222-2222-2222-222222222222',
    name: 'Mechanical Keyboard',
    description: 'Hot-swap switches',
    price: 3_100_000,
    currency: 'IRR',
    sellerId: 'seller-1',
    status: 'Published',
  },
  {
    id: '33333333-3333-3333-3333-333333333333',
    name: 'USB-C Hub',
    description: '7-in-1 adapter',
    price: 980_000,
    currency: 'IRR',
    sellerId: 'seller-2',
    status: 'Published',
  },
];

function filterDemo(products: Product[], search: string): Product[] {
  const q = search.trim().toLowerCase();
  if (!q) return products;
  return products.filter(
    (p) =>
      p.name.toLowerCase().includes(q) ||
      (p.description?.toLowerCase().includes(q) ?? false),
  );
}

export function CatalogPage() {
  const [searchParams, setSearchParams] = useSearchParams();
  const queryTerm = searchParams.get('q') ?? '';
  const [draft, setDraft] = useState(queryTerm);

  useEffect(() => {
    setDraft(queryTerm);
  }, [queryTerm]);

  const query = useQuery({
    queryKey: ['catalog', queryTerm],
    queryFn: async () => {
      try {
        return await catalogApi.list(queryTerm || undefined);
      } catch {
        return filterDemo(DEMO_PRODUCTS, queryTerm);
      }
    },
  });

  function onSearch(e: FormEvent) {
    e.preventDefault();
    const next = draft.trim();
    if (next) setSearchParams({ q: next });
    else setSearchParams({});
  }

  if (query.isLoading) return <LoadingState />;
  if (query.isError) return <ErrorState message="Failed to load catalog." />;

  const products = query.data ?? [];
  const emptyMessage = queryTerm
    ? `No products match “${queryTerm}”.`
    : 'No products published yet.';

  return (
    <section>
      <div className="section-head">
        <h1>Catalog / کاتالوگ</h1>
        <p className="muted">Browse published products from sellers.</p>
        <form className="form" onSubmit={onSearch} style={{ maxWidth: '28rem', marginTop: '1rem' }}>
          <label>
            Search / جستجو
            <input
              type="search"
              value={draft}
              onChange={(e) => setDraft(e.target.value)}
              placeholder="Headphones, keyboard…"
            />
          </label>
          <button type="submit" className="btn">
            Search
          </button>
        </form>
      </div>
      {products.length === 0 ? (
        <EmptyState message={emptyMessage} />
      ) : (
        <div className="product-grid">
          {products.map((product) => (
            <Link key={product.id} to={`/products/${product.id}`} className="product-tile">
              <div className="product-media" />
              <h2>{product.name}</h2>
              <p className="muted">{product.description}</p>
              <strong>
                {product.price.toLocaleString()} {product.currency}
              </strong>
            </Link>
          ))}
        </div>
      )}
    </section>
  );
}