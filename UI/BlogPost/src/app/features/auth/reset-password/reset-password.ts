import { Component, inject, OnInit, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { AuthService } from '../services/auth.service';

@Component({
  selector: 'app-reset-password',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './reset-password.html',
  styleUrl: './reset-password.css',
})
export class ResetPassword implements OnInit {
  private authService = inject(AuthService);
  private route = inject(ActivatedRoute);

  isSubmitting = signal(false);
  successMessage = signal<string | null>(null);
  errorMessage = signal<string | null>(null);
  hasValidLinkParams = signal(true);

  private email = '';
  private token = '';

  resetPasswordForm = new FormGroup({
    newPassword: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(6)],
    }),
    confirmPassword: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
  });

  ngOnInit(): void {
    const emailParam = this.route.snapshot.queryParamMap.get('email') ?? '';
    const tokenParam = this.route.snapshot.queryParamMap.get('token') ?? '';

    if (!emailParam || !tokenParam) {
      this.hasValidLinkParams.set(false);
      this.errorMessage.set('Invalid or incomplete password reset link.');
      return;
    }

    this.email = emailParam;
    this.token = tokenParam;
  }

  onFormSubmit(): void {
    if (!this.hasValidLinkParams()) {
      return;
    }

    if (this.resetPasswordForm.invalid) {
      this.resetPasswordForm.markAllAsTouched();
      return;
    }

    const { newPassword, confirmPassword } = this.resetPasswordForm.getRawValue();
    if (newPassword !== confirmPassword) {
      this.errorMessage.set('Passwords do not match.');
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    this.authService
      .resetPassword({
        email: this.email,
        token: this.token,
        newPassword,
      })
      .subscribe({
        next: (res) => {
          this.isSubmitting.set(false);
          this.successMessage.set(
            res?.message || 'Password has been reset successfully.'
          );
          this.resetPasswordForm.reset();
        },
        error: (err) => {
          this.isSubmitting.set(false);
          const validationErrors = err?.error?.errors;
          if (validationErrors) {
            const messages = Object.values(validationErrors).flat() as string[];
            this.errorMessage.set(messages.join(' '));
          } else {
            this.errorMessage.set('Failed to reset password. The link may have expired.');
          }
        },
      });
  }
}
