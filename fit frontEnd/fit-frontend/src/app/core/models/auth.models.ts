export enum UserRole {
  Admin = 'Admin',
  Coach = 'Coach',
  User = 'User'
}

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  role: UserRole;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthUser {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  role: string;
}

export interface AuthResponse {
  token: string;
  expiresAt: string;
  user: AuthUser;
}

export enum Sport {
  Football = 'Football',
  Basketball = 'Basketball',
  Swimming = 'Swimming',
  Gym = 'Gym',
  Padel = 'Padel'
}

export interface CoachProfileRequest {
  userId: string;
  sport: Sport;
  yearsOfExperience: number;
  city: string;
  municipality: string;
  workingDays: string[];
  workingHoursFrom: string;
  workingHoursTo: string;
  certificates: string;
}

export interface CoachMediaRequest {
  userId: string;
  bio: string;
  /** Base64-encoded image content (without data-URL prefix), or null if not provided */
  profileImageUrl: string | null;
}

export interface CoachProfile {
  userId: string;
  firstName: string;
  lastName: string;
  sport: Sport;
  yearsOfExperience: number;
  city: string;
  municipality: string;
  workingDays: string[];
  workingHoursFrom: string;
  workingHoursTo: string;
  certificates: string;
  bio: string;
  profileImageUrl: string | null;
}

export interface CoachSearchFilters {
  sport?: string;
  city?: string;
  municipality?: string;
}

export interface UpdateUserRequest {
  userId: string;
  firstName: string;
  lastName: string;
  email: string;
}
