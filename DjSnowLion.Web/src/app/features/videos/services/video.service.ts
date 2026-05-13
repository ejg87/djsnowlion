import { Injectable, inject, signal, computed } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ApiService } from '../../../core/services/api.service';
import { Video } from '../../../core/models/video.model';

@Injectable({
  providedIn: 'root'
})
export class VideoService {
  private readonly apiService = inject(ApiService);

  // ─────────────────────────────────────
  // State — Signals
  // ─────────────────────────────────────
  readonly videos = signal<Video[]>([]);
  readonly playlists = signal<string[]>([]);
  readonly selectedPlaylist = signal<string>('All');
  readonly isLoading = signal<boolean>(false);
  readonly error = signal<string | null>(null);

  // ─────────────────────────────────────
  // Derived State
  // ─────────────────────────────────────
  readonly filteredVideos = computed(() => {
    const selected = this.selectedPlaylist();
    const allVideos = this.videos();

    if (selected === 'All') return allVideos;
    return allVideos.filter((v) => v.playlistTitle === selected);
  });

  readonly hasVideos = computed(() => this.videos().length > 0);
  readonly hasError = computed(() => this.error() !== null);

  // ─────────────────────────────────────
  // Actions
  // ─────────────────────────────────────
  async loadVideos(): Promise<void> {
    this.isLoading.set(true);
    this.error.set(null);

    try {
      this.apiService.getVideos().subscribe({
        next: (videos) => {
          this.videos.set(videos);
          const playlistTitles = [...new Set(videos.map((v) => v.playlistTitle))];
          this.playlists.set(['All', ...playlistTitles]);
          this.isLoading.set(false);
        },
        error: (err) => {
          this.error.set(err.message);
          this.isLoading.set(false);
        }
      });
    } catch (err) {
      this.error.set('Failed to load videos');
      this.isLoading.set(false);
    }
  }

  selectPlaylist(playlist: string): void {
    this.selectedPlaylist.set(playlist);
  }
}