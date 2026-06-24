import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { ApiService } from '../core/api.service';
import { PagedResult, Ticket } from '../core/models';

@Injectable({ providedIn: 'root' })
export class TicketsService {
  private readonly http = inject(HttpClient);
  private readonly api = inject(ApiService);

  getPaged(query: Record<string, string | number | boolean | null | undefined>) {
    let params = new HttpParams();
    Object.entries(query).forEach(([key, value]) => {
      if (value !== null && value !== undefined && value !== '') {
        params = params.set(key, String(value));
      }
    });
    return this.http.get<PagedResult<Ticket>>(`${this.api.baseUrl}/tickets`, { params });
  }

  getById(id: string) {
    return this.http.get<Ticket>(`${this.api.baseUrl}/tickets/${id}`);
  }

  create(payload: Record<string, unknown>) {
    return this.http.post<Ticket>(`${this.api.baseUrl}/tickets`, payload);
  }

  update(id: string, payload: Record<string, unknown>) {
    return this.http.put<Ticket>(`${this.api.baseUrl}/tickets/${id}`, payload);
  }

  delete(id: string) {
    return this.http.delete<void>(`${this.api.baseUrl}/tickets/${id}`);
  }
}
