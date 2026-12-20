import { catalog, type CatalogItem } from '../data/catalog';

export function normalizeTitle(value: string): string {
  return value
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .toLowerCase()
    .replace(/[^a-z0-9]+/g, ' ')
    .trim();
}

export function findCatalogByTitle(title: string): CatalogItem | undefined {
  const normalized = normalizeTitle(title);
  if (!normalized) return undefined;
  return catalog.find((item) => normalizeTitle(item.title) === normalized)
    ?? catalog.find((item) => {
      const candidate = normalizeTitle(item.title);
      return candidate.includes(normalized) || normalized.includes(candidate);
    });
}

export function findCatalogById(id: string): CatalogItem | undefined {
  return catalog.find((item) => item.id === id);
}

export function allGenres(): string[] {
  return [...new Set(catalog.flatMap((item) => item.genres))].sort((a, b) => a.localeCompare(b, 'es'));
}

export function similarMovies(movie: CatalogItem, limit = 12): CatalogItem[] {
  const genres = new Set(movie.genres);
  return catalog
    .filter((item) => item.id !== movie.id)
    .map((item) => {
      const shared = item.genres.filter((genre) => genres.has(genre)).length;
      const score = shared * 100 - Math.abs(item.score - movie.score);
      return { item, score };
    })
    .sort((a, b) => b.score - a.score || b.item.year - a.item.year)
    .slice(0, limit)
    .map(({ item }) => item);
}
