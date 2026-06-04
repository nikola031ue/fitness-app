import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CoachProfileRequest, CoachMediaRequest, CoachProfile, CoachSearchFilters } from '../models/auth.models';

@Injectable({ providedIn: 'root' })
export class CoachService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}`;

  setupProfile(request: CoachProfileRequest): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/coachinfo`, request);
  }

  uploadProfileMedia(request: CoachMediaRequest): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/coachinfo/media`, request);
  }

  getMyProfile(userId: string): Observable<CoachProfile> {
    return this.http.get<CoachProfile>(`${this.baseUrl}/coachinfo/${userId}`);
  }

  updateInfo(request: CoachProfileRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/coachinfo`, request);
  }

  updateMedia(request: CoachMediaRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/coachinfo/media`, request);
  }

  getCoaches(filters?: CoachSearchFilters): Observable<CoachProfile[]> {
    let params = new HttpParams();
    if (filters?.sport) params = params.set('sport', filters.sport);
    if (filters?.city) params = params.set('city', filters.city);
    if (filters?.municipality) params = params.set('municipality', filters.municipality);
    return this.http.get<CoachProfile[]>(`${this.baseUrl}/coachinfo/coaches`, { params });
  }
}
