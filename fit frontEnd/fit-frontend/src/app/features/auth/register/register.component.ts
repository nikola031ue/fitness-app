import { Component, ChangeDetectionStrategy, inject, signal, computed } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { RegisterRequest, UserRole } from '../../../core/models/auth.models';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RegisterComponent {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  readonly UserRole = UserRole;
  readonly isLoading = signal(false);
  readonly errorMessage = signal('');
  readonly selectedRole = signal<UserRole>(UserRole.User);
  readonly showPassword = signal(false);
  readonly isCoach = computed(() => this.selectedRole() === UserRole.Coach);

  readonly registerForm = this.fb.group({
    firstName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]],
    lastName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8), Validators.maxLength(100)]]
  });

  selectRole(role: UserRole): void {
    this.selectedRole.set(role);
  }

  togglePassword(): void {
    this.showPassword.update(v => !v);
  }

  onSubmit(): void {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }
    this.isLoading.set(true);
    this.errorMessage.set('');

    const { firstName, lastName, email, password } = this.registerForm.value;
    const request: RegisterRequest = {
      firstName: firstName!,
      lastName: lastName!,
      email: email!,
      password: password!,
      role: this.selectedRole()
    };

    this.authService.register(request).subscribe({
      next: () => {
        this.isLoading.set(false);
        if (this.selectedRole() === UserRole.Coach) {
          this.router.navigate(['/coach/setup']);
        } else {
          this.router.navigate(['/auth/login'], { queryParams: { registered: true } });
        }
      },
      error: (err: { error?: { message?: string } }) => {
        this.isLoading.set(false);
        this.errorMessage.set(err.error?.message ?? 'Registration failed. Please try again.');
      }
    });
  }
}
