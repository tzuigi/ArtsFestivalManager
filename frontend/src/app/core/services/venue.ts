import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Stage, Venue } from '../../shared/models/festival';

@Injectable({ providedIn: 'root' })
export class VenueService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/api`;

  getVenues(): Observable<Venue[]> {
    return this.http.get<Venue[]>(`${this.apiUrl}/venues`);
  }

  getStages(): Observable<Stage[]> {
    return this.http.get<Stage[]>(`${this.apiUrl}/stages`);
  }
}
