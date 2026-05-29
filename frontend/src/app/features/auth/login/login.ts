import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, ActivatedRoute, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth';
import { LanguageService } from '../../../core/services/language';

@Component({
  selector: 'app-login',
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  private fb = inject(FormBuilder);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private authService = inject(AuthService);
  language = inject(LanguageService);

  loginForm: FormGroup;
  loading = signal(false);
  submitted = signal(false);
  error = signal<string | null>(null);
  registered = signal(false);

  constructor() {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });
    if (this.route.snapshot.queryParams['registered']) {
      this.registered.set(true);
    }
  }

  get f() { return this.loginForm.controls; }

  showError(controlName: string): boolean {
    const control = this.loginForm.controls[controlName];
    return control.invalid && (control.touched || this.submitted());
  }

  fieldError(controlName: string): string | null {
    const control = this.loginForm.controls[controlName];
    if (!this.showError(controlName)) return null;
    if (control.hasError('required')) return this.language.t('auth.required');
    if (control.hasError('email')) return this.language.t('auth.emailInvalid');
    if (control.hasError('minlength')) return this.language.t('auth.min6');
    return this.language.t('auth.invalid');
  }

  onSubmit(): void {
    this.submitted.set(true);
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    this.authService.login(this.f['email'].value, this.f['password'].value).subscribe({
      next: () => {
        const returnUrl = this.route.snapshot.queryParams['returnUrl'] ?? '/events';
        if (returnUrl === '/events') {
          this.router.navigate(['/events'], { queryParams: this.language.queryParams() });
        } else {
          this.router.navigateByUrl(returnUrl);
        }
      },
      error: err => {
        this.error.set(err.error?.message ?? this.language.t('auth.loginError'));
        this.loading.set(false);
      }
    });
  }
}
