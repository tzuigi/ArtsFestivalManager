import { Injectable, signal } from '@angular/core';

export type AppTheme = 'light' | 'dark';

const THEME_STORAGE_KEY = 'af-theme';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  current = signal<AppTheme>(this.readInitialTheme());

  constructor() {
    this.applyTheme(this.current());
    this.bindSystemTheme();
  }

  toggleTheme(): void {
    this.setTheme(this.current() === 'dark' ? 'light' : 'dark');
  }

  setTheme(theme: AppTheme): void {
    this.current.set(theme);
    this.persistTheme(theme);
    this.applyTheme(theme);
  }

  private readInitialTheme(): AppTheme {
    const savedTheme = this.readSavedTheme();
    if (savedTheme) {
      return savedTheme;
    }

    const domTheme = this.readDomTheme();
    if (domTheme) {
      return domTheme;
    }

    return this.prefersDarkScheme() ? 'dark' : 'light';
  }

  private readSavedTheme(): AppTheme | null {
    try {
      const theme = localStorage.getItem(THEME_STORAGE_KEY);
      return theme === 'dark' || theme === 'light' ? theme : null;
    } catch {
      return null;
    }
  }

  private readDomTheme(): AppTheme | null {
    const theme = document.documentElement.getAttribute('data-theme');
    return theme === 'dark' || theme === 'light' ? theme : null;
  }

  private prefersDarkScheme(): boolean {
    return Boolean(window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches);
  }

  private persistTheme(theme: AppTheme): void {
    try {
      localStorage.setItem(THEME_STORAGE_KEY, theme);
    } catch {
      // Ignore storage errors and keep the in-memory theme state.
    }
  }

  private applyTheme(theme: AppTheme): void {
    document.documentElement.setAttribute('data-theme', theme);
  }

  private bindSystemTheme(): void {
    if (!window.matchMedia) {
      return;
    }

    const media = window.matchMedia('(prefers-color-scheme: dark)');
    const onChange = (event: MediaQueryListEvent): void => {
      if (this.readSavedTheme()) {
        return;
      }

      const nextTheme: AppTheme = event.matches ? 'dark' : 'light';
      this.current.set(nextTheme);
      this.applyTheme(nextTheme);
    };

    if (typeof media.addEventListener === 'function') {
      media.addEventListener('change', onChange);
      return;
    }

    if (typeof media.addListener === 'function') {
      media.addListener(onChange);
    }
  }
}
