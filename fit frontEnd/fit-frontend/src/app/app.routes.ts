import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'auth',
    children: [
      {
        path: 'login',
        loadComponent: () =>
          import('./features/auth/login/login.component').then(m => m.LoginComponent)
      },
      {
        path: 'register',
        loadComponent: () =>
          import('./features/auth/register/register.component').then(m => m.RegisterComponent)
      },
      { path: '', redirectTo: 'login', pathMatch: 'full' }
    ]
  },
  {
    path: 'coach',
    children: [
      {
        path: 'setup',
        loadComponent: () =>
          import('./features/coach/setup/coach-setup.component').then(m => m.CoachSetupComponent)
      },
      {
        path: 'profile-media',
        loadComponent: () =>
          import('./features/coach/profile-media/coach-profile-media.component')
            .then(m => m.CoachProfileMediaComponent)
      },
      {
        path: 'view/:id',
        loadComponent: () =>
          import('./features/coach/view/coach-view.component')
            .then(m => m.CoachViewComponent)
      }
    ]
  },
  { path: '', redirectTo: 'auth/login', pathMatch: 'full' },
  {
    path: 'dashboard',
    loadComponent: () =>
      import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent)
  },
  {
    path: 'profile',
    loadComponent: () =>
      import('./features/profile/profile.component').then(m => m.ProfileComponent)
  },
  { path: '**', redirectTo: 'auth/login' }
];
