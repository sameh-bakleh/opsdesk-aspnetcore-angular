import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ApiService } from '../core/api.service';
import { DashboardSummary, User } from '../core/models';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private readonly http = inject(HttpClient);
  private readonly api = inject(ApiService);

  getSummary() {
    return this.http.get<DashboardSummary>(`${this.api.baseUrl}/dashboard/summary`);
  }
}

@Injectable({ providedIn: 'root' })
export class UsersService {
  private readonly http = inject(HttpClient);
  private readonly api = inject(ApiService);

  getAll() {
    return this.http.get<User[]>(`${this.api.baseUrl}/users`);
  }

  getById(id: string) {
    return this.http.get<User>(`${this.api.baseUrl}/users/${id}`);
  }

  create(payload: { email: string; password: string; role: string }) {
    return this.http.post<User>(`${this.api.baseUrl}/users`, payload);
  }

  update(id: string, payload: { email: string; role: string; password?: string }) {
    return this.http.put<User>(`${this.api.baseUrl}/users/${id}`, payload);
  }

  delete(id: string) {
    return this.http.delete<void>(`${this.api.baseUrl}/users/${id}`);
  }
}
