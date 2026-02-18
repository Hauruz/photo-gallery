import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { PagedResult, PhotoDto, ReactionResult } from '../models/api.model';

@Injectable({ providedIn: 'root' })
export class PhotoService {
  private url = `${environment.apiUrl}/photos`;

  constructor(private http: HttpClient) {}

  getByAlbum(albumId: string, page: number): Observable<PagedResult<PhotoDto>> {
    return this.http.get<PagedResult<PhotoDto>>(`${this.url}/album/${albumId}`, {
      params: new HttpParams().set('page', page)
    });
  }

  upload(albumId: string, file: File): Observable<PhotoDto> {
    const fd = new FormData();
    fd.append('file', file);
    return this.http.post<PhotoDto>(`${this.url}/album/${albumId}`, fd);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }

  getThumbnailUrl(photoId: string): string {
    return `${environment.apiUrl}/photos/${photoId}/thumbnail`;
  }

  getFullUrl(photoId: string): string {
    return `${environment.apiUrl}/photos/${photoId}/full`;
  }

  react(photoId: string, type: 'Like' | 'Dislike'): Observable<ReactionResult> {
    return this.http.post<ReactionResult>(
      `${environment.apiUrl}/reactions/${photoId}`,
      null,
      { params: new HttpParams().set('type', type === 'Like' ? '1' : '2') }
    );
  }
}
