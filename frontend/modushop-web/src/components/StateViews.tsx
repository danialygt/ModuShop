type Props = { message?: string };

export function LoadingState({ message = 'Loading… / در حال بارگذاری' }: Props) {
  return (
    <div className="state state-loading" role="status">
      <div className="spinner" aria-hidden />
      <p>{message}</p>
    </div>
  );
}

export function ErrorState({ message = 'Something went wrong. / خطایی رخ داد.' }: Props) {
  return (
    <div className="state state-error" role="alert">
      <p>{message}</p>
    </div>
  );
}

export function EmptyState({ message = 'Nothing here yet. / موردی یافت نشد.' }: Props) {
  return (
    <div className="state state-empty">
      <p>{message}</p>
    </div>
  );
}
