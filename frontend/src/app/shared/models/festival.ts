export interface CurrentUser {
  id: string;
  name: string;
  email: string;
  roles: string[];
}

export interface Lookup {
  id: number;
  nameRo: string;
  nameEn: string;
}

export interface EventSchedule {
  id: number;
  eventId: number;
  eventTitle: string;
  stageId: number;
  stageName: string;
  venueName: string;
  startDateTime: string;
  endDateTime: string;
  isAllDay: boolean;
  price: number;
  capacityLimit: number | null;
  capacity: number;
  reservedQuantity: number;
}

export interface EventSummary {
  id: number;
  title: string;
  ageRating: string;
  categoryNameRo: string;
  categoryNameEn: string;
  sectionNameRo: string;
  sectionNameEn: string;
  requiresTicket: boolean;
  isPublished: boolean;
  imageUrl: string;
  schedules: EventSchedule[];
}

export interface AdminStats {
  events: number;
  artists: number;
  sponsors: number;
  venues: number;
}

export interface AdminEventRow {
  id: number;
  title: string;
  categoryNameRo: string;
  categoryNameEn: string;
  sectionNameRo: string;
  sectionNameEn: string;
  requiresTicket: boolean;
  scheduleCount: number;
  reservedQuantity: number;
  capacity: number;
  nextStartDateTime: string | null;
  nextVenueName: string;
}

export interface AdminDashboard {
  stats: AdminStats;
  events: AdminEventRow[];
}

export interface AdminEventDetail {
  id: number;
  title: string;
  description: string;
  festivalEditionId: number;
  festivalSectionId: number;
  eventCategoryId: number;
  country: string;
  language: string;
  durationMinutes: number;
  ageRating: string;
  requiresTicket: boolean;
  imageUrl: string;
  artistIds: number[];
  schedules: EventSchedule[];
}

export interface EventDetail extends EventSummary {
  description: string;
  country: string;
  language: string;
  durationMinutes: number;
  ageRating: string;
  artists: string[];
}

export type EventAccessState =
  | 'FREE_WALKIN'
  | 'FREE_RSVP_OPEN'
  | 'FREE_SOLD_OUT'
  | 'PASS_MISSING'
  | 'PASS_WALKIN'
  | 'PASS_RESERVE_OPEN'
  | 'PASS_SOLD_OUT'
  | 'ALREADY_RESERVED'
  | 'CLOSED'
  | 'LOGIN_REQUIRED';

export interface ScheduleAccess {
  eventScheduleId: number;
  state: EventAccessState;
  reservationRequired: boolean;
  isSoldOut: boolean;
  isClosed: boolean;
  capacity: number;
  reservedQuantity: number;
  remainingQuantity: number;
  maxQuantityPerUser: number;
  existingReservationId: number | null;
  existingReservationQuantity: number;
  eligiblePassIds: number[];
}

export interface EventAccess {
  eventId: number;
  isAuthenticated: boolean;
  requiresPass: boolean;
  schedules: ScheduleAccess[];
}

export interface Venue {
  id: number;
  name: string;
  address: string;
  city: string;
  totalCapacity: number;
  stages: Stage[];
}

export interface Stage {
  id: number;
  name: string;
  venueId: number;
  venueName: string;
  capacity: number;
}

export interface Artist {
  id: number;
  name: string;
  profession: string;
  countryCode: string;
  bio: string;
}

export interface Sponsor {
  id: number;
  name: string;
  category: string;
  logoUrl: string;
  websiteUrl: string;
}

export interface TicketPass {
  id: number;
  category: string;
  validFrom: string;
  validUntil: string;
  price: number;
  status: string;
  purchasedAt: string;
}

export interface Reservation {
  id: number;
  eventScheduleId: number;
  eventTitle: string;
  stageName: string;
  venueName: string;
  startDateTime: string;
  quantity: number;
  status: string;
  reservedAt: string;
}

export interface CreateEventRequest {
  title: string;
  description: string;
  festivalEditionId: number;
  festivalSectionId: number;
  eventCategoryId: number;
  country: string;
  language: string;
  durationMinutes: number;
  ageRating: string;
  requiresTicket: boolean;
  imageUrl: string;
  artistIds: number[];
  newArtists: CreateArtistRequest[];
  schedule: UpsertScheduleRequest | null;
}

export interface CreateArtistRequest {
  name: string;
  profession: string;
  countryCode: string;
  bio: string;
}

export interface UpsertScheduleRequest {
  id: number | null;
  stageId: number;
  startDateTime: string;
  endDateTime: string;
  isAllDay: boolean;
  price: number;
  capacityLimit: number | null;
  notes: string;
}
