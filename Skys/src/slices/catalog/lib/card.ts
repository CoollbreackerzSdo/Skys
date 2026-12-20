import type { CatalogItem } from '../data/catalog';
import { formatRuntime } from '../../../shared/lib/format';

export function escapeHtml(value: string): string {
  return value
    .replaceAll('&', '&amp;')
    .replaceAll('<', '&lt;')
    .replaceAll('>', '&gt;')
    .replaceAll('"', '&quot;')
    .replaceAll("'", '&#39;');
}

export type CardVariant = 'poster' | 'landscape';

export type CardOptions = {
  rank?: number;
  fluid?: boolean;
  variant?: CardVariant;
};

function landscapeCardMarkup(movie: CatalogItem, width: string): string {
  const genres = movie.genres.slice(0, 3).map(escapeHtml).join(' / ');
  return `
    <a
      href="/title/${movie.id}"
      class="group relative block shrink-0 snap-start ${width}"
      aria-label="${escapeHtml(movie.title)}"
    >
      <div class="overflow-hidden rounded-lg border border-white/[0.08] bg-panel transition duration-300 group-hover:-translate-y-0.5 group-hover:border-brand/50 group-hover:shadow-glow">
        <div data-image-frame data-image-state="loading" class="relative aspect-video overflow-hidden bg-panel-soft">
          <img
            src="${escapeHtml(movie.backdrop)}"
            alt="${escapeHtml(movie.title)}"
            data-image-loading
            loading="lazy"
            decoding="async"
            referrerpolicy="no-referrer"
            class="h-full w-full object-cover transition duration-500 group-hover:brightness-110"
          />
          <span data-image-shimmer aria-hidden="true"></span>
          <div class="absolute inset-0 bg-gradient-to-t from-ink/90 via-ink/10 to-ink/25"></div>
          <span class="absolute left-2.5 top-2.5 inline-flex items-center gap-1.5 rounded-md border border-white/10 bg-ink/75 px-2 py-1 text-[10px] font-bold uppercase tracking-[0.12em] text-white backdrop-blur-sm">
            <span class="h-1.5 w-1.5 rounded-full bg-brand"></span>
            Película
          </span>
          <span class="absolute right-2.5 top-2.5 rounded-md border border-white/10 bg-ink/75 px-2 py-1 text-[10px] font-bold text-white backdrop-blur-sm">
            ${movie.score}%
          </span>
          <div class="absolute inset-x-0 bottom-0 flex items-end justify-between gap-2 p-2.5">
            <span class="rounded-md border border-white/10 bg-ink/80 px-2 py-1 text-[10px] font-semibold text-white/90 backdrop-blur-sm">${movie.year}</span>
            <span class="rounded-md border border-white/10 bg-ink/80 px-2 py-1 text-[10px] font-semibold text-white/90 backdrop-blur-sm">${formatRuntime(movie.runtime)}</span>
          </div>
        </div>
      </div>
      <div class="mt-2.5 px-0.5">
        <h3 class="line-clamp-1 text-[11px] font-bold uppercase tracking-[0.09em] text-white/85 transition group-hover:text-brand sm:text-xs">${escapeHtml(movie.title)}</h3>
        <p class="mt-1 line-clamp-1 text-[11px] text-muted">${genres}</p>
      </div>
    </a>
  `;
}

export function movieCardMarkup(movie: CatalogItem, options: CardOptions = {}): string {
  const rank = options.rank;
  const variant = options.variant ?? 'poster';

  if (variant === 'landscape') {
    const width = options.fluid ? 'w-full' : 'w-[260px] sm:w-[300px] xl:w-[340px]';
    return landscapeCardMarkup(movie, width);
  }

  const width = rank
    ? 'w-[140px] sm:w-[170px] lg:w-[200px]'
    : options.fluid
      ? 'w-full'
      : 'w-[160px] sm:w-[190px] lg:w-[220px]';

  const poster = `
    <div class="poster-card relative aspect-[2/3] w-full">
      <div data-image-frame data-image-state="loading" class="absolute inset-0 isolate overflow-hidden bg-panel-soft">
        <img
          src="${escapeHtml(movie.poster)}"
          alt="${escapeHtml(movie.title)}"
          data-image-loading
          loading="lazy"
          decoding="async"
          referrerpolicy="no-referrer"
          class="h-full w-full object-cover transition duration-500 group-hover:brightness-110"
        />
        <span data-image-shimmer aria-hidden="true"></span>
      </div>
      <div class="absolute inset-0 bg-gradient-to-t from-ink via-ink/15 to-transparent"></div>
      <div class="absolute inset-x-0 bottom-0 p-3">
        <div class="mb-1.5 flex items-center gap-2 text-[10px] font-bold uppercase tracking-[0.14em]">
          <span class="rounded-md border border-brand/25 bg-ink/70 px-1.5 py-0.5 text-brand">${movie.score}%</span>
          <span class="text-white/65">${movie.year}</span>
        </div>
        <h3 class="line-clamp-2 text-xs font-bold leading-tight text-white sm:text-sm">${escapeHtml(movie.title)}</h3>
      </div>
      <div class="absolute inset-0 grid place-items-center bg-ink/25 opacity-0 transition duration-300 group-hover:opacity-100">
        <span class="inline-flex items-center gap-1.5 rounded-md border border-white/15 bg-ink/85 px-3 py-2 text-[11px] font-bold uppercase tracking-[0.12em] text-white backdrop-blur-sm">
          <svg class="h-3.5 w-3.5 text-brand" viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">
            <path d="M8 5.5v13l11-6.5-11-6.5Z" />
          </svg>
          Ver ficha
        </span>
      </div>
    </div>
  `;

  if (rank) {
    return `
      <a href="/title/${movie.id}" class="group relative flex shrink-0 snap-start items-end" aria-label="${escapeHtml(movie.title)}">
        <span
          class="pointer-events-none -mr-4 select-none pb-1 font-display text-[86px] font-extrabold leading-none text-transparent [-webkit-text-stroke:2px_rgba(90,215,234,0.5)] sm:text-[108px] lg:text-[128px]"
          aria-hidden="true"
        >${rank}</span>
        <div class="${width} relative">${poster}</div>
      </a>
    `;
  }

  return `
    <a href="/title/${movie.id}" class="group relative block shrink-0 snap-start ${width}" aria-label="${escapeHtml(movie.title)}">
      ${poster}
    </a>
  `;
}

export function movieCardPlaceholderMarkup(): string {
  return `
    <div class="poster-card aspect-[2/3] w-[160px] shrink-0 snap-start">
      <div class="skeleton h-full w-full"></div>
    </div>
  `;
}
