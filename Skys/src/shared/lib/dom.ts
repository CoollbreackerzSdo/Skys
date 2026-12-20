/**
 * Registers a page load handler that runs on the initial load and after every
 * Astro ClientRouter navigation. The global flag keeps the listener unique
 * when the same module is evaluated again for a new page.
 */
export function onPageLoad(name: string, init: () => void): void {
  if (typeof document === 'undefined') return;

  const key = `__skysPageLoad_${name}`;
  const scope = window as unknown as Record<string, boolean>;

  if (!scope[key]) {
    scope[key] = true;
    document.addEventListener('astro:page-load', init);
  }

  init();
}
