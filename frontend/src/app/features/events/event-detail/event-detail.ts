import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth';
import { EventService } from '../../../core/services/event';
import { LanguageService } from '../../../core/services/language';
import { ReservationService } from '../../../core/services/reservation';
import { EventDetail as EventDetailModel, EventSchedule, ScheduleAccess } from '../../../shared/models/festival';

@Component({
  selector: 'app-event-detail',
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './event-detail.html',
  styleUrl: './event-detail.css'
})
export class EventDetail {
  private route = inject(ActivatedRoute);
  private eventService = inject(EventService);
  private reservationService = inject(ReservationService);
  auth = inject(AuthService);
  language = inject(LanguageService);

  event = signal<EventDetailModel | null>(null);
  access = signal<Map<number, ScheduleAccess>>(new Map());
  artistsExpanded = signal(true);
  scheduleExpanded = signal(true);
  selectedQuantity = signal<Record<number, number>>({});
  message = signal<string | null>(null);
  error = signal<string | null>(null);

  eventId = computed(() => this.event()?.id ?? Number(this.route.snapshot.paramMap.get('id')));

  constructor() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.loadEvent(id);
    this.loadAccess(id);
  }

  reserve(schedule: EventSchedule): void {
    const access = this.scheduleAccess(schedule.id);
    if (!access)
      return;

    const state = access.state;
    if (state !== 'FREE_RSVP_OPEN' && state !== 'PASS_RESERVE_OPEN') {
      if (state === 'LOGIN_REQUIRED')
        this.error.set(this.language.t('detail.loginRequired'));
      return;
    }

    const quantity = state === 'FREE_RSVP_OPEN' ? this.quantityFor(schedule.id) : 1;
    this.message.set(null);
    this.error.set(null);
    this.reservationService.create({
      eventScheduleId: schedule.id,
      ticketPassId: null,
      quantity
    }).subscribe({
      next: () => {
        this.message.set(this.language.t('detail.confirmed'));
        this.loadAccess(this.eventId());
      },
      error: err => {
        this.error.set(err.error?.message ?? this.language.t('detail.failed'));
        this.loadAccess(this.eventId());
      }
    });
  }

  cancelReservation(scheduleId: number): void {
    const access = this.scheduleAccess(scheduleId);
    if (!access?.existingReservationId)
      return;

    this.reservationService.cancel(access.existingReservationId).subscribe({
      next: () => {
        this.message.set(this.language.t('detail.cancelled'));
        this.error.set(null);
        this.loadAccess(this.eventId());
      },
      error: err => this.error.set(err.error?.message ?? this.language.t('detail.failed'))
    });
  }

  scheduleAccess(scheduleId: number): ScheduleAccess | null {
    return this.access().get(scheduleId) ?? null;
  }

  accessMessage(schedule: EventSchedule): string {
    const access = this.scheduleAccess(schedule.id);
    if (!access)
      return '';

    switch (access.state) {
      case 'FREE_WALKIN':
        return this.language.t('detail.freeWalkIn');
      case 'PASS_WALKIN':
        return this.language.t('detail.passWalkIn');
      case 'FREE_SOLD_OUT':
      case 'PASS_SOLD_OUT':
        return this.language.t('detail.soldOut');
      case 'PASS_MISSING':
        return this.language.t('events.passRequired');
      case 'ALREADY_RESERVED':
        return this.language.t('detail.alreadyReserved');
      case 'CLOSED':
        return this.language.t('detail.closed');
      case 'LOGIN_REQUIRED':
        return this.language.t('detail.loginToReserve');
      default:
        return '';
    }
  }

  isReservable(scheduleId: number): boolean {
    const state = this.scheduleAccess(scheduleId)?.state;
    return state === 'FREE_RSVP_OPEN' || state === 'PASS_RESERVE_OPEN';
  }

  showQuantityPicker(scheduleId: number): boolean {
    return this.scheduleAccess(scheduleId)?.state === 'FREE_RSVP_OPEN';
  }

  showLoginAction(scheduleId: number): boolean {
    return this.scheduleAccess(scheduleId)?.state === 'LOGIN_REQUIRED';
  }

  showViewPassesAction(scheduleId: number): boolean {
    return this.scheduleAccess(scheduleId)?.state === 'PASS_MISSING';
  }

  showCancelAction(scheduleId: number): boolean {
    return this.scheduleAccess(scheduleId)?.state === 'ALREADY_RESERVED';
  }

  quantityFor(scheduleId: number): number {
    return this.selectedQuantity()[scheduleId] ?? 1;
  }

  updateQuantity(scheduleId: number, value: number | string): void {
    const numericValue = Number(value);
    this.selectedQuantity.update(current => ({
      ...current,
      [scheduleId]: Number.isFinite(numericValue) ? numericValue : 1
    }));
  }

  spotsLabel(scheduleId: number): string {
    const access = this.scheduleAccess(scheduleId);
    if (!access || !access.reservationRequired || access.remainingQuantity > 1_000_000)
      return '';
    return `${access.remainingQuantity} ${this.language.t('detail.spotsLeft')}`;
  }

  reserveCta(scheduleId: number): string {
    const state = this.scheduleAccess(scheduleId)?.state;
    if (state === 'PASS_RESERVE_OPEN')
      return this.language.t('detail.reserveIncluded');
    if (state === 'FREE_RSVP_OPEN')
      return this.language.t('detail.rsvp');
    return this.language.t('detail.reserve');
  }

  passesQueryParams(): { lang: string; returnTo: string } {
    return {
      lang: this.language.current(),
      returnTo: `/events/${this.eventId()}`
    };
  }

  formatDateTime(value: string): string {
    return `${this.formatDate(value)}, ${this.formatTime(value)}`;
  }

  formatDuration(minutes: number): string {
    if (minutes < 60) {
      return `${minutes} min`;
    }

    const hours = Math.floor(minutes / 60);
    const remainingMinutes = minutes % 60;
    return remainingMinutes === 0 ? `${hours} h` : `${hours} h ${remainingMinutes} min`;
  }

  useFallbackImage(event: Event): void {
    const image = event.target as HTMLImageElement;
    image.src = 'https://images.unsplash.com/photo-1499364615650-ec38552f4f34?auto=format&fit=crop&w=1200&q=80';
  }

  artistName(artist: string): string {
    return artist.replace(/\s\([A-Za-z]{2}\)$/, '');
  }

  artistCountryCode(artist: string): string | null {
    const match = artist.match(/\(([A-Za-z]{2})\)$/);
    return match ? match[1].toLowerCase() : null;
  }

  countryName(countryCode: string): string {
    const normalized = this.normalizeCountryCode(countryCode);
    if (normalized === 'un')
      return countryCode.toUpperCase();

    const locale = this.language.current() === 'ro' ? 'ro' : 'en';
    return new Intl.DisplayNames([locale], { type: 'region' }).of(normalized.toUpperCase()) ?? normalized.toUpperCase();
  }

  flagCountryCode(countryCode: string): string {
    return this.normalizeCountryCode(countryCode);
  }

  toggleArtists(): void {
    this.artistsExpanded.update(value => !value);
  }

  toggleSchedule(): void {
    this.scheduleExpanded.update(value => !value);
  }

  private loadEvent(id: number): void {
    this.eventService.getById(id).subscribe({
      next: event => this.event.set(event),
      error: err => this.error.set(err.error?.message ?? this.language.t('detail.notFound'))
    });
  }

  private loadAccess(id: number): void {
    this.eventService.getAccess(id).subscribe({
      next: access => {
        const bySchedule = new Map<number, ScheduleAccess>();
        const quantities: Record<number, number> = {};
        for (const item of access.schedules) {
          bySchedule.set(item.eventScheduleId, item);
          quantities[item.eventScheduleId] = 1;
        }
        this.access.set(bySchedule);
        this.selectedQuantity.set(quantities);
      },
      error: err => this.error.set(err.error?.message ?? this.language.t('detail.failed'))
    });
  }

  private formatDate(value: string): string {
    const { day, month } = this.readDateParts(value);
    const monthNames = this.language.current() === 'ro'
      ? ['ianuarie', 'februarie', 'martie', 'aprilie', 'mai', 'iunie', 'iulie', 'august', 'septembrie', 'octombrie', 'noiembrie', 'decembrie']
      : ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'];
    return `${day} ${monthNames[month - 1]}`;
  }

  private formatTime(value: string): string {
    const { hour, minute } = this.readDateParts(value);
    if (this.language.current() === 'ro') {
      return `${hour.toString().padStart(2, '0')}:${minute.toString().padStart(2, '0')}`;
    }

    const period = hour >= 12 ? 'PM' : 'AM';
    const normalizedHour = hour % 12 || 12;
    return `${normalizedHour}:${minute.toString().padStart(2, '0')} ${period}`;
  }

  private readDateParts(value: string): { day: number; month: number; hour: number; minute: number } {
    const [datePart, timePart = '00:00'] = value.split('T');
    const [, month, day] = datePart.split('-').map(Number);
    const [hour, minute] = timePart.split(':').map(Number);
    return { day, month, hour, minute };
  }

  private normalizeCountryCode(countryCode: string): string {
    const code = countryCode.trim().toLowerCase();
    if (code === 'uk')
      return 'gb';

    return /^[a-z]{2}$/.test(code) ? code : 'un';
  }
}
