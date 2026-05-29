import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth';
import { LanguageService } from '../services/language';

export const adminGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);
  const language = inject(LanguageService);

  if (auth.isInRole('Admin') || auth.isInRole('Organizer')) {
    return true;
  }

  router.navigate(['/events'], { queryParams: language.queryParams() });
  return false;
};
