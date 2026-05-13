import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./features/videos/components/video-gallery/video-gallery').then(
        (m) => m.VideoGallery
      ),
  },
  {
    path: 'about',
    loadComponent: () =>
      import('./features/about/components/about/about').then(
        (m) => m.About
      ),
  },
  {
    path: 'contact',
    loadComponent: () =>
      import('./features/contact/components/contact/contact').then(
        (m) => m.Contact
      ),
  },
  {
    path: '**',
    redirectTo: '',
  },
];