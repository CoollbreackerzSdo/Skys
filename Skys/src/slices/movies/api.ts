import { api } from '../../shared/lib/api';

export type Movie = {
  id: string;
  name: string;
  description: string;
  photo: string;
  state: string;
};

export async function listMovies(): Promise<Movie[]> {
  try {
    return await api<Movie[]>('/movies/search', {
      method: 'POST',
      body: JSON.stringify({ take: 24, skip: 0, order: 0 }),
    });
  } catch {
    return [];
  }
}
