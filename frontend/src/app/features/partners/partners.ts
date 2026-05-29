import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { LanguageService } from '../../core/services/language';
import { SponsorService } from '../../core/services/sponsor';
import { ThemeService } from '../../core/services/theme';
import { Sponsor } from '../../shared/models/festival';

interface SponsorGroup {
  category: string;
  sponsors: Sponsor[];
}

const sponsorCategoryOrder = ['General', 'Financiar', 'Logistic', 'Media', 'Tehnologic', 'Cultural'];

type SponsorTheme = 'light' | 'dark';

const themedSponsorLogos: Record<string, Record<SponsorTheme, string>> = {
  'banca transilvania': {
    light: '/assets/sponsors/banca-transilvania-light.svg',
    dark: '/assets/sponsors/banca-transilvania-dark.svg'
  },
  bitdefender: {
    light: '/assets/sponsors/bitdefender-light.svg',
    dark: '/assets/sponsors/bitdefender-dark.svg'
  },
  'british american tobacco': {
    light: '/assets/sponsors/british-american-tobacco-light.svg',
    dark: '/assets/sponsors/british-american-tobacco-dark.svg'
  },
  'fan courier': {
    light: '/assets/sponsors/fan-courier-light.svg',
    dark: '/assets/sponsors/fan-courier-dark.svg'
  },
  'ing bank romania': {
    light: '/assets/sponsors/ing-light.svg',
    dark: '/assets/sponsors/ing-dark.svg'
  },
  'omv petrom': {
    light: '/assets/sponsors/omv-petrom-light.svg',
    dark: '/assets/sponsors/omv-petrom-dark.svg'
  },
  'pro tv': {
    light: '/assets/sponsors/pro-tv-light.svg',
    dark: '/assets/sponsors/pro-tv-dark.svg'
  }
};

const sponsorLogoOverrides: Record<string, string> = {
  'lidl romania': '/assets/sponsors/lidl.svg',
  mastercard: '/assets/sponsors/mastercard.svg',
  'rock fm': '/assets/sponsors/rock-fm.svg'
};

@Component({
  selector: 'app-partners',
  imports: [CommonModule],
  templateUrl: './partners.html',
  styleUrl: './partners.css'
})
export class Partners {
  private sponsorService = inject(SponsorService);
  language = inject(LanguageService);
  theme = inject(ThemeService);

  sponsors = signal<Sponsor[]>([]);
  expandedGroups = signal<Record<string, boolean>>({});
  loading = signal(true);
  error = signal<string | null>(null);

  groups = computed<SponsorGroup[]>(() => {
    const grouped = new Map<string, Sponsor[]>();
    for (const sponsor of this.sponsors()) {
      const category = sponsor.category || 'Festival';
      grouped.set(category, [...(grouped.get(category) ?? []), sponsor]);
    }

    return [...grouped.entries()]
      .map(([category, sponsors]) => ({ category, sponsors }))
      .sort((left, right) => {
        const leftIndex = sponsorCategoryOrder.indexOf(left.category);
        const rightIndex = sponsorCategoryOrder.indexOf(right.category);
        if (leftIndex === -1 && rightIndex === -1)
          return left.category.localeCompare(right.category);
        if (leftIndex === -1)
          return 1;
        if (rightIndex === -1)
          return -1;
        return leftIndex - rightIndex;
      });
  });

  constructor() {
    this.sponsorService.getAll().subscribe({
      next: sponsors => {
        this.sponsors.set(sponsors);
        const categories = [...new Set(sponsors.map(sponsor => sponsor.category || 'Festival'))];
        this.expandedGroups.set(Object.fromEntries(categories.map(category => [category, true])));
        this.loading.set(false);
      },
      error: err => {
        this.error.set(err.error?.message ?? this.language.t('partners.empty'));
        this.loading.set(false);
      }
    });
  }

  isExpanded(category: string): boolean {
    return this.expandedGroups()[category] ?? true;
  }

  toggleGroup(category: string): void {
    this.expandedGroups.update(current => ({
      ...current,
      [category]: !(current[category] ?? true)
    }));
  }

  sponsorLogoUrl(sponsor: Sponsor): string {
    const normalizedName = this.normalizeSponsorName(sponsor.name);
    const variants = this.themedLogoVariants(sponsor);
    if (variants)
      return variants[this.theme.current()];

    return sponsorLogoOverrides[normalizedName] ?? sponsor.logoUrl;
  }

  hasThemedLogo(sponsor: Sponsor): boolean {
    return Boolean(this.themedLogoVariants(sponsor));
  }

  themedLogoUrl(sponsor: Sponsor, theme: SponsorTheme): string {
    const variants = this.themedLogoVariants(sponsor);
    return variants ? variants[theme] : this.sponsorLogoUrl(sponsor);
  }

  private themedLogoVariants(sponsor: Sponsor): Record<SponsorTheme, string> | null {
    const normalizedName = this.normalizeSponsorName(sponsor.name);
    const byName = themedSponsorLogos[normalizedName];
    if (byName)
      return byName;

    const logoUrl = (sponsor.logoUrl ?? '').toLowerCase();
    if (
      normalizedName.includes('banca transilvania')
      || logoUrl.includes('banca-transilvania')
      || logoUrl.includes('bancatransilvania')
    ) {
      return themedSponsorLogos['banca transilvania'];
    }
    if (normalizedName.includes('bitdefender') || logoUrl.includes('bitdefender')) {
      return themedSponsorLogos['bitdefender'];
    }
    if (
      normalizedName.includes('british american tobacco')
      || logoUrl.includes('british-american-tobacco')
      || logoUrl.includes('/bat')
    ) {
      return themedSponsorLogos['british american tobacco'];
    }
    if (
      normalizedName.includes('fan courier')
      || logoUrl.includes('fan-courier')
      || logoUrl.includes('fancourier')
    ) {
      return themedSponsorLogos['fan courier'];
    }
    if (
      logoUrl.includes('ing-')
      || logoUrl.includes('/ing')
      || normalizedName === 'ing'
      || normalizedName.startsWith('ing ')
      || normalizedName.includes(' ing ')
    ) {
      return themedSponsorLogos['ing bank romania'];
    }
    if (
      normalizedName.includes('omv petrom')
      || logoUrl.includes('omv-petrom')
      || logoUrl.includes('omvpetrom')
    ) {
      return themedSponsorLogos['omv petrom'];
    }
    if (
      normalizedName.includes('pro tv')
      || normalizedName.includes('pro-tv')
      || logoUrl.includes('pro-tv')
      || logoUrl.includes('protv')
    ) {
      return themedSponsorLogos['pro tv'];
    }

    return null;
  }

  private normalizeSponsorName(value: string): string {
    return value
      .normalize('NFD')
      .replace(/[\u0300-\u036f]/g, '')
      .toLowerCase()
      .trim();
  }
}
