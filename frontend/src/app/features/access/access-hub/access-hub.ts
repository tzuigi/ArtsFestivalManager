import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { LanguageService } from '../../../core/services/language';
import { ReservationService } from '../../../core/services/reservation';
import { TicketPassService } from '../../../core/services/ticket-pass';
import { Reservation, TicketPass } from '../../../shared/models/festival';

@Component({
  selector: 'app-access-hub',
  imports: [CommonModule, RouterLink, RouterLinkActive, RouterOutlet],
  templateUrl: './access-hub.html',
  styleUrl: './access-hub.css'
})
export class AccessHub {
  private passService = inject(TicketPassService);
  private reservationService = inject(ReservationService);
  language = inject(LanguageService);

  passes = signal<TicketPass[]>([]);
  reservations = signal<Reservation[]>([]);
  error = signal<string | null>(null);

  activeGeneralPass = computed(() => this.activePasses().some(pass => this.normalizeCategory(pass.category) === 'general'));
  activeDayPassCount = computed(() => this.activePasses().filter(pass => this.normalizeCategory(pass.category) === 'day').length);
  upcomingReservationCount = computed(() => this.reservations()
    .filter(reservation => this.normalizeStatus(reservation.status) === 'confirmed' && new Date(reservation.startDateTime) >= new Date())
    .length);

  constructor() {
    this.loadSummary();
  }

  loadSummary(): void {
    this.passService.getMine().subscribe({
      next: passes => this.passes.set(passes),
      error: err => this.error.set(err.error?.message ?? this.language.t('access.summaryError'))
    });

    this.reservationService.getMine().subscribe({
      next: reservations => this.reservations.set(reservations),
      error: err => this.error.set(err.error?.message ?? this.language.t('access.summaryError'))
    });
  }

  private activePasses(): TicketPass[] {
    const now = new Date();
    return this.passes().filter(pass => this.normalizeStatus(pass.status) === 'confirmed' && new Date(pass.validUntil) >= now);
  }

  private normalizeCategory(category: string): string {
    return category.trim().toLowerCase();
  }

  private normalizeStatus(status: string): string {
    return status.trim().toLowerCase();
  }
}
