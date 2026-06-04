import { Component, ChangeDetectionStrategy, inject, signal, computed } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { CoachService } from '../../../core/services/coach.service';
import { CoachMediaRequest } from '../../../core/models/auth.models';

@Component({
  selector: 'app-coach-profile-media',
  standalone: true,
  imports: [],
  templateUrl: './coach-profile-media.component.html',
  styleUrl: './coach-profile-media.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CoachProfileMediaComponent {
  private readonly coachService = inject(CoachService);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  readonly isLoading  = signal(false);
  readonly errorMessage = signal('');
  readonly isDragOver = signal(false);
  readonly previewUrl = signal<string | null>(null);
  readonly selectedFile = signal<File | null>(null);
  readonly fileError  = signal('');
  readonly bio = signal('');

  readonly BIO_MAX = 300;
  readonly FILE_MAX_BYTES = 5 * 1024 * 1024; // 5 MB
  readonly ACCEPTED_TYPES = ['image/jpeg', 'image/png', 'image/webp'];

  readonly bioRemaining  = computed(() => this.BIO_MAX - this.bio().length);
  readonly isNearLimit   = computed(() => this.bioRemaining() <= 30);
  readonly selectedFileSize = computed(() => {
    const f = this.selectedFile();
    if (!f) return '';
    const kb = f.size / 1024;
    return kb >= 1024 ? `${(kb / 1024).toFixed(1)} MB` : `${Math.round(kb)} KB`;
  });

  // ── Drag & drop ──────────────────────────────────────────────────────────────
  onDragOver(event: DragEvent): void {
    event.preventDefault();
    this.isDragOver.set(true);
  }

  onDragLeave(): void {
    this.isDragOver.set(false);
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    this.isDragOver.set(false);
    this.processFile(event.dataTransfer?.files[0]);
  }

  // ── File input ───────────────────────────────────────────────────────────────
  onFileInputChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.processFile(input.files?.[0]);
    input.value = ''; // allow re-selecting same file
  }

  onDropZoneKeydown(event: KeyboardEvent, fileInput: HTMLInputElement): void {
    if (event.key === 'Enter' || event.key === ' ') {
      event.preventDefault();
      fileInput.click();
    }
  }

  removeFile(): void {
    this.selectedFile.set(null);
    this.previewUrl.set(null);
    this.fileError.set('');
  }

  // ── Bio ──────────────────────────────────────────────────────────────────────
  onBioInput(event: Event): void {
    const value = (event.target as HTMLTextAreaElement).value;
    this.bio.set(value.slice(0, this.BIO_MAX));
  }

  // ── Submit / skip ────────────────────────────────────────────────────────────
  skip(): void {
    this.router.navigate(['/auth/login'], { queryParams: { registered: true } });
  }

  onSubmit(): void {
    const userId = this.authService.getUser()?.id;
    if (!userId) {
      this.errorMessage.set('Session expired. Please sign in again.');
      this.router.navigate(['/auth/login']);
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set('');

    // previewUrl is already a base64 data URL ("data:<mime>;base64,<data>").
    // Strip the prefix so the backend receives only the raw base64 string.
    const dataUrl = this.previewUrl();
    const profileImageUrl = dataUrl ? dataUrl.split(',')[1] : null;

    const request: CoachMediaRequest = {
      userId,
      bio: this.bio(),
      profileImageUrl
    };

    this.coachService.uploadProfileMedia(request).subscribe({
      next: () => {
        this.isLoading.set(false);
        this.router.navigate(['/auth/login'], { queryParams: { registered: true } });
      },
      error: (err: { error?: { message?: string } }) => {
        this.isLoading.set(false);
        this.errorMessage.set(err.error?.message ?? 'Upload failed. Please try again.');
      }
    });
  }

  // ── Private ──────────────────────────────────────────────────────────────────
  private processFile(file: File | undefined): void {
    if (!file) return;

    if (!this.ACCEPTED_TYPES.includes(file.type)) {
      this.fileError.set('Only JPEG, PNG or WebP images are accepted.');
      return;
    }
    if (file.size > this.FILE_MAX_BYTES) {
      this.fileError.set('Image must be smaller than 5 MB.');
      return;
    }

    this.fileError.set('');
    this.selectedFile.set(file);

    const reader = new FileReader();
    reader.onload = (e) => this.previewUrl.set(e.target?.result as string);
    reader.readAsDataURL(file);
  }
}
