import { Injectable, inject, signal, computed } from '@angular/core';
import { ApiService } from '../../../core/services/api.service';
import { Video } from '../../../core/models/video.model';

@Injectable({
  providedIn: 'root'
})
export class VideoService {
  private readonly apiService = inject(ApiService);

  // ─────────────────────────────────────────
  // State — Signals
  // ─────────────────────────────────────────
  readonly videos = signal<Video[]>([]);
  readonly isLoading = signal<boolean>(false);
  readonly error = signal<string | null>(null);
  readonly currentPage = signal<number>(1);
  readonly pageSize = signal<number>(12);
  readonly windowSize = 5;

  // ─────────────────────────────────────────
  // Derived State
  // ─────────────────────────────────────────
  readonly totalPages = computed(() =>
    Math.ceil(this.videos().length / this.pageSize())
  );

  readonly paginatedVideos = computed(() => {
    const start = (this.currentPage() - 1) * this.pageSize();
    const end = start + this.pageSize();
    return this.videos().slice(start, end);
  });

  // Sliding window of 5 page numbers
  readonly visiblePages = computed(() => {
    const total = this.totalPages();
    const current = this.currentPage();
    const half = Math.floor(this.windowSize / 2);

    let start = Math.max(1, current - half);
    let end = start + this.windowSize - 1;

    if (end > total) {
      end = total;
      start = Math.max(1, end - this.windowSize + 1);
    }

    return Array.from({ length: end - start + 1 }, (_, i) => start + i);
  });

  readonly hasVideos = computed(() => this.videos().length > 0);
  readonly hasError = computed(() => this.error() !== null);

  readonly showingFrom = computed(() =>
    (this.currentPage() - 1) * this.pageSize() + 1
  );

  readonly showingTo = computed(() =>
    Math.min(this.currentPage() * this.pageSize(), this.videos().length)
  );

  // ─────────────────────────────────────────
  // Actions
  // ─────────────────────────────────────────
  async loadVideos(): Promise<void> {
    if (this.videos().length > 0) return;

    this.isLoading.set(true);
    this.error.set(null);

    this.apiService.getVideos().subscribe({
      next: (videos) => {
        this.videos.set(videos);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.error.set(err.message);
        this.isLoading.set(false);
      }
    });
  }

  goToPage(page: number): void {
  if (page < 1 || page > this.totalPages()) return;
  this.currentPage.set(page);
    }

  nextPage(): void {
    this.goToPage(this.currentPage() + 1);
  }

  prevPage(): void {
    this.goToPage(this.currentPage() - 1);
  }
}