import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Video } from '../../../../core/models/video.model';

@Component({
  selector: 'app-video-card',
  imports: [CommonModule],
  templateUrl: './video-card.html',
  styleUrl: './video-card.scss',
})
export class VideoCard {
  @Input({ required: true }) video!: Video;
  @Output() videoSelected = new EventEmitter<Video>();

  onSelect(): void {
    this.videoSelected.emit(this.video);
  }
}