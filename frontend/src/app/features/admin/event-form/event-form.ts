import { CommonModule } from '@angular/common';
import { Component, HostListener, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { forkJoin, of } from 'rxjs';
import { AdminService } from '../../../core/services/admin';
import { ArtistService } from '../../../core/services/artist';
import { LanguageService } from '../../../core/services/language';
import { LookupService } from '../../../core/services/lookup';
import { VenueService } from '../../../core/services/venue';
import { Artist, CreateArtistRequest, Lookup, Stage } from '../../../shared/models/festival';

type LookupControlName = 'festivalEditionId' | 'festivalSectionId' | 'eventCategoryId' | 'stageId';

@Component({
  selector: 'app-event-form',
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './event-form.html',
  styleUrl: './event-form.css'
})
export class EventForm {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private adminService = inject(AdminService);
  private lookupService = inject(LookupService);
  private artistService = inject(ArtistService);
  private venueService = inject(VenueService);
  language = inject(LanguageService);

  eventId = Number(this.route.snapshot.paramMap.get('id'));
  editions = signal<Lookup[]>([]);
  sections = signal<Lookup[]>([]);
  categories = signal<Lookup[]>([]);
  artists = signal<Artist[]>([]);
  stages = signal<Stage[]>([]);
  selectedArtistIds = signal<number[]>([]);
  newArtists = signal<CreateArtistRequest[]>([]);
  artistSearch = signal('');
  openLookup = signal<LookupControlName | 'ageRating' | null>(null);
  error = signal<string | null>(null);
  loading = signal(true);
  submitted = signal(false);

  ageRatingOptions: string[] = ['All ages', '12+', '14+', '15+', '16+', '18+'];

  form = this.fb.group({
    title: ['', Validators.required],
    description: ['', Validators.required],
    festivalEditionId: [0, [Validators.required, Validators.min(1)]],
    festivalSectionId: [0, [Validators.required, Validators.min(1)]],
    eventCategoryId: [0, [Validators.required, Validators.min(1)]],
    country: ['Romania'],
    language: ['Romanian'],
    durationMinutes: [90, [Validators.required, Validators.min(1)]],
    ageRating: ['All ages'],
    requiresTicket: [false],
    imageUrl: [''],
    scheduleId: [null as number | null],
    stageId: [0, [Validators.required, Validators.min(1)]],
    startDateTime: ['', Validators.required],
    endDateTime: ['', Validators.required],
    price: [0, [Validators.required, Validators.min(0)]],
    capacityLimit: [null as number | null, [Validators.min(1)]],
    notes: ['']
  });

  newArtistForm = this.fb.group({
    name: [''],
    profession: [''],
    countryCode: ['RO', [Validators.minLength(2), Validators.maxLength(2)]],
    bio: ['']
  });

  constructor() {
    const eventRequest = this.eventId ? this.adminService.getEvent(this.eventId) : of(null);

    forkJoin({
      editions: this.lookupService.getEditions(),
      sections: this.lookupService.getSections(),
      categories: this.lookupService.getCategories(),
      artists: this.artistService.getAll(),
      stages: this.venueService.getStages(),
      event: eventRequest
    }).subscribe(data => {
      this.editions.set(data.editions);
      this.sections.set(data.sections);
      this.categories.set(data.categories);
      this.artists.set(data.artists);
      this.stages.set(data.stages);
      if (data.event) {
        const primarySchedule = data.event.schedules[0] ?? null;
        this.form.patchValue({
          title: data.event.title,
          description: data.event.description,
          festivalEditionId: data.event.festivalEditionId,
          festivalSectionId: data.event.festivalSectionId,
          eventCategoryId: data.event.eventCategoryId,
          country: data.event.country,
          language: data.event.language,
          durationMinutes: data.event.durationMinutes,
          ageRating: data.event.ageRating,
          requiresTicket: data.event.requiresTicket,
          imageUrl: data.event.imageUrl,
          scheduleId: primarySchedule?.id ?? null,
          stageId: primarySchedule?.stageId ?? 0,
          startDateTime: this.toDateTimeInput(primarySchedule?.startDateTime),
          endDateTime: this.toDateTimeInput(primarySchedule?.endDateTime),
          price: primarySchedule?.price ?? 0,
          capacityLimit: primarySchedule?.capacityLimit ?? primarySchedule?.capacity ?? null,
          notes: ''
        });
        this.selectedArtistIds.set(data.event.artistIds);
      } else {
        const now = new Date();
        now.setDate(now.getDate() + 1);
        now.setMinutes(0, 0, 0);
        const end = new Date(now);
        end.setMinutes(end.getMinutes() + Number(this.form.controls.durationMinutes.value ?? 90));
        this.form.patchValue({
          festivalEditionId: data.editions[0]?.id ?? 0,
          festivalSectionId: data.sections[0]?.id ?? 0,
          eventCategoryId: data.categories[0]?.id ?? 0,
          stageId: data.stages[0]?.id ?? 0,
          startDateTime: this.toDateTimeInput(now.toISOString()),
          endDateTime: this.toDateTimeInput(end.toISOString()),
          capacityLimit: data.stages[0]?.capacity ?? null
        });
      }
      this.loading.set(false);
    }, err => {
      this.error.set(err.error?.message ?? this.language.t('admin.loadError'));
      this.loading.set(false);
    });
  }

  toggleArtist(id: number, checked: boolean): void {
    this.selectedArtistIds.update(ids => checked ? [...ids, id] : ids.filter(item => item !== id));
  }

  isArtistSelected(id: number): boolean {
    return this.selectedArtistIds().includes(id);
  }

  filteredArtists(): Artist[] {
    const query = this.artistSearch().trim().toLowerCase();
    if (!query) return this.artists();

    return this.artists().filter(artist =>
      `${artist.name} ${artist.profession} ${artist.countryCode}`.toLowerCase().includes(query));
  }

  addNewArtist(): void {
    const value = this.newArtistForm.getRawValue();
    const name = (value.name ?? '').trim();
    const profession = (value.profession ?? '').trim();
    const countryCode = (value.countryCode ?? '').trim().toUpperCase();

    if (!name || !profession || countryCode.length !== 2) {
      this.newArtistForm.markAllAsTouched();
      return;
    }

    this.newArtists.update(items => [
      ...items,
      {
        name,
        profession,
        countryCode,
        bio: (value.bio ?? '').trim()
      }
    ]);

    this.newArtistForm.reset({ name: '', profession: '', countryCode: 'RO', bio: '' });
  }

  removeNewArtist(index: number): void {
    this.newArtists.update(items => items.filter((_, itemIndex) => itemIndex !== index));
  }

  toggleLookup(controlName: LookupControlName, event: MouseEvent): void {
    event.stopPropagation();
    this.openLookup.update(current => current === controlName ? null : controlName);
  }

  selectLookup(controlName: LookupControlName, id: number, event: MouseEvent): void {
    event.stopPropagation();
    this.form.controls[controlName].setValue(id);
    this.form.controls[controlName].markAsDirty();
    this.form.controls[controlName].markAsTouched();
    this.openLookup.set(null);
  }

  toggleAgeRating(event: MouseEvent): void {
    event.stopPropagation();
    this.openLookup.update(current => current === 'ageRating' ? null : 'ageRating');
  }

  selectAgeRating(rating: string, event: MouseEvent): void {
    event.stopPropagation();
    this.form.controls.ageRating.setValue(rating);
    this.form.controls.ageRating.markAsDirty();
    this.form.controls.ageRating.markAsTouched();
    this.openLookup.set(null);
  }

  selectedAgeRatingLabel(): string {
    const current = this.form.controls.ageRating.value ?? 'All ages';
    return this.language.ageRating(current);
  }

  selectedLookupLabel(controlName: LookupControlName, options: Lookup[]): string {
    if (controlName === 'stageId') {
      const selectedId = Number(this.form.controls.stageId.value ?? 0);
      const selected = this.stages().find(stage => stage.id === selectedId);
      return selected ? this.stageLabel(selected) : this.language.t('admin.selectPlaceholder');
    }

    const selectedId = Number(this.form.controls[controlName].value ?? 0);
    const selected = options.find(option => option.id === selectedId);
    return selected ? this.language.lookupName(selected) : this.language.t('admin.selectPlaceholder');
  }

  isSelectedLookup(controlName: LookupControlName, id: number): boolean {
    return Number(this.form.controls[controlName].value ?? 0) === id;
  }

  stageLabel(stage: Stage): string {
    return `${stage.venueName} / ${stage.name} (${stage.capacity})`;
  }

  @HostListener('document:click')
  closeMenus(): void {
    this.openLookup.set(null);
  }

  showError(controlName: string): boolean {
    const control = this.form.controls[controlName as keyof typeof this.form.controls];
    return control.invalid && (control.touched || this.submitted());
  }

  fieldError(controlName: string): string | null {
    const control = this.form.controls[controlName as keyof typeof this.form.controls];
    if (!this.showError(controlName)) return null;
    if (control.hasError('required')) return this.language.t('auth.required');
    if (control.hasError('min')) return controlName === 'durationMinutes'
      ? this.language.t('admin.durationMin')
      : this.language.t('admin.selectValid');
    return this.language.t('auth.invalid');
  }

  save(): void {
    this.submitted.set(true);
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const value = this.form.getRawValue();
    const payload = {
      title: value.title ?? '',
      description: value.description ?? '',
      festivalEditionId: Number(value.festivalEditionId),
      festivalSectionId: Number(value.festivalSectionId),
      eventCategoryId: Number(value.eventCategoryId),
      country: value.country ?? '',
      language: value.language ?? '',
      durationMinutes: Number(value.durationMinutes ?? 0),
      ageRating: value.ageRating ?? '',
      requiresTicket: Boolean(value.requiresTicket),
      imageUrl: value.imageUrl ?? '',
      artistIds: this.selectedArtistIds(),
      newArtists: this.newArtists(),
      schedule: {
        id: value.scheduleId,
        stageId: Number(value.stageId),
        startDateTime: value.startDateTime ?? '',
        endDateTime: value.endDateTime ?? '',
        isAllDay: false,
        price: Number(value.price ?? 0),
        capacityLimit: value.capacityLimit == null ? null : Number(value.capacityLimit),
        notes: value.notes ?? ''
      }
    };

    const request = this.eventId
      ? this.adminService.updateEvent(this.eventId, payload)
      : this.adminService.createEvent(payload);

    request.subscribe({
      next: () => this.router.navigate(['/admin'], { queryParams: this.language.queryParams() }),
      error: err => this.error.set(err.error?.message ?? this.language.t('admin.saveError'))
    });
  }

  private toDateTimeInput(value?: string | null): string {
    if (!value) return '';
    const date = new Date(value);
    if (Number.isNaN(date.getTime())) return '';
    const local = new Date(date.getTime() - date.getTimezoneOffset() * 60000);
    return local.toISOString().slice(0, 16);
  }
}
