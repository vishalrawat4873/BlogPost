import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { tap } from 'rxjs';
import { environment } from '../../../../environments/environment.development';
import {
  ForgotPasswordRequest,
  LoginRequest,
  LoginResponse,
  RegisterRequest,
  ResetPasswordRequest,
  User,
} from '../models/auth.model';

const TOKEN_STORAGE_KEY = 'auth-token';
const USER_STORAGE_KEY = 'auth-user';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private http = inject(HttpClient);
  private apiBaseUrl = environment.apiBaseUrl;

  user = signal<User | null>(this.loadUserFromStorage());
  isLoggedIn = computed(() => this.user() !== null);
  isWriter = computed(() => this.user()?.roles.includes('Writer') ?? false);

  login(request: LoginRequest) {
    return this.http
      .post<LoginResponse>(`${this.apiBaseUrl}/api/Auth/login`, request)
      .pipe(
        tap((response) => {
          const loggedInUser: User = {
            email: response.email,
            roles: response.roles ?? [],
          };
          localStorage.setItem(TOKEN_STORAGE_KEY, response.token);
          localStorage.setItem(USER_STORAGE_KEY, JSON.stringify(loggedInUser));
          this.user.set(loggedInUser);
        })
      );
  }

  register(request: RegisterRequest) {
    return this.http.post<void>(`${this.apiBaseUrl}/api/Auth/register`, request);
  }

  forgotPassword(request: ForgotPasswordRequest) {
    return this.http.post<{ message: string }>(
      `${this.apiBaseUrl}/api/Auth/forgot-password`,
      request
    );
  }

  resetPassword(request: ResetPasswordRequest) {
    return this.http.post<{ message: string }>(
      `${this.apiBaseUrl}/api/Auth/reset-password`,
      request
    );
  }

  logout(): void {
    localStorage.removeItem(TOKEN_STORAGE_KEY);
    localStorage.removeItem(USER_STORAGE_KEY);
    this.user.set(null);
  }

  getToken(): string | null {
    const token = localStorage.getItem(TOKEN_STORAGE_KEY);
    if (!token) {
      return null;
    }

    if (this.isTokenExpired(token)) {
      this.logout();
      return null;
    }

    return token;
  }

  private loadUserFromStorage(): User | null {
    const token = localStorage.getItem(TOKEN_STORAGE_KEY);
    const rawUser = localStorage.getItem(USER_STORAGE_KEY);

    if (!token || !rawUser || this.isTokenExpired(token)) {
      localStorage.removeItem(TOKEN_STORAGE_KEY);
      localStorage.removeItem(USER_STORAGE_KEY);
      return null;
    }

    try {
      return JSON.parse(rawUser) as User;
    } catch {
      return null;
    }
  }

  private isTokenExpired(token: string): boolean {
    try {
      const payload = token.split('.')[1];
      if (!payload) {
        return true;
      }
      const base64 = payload.replace(/-/g, '+').replace(/_/g, '/');
      const decoded = JSON.parse(atob(base64)) as { exp?: number };
      if (!decoded.exp) {
        return false;
      }
      return decoded.exp * 1000 < Date.now();
    } catch {
      return true;
    }
  }
}
