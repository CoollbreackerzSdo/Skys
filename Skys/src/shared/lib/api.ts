const API_BASE = (import.meta.env.PUBLIC_API_URL ?? '/api').replace(/\/$/, '');

export class ApiError extends Error {
  status: number;
  details?: Record<string, string[]>;

  constructor(message: string, status: number, details?: Record<string, string[]>) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
    this.details = details;
  }
}

type Problem = {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;
};

export async function api<T>(path: string, init: RequestInit = {}): Promise<T> {
  const headers = new Headers(init.headers);
  const token = getToken();

  if (token) headers.set('Authorization', `Bearer ${token}`);
  if (init.body && !(init.body instanceof FormData) && !headers.has('Content-Type')) {
    headers.set('Content-Type', 'application/json');
  }

  const response = await fetch(`${API_BASE}${path.startsWith('/') ? path : `/${path}`}`, {
    ...init,
    headers,
  });

  if (response.status === 204) return undefined as T;

  const contentType = response.headers.get('content-type') ?? '';
  const isJson = contentType.includes('application/json') || contentType.includes('+json');
  const payload = isJson ? await response.json() : await response.text();

  if (!response.ok) {
    const problem = payload as Problem;
    throw new ApiError(
      problem?.detail ?? problem?.title ?? 'No se pudo completar la solicitud.',
      response.status,
      problem?.errors,
    );
  }

  return payload as T;
}

export function assetUrl(path: string | null | undefined): string | null {
  if (!path) return null;
  if (/^(https?:)?\/\//.test(path) || path.startsWith('data:') || path.startsWith('blob:')) return path;
  const normalized = path.startsWith('/') ? path : `/img/${path}`;
  return `${API_BASE}${normalized}`;
}

export function getToken(): string | null {
  if (typeof localStorage === 'undefined') return null;
  try {
    const raw = localStorage.getItem('skys.session');
    if (!raw) return null;
    const session = JSON.parse(raw) as { token?: string; exp?: string };
    if (!session.token) return null;
    if (session.exp && new Date(session.exp).getTime() <= Date.now()) {
      localStorage.removeItem('skys.session');
      return null;
    }
    return session.token;
  } catch {
    return null;
  }
}
