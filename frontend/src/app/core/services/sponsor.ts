import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Sponsor } from '../../shared/models/festival';

@Injectable({ providedIn: 'root' })
export class SponsorService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/api/sponsors`;

  getAll(): Observable<Sponsor[]> {
    return this.http.get<Sponsor[]>(this.apiUrl);
  }
}
