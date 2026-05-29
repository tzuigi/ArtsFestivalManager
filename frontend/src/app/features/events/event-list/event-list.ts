import { CommonModule } from '@angular/common';
import { Component, HostListener, effect, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { debounceTime, distinctUntilChanged, merge } from 'rxjs';
import { LookupService } from '../../../core/services/lookup';
import { EventService } from '../../../core/services/event';
import { LanguageService } from '../../../core/services/language';
import { EventSummary, Lookup } from '../../../shared/models/festival';

type FilterMenuKey = 'sectionId' | 'categoryId' | 'date' | 'ageRating' | 'accessType';

@Component({
  selector: 'app-event-list',
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './event-list.html',
  styleUrl: './event-list.css'
})
export class EventList {
  private eventService = inject(EventService);
  private lookupService = inject(LookupService);
  private fb = inject(FormBuilder);
  language = inject(LanguageService);

  events = signal<EventSummary[]>([]);
  allEvents = signal<EventSummary[]>([]);
  sections = signal<Lookup[]>([]);
  categories = signal<Lookup[]>([]);
  ageRatings = signal<string[]>([]);
  availableDates = signal<string[]>([]);
  festivalPeriodLabel = signal<string>('');
  loading = signal(true);
  error = signal<string | null>(null);
  filterMenus = signal<Record<FilterMenuKey, boolean>>({
    sectionId: false,
    categoryId: false,
    date: false,
    ageRating: false,
    accessType: false
  });

  filterForm = this.fb.group({
    q: [''],
    sectionId: [''],
    categoryId: [''],
    date: [''],
    ageRating: ['all'],
    accessType: ['any']
  });

  constructor() {
    this.loadLookups();

    this.filterForm.controls.q.valueChanges
      .pipe(
        debounceTime(80),
        distinctUntilChanged(),
        takeUntilDestroyed()
      )
      .subscribe(() => this.applyLanguageSensitiveFilters());

    merge(
      this.filterForm.controls.sectionId.valueChanges.pipe(distinctUntilChanged()),
      this.filterForm.controls.categoryId.valueChanges.pipe(distinctUntilChanged()),
      this.filterForm.controls.date.valueChanges.pipe(distinctUntilChanged()),
      this.filterForm.controls.ageRating.valueChanges.pipe(distinctUntilChanged()),
      this.filterForm.controls.accessType.valueChanges.pipe(distinctUntilChanged())
    )
      .pipe(
        takeUntilDestroyed()
      )
      .subscribe(() => this.applyLanguageSensitiveFilters());

    effect(() => {
      this.language.current();
      this.applyLanguageSensitiveFilters();
      this.refreshFestivalPeriodLabel();
    });

    this.loadEvents();
  }

  loadEvents(): void {
    this.loading.set(true);
    this.error.set(null);
    this.eventService.getAll().subscribe({
      next: events => {
        this.allEvents.set(events);
        this.ageRatings.set(this.buildAgeRatings(events));
        const sortedDays = [...new Set(
          events.flatMap(event => event.schedules.map(schedule => schedule.startDateTime.slice(0, 10)))
        )].sort();

        this.availableDates.set(this.expandCalendarDays(sortedDays));
        this.refreshFestivalPeriodLabel();
        this.applyLanguageSensitiveFilters();
        this.loading.set(false);
      },
      error: err => {
        this.error.set(err.error?.message ?? this.language.t('events.loadError'));
        this.loading.set(false);
      }
    });
  }

  resetFilters(): void {
    this.filterForm.reset({ q: '', sectionId: '', categoryId: '', date: '', ageRating: 'all', accessType: 'any' });
    this.closeFilterMenus();
  }

  hasActiveFilters(): boolean {
    const value = this.filterForm.value;
    return Boolean(
      value.q?.trim()
      || value.sectionId
      || value.categoryId
      || value.date
      || (value.ageRating && value.ageRating !== 'all')
      || (value.accessType && value.accessType !== 'any')
    );
  }

  festivalEyebrow(): string {
    const period = this.festivalPeriodLabel();
    if (!period)
      return this.language.t('events.eyebrow');
    return `${this.language.t('events.city')} / ${period}`;
  }

  formatDateOption(value: string): string {
    const { day, month, year } = this.readDateParts(value);
    return `${day} ${this.monthNames()[month - 1]} ${year}`;
  }

  firstScheduleLabel(event: EventSummary): string {
    return this.scheduleLabel(event);
  }

  isFilterMenuOpen(menu: FilterMenuKey): boolean {
    return this.filterMenus()[menu];
  }

  toggleFilterMenu(event: MouseEvent, menu: FilterMenuKey): void {
    event.stopPropagation();
    this.filterMenus.set({
      sectionId: false,
      categoryId: false,
      date: false,
      ageRating: false,
      accessType: false,
      [menu]: !this.filterMenus()[menu]
    });
  }

  selectFilterOption(event: MouseEvent, menu: FilterMenuKey, value: string): void {
    event.stopPropagation();
    this.setFilterControl(menu, value);
    this.closeFilterMenus();
  }

  selectedSectionLabel(): string {
    const current = this.filterForm.value.sectionId ?? '';
    if (!current)
      return this.language.t('events.allSections');

    const selected = this.sections().find(section => String(section.id) === String(current));
    return selected ? this.language.lookupName(selected) : this.language.t('events.allSections');
  }

  selectedCategoryLabel(): string {
    const current = this.filterForm.value.categoryId ?? '';
    if (!current)
      return this.language.t('events.allCategories');

    const selected = this.categories().find(category => String(category.id) === String(current));
    return selected ? this.language.lookupName(selected) : this.language.t('events.allCategories');
  }

  selectedDateLabel(): string {
    const current = this.filterForm.value.date ?? '';
    return current ? this.formatDateOption(current) : this.language.t('events.allDates');
  }

  selectedAgeRatingLabel(): string {
    const current = this.filterForm.value.ageRating ?? 'all';
    return current === 'all' ? this.language.t('events.allAges') : this.language.ageRating(current);
  }

  selectedAccessTypeLabel(): string {
    const current = this.filterForm.value.accessType ?? 'any';
    if (current === 'free')
      return this.language.t('events.accessFree');
    if (current === 'pass')
      return this.language.t('events.accessPassRequired');
    return this.language.t('events.accessAny');
  }

  matchesLookupId(current: string | null | undefined, optionId: number): boolean {
    return `${current ?? ''}` === `${optionId}`;
  }

  scheduleLabel(event: EventSummary): string {
    const sorted = [...event.schedules].sort((a, b) => a.startDateTime.localeCompare(b.startDateTime));
    const first = sorted[0];
    if (!first) return this.language.t('events.unscheduled');

    const dates = [...new Set(sorted.map(schedule => this.formatDate(schedule.startDateTime)))];
    const venues = [...new Set(sorted.map(schedule => schedule.venueName))];
    const joiner = this.language.current() === 'ro' ? ' si ' : ' and ';

    return `${dates.join(joiner)} / ${this.formatTime(first.startDateTime)} / ${venues.join(', ')}`;
  }

  useFallbackImage(event: Event): void {
    const image = event.target as HTMLImageElement;
    image.src = 'https://images.unsplash.com/photo-1499364615650-ec38552f4f34?auto=format&fit=crop&w=1200&q=80';
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    const target = event.target as HTMLElement | null;
    if (!target?.closest('.select-wrap')) {
      this.closeFilterMenus();
    }
  }

  private formatDate(value: string): string {
    const { day, month } = this.readDateParts(value);
    return `${day} ${this.monthNames()[month - 1]}`;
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

  private readDateParts(value: string): { year: number; day: number; month: number; hour: number; minute: number } {
    const [datePart, timePart = '00:00'] = value.split('T');
    const [year, month, day] = datePart.split('-').map(Number);
    const [hour, minute] = timePart.split(':').map(Number);
    return { year, day, month, hour, minute };
  }

  private loadLookups(): void {
    this.lookupService.getSections().subscribe(sections => this.sections.set(sections));
    this.lookupService.getCategories().subscribe(categories => this.categories.set(categories));
  }

  private applyLanguageSensitiveFilters(): void {
    const query = this.normalize(this.filterForm.controls.q.value ?? '');
    const sectionId = this.filterForm.controls.sectionId.value ?? '';
    const categoryId = this.filterForm.controls.categoryId.value ?? '';
    const date = this.filterForm.controls.date.value ?? '';
    const ageRating = this.filterForm.controls.ageRating.value ?? 'all';
    const accessType = this.filterForm.controls.accessType.value ?? 'any';

    let filtered = this.allEvents();

    if (sectionId) {
      const selectedSection = this.sections().find(section => String(section.id) === String(sectionId));
      if (selectedSection) {
        filtered = filtered.filter(event =>
          event.sectionNameRo === selectedSection.nameRo && event.sectionNameEn === selectedSection.nameEn);
      }
    }

    if (categoryId) {
      const selectedCategory = this.categories().find(category => String(category.id) === String(categoryId));
      if (selectedCategory) {
        filtered = filtered.filter(event =>
          event.categoryNameRo === selectedCategory.nameRo && event.categoryNameEn === selectedCategory.nameEn);
      }
    }

    if (date) {
      filtered = filtered.filter(event => event.schedules.some(schedule => schedule.startDateTime.slice(0, 10) === date));
    }

    if (ageRating && ageRating !== 'all') {
      filtered = filtered.filter(event => event.ageRating === ageRating);
    }

    if (accessType === 'free') {
      filtered = filtered.filter(event => !event.requiresTicket);
    }

    if (accessType === 'pass') {
      filtered = filtered.filter(event => event.requiresTicket);
    }

    if (query.length) {
      filtered = filtered.filter(event =>
        this.normalize(this.language.eventTitle(event.title)).includes(query));
    }

    this.events.set(filtered);
  }

  private buildAgeRatings(events: EventSummary[]): string[] {
    return [...new Set(events.map(event => event.ageRating).filter(Boolean))]
      .filter(rating => rating !== 'All ages')
      .sort((left, right) => left.localeCompare(right, undefined, { numeric: true }));
  }

  private expandCalendarDays(sortedDays: string[]): string[] {
    const first = sortedDays[0];
    const last = sortedDays[sortedDays.length - 1];
    if (!first || !last)
      return [];

    const days: string[] = [];
    const cursor = new Date(`${first}T00:00:00Z`);
    const end = new Date(`${last}T00:00:00Z`);

    while (cursor <= end) {
      days.push(cursor.toISOString().slice(0, 10));
      cursor.setUTCDate(cursor.getUTCDate() + 1);
    }

    return days;
  }

  private buildFestivalPeriod(sortedDays: string[]): string {
    const first = sortedDays[0];
    const last = sortedDays[sortedDays.length - 1];
    if (!first || !last)
      return '';

    const start = this.readDateParts(first);
    const end = this.readDateParts(last);

    if (start.year === end.year && start.month === end.month) {
      return `${start.day}-${end.day} ${this.monthNames()[start.month - 1]} ${start.year}`;
    }

    if (start.year === end.year) {
      return `${start.day} ${this.monthNames()[start.month - 1]} - ${end.day} ${this.monthNames()[end.month - 1]} ${start.year}`;
    }

    return `${start.day} ${this.monthNames()[start.month - 1]} ${start.year} - ${end.day} ${this.monthNames()[end.month - 1]} ${end.year}`;
  }

  private refreshFestivalPeriodLabel(): void {
    const availableDates = this.availableDates();
    if (!availableDates.length) {
      this.festivalPeriodLabel.set('');
      return;
    }

    this.festivalPeriodLabel.set(this.buildFestivalPeriod(availableDates));
  }

  private monthNames(): string[] {
    return this.language.current() === 'ro'
      ? ['ianuarie', 'februarie', 'martie', 'aprilie', 'mai', 'iunie', 'iulie', 'august', 'septembrie', 'octombrie', 'noiembrie', 'decembrie']
      : ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'];
  }

  private setFilterControl(menu: FilterMenuKey, value: string): void {
    if (menu === 'sectionId') {
      this.filterForm.patchValue({ sectionId: value });
      return;
    }

    if (menu === 'categoryId') {
      this.filterForm.patchValue({ categoryId: value });
      return;
    }

    if (menu === 'date') {
      this.filterForm.patchValue({ date: value });
      return;
    }

    if (menu === 'ageRating') {
      this.filterForm.patchValue({ ageRating: value });
      return;
    }

    this.filterForm.patchValue({ accessType: value });
  }

  private closeFilterMenus(): void {
    if (!Object.values(this.filterMenus()).some(Boolean))
      return;

    this.filterMenus.set({
      sectionId: false,
      categoryId: false,
      date: false,
      ageRating: false,
      accessType: false
    });
  }

  private normalize(value: string): string {
    return value
      .normalize('NFD')
      .replace(/[\u0300-\u036f]/g, '')
      .toLowerCase()
      .trim();
  }
}
