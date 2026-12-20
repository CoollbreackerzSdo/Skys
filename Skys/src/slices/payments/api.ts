import { api } from '../../shared/lib/api';

export type Product = {
  id: string;
  elementId: string;
  name: string;
  description: string;
  price: number;
  currency: string;
  state: string;
};

export type CheckoutResult = {
  purchaseId: string;
  url: string;
};

export type Purchase = {
  id: string;
  status: string;
  totalPrice: number;
  currency: string;
  email: string | null;
  register: string;
  paidAt: string | null;
  products: string[];
};

export async function listProducts(): Promise<Product[]> {
  return api<Product[]>('/payments/products?take=100&skip=0&order=0');
}

export async function createCheckout(productIds: string[]): Promise<CheckoutResult> {
  return api<CheckoutResult>('/payments/checkout', {
    method: 'POST',
    body: JSON.stringify({ products: productIds }),
  });
}

export async function listPurchases(): Promise<Purchase[]> {
  return api<Purchase[]>('/payments/purchases');
}
