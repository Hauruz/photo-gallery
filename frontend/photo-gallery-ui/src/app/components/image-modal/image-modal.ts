import { Component, input, output } from '@angular/core';

@Component({
  selector: 'app-image-modal',
  standalone: true,
  templateUrl: './image-modal.html',
  styleUrl: './image-modal.scss'
})
export class ImageModalComponent {
  imageUrl = input.required<string>();
  close = output<void>();

  onOverlayClick(): void {
    this.close.emit();
  }
}
