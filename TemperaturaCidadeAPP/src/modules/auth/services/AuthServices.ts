import { api } from '@/shared/services/api';

export interface AuthPayload {
  email: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  email: string;
}

export const AuthService = {
  register(data: AuthPayload) {
    return api.post<AuthResponse>('/api/auth/register', data);
  },

  login(data: AuthPayload) {
    return api.post<AuthResponse>('/api/auth/login', data);
  }
};