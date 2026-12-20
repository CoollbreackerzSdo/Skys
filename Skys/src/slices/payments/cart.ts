const CART_KEY = 'skys.cart';

export function readCart(): string[] {
  if (typeof localStorage === 'undefined') return [];
  try {
    const parsed = JSON.parse(localStorage.getItem(CART_KEY) ?? '[]') as unknown;
    return Array.isArray(parsed) ? parsed.filter((item): item is string => typeof item === 'string') : [];
  } catch {
    return [];
  }
}

export function writeCart(ids: string[]): void {
  localStorage.setItem(CART_KEY, JSON.stringify([...new Set(ids)]));
  window.dispatchEvent(new CustomEvent('skys:cart-change'));
}

export function addToCart(id: string): string[] {
  const next = [...new Set([...readCart(), id])];
  writeCart(next);
  return next;
}

export function removeFromCart(id: string): string[] {
  const next = readCart().filter((item) => item !== id);
  writeCart(next);
  return next;
}

export function clearCart(): void {
  writeCart([]);
}

export function isInCart(id: string): boolean {
  return readCart().includes(id);
}
