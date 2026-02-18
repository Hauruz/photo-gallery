export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface AlbumDto {
  id: string;
  title: string;
  ownerId: string;
  createdAt: string;
  coverThumbnailUrl: string | null;
  photoCount: number;
}

export interface PhotoDto {
  id: string;
  albumId: string;
  uploaderId: string;
  fileName: string;
  thumbnailUrl: string;
  fullImageUrl: string;
  createdAt: string;
  likeCount: number;
  dislikeCount: number;
  currentUserReaction: string | null;
}

export interface ReactionResult {
  likes: number;
  dislikes: number;
  userReaction: string | null;
}
