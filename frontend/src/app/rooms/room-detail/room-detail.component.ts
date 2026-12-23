import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { RoomsService } from '../rooms.service';
import { Room } from '../room.model';

@Component({
  selector: 'app-room-detail',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './room-detail.component.html',
  styleUrl: './room-detail.component.scss',
})
export class RoomDetailComponent {
  private readonly roomsService = inject(RoomsService);
  private readonly route = inject(ActivatedRoute);

  protected readonly room = signal<Room | null>(null);
  protected readonly loading = signal(true);
  protected readonly notFound = signal(false);

  constructor() {
    const roomId = this.route.snapshot.paramMap.get('roomId');
    if (!roomId) {
      this.loading.set(false);
      this.notFound.set(true);
      return;
    }

    this.roomsService.getRoomDetail(roomId).subscribe({
      next: (room) => {
        this.room.set(room);
        this.loading.set(false);
      },
      error: () => {
        this.notFound.set(true);
        this.loading.set(false);
      },
    });
  }
}
