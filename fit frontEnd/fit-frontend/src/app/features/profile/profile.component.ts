import {
  Component, ChangeDetectionStrategy, inject, signal, computed,
  OnInit, WritableSignal
} from '@angular/core';
import { Router } from '@angular/router';
import { FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { AuthService } from '../../core/services/auth.service';
import { CoachService } from '../../core/services/coach.service';
import {
  CoachProfile, CoachProfileRequest, CoachMediaRequest,
  UpdateUserRequest, Sport, UserRole
} from '../../core/models/auth.models';

const ALL_DAYS = ['Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'];
const BIO_MAX = 500;

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ProfileComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly coachService = inject(CoachService);
  private readonly router = inject(Router);

  readonly user = this.authService.getUser();
  readonly isCoach = this.user?.role === UserRole.Coach;
  readonly allDays = ALL_DAYS;
  readonly bioMax = BIO_MAX;
  readonly sportOptions = Object.values(Sport);

  // Loading / error state
  readonly isLoadingProfile = signal(true);
  readonly loadError = signal('');

  // Coach profile raw data
  readonly coachProfile = signal<CoachProfile | null>(null);

  // Coach — working days selection
  readonly selectedDays = signal<string[]>([]);

  // Coach — photo & bio
  readonly previewUrl = signal<string | null>(null);
  readonly bio = signal('');
  readonly bioRemaining = computed(() => BIO_MAX - this.bio().length);
  readonly isNearLimit = computed(() => this.bioRemaining() <= 30);

  // Per-section save state
  readonly isSavingInfo     = signal(false);
  readonly isSavingSchedule = signal(false);
  readonly isSavingMedia    = signal(false);
  readonly isSavingUser     = signal(false);

  readonly successInfo     = signal(false);
  readonly successSchedule = signal(false);
  readonly successMedia    = signal(false);
  readonly successUser     = signal(false);

  readonly errorInfo     = signal('');
  readonly errorSchedule = signal('');
  readonly errorMedia    = signal('');
  readonly errorUser     = signal('');

  // Coach — professional info form
  readonly infoForm = this.fb.group({
    sport:              ['' as string,  Validators.required],
    yearsOfExperience:  [0,             [Validators.required, Validators.min(0), Validators.max(70)]],
    city:               ['',            [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
    municipality:       ['',            [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
    certificates:       ['' as string]
  });

  // Coach — schedule form
  readonly scheduleForm = this.fb.group({
    workingHoursFrom: ['', Validators.required],
    workingHoursTo:   ['', Validators.required]
  });

  // User — personal info form
  readonly profileForm = this.fb.group({
    firstName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]],
    lastName:  ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]],
    email:     ['', [Validators.required, Validators.email]]
  });

  ngOnInit(): void {
    if (!this.user) {
      this.router.navigate(['/auth/login']);
      return;
    }

    this.profileForm.patchValue({
      firstName: this.user.firstName,
      lastName:  this.user.lastName,
      email:     this.user.email
    });

    if (this.isCoach) {
      this.coachService.getMyProfile(this.user.id).subscribe({
        next: (profile) => {
          this.coachProfile.set(profile);
          this.populateCoachForms(profile);
          this.isLoadingProfile.set(false);
        },
        error: () => {
          this.loadError.set('Could not load your coach profile. You can still edit your info below.');
          this.isLoadingProfile.set(false);
        }
      });
    } else {
      this.isLoadingProfile.set(false);
    }
  }

  private populateCoachForms(p: CoachProfile): void {
    this.infoForm.patchValue({
      sport:             p.sport,
      yearsOfExperience: p.yearsOfExperience,
      city:              p.city,
      municipality:      p.municipality,
      certificates:      p.certificates ?? ''
    });
    this.scheduleForm.patchValue({
      workingHoursFrom: p.workingHoursFrom,
      workingHoursTo:   p.workingHoursTo
    });
    this.selectedDays.set([...(p.workingDays ?? [])]);
    this.bio.set(p.bio ?? '');
    if (p.profileImageUrl) {
      const src = p.profileImageUrl.startsWith('http') || p.profileImageUrl.startsWith('data:')
        ? p.profileImageUrl
        : `data:image/jpeg;base64,${p.profileImageUrl}`;
      this.previewUrl.set(src);
    }
  }

  // ─── Day chips ────────────────────────────────────────────────────────────
  toggleDay(day: string): void {
    this.selectedDays.update(days =>
      days.includes(day) ? days.filter(d => d !== day) : [...days, day]
    );
  }

  isDaySelected(day: string): boolean {
    return this.selectedDays().includes(day);
  }

  // ─── Bio input ────────────────────────────────────────────────────────────
  onBioInput(event: Event): void {
    const val = (event.target as HTMLTextAreaElement).value;
    this.bio.set(val.slice(0, BIO_MAX));
  }

  // ─── Image handling ───────────────────────────────────────────────────────
  onFileSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (file) this.processFile(file);
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    const file = event.dataTransfer?.files[0];
    if (file) this.processFile(file);
  }

  onDragOver(event: DragEvent): void {
    event.preventDefault();
  }

  removePhoto(): void {
    this.previewUrl.set(null);
  }

  private processFile(file: File): void {
    const allowed = ['image/jpeg', 'image/png', 'image/webp'];
    if (!allowed.includes(file.type)) {
      this.errorMedia.set('Only JPEG, PNG, or WebP images are allowed.');
      return;
    }
    if (file.size > 5 * 1024 * 1024) {
      this.errorMedia.set('Image must be under 5 MB.');
      return;
    }
    this.errorMedia.set('');
    const reader = new FileReader();
    reader.onload = (e) => this.previewUrl.set(e.target?.result as string);
    reader.readAsDataURL(file);
  }

  // ─── Save: Professional Info ──────────────────────────────────────────────
  onSaveInfo(): void {
    if (this.infoForm.invalid) { this.infoForm.markAllAsTouched(); return; }
    this.isSavingInfo.set(true);
    this.errorInfo.set('');
    this.coachService.updateInfo(this.buildCoachRequest()).subscribe({
      next: () => { this.isSavingInfo.set(false); this.flash(this.successInfo); },
      error: (err) => { this.isSavingInfo.set(false); this.errorInfo.set(err.error?.message ?? 'Save failed.'); }
    });
  }

  // ─── Save: Schedule ───────────────────────────────────────────────────────
  onSaveSchedule(): void {
    if (this.scheduleForm.invalid) { this.scheduleForm.markAllAsTouched(); return; }
    this.isSavingSchedule.set(true);
    this.errorSchedule.set('');
    this.coachService.updateInfo(this.buildCoachRequest()).subscribe({
      next: () => { this.isSavingSchedule.set(false); this.flash(this.successSchedule); },
      error: (err) => { this.isSavingSchedule.set(false); this.errorSchedule.set(err.error?.message ?? 'Save failed.'); }
    });
  }

  // ─── Save: Photo & Bio ────────────────────────────────────────────────────
  onSaveMedia(): void {
    const userId = this.user!.id;
    this.isSavingMedia.set(true);
    this.errorMedia.set('');
    const dataUrl = this.previewUrl();
    const profileImageUrl = dataUrl
      ? (dataUrl.startsWith('data:') ? dataUrl.split(',')[1] : dataUrl)
      : null;
    const request: CoachMediaRequest = { userId, bio: this.bio(), profileImageUrl };
    this.coachService.uploadProfileMedia(request).subscribe({
      next: () => { this.isSavingMedia.set(false); this.flash(this.successMedia); },
      error: (err) => { this.isSavingMedia.set(false); this.errorMedia.set(err.error?.message ?? 'Save failed.'); }
    });
  }

  // ─── Save: User Personal Info ─────────────────────────────────────────────
  onSaveProfile(): void {
    if (this.profileForm.invalid) { this.profileForm.markAllAsTouched(); return; }
    this.isSavingUser.set(true);
    this.errorUser.set('');
    const v = this.profileForm.value;
    const request: UpdateUserRequest = {
      userId:    this.user!.id,
      firstName: v.firstName!,
      lastName:  v.lastName!,
      email:     v.email!
    };
    this.authService.updateProfile(request).subscribe({
      next: () => { this.isSavingUser.set(false); this.flash(this.successUser); },
      error: (err) => { this.isSavingUser.set(false); this.errorUser.set(err.error?.message ?? 'Save failed.'); }
    });
  }

  // ─── Navigation ───────────────────────────────────────────────────────────
  onBack(): void {
    this.router.navigate(['/dashboard']);
  }

  onLogout(): void {
    this.authService.clearSession();
    this.router.navigate(['/auth/login']);
  }

  // ─── Helpers ─────────────────────────────────────────────────────────────
  getInitials(): string {
    if (!this.user) return '?';
    return `${this.user.firstName[0]}${this.user.lastName[0]}`.toUpperCase();
  }

  getAvatarSrc(url: string | null): string | null {
    if (!url) return null;
    if (url.startsWith('http') || url.startsWith('data:')) return url;
    return `data:image/jpeg;base64,${url}`;
  }

  fieldError(form: ReturnType<ProfileComponent['fb']['group']>, name: string): string | null {
    const ctrl = form.get(name);
    if (!ctrl?.invalid || !ctrl.touched) return null;
    if (ctrl.errors?.['required'])   return 'This field is required.';
    if (ctrl.errors?.['email'])      return 'Must be a valid email.';
    if (ctrl.errors?.['minlength'])  return `Minimum ${ctrl.errors['minlength'].requiredLength} characters.`;
    if (ctrl.errors?.['maxlength'])  return `Maximum ${ctrl.errors['maxlength'].requiredLength} characters.`;
    if (ctrl.errors?.['min'])        return `Minimum value is ${ctrl.errors['min'].min}.`;
    if (ctrl.errors?.['max'])        return `Maximum value is ${ctrl.errors['max'].max}.`;
    return 'Invalid value.';
  }

  private buildCoachRequest(): CoachProfileRequest {
    const iv = this.infoForm.value;
    const sv = this.scheduleForm.value;
    return {
      userId:            this.user!.id,
      sport:             iv.sport as Sport,
      yearsOfExperience: Number(iv.yearsOfExperience),
      city:              iv.city!,
      municipality:      iv.municipality!,
      workingDays:       this.selectedDays(),
      workingHoursFrom:  sv.workingHoursFrom!,
      workingHoursTo:    sv.workingHoursTo!,
      certificates:      iv.certificates ?? ''
    };
  }

  private flash(sig: WritableSignal<boolean>): void {
    sig.set(true);
    setTimeout(() => sig.set(false), 2500);
  }
}
