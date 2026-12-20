import { api } from '../../shared/lib/api';
import { clearSession, saveSession, type Session } from '../../shared/lib/session';

export type Profile = {
  email: string;
  userName: string;
  firstName: string | null;
  lastName: string | null;
  photoId: string | null;
  bannerId: string | null;
};

export async function signIn(emailOrUserName: string, password: string): Promise<Session> {
  const session = await api<Session>('/auth/sign-in', {
    method: 'POST',
    body: JSON.stringify({ emailOrUserName, password }),
  });
  saveSession(session);
  return session;
}

export async function signUp(input: {
  email: string;
  userName: string;
  password: string;
  firstName?: string;
  lastName?: string;
  photo?: File;
  banner?: File;
}): Promise<Session> {
  const form = new FormData();
  form.set('email', input.email);
  form.set('userName', input.userName);
  form.set('password', input.password);
  if (input.firstName) form.set('firstName', input.firstName);
  if (input.lastName) form.set('lastName', input.lastName);
  if (input.photo?.size) form.set('photo', input.photo);
  if (input.banner?.size) form.set('banner', input.banner);

  const session = await api<Session>('/auth/sign-up', { method: 'POST', body: form });
  saveSession(session);
  return session;
}

export async function getProfile(): Promise<Profile> {
  return api<Profile>('/users');
}

export async function updateProfile(input: {
  userName: string;
  firstName?: string;
  lastName?: string;
  photo?: File;
  banner?: File;
}): Promise<Profile> {
  const form = new FormData();
  form.set('userName', input.userName);
  if (input.firstName) form.set('firstName', input.firstName);
  if (input.lastName) form.set('lastName', input.lastName);
  if (input.photo?.size) form.set('photo', input.photo);
  if (input.banner?.size) form.set('banner', input.banner);

  return api<Profile>('/users', { method: 'PUT', body: form });
}

export async function signOut(): Promise<void> {
  try {
    await api('/auth/sign-out');
  } finally {
    clearSession();
  }
}
