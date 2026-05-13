import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { VideoService } from '../../services/video.service';
import { VideoCard } from '../video-card/video-card';
import { VideoModal } from '../video-modal/video-modal';
import { Hero } from '../../../../shared/components/hero/hero';
import { Video } from '../../../../core/models/video.model';

@Component({
  selector: 'app-video-gallery',
  imports: [CommonModule, VideoCard, VideoModal, Hero],
  templateUrl: './video-gallery.html',
  styleUrl: './video-gallery.scss',
})
export class VideoGallery implements OnInit {
  readonly videoService = inject(VideoService);
  readonly selectedVideo = signal<Video | null>(null);

  ngOnInit(): void {
    this.videoService.loadVideos();
  }

  openVideo(video: Video): void {
    this.selectedVideo.set(video);
  }

  closeVideo(): void {
    this.selectedVideo.set(null);
  }

  selectPlaylist(playlist: string): void {
    this.videoService.selectPlaylist(playlist);
  }
}