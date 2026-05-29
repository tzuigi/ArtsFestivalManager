import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { LanguageService } from '../../../core/services/language';
import { ReservationService } from '../../../core/services/reservation';
import { Reservation } from '../../../shared/models/festival';

@Component({
  selector: 'app-my-reservations',
  imports: [CommonModule],
  templateUrl: './my-reservations.html',
  styleUrl: './my-reservations.css'
})
export class MyReservations {
  private service = inject(ReservationService);
  language = inject(LanguageService);
  reservations = signal<Reservation[]>([]);
  error = signal<string | null>(null);

  constructor() {
    this.load();
  }

  load(): void {
    this.service.getMine().subscribe({
      next: reservations => this.reservations.set(reservations),
      error: err => this.error.set(err.error?.message ?? this.language.t('reservations.loadError'))
    });
  }

  cancel(id: number): void {
    this.service.cancel(id).subscribe(() => this.load());
  }

  statusLabel(value: string): string {
    return this.language.status(value);
  }

  isConfirmed(value: string): boolean {
    return value.trim().toLowerCase() === 'confirmed';
  }

  formatDateTime(value: string): string {
    const { day, month, hour, minute } = this.readDateParts(value);
    const monthNames = this.language.current() === 'ro'
      ? ['ianuarie', 'februarie', 'martie', 'aprilie', 'mai', 'iunie', 'iulie', 'august', 'septembrie', 'octombrie', 'noiembrie', 'decembrie']
      : ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'];

    if (this.language.current() === 'ro') {
      return `${day} ${monthNames[month - 1]}, ${hour.toString().padStart(2, '0')}:${minute.toString().padStart(2, '0')}`;
    }

    const period = hour >= 12 ? 'PM' : 'AM';
    const normalizedHour = hour % 12 || 12;
    return `${day} ${monthNames[month - 1]}, ${normalizedHour}:${minute.toString().padStart(2, '0')} ${period}`;
  }

  private readDateParts(value: string): { day: number; month: number; hour: number; minute: number } {
    const [datePart, timePart = '00:00'] = value.split('T');
    const [, month, day] = datePart.split('-').map(Number);
    const [hour, minute] = timePart.split(':').map(Number);
    return { day, month, hour, minute };
  }
}
