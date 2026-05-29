import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreateEventRequest, EventAccess, EventDetail, EventSummary } from '../../shared/models/festival';

export interface EventFilters {
  sectionId?: number | null;
  categoryId?: number | null;
  date?: string | null;
  q?: string | null;
}

@Injectable({ providedIn: 'root' })
export class EventService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/api/events`;

  getAll(filters: EventFilters = {}): Observable<EventSummary[]> {
    let params = new HttpParams();
    Object.entries(filters).forEach(([key, value]) => {
      if (value !== null && value !== undefined && value !== '') {
        params = params.set(key, String(value));
      }
    });
    return this.http.get<EventSummary[]>(this.apiUrl, { params });
  }

  getById(id: number): Observable<EventDetail> {
    return this.http.get<EventDetail>(`${this.apiUrl}/${id}`);
  }

  getAccess(id: number): Observable<EventAccess> {
    return this.http.get<EventAccess>(`${this.apiUrl}/${id}/access`);
  }

  create(payload: CreateEventRequest): Observable<EventDetail> {
    return this.http.post<EventDetail>(this.apiUrl, payload);
  }

  update(id: number, payload: CreateEventRequest): Observable<EventDetail> {
    return this.http.put<EventDetail>(`${this.apiUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
