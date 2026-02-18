import { Routes } from '@angular/router';
import { authGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'albums', pathMatch: 'full' },
  {
    path: 'login',
    loadComponent: () => import('./pages/login/login').then(m => m.LoginComponent)
  },
  {
    path: 'albums',
    loadComponent: () => import('./pages/albums/albums').then(m => m.AlbumsComponent)
  },
  {
    path: 'albums/:id',
    loadComponent: () => import('./pages/album-view/album-view').then(m => m.AlbumViewComponent)
  },
  {
    path: 'my-albums',
    loadComponent: () => import('./pages/my-albums/my-albums').then(m => m.MyAlbumsComponent),
    canActivate: [authGuard]
  }
];
