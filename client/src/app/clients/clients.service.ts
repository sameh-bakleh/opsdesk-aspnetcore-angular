import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { ApiService } from '../core/api.service';
import { Client, PagedResult } from '../core/models';

@Injectable({ providedIn: 'root' })
export class ClientsService {
  private readonly http = inject(HttpClient);
  private readonly api = inject(ApiService);

  getPaged(query: Record<string, string | number | boolean | null | undefined>) {
    let params = new HttpParams();
    Object.entries(query).forEach(([key, value]) => {
      if (value !== null && value !== undefined && value !== '') {
        params = params.set(key, String(value));
      }
    });
    return this.http.get<PagedResult<Client>>(`${this.api.baseUrl}/clients`, { params });
  }

  getById(id: string) {
    return this.http.get<Client>(`${this.api.baseUrl}/clients/${id}`);
  }

  create(payload: Partial<Client>) {
    return this.http.post<Client>(`${this.api.baseUrl}/clients`, payload);
  }

  update(id: string, payload: Partial<Client>) {
    return this.http.put<Client>(`${this.api.baseUrl}/clients/${id}`, payload);
  }

  delete(id: string) {
    return this.http.delete<void>(`${this.api.baseUrl}/clients/${id}`);
  }
}
