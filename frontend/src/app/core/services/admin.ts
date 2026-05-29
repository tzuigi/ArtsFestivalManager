import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AdminDashboard, AdminEventDetail, CreateEventRequest } from '../../shared/models/festival';

@Injectable({ providedIn: 'root' })
export class AdminService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/api/admin`;

  getDashboard(): Observable<AdminDashboard> {
    return this.http.get<AdminDashboard>(`${this.apiUrl}/dashboard`);
  }

  getEvent(id: number): Observable<AdminEventDetail> {
    return this.http.get<AdminEventDetail>(`${this.apiUrl}/events/${id}`);
  }

  createEvent(payload: CreateEventRequest): Observable<AdminEventDetail> {
    return this.http.post<AdminEventDetail>(`${this.apiUrl}/events`, payload);
  }

  updateEvent(id: number, payload: CreateEventRequest): Observable<AdminEventDetail> {
    return this.http.put<AdminEventDetail>(`${this.apiUrl}/events/${id}`, payload);
  }

  deleteEvent(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/events/${id}`);
  }
}
