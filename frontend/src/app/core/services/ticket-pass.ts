import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { TicketPass } from '../../shared/models/festival';

export interface PurchasePassRequest {
  category: string;
  validFrom: string;
  validUntil: string;
  price: number;
  cardNumber: string;
  cardExpiration: string;
  cvv: string;
}

@Injectable({ providedIn: 'root' })
export class TicketPassService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/api/ticket-passes`;

  getMine(): Observable<TicketPass[]> {
    return this.http.get<TicketPass[]>(`${this.apiUrl}/me`);
  }

  purchase(payload: PurchasePassRequest): Observable<TicketPass> {
    return this.http.post<TicketPass>(`${this.apiUrl}/purchase`, payload);
  }
}
