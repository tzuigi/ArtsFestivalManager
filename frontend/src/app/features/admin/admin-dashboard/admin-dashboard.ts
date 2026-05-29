import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AdminService } from '../../../core/services/admin';
import { LanguageService } from '../../../core/services/language';
import { AdminDashboard as AdminDashboardModel, AdminEventRow } from '../../../shared/models/festival';

@Component({
  selector: 'app-admin-dashboard',
  imports: [CommonModule, RouterLink],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css'
})
export class AdminDashboard {
  private adminService = inject(AdminService);
  language = inject(LanguageService);

  dashboard = signal<AdminDashboardModel | null>(null);
  events = computed(() => this.dashboard()?.events ?? []);
  stats = computed(() => this.dashboard()?.stats);
  loading = signal(true);
  error = signal<string | null>(null);
  deletingId = signal<number | null>(null);

  constructor() {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.adminService.getDashboard().subscribe({
      next: dashboard => {
        this.dashboard.set(dashboard);
        this.loading.set(false);
      },
      error: err => {
        this.error.set(err.error?.message ?? this.language.t('admin.loadError'));
        this.loading.set(false);
      }
    });
  }

  deleteEvent(id: number): void {
    if (!confirm(this.language.t('admin.deleteConfirm')))
      return;

    this.deletingId.set(id);
    this.adminService.deleteEvent(id).subscribe({
      next: () => {
        this.deletingId.set(null);
        this.load();
      },
      error: err => {
        this.error.set(err.error?.message ?? this.language.t('admin.deleteError'));
        this.deletingId.set(null);
      }
    });
  }

  sectionName(event: AdminEventRow): string {
    return this.language.current() === 'en' ? event.sectionNameEn : event.sectionNameRo;
  }

  categoryName(event: AdminEventRow): string {
    return this.language.current() === 'en' ? event.categoryNameEn : event.categoryNameRo;
  }

  scheduleLabel(event: AdminEventRow): string {
    if (!event.nextStartDateTime)
      return this.language.t('admin.noSchedule');

    const locale = this.language.current() === 'ro' ? 'ro-RO' : 'en-US';
    const formatted = new Intl.DateTimeFormat(locale, {
      day: '2-digit',
      month: 'short',
      hour: '2-digit',
      minute: '2-digit'
    }).format(new Date(event.nextStartDateTime));

    return event.nextVenueName ? `${formatted} / ${event.nextVenueName}` : formatted;
  }

  occupancyLabel(event: AdminEventRow): string {
    if (!event.capacity)
      return this.language.t('admin.openCapacity');

    return `${event.reservedQuantity}/${event.capacity}`;
  }
}
