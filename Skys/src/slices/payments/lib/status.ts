export type StatusMeta = {
  label: string;
  className: string;
  dotClassName: string;
};

const statusMap: Record<string, StatusMeta> = {
  paid: {
    label: 'Pagado',
    className: 'border-emerald-400/30 bg-emerald-400/15 text-emerald-200',
    dotClassName: 'bg-emerald-400',
  },
  pending: {
    label: 'Pendiente',
    className: 'border-amber-400/30 bg-amber-400/15 text-amber-200',
    dotClassName: 'bg-amber-400',
  },
  failed: {
    label: 'Fallido',
    className: 'border-rose-400/30 bg-rose-400/10 text-rose-200',
    dotClassName: 'bg-rose-400',
  },
  canceled: {
    label: 'Cancelado',
    className: 'border-white/15 bg-white/5 text-muted',
    dotClassName: 'bg-muted',
  },
  refunded: {
    label: 'Reembolsado',
    className: 'border-sky-400/30 bg-sky-400/15 text-sky-200',
    dotClassName: 'bg-sky-400',
  },
};

export function statusFor(status: string): StatusMeta {
  return statusMap[status.toLowerCase()] ?? {
    label: status,
    className: 'border-white/15 bg-white/5 text-muted',
    dotClassName: 'bg-muted',
  };
}
