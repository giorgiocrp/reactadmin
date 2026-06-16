import api from './client';
import type { AdGroupMapping, AuthResponse, MeResponse, Permission, Role } from '../types/auth';

export async function login(username: string) {
  const { data } = await api.post<AuthResponse>('/api/auth/login', { username });
  return data;
}

export async function getMe() {
  const { data } = await api.get<MeResponse>('/api/auth/me');
  return data;
}

export async function logout() {
  await api.post('/api/auth/logout');
}

export async function getRoles() {
  const { data } = await api.get<Role[]>('/api/roles');
  return data;
}

export async function getPermissions() {
  const { data } = await api.get<Permission[]>('/api/permissions');
  return data;
}

export async function getAdGroupMappings() {
  const { data } = await api.get<AdGroupMapping[]>('/api/ad-group-mappings');
  return data;
}
