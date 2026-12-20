export type Session = {
  token: string;
  refreshToken: string;
  exp: string;
  refreshExp: string;
};

const SESSION_KEY = 'skys.session';
const LIST_KEY = 'skys.list';

export function readSession(): Session | null {
  if (typeof localStorage === 'undefined') return null;
  try {
    const raw = localStorage.getItem(SESSION_KEY);
    if (!raw) return null;
    const session = JSON.parse(raw) as Session;
    if (!session.token || (session.exp && new Date(session.exp).getTime() <= Date.now())) {
      localStorage.removeItem(SESSION_KEY);
      return null;
    }
    return session;
  } catch {
    return null;
  }
}

export function saveSession(session: Session): void {
  localStorage.setItem(SESSION_KEY, JSON.stringify(session));
}

export function clearSession(): void {
  localStorage.removeItem(SESSION_KEY);
}

export function isAuthenticated(): boolean {
  return readSession() !== null;
}

export function readList(): string[] {
  if (typeof localStorage === 'undefined') return [];
  try {
    return JSON.parse(localStorage.getItem(LIST_KEY) ?? '[]') as string[];
  } catch {
    return [];
  }
}

export function toggleList(id: string): boolean {
  const list = readList();
  const next = list.includes(id) ? list.filter((item) => item !== id) : [...list, id];
  localStorage.setItem(LIST_KEY, JSON.stringify(next));
  return next.includes(id);
}

export function isInList(id: string): boolean {
  return readList().includes(id);
}

export function removeFromList(id: string): void {
  const next = readList().filter((item) => item !== id);
  localStorage.setItem(LIST_KEY, JSON.stringify(next));
}
