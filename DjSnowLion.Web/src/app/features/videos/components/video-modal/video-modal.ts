import { Component, Input, Output, EventEmitter, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Video } from '../../../../core/models/video.model';
import { SafeUrlPipe } from '../../../../shared/pipes/safe-url.pipe';

@Component({
  selector: 'app-video-modal',
  imports: [CommonModule, SafeUrlPipe],
  templateUrl: './video-modal.html',
  styleUrl: './video-modal.scss',
})
export class VideoModal implements OnInit, OnDestroy {
  @Input({ required: true }) video!: Video;
  @Output() closed = new EventEmitter<void>();

  get embedUrl(): string {
    return `https://www.youtube.com/embed/${this.video.id}?autoplay=1&rel=0`;
  }

  ngOnInit(): void {
    document.body.style.overflow = 'hidden';
    document.addEventListener('keydown', this.onKeyDown);
  }

  ngOnDestroy(): void {
    document.body.style.overflow = '';
    document.removeEventListener('keydown', this.onKeyDown);
  }

  close(): void {
    this.closed.emit();
  }

  onOverlayClick(event: MouseEvent): void {
    if (event.target === event.currentTarget) {
      this.close();
    }
  }

  private onKeyDown = (event: KeyboardEvent): void => {
    if (event.key === 'Escape') {
      this.close();
    }
  };
}