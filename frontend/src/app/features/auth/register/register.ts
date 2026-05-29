import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ReactiveFormsModule, FormBuilder, FormGroup, Validators,
  AbstractControl, ValidationErrors
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth';
import { LanguageService } from '../../../core/services/language';

function passwordsMatch(group: AbstractControl): ValidationErrors | null {
  const pwd = group.get('password')?.value;
  const cpwd = group.get('confirmPassword')?.value;
  return pwd === cpwd ? null : { passwordsMismatch: true };
}

@Component({
  selector: 'app-register',
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class Register {
  private fb = inject(FormBuilder);
  private router = inject(Router);
  private authService = inject(AuthService);
  language = inject(LanguageService);

  registerForm: FormGroup;
  loading = signal(false);
  submitted = signal(false);
  error = signal<string | null>(null);

  constructor() {
    this.registerForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      fullName: ['', [Validators.required, Validators.minLength(3)]],
      password: ['', [
        Validators.required,
        Validators.minLength(6),
        Validators.pattern(/^(?=.*[A-Z])(?=.*[^A-Za-z0-9]).+$/)
      ]],
      confirmPassword: ['', Validators.required]
    }, { validators: passwordsMatch });
  }

  get f() { return this.registerForm.controls; }

  showError(controlName: string): boolean {
    const control = this.registerForm.controls[controlName];
    return control.invalid && (control.touched || this.submitted());
  }

  fieldError(controlName: string): string | null {
    const control = this.registerForm.controls[controlName];
    if (!this.showError(controlName)) return null;
    if (control.hasError('required')) return this.language.t('auth.required');
    if (control.hasError('email')) return this.language.t('auth.emailInvalid');
    if (control.hasError('minlength')) return controlName === 'fullName'
      ? this.language.t('auth.min3')
      : this.language.t('auth.passwordPolicy');
    if (control.hasError('pattern') && controlName === 'password') return this.language.t('auth.passwordPolicy');
    return this.language.t('auth.invalid');
  }

  confirmPasswordError(): string | null {
    const control = this.registerForm.controls['confirmPassword'];
    if (!(control.touched || this.submitted())) return null;
    if (control.hasError('required')) return this.language.t('auth.confirmRequired');
    if (this.registerForm.hasError('passwordsMismatch')) return this.language.t('auth.passwordMismatch');
    return null;
  }

  onSubmit(): void {
    this.submitted.set(true);
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    const { email, fullName, password } = this.registerForm.value;

    this.authService.register(email, fullName, password).subscribe({
      next: () => this.router.navigate(['/events'], { queryParams: this.language.queryParams() }),
      error: err => {
        this.error.set(this.registrationError(err));
        this.loading.set(false);
      }
    });
  }

  private registrationError(err: any): string {
    if (err.error?.message)
      return err.error.message;

    if (Array.isArray(err.error?.errors) && err.error.errors.length)
      return err.error.errors.join(' ');

    return this.language.t('auth.registerError');
  }
}
