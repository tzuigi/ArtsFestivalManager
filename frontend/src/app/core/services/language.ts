import { Injectable, signal } from '@angular/core';
import { NavigationEnd, Params, Router } from '@angular/router';
import { filter } from 'rxjs';
import { EventSummary, Lookup } from '../../shared/models/festival';

export type AppLanguage = 'en' | 'ro';

const eventTitles: Record<string, string> = {
  'Concert pop': 'Pop concert',
  'Seară de jazz': 'Jazz evening',
  'Gală de muzică clasică': 'Classical music gala',
  'Muzică latino': 'Latin music night',
  'Blues de noapte': 'Late-night blues',
  'Expoziție artă urbană': 'Urban art exhibition',
  'Expoziție sculptură contemporană': 'Contemporary sculpture exhibition',
  'Fotografie de stradă': 'Street photography exhibition',
  'Instalație multimedia': 'Multimedia installation',
  'Comedie clasică': 'Classic comedy',
  'Tragedie modernă': 'Modern tragedy',
  'Teatru absurd': 'Absurd theatre',
  'Atelier de fotografie pentru începători': 'Photography workshop for beginners',
  'Laborator de scriere creativă': 'Creative writing lab',
  'Atelier de artă digitală': 'Digital art workshop',
  'Atelier de dans contemporan': 'Contemporary dance workshop',
  'Proiecție film cult': 'Cult film screening',
  'Scurtmetraje independente': 'Independent short films',
  'Film românesc restaurat': 'Restored Romanian film',
  'Lansare volum poezie contemporană': 'Contemporary poetry book launch',
  'Lansare roman contemporan': 'Contemporary novel launch',
  'Lansare eseu cultural': 'Cultural essay launch',
  'Indie românesc': 'Romanian indie night',
  'Sesiune techno minimal': 'Minimal techno session',
  'Sesiune house': 'House session',
  'Sesiune trance clasică': 'Classic trance session'
};

const eventDescriptions: Record<string, string> = {
  'Concert pop': 'Large pop concert with live band, choreography and projection design.',
  'Seară de jazz': 'Jazz evening with contemporary arrangements and acoustic improvisation.',
  'Gală de muzică clasică': 'Classical gala featuring orchestral highlights and guest vocal performances.',
  'Muzică latino': 'Latin music event with dance-driven rhythms and open-air staging.',
  'Blues de noapte': 'Late-night blues concert with electric guitar and small ensemble.',
  'Expoziție artă urbană': 'Urban art exhibition with graphic works, posters and visual interventions in public space.',
  'Expoziție sculptură contemporană': 'Exhibition focused on contemporary sculpture and material experiments.',
  'Fotografie de stradă': 'Street photography selection documenting urban life and public spaces.',
  'Instalație multimedia': 'Multimedia installation combining sound, light and interactive visual elements.',
  'Comedie clasică': 'Classic comedy staged in a contemporary rhythm, focused on text, gesture and ensemble play.',
  'Tragedie modernă': 'Modern tragedy with minimalist staging and psychological focus.',
  'Teatru absurd': 'Absurd theatre piece built around fragmented dialogue and visual composition.',
  'Atelier de fotografie pentru începători': 'Introductory workshop about composition, natural light and visual storytelling.',
  'Laborator de scriere creativă': 'Practical session about character, dialogue and short-form writing.',
  'Atelier de artă digitală': 'Hands-on digital art workshop on composition, layers and visual storytelling.',
  'Atelier de dans contemporan': 'Contemporary dance workshop centered on movement, rhythm and stage expression.',
  'Proiecție film cult': 'Outdoor screening followed by a short discussion with the programming team.',
  'Scurtmetraje independente': 'Independent short films block followed by audience Q&A.',
  'Film românesc restaurat': 'Restored Romanian film screening with contextual notes from curators.',
  'Lansare volum poezie contemporană': 'Book launch with readings, discussion and signing session.',
  'Lansare roman contemporan': 'Contemporary novel launch with live reading and moderated conversation.',
  'Lansare eseu cultural': 'Cultural essay launch focused on current debates in arts and society.',
  'Indie românesc': 'Indie concert with an evening program in a club venue.',
  'Sesiune techno minimal': 'Late-night minimal techno set in an indoor club space.',
  'Sesiune house': 'House music set with a groove-focused dancefloor format.',
  'Sesiune trance clasică': 'Classic trance night with extended DJ sets and visual lights.'
};

const normalizeLookupKey = (value: string): string => value
  .normalize('NFD')
  .replace(/[\u0300-\u036f]/g, '')
  .toLowerCase()
  .trim();

const eventTitlesByNormalizedKey: Record<string, string> = Object.fromEntries(
  Object.entries(eventTitles).map(([key, value]) => [normalizeLookupKey(key), value])
);

const eventDescriptionsByNormalizedKey: Record<string, string> = Object.fromEntries(
  Object.entries(eventDescriptions).map(([key, value]) => [normalizeLookupKey(key), value])
);

const eventTitleFallbacksByNormalizedKey: Record<string, string> = {
  'concert pop': 'Pop concert',
  'seara de jazz': 'Jazz evening',
  'gala de muzica clasica': 'Classical music gala',
  'muzica latino': 'Latin music night',
  'blues de noapte': 'Late-night blues',
  'expozitie arta urbana': 'Urban art exhibition',
  'expozitie sculptura contemporana': 'Contemporary sculpture exhibition',
  'fotografie de strada': 'Street photography exhibition',
  'instalatie multimedia': 'Multimedia installation',
  'comedie clasica': 'Classic comedy',
  'tragedie moderna': 'Modern tragedy',
  'teatru absurd': 'Absurd theatre',
  'atelier de fotografie pentru incepatori': 'Photography workshop for beginners',
  'laborator de scriere creativa': 'Creative writing lab',
  'atelier de arta digitala': 'Digital art workshop',
  'atelier de dans contemporan': 'Contemporary dance workshop',
  'proiectie film cult': 'Cult film screening',
  'scurtmetraje independente': 'Independent short films',
  'film romanesc restaurat': 'Restored Romanian film',
  'lansare volum poezie contemporana': 'Contemporary poetry book launch',
  'lansare roman contemporan': 'Contemporary novel launch',
  'lansare eseu cultural': 'Cultural essay launch',
  'indie romanesc': 'Romanian indie night',
  'sesiune techno minimal': 'Minimal techno session',
  'sesiune house': 'House session',
  'sesiune trance clasica': 'Classic trance session'
};

const eventDescriptionFallbacksByNormalizedKey: Record<string, string> = {
  'concert pop': 'Large pop concert with live band, choreography and projection design.',
  'seara de jazz': 'Jazz evening with contemporary arrangements and acoustic improvisation.',
  'gala de muzica clasica': 'Classical gala featuring orchestral highlights and guest vocal performances.',
  'muzica latino': 'Latin music event with dance-driven rhythms and open-air staging.',
  'blues de noapte': 'Late-night blues concert with electric guitar and small ensemble.',
  'expozitie arta urbana': 'Urban art exhibition with graphic works, posters and visual interventions in public space.',
  'expozitie sculptura contemporana': 'Exhibition focused on contemporary sculpture and material experiments.',
  'fotografie de strada': 'Street photography selection documenting urban life and public spaces.',
  'instalatie multimedia': 'Multimedia installation combining sound, light and interactive visual elements.',
  'comedie clasica': 'Classic comedy staged in a contemporary rhythm, focused on text, gesture and ensemble play.',
  'tragedie moderna': 'Modern tragedy with minimalist staging and psychological focus.',
  'teatru absurd': 'Absurd theatre piece built around fragmented dialogue and visual composition.',
  'atelier de fotografie pentru incepatori': 'Introductory workshop about composition, natural light and visual storytelling.',
  'laborator de scriere creativa': 'Practical session about character, dialogue and short-form writing.',
  'atelier de arta digitala': 'Hands-on digital art workshop on composition, layers and visual storytelling.',
  'atelier de dans contemporan': 'Contemporary dance workshop centered on movement, rhythm and stage expression.',
  'proiectie film cult': 'Outdoor screening followed by a short discussion with the programming team.',
  'scurtmetraje independente': 'Independent short films block followed by audience Q&A.',
  'film romanesc restaurat': 'Restored Romanian film screening with contextual notes from curators.',
  'lansare volum poezie contemporana': 'Book launch with readings, discussion and signing session.',
  'lansare roman contemporan': 'Contemporary novel launch with live reading and moderated conversation.',
  'lansare eseu cultural': 'Cultural essay launch focused on current debates in arts and society.',
  'indie romanesc': 'Indie concert with an evening program in a club venue.',
  'sesiune techno minimal': 'Late-night minimal techno set in an indoor club space.',
  'sesiune house': 'House music set with a groove-focused dancefloor format.',
  'sesiune trance clasica': 'Classic trance night with extended DJ sets and visual lights.'
};

const sponsorCategories: Record<string, { en: string; ro: string }> = {
  General: { en: 'General', ro: 'General' },
  Financiar: { en: 'Financial', ro: 'Financiar' },
  Logistic: { en: 'Logistics', ro: 'Logistic' },
  Media: { en: 'Media', ro: 'Media' },
  Tehnologic: { en: 'Technology', ro: 'Tehnologic' },
  Cultural: { en: 'Cultural', ro: 'Cultural' }
};

const translations: Record<AppLanguage, Record<string, string>> = {
  en: {
    'brand.title': 'Just a Regular Arts Festival',
    'brand.subtitle': '',
    'nav.program': 'Program',
    'nav.partners': 'Partners',
    'nav.passes': 'Passes',
    'nav.reservations': 'Reservations',
    'nav.myAccess': 'My Account',
    'nav.admin': 'Admin',
    'nav.login': 'Login',
    'nav.register': 'Register',
    'nav.logout': 'Logout',
    'nav.darkMode': 'Dark mode',
    'nav.lightMode': 'Light mode',
    'nav.darkLightMode': 'Dark/Light Mode',
    'ui.scrollTop': 'Scroll to top',
    'events.eyebrow': 'Bucharest / June 2026',
    'events.city': 'Bucharest',
    'events.title': 'Just a Regular Arts Festival',
    'events.intro': 'Concerts, exhibitions, theatre, film, workshops and night sessions across independent venues.',
    'events.published': 'Published events',
    'events.sections': 'Sections',
    'events.categories': 'Categories',
    'events.search': 'Search...',
    'events.filterSections': 'Sections',
    'events.filterCategories': 'Event category',
    'events.filterDates': 'Dates',
    'events.filterAgeRatings': 'Age ratings',
    'events.filterAdmission': 'Admission Type',
    'events.allSections': 'All sections',
    'events.allCategories': 'All categories',
    'events.allDates': 'All dates',
    'events.allAges': 'All ages',
    'events.allAccessTypes': 'All access types',
    'events.accessAny': 'Any',
    'events.accessFree': 'Free access',
    'events.accessPassRequired': 'Pass Required',
    'events.apply': 'Apply',
    'events.reset': 'Reset',
    'events.loading': 'Loading program...',
    'events.passRequired': 'Pass required',
    'events.freeAccess': 'Free access',
    'events.free': 'Free access',
    'events.details': 'Details',
    'events.unscheduled': 'Unscheduled',
    'events.loadError': 'Program could not be loaded.',
    'detail.back': 'Back to program',
    'detail.duration': 'Duration',
    'detail.ageRating': 'Age rating',
    'detail.artists': 'Artists',
    'detail.program': 'Program',
    'detail.schedule': 'Schedule',
    'detail.access': 'Access',
    'detail.pass': 'Pass',
    'detail.selectPass': 'Select pass',
    'detail.reserved': 'reserved',
    'detail.reserve': 'Reserve',
    'detail.rsvp': 'RSVP',
    'detail.reserveIncluded': 'Reserve spot (included with pass)',
    'detail.loginToReserve': 'Login to reserve',
    'detail.freeWalkIn': 'Free entry. No reservation needed.',
    'detail.passWalkIn': 'Valid pass. No reservation needed.',
    'detail.soldOut': 'Sold out',
    'detail.closed': 'Reservations are closed.',
    'detail.viewPasses': 'Buy pass',
    'detail.alreadyReserved': 'Reserved',
    'detail.spotsLeft': 'spots left',
    'detail.quantity': 'Quantity',
    'detail.cancelled': 'Reservation cancelled.',
    'detail.loginRequired': 'Login is required for reservations.',
    'detail.confirmed': 'Reservation confirmed.',
    'detail.failed': 'Reservation failed.',
    'detail.notFound': 'Event not found.',
    'auth.loginTitle': 'Login',
    'auth.registerTitle': 'Register',
    'auth.fullName': 'Full name',
    'auth.email': 'Email',
    'auth.password': 'Password',
    'auth.confirmPassword': 'Confirm password',
    'auth.loginButton': 'Login',
    'auth.registerButton': 'Register',
    'auth.createAccount': 'Create account',
    'auth.haveAccount': 'Login',
    'auth.registered': 'Account created. Log in with your credentials.',
    'auth.required': 'This field is required.',
    'auth.emailInvalid': 'Enter a valid email address.',
    'auth.min3': 'Use at least 3 characters.',
    'auth.min6': 'Use at least 6 characters.',
    'auth.passwordPolicy': 'Use at least 6 characters, one lowercase letter and one special character.',
    'auth.invalid': 'Invalid value.',
    'auth.confirmRequired': 'Confirm the password.',
    'auth.passwordMismatch': 'Passwords do not match.',
    'auth.loginError': 'Email or password is incorrect.',
    'auth.registerError': 'Registration failed.',
    'passes.title': 'Passes',
    'passes.category': 'Category',
    'passes.categoryGeneral': 'General pass',
    'passes.categoryDay': 'Day pass',
    'passes.validFrom': 'Valid from',
    'passes.validUntil': 'Valid until',
    'passes.price': 'Price',
    'passes.day': 'Pass day',
    'passes.card': 'Card',
    'passes.cardNumber': 'Card number',
    'passes.cardExpiration': 'Expiration date',
    'passes.securityCode': 'Security code (CVV)',
    'passes.purchase': 'Purchase',
    'passes.mine': 'My passes',
    'passes.backToEvent': 'Back to event',
    'passes.confirmed': 'Pass confirmed.',
    'passes.failed': 'Pass purchase failed.',
    'passes.generalLocked': 'Purchasing is blocked on this account because it already has a confirmed general pass. Passes are account-bound and cannot be shared or bought in multiple copies on one account.',
    'passes.lockedAction': 'Already covered by general pass',
    'passes.dateRange': 'Valid until must be after valid from.',
    'validation.nonNegative': 'Value cannot be negative.',
    'validation.cardDigits': 'Use at least 12 digits.',
    'validation.cardExpiration': 'Use MM/YY or MM/YYYY.',
    'validation.cvv': 'Use 3 or 4 digits.',
    'reservations.title': 'Reservations',
    'reservations.cancel': 'Cancel',
    'reservations.loadError': 'Reservations could not be loaded.',
    'access.title': 'My Account',
    'access.generalPass': 'General pass',
    'access.dayPasses': 'Active day passes',
    'status.confirmed': 'Confirmed',
    'status.cancelled': 'Cancelled',
    'status.pending': 'Pending',
    'access.upcoming': 'Upcoming reservations',
    'access.passesTab': 'Passes',
    'access.reservationsTab': 'Reservations',
    'access.active': 'Active',
    'access.inactive': 'Not active',
    'access.summaryError': 'Access summary could not be loaded.',
    'common.loading': 'Loading...',
    'admin.eyebrow': 'Operations desk',
    'admin.titleDashboard': 'Admin console',
    'admin.dashboardIntro': 'Manage event publishing, access rules, capacity pressure, and editorial data from one place.',
    'admin.events': 'Events',
    'admin.artists': 'Artists',
    'admin.sponsors': 'Sponsors',
    'admin.venues': 'Venues',
    'admin.newEvent': 'New event',
    'admin.eventInventory': 'Event inventory',
    'admin.refresh': 'Refresh',
    'admin.edit': 'Edit',
    'admin.delete': 'Delete',
    'admin.deleting': 'Deleting',
    'admin.deleteConfirm': 'Delete this event? This cannot be undone.',
    'admin.deleteError': 'Event could not be deleted.',
    'admin.loadError': 'Admin data could not be loaded.',
    'admin.emptyEvents': 'No events are listed yet.',
    'admin.passRequired': 'Pass required',
    'admin.freeAccess': 'Free access',
    'admin.nextSlot': 'Next slot',
    'admin.occupancy': 'Occupancy',
    'admin.noSchedule': 'No schedule',
    'admin.openCapacity': 'Open capacity',
    'admin.backToDashboard': 'Back to admin',
    'admin.eventEditor': 'Event editor',
    'admin.formIntro': 'Keep the public event page, access model, and catalog metadata aligned before publishing.',
    'admin.coreInfo': 'Core information',
    'admin.classification': 'Classification',
    'admin.media': 'Media',
    'admin.durationMinutes': 'Duration, minutes',
    'admin.country': 'Country',
    'admin.language': 'Language',
    'admin.selectPlaceholder': 'Select option',
    'admin.imagePreview': 'Event image preview',
    'admin.editEvent': 'Edit event',
    'admin.title': 'Title',
    'admin.edition': 'Edition',
    'admin.section': 'Section',
    'admin.category': 'Category',
    'admin.ageRating': 'Age rating',
    'admin.imageUrl': 'Image URL',
    'admin.description': 'Description',
    'admin.requiresTicket': 'Requires ticket',
    'admin.slot': 'Primary slot',
    'admin.stage': 'Stage',
    'admin.startDateTime': 'Starts',
    'admin.endDateTime': 'Ends',
    'admin.price': 'Price',
    'admin.capacityLimit': 'Occupancy limit',
    'admin.notes': 'Notes',
    'admin.artistSearch': 'Search artists',
    'admin.artistSearchPlaceholder': 'Type a name, role, or country',
    'admin.newArtist': 'New artist entry',
    'admin.artistName': 'Name',
    'admin.artistProfession': 'Profession',
    'admin.artistCountryCode': 'Country code',
    'admin.artistBio': 'Bio',
    'admin.addArtist': 'Add artist',
    'admin.removeArtist': 'Remove artist',
    'admin.save': 'Save',
    'admin.newEventTitle': 'New event',
    'admin.durationMin': 'Duration must be at least 1 minute.',
    'admin.selectValid': 'Select a valid option.',
    'admin.saveError': 'Event could not be saved.',
    'partners.eyebrow': 'Festival partners',
    'partners.title': 'Partners',
    'partners.intro': 'Organizations supporting the festival as a whole.',
    'partners.loading': 'Loading partners...',
    'partners.empty': 'No partners are listed yet.',
    'partners.website': 'Website'
  },
  ro: {
    'brand.title': 'Just a Regular Arts Festival',
    'brand.subtitle': '',
    'nav.program': 'Program',
    'nav.partners': 'Parteneri',
    'nav.passes': 'Abonamente',
    'nav.reservations': 'Rezerv\u0103ri',
    'nav.myAccess': 'Contul meu',
    'nav.admin': 'Admin',
    'nav.login': 'Autentificare',
    'nav.register': '\u00cenregistrare',
    'nav.logout': 'Ie\u0219ire',
    'nav.darkMode': 'Mod \u00eentunecat',
    'nav.lightMode': 'Mod luminos',
    'nav.darkLightMode': 'Mod \u00eentunecat/luminos',
    'ui.scrollTop': 'Sus',
    'events.eyebrow': 'Bucure\u0219ti / iunie 2026',
    'events.city': 'Bucure\u0219ti',
    'events.title': 'Just a Regular Arts Festival',
    'events.intro': 'Concerte, expozi\u021bii, teatru, film, ateliere \u0219i sesiuni de noapte \u00een spa\u021bii independente.',
    'events.published': 'Evenimente publicate',
    'events.sections': 'Sec\u021biuni',
    'events.categories': 'Categorii',
    'events.search': 'Caut\u0103...',
    'events.filterSections': 'Sec\u021biuni',
    'events.filterCategories': 'Categorie eveniment',
    'events.filterDates': 'Date',
    'events.filterAgeRatings': 'Categorii de v\u00e2rst\u0103',
    'events.filterAdmission': 'Tip acces',
    'events.allSections': 'Toate sec\u021biunile',
    'events.allCategories': 'Toate categoriile',
    'events.allDates': 'Toate datele',
    'events.allAges': 'Toate v\u00e2rstele',
    'events.allAccessTypes': 'Toate tipurile de acces',
    'events.accessAny': 'Oricare',
    'events.accessFree': 'Acces gratuit',
    'events.accessPassRequired': 'Necesit\u0103 abonament',
    'events.apply': 'Aplic\u0103',
    'events.reset': 'Reseteaz\u0103',
    'events.loading': 'Se \u00eencarc\u0103 programul...',
    'events.passRequired': 'Necesit\u0103 abonament',
    'events.freeAccess': 'Acces gratuit',
    'events.free': 'Acces gratuit',
    'events.details': 'Detalii',
    'events.unscheduled': 'F\u0103r\u0103 programare',
    'events.loadError': 'Programul nu a putut fi \u00eenc\u0103rcat.',
    'detail.back': '\u00cenapoi la program',
    'detail.duration': 'Durata',
    'detail.ageRating': 'Categorie de v\u00e2rst\u0103',
    'detail.artists': 'Arti\u0219ti',
    'detail.program': 'Program',
    'detail.schedule': 'Orar',
    'detail.access': 'Acces',
    'detail.pass': 'Abonament',
    'detail.selectPass': 'Selecteaz\u0103 abonamentul',
    'detail.reserved': 'rezervate',
    'detail.reserve': 'Rezerv\u0103',
    'detail.rsvp': 'RSVP',
    'detail.reserveIncluded': 'Rezerv\u0103 locul (inclus \u00een abonament)',
    'detail.loginToReserve': 'Autentific\u0103-te pentru rezervare',
    'detail.freeWalkIn': 'Acces gratuit. Nu este necesar\u0103 rezervare.',
    'detail.passWalkIn': 'Abonament valid. Nu este necesar\u0103 rezervare.',
    'detail.soldOut': 'Complet',
    'detail.closed': 'Rezerv\u0103rile s-au \u00eenchis.',
    'detail.viewPasses': 'Cumpara abonament',
    'detail.alreadyReserved': 'Rezervat',
    'detail.spotsLeft': 'locuri r\u0103mase',
    'detail.quantity': 'Cantitate',
    'detail.cancelled': 'Rezervarea a fost anulat\u0103.',
    'detail.loginRequired': 'Autentificarea este necesar\u0103 pentru rezerv\u0103ri.',
    'detail.confirmed': 'Rezervare confirmat\u0103.',
    'detail.failed': 'Rezervarea a e\u0219uat.',
    'detail.notFound': 'Evenimentul nu a fost g\u0103sit.',
    'auth.loginTitle': 'Autentificare',
    'auth.registerTitle': '\u00cenregistrare',
    'auth.fullName': 'Nume complet',
    'auth.email': 'Email',
    'auth.password': 'Parol\u0103',
    'auth.confirmPassword': 'Confirm\u0103 parola',
    'auth.loginButton': 'Autentificare',
    'auth.registerButton': '\u00cenregistrare',
    'auth.createAccount': 'Creeaz\u0103 cont',
    'auth.haveAccount': 'Autentificare',
    'auth.registered': 'Cont creat. Autentific\u0103-te cu datele tale.',
    'auth.required': 'Acest c\u00e2mp este obligatoriu.',
    'auth.emailInvalid': 'Introdu o adres\u0103 de email valid\u0103.',
    'auth.min3': 'Folose\u0219te cel pu\u021bin 3 caractere.',
    'auth.min6': 'Folose\u0219te cel pu\u021bin 6 caractere.',
    'auth.passwordPolicy': 'Folose\u0219te cel pu\u021bin 6 caractere, o liter\u0103 mic\u0103 \u0219i un caracter special.',
    'auth.invalid': 'Valoare invalid\u0103.',
    'auth.confirmRequired': 'Confirm\u0103 parola.',
    'auth.passwordMismatch': 'Parolele nu coincid.',
    'auth.loginError': 'Email sau parola incorect\u0103.',
    'auth.registerError': '\u00cenregistrarea a e\u0219uat.',
    'passes.title': 'Abonamente',
    'passes.category': 'Categorie',
    'passes.categoryGeneral': 'Abonament general',
    'passes.categoryDay': 'Abonament de o zi',
    'passes.validFrom': 'Valabil de la',
    'passes.validUntil': 'Valabil p\u00e2n\u0103 la',
    'passes.price': 'Pre\u021b',
    'passes.day': 'Ziua abonamentului',
    'passes.card': 'Card',
    'passes.cardNumber': 'Num\u0103r card',
    'passes.cardExpiration': 'Data expir\u0103rii',
    'passes.securityCode': 'Cod de securitate (CVV)',
    'passes.purchase': 'Cump\u0103r\u0103',
    'passes.mine': 'Abonamentele mele',
    'passes.backToEvent': '\u00cenapoi la eveniment',
    'passes.confirmed': 'Abonament confirmat.',
    'passes.failed': 'Cump\u0103rarea abonamentului a e\u0219uat.',
    'passes.generalLocked': 'Cumpararea este blocata pe acest cont deoarece exista deja un abonament general confirmat. Abonamentele sunt legate de cont si nu pot fi partajate sau cumparate in mai multe exemplare pe acelasi cont.',
    'passes.lockedAction': 'Deja acoperit de abonamentul general',
    'passes.dateRange': 'Data final\u0103 trebuie s\u0103 fie dup\u0103 data ini\u021bial\u0103.',
    'validation.nonNegative': 'Valoarea nu poate fi negativ\u0103.',
    'validation.cardDigits': 'Folose\u0219te cel pu\u021bin 12 cifre.',
    'validation.cardExpiration': 'Folose\u0219te formatul LL/AA sau LL/AAAA.',
    'validation.cvv': 'Folose\u0219te 3 sau 4 cifre.',
    'reservations.title': 'Rezerv\u0103ri',
    'reservations.cancel': 'Anuleaz\u0103',
    'reservations.loadError': 'Rezerv\u0103rile nu au putut fi \u00eenc\u0103rcate.',
    'access.title': 'Contul meu',
    'access.generalPass': 'Abonament general',
    'access.dayPasses': 'Abonamente de o zi active',
    'status.confirmed': 'Confirmat',
    'status.cancelled': 'Anulat',
    'status.pending': 'In asteptare',
    'access.upcoming': 'Rezerv\u0103ri viitoare',
    'access.passesTab': 'Abonamente',
    'access.reservationsTab': 'Rezerv\u0103ri',
    'access.active': 'Activ',
    'access.inactive': 'Inactiv',
    'access.summaryError': 'Sumarul de acces nu a putut fi \u00eenc\u0103rcat.',
    'common.loading': 'Se \u00eencarc\u0103...',
    'admin.eyebrow': 'Panou opera\u021bional',
    'admin.titleDashboard': 'Consol\u0103 admin',
    'admin.dashboardIntro': 'Gestioneaz\u0103 publicarea evenimentelor, regulile de acces, presiunea pe capacitate \u0219i datele editoriale dintr-un singur loc.',
    'admin.events': 'Evenimente',
    'admin.artists': 'Arti\u0219ti',
    'admin.sponsors': 'Sponsori',
    'admin.venues': 'Loca\u021bii',
    'admin.newEvent': 'Eveniment nou',
    'admin.eventInventory': 'Inventar evenimente',
    'admin.refresh': 'Re\u00eemprosp\u0103teaz\u0103',
    'admin.edit': 'Editeaz\u0103',
    'admin.delete': '\u0218terge',
    'admin.deleting': 'Se \u0219terge',
    'admin.deleteConfirm': '\u0218tergi acest eveniment? Ac\u021biunea nu poate fi anulat\u0103.',
    'admin.deleteError': 'Evenimentul nu a putut fi \u0219ters.',
    'admin.loadError': 'Datele de administrare nu au putut fi \u00eenc\u0103rcate.',
    'admin.emptyEvents': 'Nu exist\u0103 evenimente listate.',
    'admin.passRequired': 'Necesit\u0103 abonament',
    'admin.freeAccess': 'Acces gratuit',
    'admin.nextSlot': 'Urm\u0103torul interval',
    'admin.occupancy': 'Ocupare',
    'admin.noSchedule': 'F\u0103r\u0103 programare',
    'admin.openCapacity': 'Capacitate deschis\u0103',
    'admin.backToDashboard': '\u00cenapoi la admin',
    'admin.eventEditor': 'Editor eveniment',
    'admin.formIntro': 'P\u0103streaz\u0103 pagina public\u0103, modelul de acces \u0219i metadatele de catalog aliniate \u00eenainte de publicare.',
    'admin.coreInfo': 'Informa\u021bii principale',
    'admin.classification': 'Clasificare',
    'admin.media': 'Media',
    'admin.durationMinutes': 'Durat\u0103, minute',
    'admin.country': '\u021aar\u0103',
    'admin.language': 'Limb\u0103',
    'admin.selectPlaceholder': 'Selecteaz\u0103 op\u021biunea',
    'admin.imagePreview': 'Previzualizare imagine eveniment',
    'admin.editEvent': 'Editeaz\u0103 eveniment',
    'admin.title': 'Titlu',
    'admin.edition': 'Edi\u021bie',
    'admin.section': 'Sec\u021biune',
    'admin.category': 'Categorie',
    'admin.ageRating': 'V\u00e2rst\u0103',
    'admin.imageUrl': 'URL imagine',
    'admin.description': 'Descriere',
    'admin.requiresTicket': 'Necesit\u0103 abonament',
    'admin.slot': 'Interval principal',
    'admin.stage': 'Scen\u0103',
    'admin.startDateTime': '\u00cencepe',
    'admin.endDateTime': 'Se termin\u0103',
    'admin.price': 'Pre\u021b',
    'admin.capacityLimit': 'Limit\u0103 ocupare',
    'admin.notes': 'Note',
    'admin.artistSearch': 'Caut\u0103 arti\u0219ti',
    'admin.artistSearchPlaceholder': 'Scrie nume, rol sau \u021bar\u0103',
    'admin.newArtist': 'Artist nou',
    'admin.artistName': 'Nume',
    'admin.artistProfession': 'Profesie',
    'admin.artistCountryCode': 'Cod \u021bar\u0103',
    'admin.artistBio': 'Bio',
    'admin.addArtist': 'Adaug\u0103 artist',
    'admin.removeArtist': 'Elimin\u0103 artist',
    'admin.save': 'Salveaz\u0103',
    'admin.newEventTitle': 'Eveniment nou',
    'admin.durationMin': 'Durata trebuie s\u0103 fie de cel pu\u021bin 1 minut.',
    'admin.selectValid': 'Selecteaz\u0103 o op\u021biune valid\u0103.',
    'admin.saveError': 'Evenimentul nu a putut fi salvat.',
    'partners.eyebrow': 'Partenerii festivalului',
    'partners.title': 'Parteneri',
    'partners.intro': 'Organiza\u021biile care sus\u021bin festivalul ca \u00eentreg.',
    'partners.loading': 'Se \u00eencarc\u0103 partenerii...',
    'partners.empty': 'Nu exist\u0103 parteneri lista\u021bi.',
    'partners.website': 'Website'
  }
};

@Injectable({ providedIn: 'root' })
export class LanguageService {
  current = signal<AppLanguage>(this.initialLanguage());

  constructor(private router: Router) {
    this.persistLanguage(this.current());
    this.router.events
      .pipe(filter((event): event is NavigationEnd => event instanceof NavigationEnd))
      .subscribe(() => this.syncLanguageAfterNavigation());
  }

  t(key: string): string {
    return translations[this.current()][key] ?? translations.en[key] ?? key;
  }

  queryParams(): Params {
    return { lang: this.current() };
  }

  eventTitle(title: string): string {
    if (this.current() !== 'en')
      return title;

    const normalized = normalizeLookupKey(title);
    return eventTitlesByNormalizedKey[normalized] ?? eventTitleFallbacksByNormalizedKey[normalized] ?? title;
  }

  eventDescription(title: string, description: string): string {
    if (this.current() !== 'en')
      return description;

    const normalized = normalizeLookupKey(title);
    return eventDescriptionsByNormalizedKey[normalized] ?? eventDescriptionFallbacksByNormalizedKey[normalized] ?? description;
  }

  lookupName(item: Lookup): string {
    return this.current() === 'en' ? item.nameEn : item.nameRo;
  }

  eventSectionName(event: EventSummary): string {
    return this.current() === 'en' ? event.sectionNameEn : event.sectionNameRo;
  }

  eventCategoryName(event: EventSummary): string {
    return this.current() === 'en' ? event.categoryNameEn : event.categoryNameRo;
  }

  sponsorCategory(category: string): string {
    const localized = sponsorCategories[category];
    if (!localized)
      return category;
    return this.current() === 'en' ? localized.en : localized.ro;
  }

  passCategory(category: string): string {
    const normalized = normalizeLookupKey(category);
    if (normalized === 'general')
      return this.t('passes.categoryGeneral');
    if (normalized === 'day')
      return this.t('passes.categoryDay');
    return category;
  }

  status(value: string): string {
    const normalized = normalizeLookupKey(value);
    if (normalized === 'confirmed')
      return this.t('status.confirmed');
    if (normalized === 'cancelled')
      return this.t('status.cancelled');
    if (normalized === 'pending')
      return this.t('status.pending');
    return value;
  }

  ageRating(value: string): string {
    if (value !== 'All ages')
      return value;
    return this.current() === 'ro' ? 'Toate v\u00e2rstele' : 'All ages';
  }

  setLanguage(language: AppLanguage): void {
    this.current.set(language);
    this.persistLanguage(language);
    this.router.navigate([], {
      queryParams: { lang: language },
      queryParamsHandling: 'merge',
      replaceUrl: true
    });
  }

  private initialLanguage(): AppLanguage {
    return this.readLanguageFromUrl() ?? 'ro';
  }

  private syncLanguageAfterNavigation(): void {
    const savedLanguage = this.readSavedLanguage();
    const urlLanguage = this.readLanguageFromUrl();
    const nextLanguage = urlLanguage ? savedLanguage ?? urlLanguage : this.current();

    this.current.set(nextLanguage);
    if (urlLanguage !== nextLanguage) {
      this.router.navigate([], {
        queryParams: { lang: nextLanguage },
        queryParamsHandling: 'merge',
        replaceUrl: true
      });
    }
  }

  private readLanguageFromUrl(): AppLanguage | null {
    const value = new URLSearchParams(window.location.search).get('lang');
    return value === 'en' || value === 'ro' ? value : null;
  }

  private readSavedLanguage(): AppLanguage | null {
    const value = localStorage.getItem('appLanguage');
    return value === 'en' || value === 'ro' ? value : null;
  }

  private persistLanguage(language: AppLanguage): void {
    localStorage.setItem('appLanguage', language);
  }
}
