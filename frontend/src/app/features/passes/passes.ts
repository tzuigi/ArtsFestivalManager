import { CommonModule } from '@angular/common';
import { Component, HostListener, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { LanguageService } from '../../core/services/language';
import { TicketPassService } from '../../core/services/ticket-pass';
import { TicketPass } from '../../shared/models/festival';

@Component({
  selector: 'app-passes',
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './passes.html',
  styleUrl: './passes.css'
})
export class Passes {
  private service = inject(TicketPassService);
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  language = inject(LanguageService);

  passes = signal<TicketPass[]>([]);
  message = signal<string | null>(null);
  error = signal<string | null>(null);
  submitted = signal(false);
  returnTo = signal<string | null>(null);
  isCategoryMenuOpen = signal(false);
  isDayMenuOpen = signal(false);
  hasGeneralPass = computed(() => this.passes().some(pass =>
    this.normalize(pass.category) === 'general' && this.normalize(pass.status) === 'confirmed'));
  availablePassDays = this.expandFestivalDays('2026-06-16', '2026-06-26');

  form = this.fb.group({
    category: ['General', Validators.required],
    day: ['2026-06-16', Validators.required],
    cardNumber: ['4111 1111 1111 1111', [Validators.required, Validators.pattern(/^(?:\d[ -]?){12,19}$/)]],
    cardExpiration: ['12/30', [Validators.required, Validators.pattern(/^(0[1-9]|1[0-2])\/(\d{2}|\d{4})$/)]],
    cvv: ['123', [Validators.required, Validators.pattern(/^\d{3,4}$/)]]
  });

  constructor() {
    this.returnTo.set(this.route.snapshot.queryParamMap.get('returnTo'));
    this.form.controls.category.valueChanges.subscribe(category => {
      if (category !== 'Day') {
        this.form.controls.day.setValue('2026-06-16', { emitEvent: false });
      }
    });
    this.load();
  }

  load(): void {
    this.service.getMine().subscribe(passes => this.passes.set(passes));
  }

  showError(controlName: string): boolean {
    const control = this.form.controls[controlName as keyof typeof this.form.controls];
    return control.invalid && (control.touched || this.submitted());
  }

  fieldError(controlName: string): string | null {
    const control = this.form.controls[controlName as keyof typeof this.form.controls];
    if (!this.showError(controlName)) return null;
    if (control.hasError('required')) return this.language.t('auth.required');
    if (controlName === 'cardNumber' && control.hasError('pattern')) return this.language.t('validation.cardDigits');
    if (controlName === 'cardExpiration' && control.hasError('pattern')) return this.language.t('validation.cardExpiration');
    if (control.hasError('pattern')) return this.language.t('validation.cvv');
    return this.language.t('auth.invalid');
  }

  isDayCategory(): boolean {
    return this.form.controls.category.value === 'Day';
  }

  selectedCategoryLabel(): string {
    return this.passCategoryLabel(this.form.controls.category.value ?? 'General');
  }

  passPrice(): number {
    return this.isDayCategory() ? 45 : 250;
  }

  passCategoryLabel(category: string): string {
    return this.language.passCategory(category);
  }

  passStatusLabel(status: string): string {
    return this.language.status(status);
  }

  formatPassDate(value: string): string {
    const [year, month, day] = value.slice(0, 10).split('-').map(Number);
    return `${day} ${this.monthNames()[month - 1]} ${year}`;
  }

  formatRon(value: number): string {
    const locale = this.language.current() === 'ro' ? 'ro-RO' : 'en-US';
    return `${new Intl.NumberFormat(locale, { maximumFractionDigits: 0 }).format(value)} RON`;
  }

  buildPassWindow(): { validFrom: string; validUntil: string } {
    if (!this.isDayCategory()) {
      return { validFrom: '2026-06-16T00:00:00Z', validUntil: '2026-06-26T23:59:00Z' };
    }

    const day = this.form.controls.day.value ?? '2026-06-16';
    return {
      validFrom: `${day}T00:00:00Z`,
      validUntil: `${day}T23:59:00Z`
    };
  }

  returnRoute(): string {
    return this.returnTo() ?? '/events';
  }

  selectedDayLabel(): string {
    const selected = this.form.controls.day.value ?? '2026-06-16';
    return this.formatDateOption(selected);
  }

  passDayLabel(day: string): string {
    return this.formatDateOption(day);
  }

  toggleCategoryMenu(event: MouseEvent): void {
    event.stopPropagation();
    this.isDayMenuOpen.set(false);
    this.isCategoryMenuOpen.set(!this.isCategoryMenuOpen());
  }

  selectCategory(event: MouseEvent, category: string): void {
    event.stopPropagation();
    this.form.controls.category.setValue(category);
    this.isCategoryMenuOpen.set(false);
  }

  toggleDayMenu(event: MouseEvent): void {
    event.stopPropagation();
    this.isCategoryMenuOpen.set(false);
    this.isDayMenuOpen.set(!this.isDayMenuOpen());
  }

  selectDay(event: MouseEvent, day: string): void {
    event.stopPropagation();
    this.form.controls.day.setValue(day);
    this.isDayMenuOpen.set(false);
  }

  purchase(): void {
    this.submitted.set(true);
    if (this.hasGeneralPass()) {
      this.message.set(null);
      this.error.set(this.language.t('passes.generalLocked'));
      return;
    }

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const value = this.form.getRawValue();
    const window = this.buildPassWindow();
    this.service.purchase({
      category: value.category ?? 'General',
      validFrom: window.validFrom,
      validUntil: window.validUntil,
      price: this.passPrice(),
      cardNumber: (value.cardNumber ?? '').replace(/[\s-]/g, ''),
      cardExpiration: value.cardExpiration ?? '',
      cvv: value.cvv ?? ''
    }).subscribe({
      next: () => {
        this.message.set(this.language.t('passes.confirmed'));
        this.error.set(null);
        this.load();
      },
      error: err => {
        this.message.set(null);
        this.error.set(err.error?.message ?? this.language.t('passes.failed'));
      }
    });
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    const target = event.target as HTMLElement | null;
    if (!target?.closest('.select-wrap')) {
      this.isCategoryMenuOpen.set(false);
      this.isDayMenuOpen.set(false);
    }
  }

  private formatDateOption(value: string): string {
    const [year, month, day] = value.split('-').map(Number);
    return `${day} ${this.monthNames()[month - 1]} ${year}`;
  }

  private expandFestivalDays(start: string, end: string): string[] {
    const days: string[] = [];
    const cursor = new Date(`${start}T00:00:00Z`);
    const endDate = new Date(`${end}T00:00:00Z`);

    while (cursor <= endDate) {
      days.push(cursor.toISOString().slice(0, 10));
      cursor.setUTCDate(cursor.getUTCDate() + 1);
    }

    return days;
  }

  private monthNames(): string[] {
    return this.language.current() === 'ro'
      ? ['ianuarie', 'februarie', 'martie', 'aprilie', 'mai', 'iunie', 'iulie', 'august', 'septembrie', 'octombrie', 'noiembrie', 'decembrie']
      : ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'];
  }

  private normalize(value: string): string {
    return value.trim().toLowerCase();
  }
}
