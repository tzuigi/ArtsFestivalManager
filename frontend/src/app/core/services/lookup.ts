import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Lookup } from '../../shared/models/festival';

@Injectable({ providedIn: 'root' })
export class LookupService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/api/lookups`;

  getEditions(): Observable<Lookup[]> {
    return this.http.get<Lookup[]>(`${this.apiUrl}/editions`);
  }

  getSections(): Observable<Lookup[]> {
    return this.http.get<Lookup[]>(`${this.apiUrl}/sections`);
  }

  getCategories(): Observable<Lookup[]> {
    return this.http.get<Lookup[]>(`${this.apiUrl}/categories`);
  }
}
