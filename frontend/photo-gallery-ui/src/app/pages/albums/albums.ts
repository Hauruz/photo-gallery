import { Component, OnInit, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AlbumService } from '../../services/album.service';
import { AuthService } from '../../services/auth.service';
import { AlbumDto, PagedResult } from '../../models/api.model';
import { PaginationComponent } from '../../components/pagination/pagination';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-albums',
  standalone: true,
  imports: [RouterLink, DatePipe, PaginationComponent],
  templateUrl: './albums.html',
  styleUrl: './albums.scss'
})
export class AlbumsComponent implements OnInit {
  result = signal<PagedResult<AlbumDto> | null>(null);
  page = signal(1);

  constructor(
    private albumService: AlbumService,
    public auth: AuthService
  ) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.albumService.getAll(this.page()).subscribe(res => this.result.set(res));
  }

  onPageChange(p: number): void {
    this.page.set(p);
    this.load();
  }

  deleteAlbum(id: string): void {
    if (!confirm('Delete this album?')) return;
    this.albumService.delete(id).subscribe(() => this.load());
  }

  coverUrl(album: AlbumDto): string {
    return album.coverThumbnailUrl
      ? environment.apiUrl.replace('/api', '') + album.coverThumbnailUrl
      : '';
  }
}
