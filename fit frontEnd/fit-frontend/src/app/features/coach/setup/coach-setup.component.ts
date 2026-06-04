import { Component, ChangeDetectionStrategy, inject, signal } from '@angular/core';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CoachService } from '../../../core/services/coach.service';
import { AuthService } from '../../../core/services/auth.service';
import { CoachProfileRequest, Sport } from '../../../core/models/auth.models';

interface DayOption {
  value: string;
  label: string;
  short: string;
}

interface SportOption {
  value: Sport;
  label: string;
}

@Component({
  selector: 'app-coach-setup',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './coach-setup.component.html',
  styleUrl: './coach-setup.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CoachSetupComponent {
  private readonly fb = inject(FormBuilder);
  private readonly coachService = inject(CoachService);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  readonly isLoading = signal(false);
  readonly errorMessage = signal('');
  readonly selectedDays = signal<string[]>([]);
  readonly daysError = signal(false);

  readonly sports: SportOption[] = [
    { value: Sport.Football,   label: 'Football' },
    { value: Sport.Basketball, label: 'Basketball' },
    { value: Sport.Swimming,   label: 'Swimming' },
    { value: Sport.Gym,        label: 'Gym' },
    { value: Sport.Padel,      label: 'Padel' }
  ];

  readonly weekDays: DayOption[] = [
    { value: 'Monday',    label: 'Monday',    short: 'Mon' },
    { value: 'Tuesday',   label: 'Tuesday',   short: 'Tue' },
    { value: 'Wednesday', label: 'Wednesday', short: 'Wed' },
    { value: 'Thursday',  label: 'Thursday',  short: 'Thu' },
    { value: 'Friday',    label: 'Friday',    short: 'Fri' },
    { value: 'Saturday',  label: 'Saturday',  short: 'Sat' },
    { value: 'Sunday',    label: 'Sunday',    short: 'Sun' }
  ];

  readonly setupForm = this.fb.group({
    sport:              ['', Validators.required],
    yearsOfExperience:  [null as number | null, [Validators.required, Validators.min(0), Validators.max(70)]],
    city:               ['', [Validators.required, Validators.minLength(2)]],
    municipality:       ['', [Validators.required, Validators.minLength(2)]],
    workingHoursFrom:   ['', Validators.required],
    workingHoursTo:     ['', Validators.required],
    certificates:       ['']
  });

  isDaySelected(day: string): boolean {
    return this.selectedDays().includes(day);
  }

  toggleDay(day: string): void {
    this.daysError.set(false);
    this.selectedDays.update(days =>
      days.includes(day) ? days.filter(d => d !== day) : [...days, day]
    );
  }

  onSubmit(): void {
    if (this.setupForm.invalid) {
      this.setupForm.markAllAsTouched();
    }
    if (this.selectedDays().length === 0) {
      this.daysError.set(true);
    }
    if (this.setupForm.invalid || this.selectedDays().length === 0) {
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set('');

    const { sport, yearsOfExperience, city, municipality, workingHoursFrom, workingHoursTo, certificates } =
      this.setupForm.value;

    const userId = this.authService.getUser()?.id;
    if (!userId) {
      this.isLoading.set(false);
      this.errorMessage.set('Session expired. Please sign in again.');
      this.router.navigate(['/auth/login']);
      return;
    }

    const request: CoachProfileRequest = {
      userId,
      sport:              sport as Sport,
      yearsOfExperience:  yearsOfExperience!,
      city:               city!,
      municipality:       municipality!,
      workingDays:        this.selectedDays(),
      workingHoursFrom:   workingHoursFrom!,
      workingHoursTo:     workingHoursTo!,
      certificates:       certificates ?? ''
    };

    this.coachService.setupProfile(request).subscribe({
      next: () => {
        this.isLoading.set(false);
        this.router.navigate(['/coach/profile-media']);
      },
      error: (err: { error?: { message?: string } }) => {
        this.isLoading.set(false);
        this.errorMessage.set(err.error?.message ?? 'Failed to save profile. Please try again.');
      }
    });
  }
}
