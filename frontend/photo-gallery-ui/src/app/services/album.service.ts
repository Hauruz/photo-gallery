import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { AlbumDto, PagedResult } from '../models/api.model';

@Injectable({ providedIn: 'root' })
export class AlbumService {
  private url = `${environment.apiUrl}/albums`;

  constructor(private http: HttpClient) {}

  getAll(page: number): Observable<PagedResult<AlbumDto>> {
    return this.http.get<PagedResult<AlbumDto>>(this.url, {
      params: new HttpParams().set('page', page)
    });
  }

  getById(id: string): Observable<AlbumDto> {
    return this.http.get<AlbumDto>(`${this.url}/${id}`);
  }

  getMy(page: number): Observable<PagedResult<AlbumDto>> {
    return this.http.get<PagedResult<AlbumDto>>(`${this.url}/my`, {
      params: new HttpParams().set('page', page)
    });
  }

  create(title: string): Observable<AlbumDto> {
    return this.http.post<AlbumDto>(this.url, { title });
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
