import { Component, ChangeDetectionStrategy, inject, signal, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../core/services/auth.service';
import { CoachService } from '../../core/services/coach.service';
import { CoachProfile, Sport } from '../../core/models/auth.models';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DashboardComponent implements OnInit {
  private readonly coachService = inject(CoachService);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  readonly user = this.authService.getUser();
  private readonly allCoaches = signal<CoachProfile[]>([]);
  readonly coaches = signal<CoachProfile[]>([]);
  readonly isLoading = signal(true);
  readonly errorMessage = signal('');

  readonly sportOptions = Object.values(Sport);

  filterSport = '';
  filterCity = '';

  ngOnInit(): void {
    this.loadCoaches();
  }

  loadCoaches(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.coachService.getCoaches().subscribe({
      next: (data) => {
        this.allCoaches.set(data);
        this.applyFilters();
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Failed to load coaches. Please try again.');
        this.isLoading.set(false);
      }
    });
  }

  private applyFilters(): void {
    let result = this.allCoaches();

    if (this.filterSport) {
      result = result.filter(c => c.sport === this.filterSport);
    }

    if (this.filterCity.trim()) {
      const city = this.filterCity.trim().toLowerCase();
      result = result.filter(c => c.city.toLowerCase().includes(city));
    }

    this.coaches.set(result);
  }

  onSearch(): void {
    this.applyFilters();
  }

  onClearFilters(): void {
    this.filterSport = '';
    this.filterCity = '';
    this.applyFilters();
  }

  onLogout(): void {
    this.authService.clearSession();
    this.router.navigate(['/auth/login']);
  }

  goToProfile(): void {
    this.router.navigate(['/profile']);
  }

  viewCoach(userId: string): void {
    this.router.navigate(['/coach/view', userId]);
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

  formatHours(from: string, to: string): string {
    return `${from} – ${to}`;
  }

  getUniqueDays(days: string[]): string[] {
    return [...new Set(days)];
  }
}
