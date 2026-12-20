import { readSession } from './session';

/**
 * Reflects the client-side session on <html> so auth-gated elements can be
 * hidden by CSS before page scripts finish initializing, and after every
 * View Transition navigation.
 */
export function syncAuthVisibility(): void {
  if (typeof document === 'undefined') return;
  const authenticated = readSession() !== null;
  document.documentElement.dataset.authenticated = authenticated ? 'true' : 'false';
}

export function initAuthVisibility(): void {
  if (typeof document === 'undefined') return;

  const scope = window as unknown as Record<string, boolean>;
  if (!scope.__skysAuthVisibility) {
    scope.__skysAuthVisibility = true;
    document.addEventListener('astro:page-load', syncAuthVisibility);
  }

  syncAuthVisibility();
}
