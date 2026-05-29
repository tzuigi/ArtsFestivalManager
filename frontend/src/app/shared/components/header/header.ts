import { CommonModule } from '@angular/common';
import { Component, computed, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../../core/services/auth';
import { LanguageService } from '../../../core/services/language';
import { ThemeService } from '../../../core/services/theme';

@Component({
  selector: 'app-header',
  imports: [CommonModule, RouterLink, RouterLinkActive],
  templateUrl: './header.html',
  styleUrl: './header.css'
})
export class Header {
  auth = inject(AuthService);
  language = inject(LanguageService);
  theme = inject(ThemeService);
  private router = inject(Router);
  readonly themeToggleTooltip = computed(() => this.language.t('nav.darkLightMode'));

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/events'], { queryParams: this.language.queryParams() });
  }

  toggleTheme(): void {
    this.theme.toggleTheme();
  }
}
