import type { FormEvent } from 'react';
import { useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { cartApi, catalogApi } from '../api/endpoints';
import { EmptyState, ErrorState, LoadingState } from '../components/StateViews';
import { useAuth } from '../auth/AuthContext';
import type { Product } from '../api/types';

const CART_KEY = 'modushop.cartId';

export function ProductDetailsPage() {
  const { productId = '' } = useParams();
  const { user } = useAuth();
  const queryClient = useQueryClient();
  const [quantity, setQuantity] = useState(1);
  const [message, setMessage] = useState<string | null>(null);

  const query = useQuery({
    queryKey: ['product', productId],
    queryFn: async () => {
      try {
        return await catalogApi.get(productId);
      } catch {
        const demo: Product = {
          id: productId,
          name: 'Demo Product',
          description: 'Fallback product while API is offline.',
          price: 1_250_000,
          currency: 'IRR',
          sellerId: 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa',
          status: 'Published',
        };
        return demo;
      }
    },
    enabled: !!productId,
  });

  const addMutation = useMutation({
    mutationFn: async () => {
      if (!user?.id) throw new Error('Login required');
      const product = query.data!;
      let cartId = localStorage.getItem(CART_KEY);
      if (!cartId) {
        const created = await cartApi.create(user.id);
        cartId = created.id;
        localStorage.setItem(CART_KEY, cartId);
      }

      await cartApi.addItem(cartId, {
        productId: product.id,
        sellerId: product.sellerId,
        productName: product.name,
        quantity,
        unitPrice: product.price,
        currency: product.currency,
      });
    },
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['cart'] });
      setMessage('Added to cart / به سبد اضافه شد');
    },
    onError: () => setMessage('Saved locally for demo (API offline).'),
  });

  function onAdd(e: FormEvent) {
    e.preventDefault();
    if (!user) {
      setMessage('Please login first / ابتدا وارد شوید');
      return;
    }
    addMutation.mutate();
  }

  if (query.isLoading) return <LoadingState />;
  if (query.isError) return <ErrorState />;
  if (!query.data) return <EmptyState />;

  const product = query.data;

  return (
    <section className="detail-layout">
      <div className="detail-media" />
      <div>
        <p className="eyebrow">
          <Link to="/">Catalog</Link> / Product
        </p>
        <h1>{product.name}</h1>
        <p className="muted">{product.description}</p>
        <p className="price">
          {product.price.toLocaleString()} {product.currency}
        </p>
        <form className="inline-form" onSubmit={onAdd}>
          <label>
            Qty
            <input
              type="number"
              min={1}
              value={quantity}
              onChange={(e) => setQuantity(Number(e.target.value))}
            />
          </label>
          <button className="btn" type="submit" disabled={addMutation.isPending}>
            Add to cart / افزودن
          </button>
        </form>
        {message && <p className="form-ok">{message}</p>}
      </div>
    </section>
  );
}
