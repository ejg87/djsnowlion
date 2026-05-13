import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Video } from '../models/video.model';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/api/v1`;

  getVideos(): Observable<Video[]> {
    return this.http.get<Video[]>(`${this.baseUrl}/videos`);
  }

  getVideosByPlaylist(playlistId: string): Observable<Video[]> {
    return this.http.get<Video[]>(`${this.baseUrl}/videos/playlist/${playlistId}`);
  }

  getPlaylists(): Observable<string[]> {
    return this.http.get<string[]>(`${this.baseUrl}/videos/playlists`);
  }
}