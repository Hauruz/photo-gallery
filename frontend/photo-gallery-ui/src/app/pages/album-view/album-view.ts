import { Component, OnInit, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { PhotoService } from '../../services/photo.service';
import { AlbumService } from '../../services/album.service';
import { AuthService } from '../../services/auth.service';
import { PagedResult, PhotoDto } from '../../models/api.model';
import { PaginationComponent } from '../../components/pagination/pagination';
import { ImageModalComponent } from '../../components/image-modal/image-modal';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-album-view',
  standalone: true,
  imports: [PaginationComponent, ImageModalComponent],
  templateUrl: './album-view.html',
  styleUrl: './album-view.scss'
})
export class AlbumViewComponent implements OnInit {
  albumId = '';
  result = signal<PagedResult<PhotoDto> | null>(null);
  page = signal(1);
  selectedImage = signal<string | null>(null);
  albumOwnerId = signal<string | null>(null);

  constructor(
    private route: ActivatedRoute,
    private photoService: PhotoService,
    private albumService: AlbumService,
    public auth: AuthService
  ) {}

  ngOnInit(): void {
    this.albumId = this.route.snapshot.paramMap.get('id')!;
    this.albumService.getById(this.albumId).subscribe(a => this.albumOwnerId.set(a.ownerId));
    this.load();
  }

  load(): void {
    this.photoService.getByAlbum(this.albumId, this.page()).subscribe(res => this.result.set(res));
  }

  onPageChange(p: number): void {
    this.page.set(p);
    this.load();
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files?.length) return;

    this.photoService.upload(this.albumId, input.files[0]).subscribe(() => {
      input.value = '';
      this.load();
    });
  }

  deletePhoto(id: string): void {
    if (!confirm('Delete this photo?')) return;
    this.photoService.delete(id).subscribe(() => this.load());
  }

  openFullImage(photo: PhotoDto): void {
    this.selectedImage.set(this.fullUrl(photo));
  }

  closeModal(): void {
    this.selectedImage.set(null);
  }

  like(photo: PhotoDto): void {
    this.photoService.react(photo.id, 'Like').subscribe(res => {
      this.updatePhoto(photo.id, res);
    });
  }

  dislike(photo: PhotoDto): void {
    this.photoService.react(photo.id, 'Dislike').subscribe(res => {
      this.updatePhoto(photo.id, res);
    });
  }

  private updatePhoto(photoId: string, res: { likes: number; dislikes: number; userReaction: string | null }): void {
    const current = this.result();
    if (!current) return;

    const updatedItems = current.items.map(p =>
      p.id === photoId
        ? { ...p, likeCount: res.likes, dislikeCount: res.dislikes, currentUserReaction: res.userReaction }
        : p
    );

    this.result.set({ ...current, items: updatedItems });
  }

  canDelete(photo: PhotoDto): boolean {
    return this.auth.isAdmin() || photo.uploaderId === this.auth.userId();
  }

  canUpload(): boolean {
    return this.auth.isLoggedIn() && (this.auth.isAdmin() || this.albumOwnerId() === this.auth.userId());
  }

  thumbUrl(photo: PhotoDto): string {
    return environment.apiUrl.replace('/api', '') + photo.thumbnailUrl;
  }

  fullUrl(photo: PhotoDto): string {
    return environment.apiUrl.replace('/api', '') + photo.fullImageUrl;
  }
}
