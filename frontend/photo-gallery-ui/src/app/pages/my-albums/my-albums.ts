import { Component, OnInit, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AlbumService } from '../../services/album.service';
import { AlbumDto, PagedResult } from '../../models/api.model';
import { PaginationComponent } from '../../components/pagination/pagination';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-my-albums',
  standalone: true,
  imports: [RouterLink, DatePipe, FormsModule, PaginationComponent],
  templateUrl: './my-albums.html',
  styleUrl: './my-albums.scss'
})
export class MyAlbumsComponent implements OnInit {
  result = signal<PagedResult<AlbumDto> | null>(null);
  page = signal(1);
  newTitle = signal('');

  constructor(private albumService: AlbumService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.albumService.getMy(this.page()).subscribe(res => this.result.set(res));
  }

  onPageChange(p: number): void {
    this.page.set(p);
    this.load();
  }

  createAlbum(): void {
    const title = this.newTitle().trim();
    if (!title) return;
    this.albumService.create(title).subscribe(() => {
      this.newTitle.set('');
      this.page.set(1);
      this.load();
    });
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
