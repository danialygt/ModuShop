import type { FormEvent } from 'react';
import { useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { sellerApi } from '../api/endpoints';
import { EmptyState, ErrorState, LoadingState } from '../components/StateViews';
import type { Product } from '../api/types';

export function SellerDashboardPage() {
  const queryClient = useQueryClient();
  const [name, setName] = useState('');
  const [price, setPrice] = useState(1_000_000);
  const [productId, setProductId] = useState('');
  const [qty, setQty] = useState(10);

  const productsQuery = useQuery({
    queryKey: ['seller-products'],
    queryFn: async () => {
      try {
        return await sellerApi.products();
      } catch {
        const demo: Product[] = [
          {
            id: '11111111-1111-1111-1111-111111111111',
            name: 'Wireless Headphones',
            price: 2_450_000,
            currency: 'IRR',
            sellerId: 'me',
            status: 'Published',
          },
        ];
        return demo;
      }
    },
  });

  const inventoryQuery = useQuery({
    queryKey: ['seller-inventory'],
    queryFn: async () => {
      try {
        return await sellerApi.inventory();
      } catch {
        return [{ productId: '11111111-1111-1111-1111-111111111111', quantityOnHand: 12, quantityReserved: 1 }];
      }
    },
  });

  const createMutation = useMutation({
    mutationFn: () => sellerApi.upsertProduct({ name, price, currency: 'IRR' }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['seller-products'] });
      setName('');
    },
    onError: () => {
      queryClient.setQueryData<Product[]>(['seller-products'], (prev) => [
        ...(prev ?? []),
        {
          id: crypto.randomUUID(),
          name,
          price,
          currency: 'IRR',
          sellerId: 'me',
          status: 'Draft',
        },
      ]);
      setName('');
    },
  });

  const adjustMutation = useMutation({
    mutationFn: () => sellerApi.adjustInventory(productId, qty),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['seller-inventory'] }),
    onError: () => {
      queryClient.setQueryData(['seller-inventory'], [
        { productId, quantityOnHand: qty, quantityReserved: 0 },
      ]);
    },
  });

  function onCreate(e: FormEvent) {
    e.preventDefault();
    createMutation.mutate();
  }

  function onAdjust(e: FormEvent) {
    e.preventDefault();
    adjustMutation.mutate();
  }

  if (productsQuery.isLoading || inventoryQuery.isLoading) return <LoadingState />;
  if (productsQuery.isError || inventoryQuery.isError) return <ErrorState />;

  const products = productsQuery.data ?? [];
  const inventory = inventoryQuery.data ?? [];

  return (
    <section className="dashboard">
      <h1>Seller Dashboard / پنل فروشنده</h1>
      <p className="muted">Manage products and inventory stock levels.</p>

      <div className="dashboard-grid">
        <div className="panel">
          <h2>Products</h2>
          {products.length === 0 ? (
            <EmptyState message="No products yet." />
          ) : (
            <ul className="list">
              {products.map((p) => (
                <li key={p.id} className="list-row">
                  <span>{p.name}</span>
                  <strong>
                    {p.price.toLocaleString()} {p.currency}
                  </strong>
                </li>
              ))}
            </ul>
          )}
          <form className="form" onSubmit={onCreate}>
            <label>
              New product name
              <input value={name} onChange={(e) => setName(e.target.value)} required />
            </label>
            <label>
              Price (IRR)
              <input
                type="number"
                value={price}
                onChange={(e) => setPrice(Number(e.target.value))}
                min={1}
              />
            </label>
            <button className="btn" type="submit">
              Save product
            </button>
          </form>
        </div>

        <div className="panel">
          <h2>Inventory</h2>
          {inventory.length === 0 ? (
            <EmptyState message="No stock rows." />
          ) : (
            <ul className="list">
              {inventory.map((row) => (
                <li key={row.productId} className="list-row">
                  <span>{row.productId.slice(0, 8)}…</span>
                  <span>
                    on-hand {row.quantityOnHand} / reserved {row.quantityReserved}
                  </span>
                </li>
              ))}
            </ul>
          )}
          <form className="form" onSubmit={onAdjust}>
            <label>
              Product id
              <input value={productId} onChange={(e) => setProductId(e.target.value)} required />
            </label>
            <label>
              Quantity on hand
              <input type="number" value={qty} onChange={(e) => setQty(Number(e.target.value))} min={0} />
            </label>
            <button className="btn" type="submit">
              Adjust stock
            </button>
          </form>
        </div>
      </div>
    </section>
  );
}
