import { Component, ChangeDetectionStrategy, inject, signal, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CoachService } from '../../../core/services/coach.service';
import { CoachProfile } from '../../../core/models/auth.models';

@Component({
  selector: 'app-coach-view',
  standalone: true,
  imports: [],
  templateUrl: './coach-view.component.html',
  styleUrl: './coach-view.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CoachViewComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly coachService = inject(CoachService);

  readonly coach = signal<CoachProfile | null>(null);
  readonly isLoading = signal(true);
  readonly errorMessage = signal('');

  ngOnInit(): void {
    const userId = this.route.snapshot.paramMap.get('id') ?? '';
    this.coachService.getMyProfile(userId).subscribe({
      next: (data) => {
        this.coach.set(data);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Could not load coach profile. Please try again.');
        this.isLoading.set(false);
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/dashboard']);
  }

  getAvatarSrc(url: string | null): string | null {
    if (!url) return null;
    if (url.startsWith('http') || url.startsWith('data:')) return url;
    return `data:image/jpeg;base64,${url}`;
  }

  getInitials(coach: CoachProfile): string {
    const first = coach.firstName?.[0] ?? '?';
    const last = coach.lastName?.[0] ?? '';
    return (first + last).toUpperCase();
  }

  getSportIcon(sport: string): string {
    const icons: Record<string, string> = {
      Football: '⚽',
      Basketball: '🏀',
      Swimming: '🏊',
      Gym: '🏋️',
      Padel: '🎾'
    };
    return icons[sport] ?? '🏅';
  }

  getUniqueDays(days: string[]): string[] {
    return [...new Set(days)];
  }

  formatHours(from: string, to: string): string {
    return `${from} – ${to}`;
  }
}
